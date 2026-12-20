"""Create the user-requested single installation archive on GitHub runners."""
import argparse
import hashlib
import io
import json
from pathlib import Path, PurePosixPath
import urllib.request
import urllib.error
import time
import xml.etree.ElementTree as ET
from zipfile import ZipFile, ZIP_DEFLATED

ROOT = Path(__file__).resolve().parents[1]
CACHE = ROOT / ".build" / "archives"
COMPONENTS = ("Chronicler", "MightyMooseCore")
REQUIRED = {
    "chronicler.dll", "mightymoosecore.dll", "system.data.sqlite.dll",
    "sqlite.interop.dll", "nito.asyncex.coordination.dll",
    "nito.asyncex.tasks.dll", "nito.collections.deque.dll", "nito.disposables.dll",
}

def digest(data):
    return hashlib.sha256(data).hexdigest()

def acquire(source):
    CACHE.mkdir(parents=True, exist_ok=True)
    path = CACHE / source["file"]
    if not path.exists():
        request = urllib.request.Request(source["url"], headers={"User-Agent": "SanctuaryCore-Bundle/0.1"})
        for attempt in range(4):
            try:
                with urllib.request.urlopen(request, timeout=90) as response:
                    data = response.read(64 * 1024 * 1024 + 1)
                break
            except (urllib.error.URLError, TimeoutError):
                if attempt == 3:
                    raise
                print("Temporary download failure, retrying " + source["name"], flush=True)
                time.sleep(2 ** attempt)
        if len(data) > 64 * 1024 * 1024:
            raise ValueError("Archive exceeds size limit")
        if digest(data).lower() != source["sha256"].lower():
            raise ValueError("Archive differs from supplied ZIP: " + source["name"])
        path.write_bytes(data)
    data = path.read_bytes()
    if digest(data).lower() != source["sha256"].lower():
        raise ValueError("Cached archive mismatch: " + source["name"])
    return data

def entries(data):
    with ZipFile(io.BytesIO(data)) as archive:
        if len(archive.infolist()) > 5000 or sum(i.file_size for i in archive.infolist()) > 128 * 1024 * 1024:
            raise ValueError("Archive limits exceeded")
        for info in archive.infolist():
            if info.is_dir():
                continue
            name = info.filename.replace("\\", "/")
            p = PurePosixPath(name)
            if p.is_absolute() or ".." in p.parts or ":" in name:
                raise ValueError("Unsafe archive path")
            yield str(p), archive.read(info)

def destination(component, original):
    p = PurePosixPath(original)
    # Preserve the upstream server-root layout, including native SQLite paths.
    for index, part in enumerate(p.parts):
        if part.lower() in ("mods", "configs"):
            return str(PurePosixPath(*p.parts[index:]))
    if p.suffix.lower() == ".dll":
        parent = "Mods/MightyMoose/Chronicler" if component == "Chronicler" else "Mods/MightyMoose"
        return parent + "/" + original
    if p.name.lower().endswith(".template"):
        return "Configs/" + p.name
    return "docs/reference/" + component + "/" + original

def sources():
    items = json.loads((ROOT / "audit/sources.json").read_text(encoding="utf-8"))
    selected = [s for s in items if s["name"] in COMPONENTS]
    if {s["name"] for s in selected} != set(COMPONENTS):
        raise ValueError("Required component missing")
    return selected

def prepare():
    selected = sources()
    for source in selected:
        data = acquire(source)
        print(source["name"], source["sha256"], flush=True)
        for path, _ in entries(data):
            print("  " + path, flush=True)
        if source["name"] == "Chronicler":
            reference = ROOT / ".build/reference"
            reference.mkdir(parents=True, exist_ok=True)
            for original, content in entries(data):
                base = PurePosixPath(original).name
                if base.lower() in ("system.data.sqlite.dll", "sqlite.interop.dll"):
                    (reference / base).write_bytes(content)
        if source["name"] == "MightyMooseCore":
            matches = [content for name, content in entries(data)
                       if PurePosixPath(name).name.lower() == "mightymoosecore.dll"]
            if len(matches) != 1:
                raise ValueError("Exactly one MightyMooseCore required")
            target = ROOT / ".build/reference/MightyMooseCore.dll"
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_bytes(matches[0])

