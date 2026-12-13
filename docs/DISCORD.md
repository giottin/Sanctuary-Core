# Infrastructure Discord

Aucun bot, relais ou appel Discord n’est implémenté dans cette première DLL. Les mods de référence restent séparés ; aucun token n’est demandé ou enregistré.

DiscordLink officiel : https://github.com/Eco-DiscordLink/EcoDiscordPlugin . LICENSE.txt contient GNU AGPL version 3. Le projet develop consulté annonce 4.2.0/net10.0, DSharpPlus 5.0.0 et MightyMooseCore. Choisir une révision V14 vérifiée avant intégration. Préserver les comptes liés, commandes, rôles professions/villes et migrations après examen des modules réels.

EasyServer annonce un relais Discord par webhook. La future suite doit désigner un seul propriétaire par flux et par connexion, éviter boucles, doublons et resynchronisations concurrentes. Un rôle Discord ne doit jamais accorder le rang administrateur Sanctuary Core.

Les annonces et invitations doivent partager l’infrastructure de notifications lorsque leurs API sont établies. Ne pas traiter un message utilisateur dans un salon comme preuve de vote. Les paramètres structurels et secrets devront rester hors du jeu et du dépôt ; le diagnostic ne devra jamais afficher de token.
