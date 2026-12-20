"""Read official NuGet metadata on a remote runner to select a .NET 10-compatible pair."""
import json
import urllib.request
import xml.etree.ElementTree as ET

BASE = "https://api.nuget.org/v3-flatcontainer/"
def get(url):
    with urllib.request.urlopen(url, timeout=30) as r:
        return r.read(4 * 1024 * 1024)
versions = json.loads(get(BASE + "dsharpplus.commands/index.json"))["versions"]
for version in reversed(versions[-50:]):
    if not version.startswith("5.0.0"):
        continue
    root = ET.fromstring(get(BASE + "dsharpplus.commands/" + version + "/dsharpplus.commands.nuspec"))
    groups = [n.attrib.get("targetFramework", "") for n in root.iter() if n.tag.endswith("group")]
    print(version, groups, flush=True)
    if any(v.lower().replace(".", "").startswith(("net10", "net9", "net8", "netstandard")) for v in groups):
        print("NET10_COMPATIBLE_DSHARP_PAIR=" + version, flush=True)
        core = ET.fromstring(get(BASE + "dsharpplus/" + version + "/dsharpplus.nuspec"))
        print("CORE_GROUPS=" + str([n.attrib.get("targetFramework", "") for n in core.iter() if n.tag.endswith("group")]), flush=True)
        break
else:
    raise SystemExit("No compatible pair in inspected metadata")