def package():
    payload = {}
    provenance = {}
    dlls = {}
    def add(name, data, origin):
        key = name.lower()
        if key in (p.lower() for p in payload):
            existing = next(p for p in payload if p.lower() == key)
            if payload[existing] != data:
                raise ValueError("Conflicting package path: " + name)
            return
        if name.lower().endswith(".dll"):
            base = PurePosixPath(name).name.lower()
            if base.startswith(("eco.", "ecoserver.", "strangecloud.")):
                raise ValueError("Eco game binaries must never be redistributed: " + name)
            if base in dlls:
                other = dlls[base]
                if payload[other] != data:
                    raise ValueError("Conflicting dependency binaries: " + base)
                return
            dlls[base] = name
        payload[name] = data
        provenance[name] = {"origin": origin, "sha256": digest(data), "bytes": len(data)}

    for source in sources():
        for path, data in entries(acquire(source)):
            # Databases and active configs must never overwrite an existing server.
            if path.lower().endswith((".db", ".sqlite", ".sqlite3", ".eco")):
                raise ValueError("Unexpected active configuration or database in input: " + path)
            add(destination(source["name"], path), data, source["name"] + ":" + path)
    output = ROOT / "src/SanctuaryCore/bin/Release/net10.0"
    main = output / "SanctuaryCore.dll"
    if not main.is_file():
        raise ValueError("SanctuaryCore.dll was not built")
    add("Mods/SanctuaryCore/SanctuaryCore.dll", main.read_bytes(), "compiled Sanctuary Core + Sanctuary Link")
    assets = json.loads((ROOT / "src/SanctuaryCore/obj/project.assets.json").read_text())
    target = next(iter(assets["targets"].values()))
    by_id = {key.rsplit("/", 1)[0].lower(): key for key, value in target.items() if value.get("type") == "package"}
    project = ET.parse(ROOT / "src/SanctuaryCore/SanctuaryCore.csproj")
    roots = [node.attrib["Include"].lower() for node in project.iter("PackageReference")
             if node.attrib["Include"].lower() != "eco.referenceassemblies"]
    queue = list(roots)
    included_packages = set()
    allowed_dlls = set()
    while queue:
        identity = queue.pop()
        if identity in included_packages:
            continue
        if identity == "eco.referenceassemblies" or identity.startswith("strangecloud"):
            raise ValueError("Build-only Eco dependency entered runtime closure")
        included_packages.add(identity)
        entry = target[by_id[identity]]
        queue.extend(dependency.lower() for dependency in entry.get("dependencies", {}))
        for runtime_path in entry.get("runtime", {}):
            if runtime_path.lower().endswith(".dll"):
                allowed_dlls.add(PurePosixPath(runtime_path).name)
    for name in sorted(allowed_dlls):
        dll = output / name
        if not dll.is_file():
            raise ValueError("Required NuGet runtime dependency missing: " + name)
        add("Mods/SanctuaryCore/Dependencies/" + name, dll.read_bytes(), "NuGet runtime closure")
    ignored = sorted(d.name for d in output.glob("*.dll")
                     if d.name not in allowed_dlls and d.name != "SanctuaryCore.dll")
    print("Excluded build-only files: " + ", ".join(ignored))
    if not REQUIRED.issubset(dlls):
        raise ValueError("Missing embedded dependencies: " + str(REQUIRED - dlls.keys()))
    if "discordlink.dll" in dlls:
        raise ValueError("Sanctuary Link must compile into SanctuaryCore.dll")
    for path in ["LICENSE.txt", "THIRD_PARTY_NOTICES.md", "README.md", "README.fr.md", "docs/INSTALLATION_BUNDLE.md",
                 "docs/RELEASE_NOTES_0.1.0-alpha.2.md", "vendor/SanctuaryLink/UPSTREAM.md",
                 "vendor/SanctuaryLink/LICENSE.txt", "config/distribution-contract.json"]:
        add(path, (ROOT / path).read_bytes(), "repository")
    assets = json.loads((ROOT / "src/SanctuaryCore/obj/project.assets.json").read_text())
    packages = []
    for identity, library in assets["libraries"].items():
        if library.get("type") != "package" or identity.rsplit("/", 1)[0].lower() not in included_packages:
            continue
        name, version = identity.rsplit("/", 1)
        packages.append({"id": name, "version": version, "source": "https://www.nuget.org/packages/" + identity})
        for folder in assets["packageFolders"]:
            package_root = Path(folder) / library["path"]
            if not package_root.is_dir():
                continue
            for notice in package_root.rglob("*"):
                if not notice.is_file() or not notice.name.lower().startswith(("license", "notice", "third-party-notices")):
                    continue
                if notice.suffix.lower() not in ("", ".txt", ".md"):
                    continue
                add("licenses/packages/" + identity + "/" + notice.relative_to(package_root).as_posix(),
                    notice.read_bytes(), "NuGet:" + identity)
            break
    add("licenses/NUGET-PACKAGES.json", json.dumps(packages, indent=2).encode(), "NuGet restore metadata")
    manifest = {
        "package": "SanctuaryCore-0.1.0-alpha.2-Windows-x64",
        "scope": "Sanctuary Link compiled into SanctuaryCore.dll; full unchanged Chronicler engine and Core bundled",
        "notYetIntegrated": ["EasyServer", "Nid Chat Tags", "Discord Popup", "votes", "complete native administration UI"],
        "runtimeTested": False, "files": provenance,
    }
    manifest_data = json.dumps(manifest, indent=2, ensure_ascii=False).encode("utf-8")
    payload["BUNDLE-MANIFEST.json"] = manifest_data
    dist = ROOT / "dist"
    dist.mkdir(exist_ok=True)
    archive_path = dist / "SanctuaryCore-v0.1.0-alpha.2-Windows-x64.zip"
    with ZipFile(archive_path, "w", ZIP_DEFLATED) as archive:
        for name, data in sorted(payload.items()):
            archive.writestr(name, data)
    with ZipFile(archive_path) as archive:
        if archive.testzip() is not None or len(archive.namelist()) != len(payload):
            raise ValueError("Invalid output archive")
    (dist / "BUNDLE-MANIFEST.json").write_bytes(manifest_data)
    (dist / "SHA256SUMS.txt").write_text(digest(archive_path.read_bytes()) + "  " + archive_path.name + "\n")
    print("Single installation archive created:", archive_path.name)
    print("Native SQLite is the original Windows binary; Linux runtime is not supported by this archive.")
    for name in sorted(dlls.values()):
        print("  " + name)

if __name__ == "__main__":
    parser = argparse.ArgumentParser()
    parser.add_argument("action", choices=["prepare", "package"])
    args = parser.parse_args()
    prepare() if args.action == "prepare" else package()
