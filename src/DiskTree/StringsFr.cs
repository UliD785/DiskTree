namespace DiskTree;

/// <summary>Textes français (France). Espaces réservés {0}, {1} ... comme string.Format.</summary>
internal static class StringsFr
{
    public static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>
    {
        // ---------- Formate ----------
        ["Fmt.Units"] = "o|Ko|Mo|Go|To|Po",
        ["Fmt.Percent"] = "{0} %",

        // ---------- Allgemein ----------
        ["Common.Cancel"] = "Annuler",
        ["Common.Ok"] = "OK",
        ["Common.Close"] = "Fermer",
        ["Common.Canceled"] = "annulé",
        ["Common.Freed"] = "{0} libérés",

        ["Caption.Minimize"] = "Réduire",
        ["Caption.Maximize"] = "Agrandir",
        ["Caption.Restore"] = "Niveau inférieur",
        ["Caption.Close"] = "Fermer",

        // ---------- Baum ----------
        ["Tree.LinkNotCounted"] = "Lien – non compté",
        ["Tree.FilesFolders"] = "{0} fichiers · {1} dossiers",
        ["Tree.NoAccess"] = "accès refusé",
        ["Ext.File"] = "Fichier",
        ["Ext.None"] = "(aucune)",

        // ---------- Loeschen (Kern) ----------
        ["Delete.RefuseDrive"] = "Un lecteur entier ne peut pas être supprimé.",
        ["Delete.RefuseSystem"] = "Il s'agit d'un dossier système de Windows ou de votre profil. Il ne sera pas supprimé.",
        ["Delete.WindowsError"] = "Windows signale l'erreur {0}",
        ["Delete.RecycleBinError"] = "Corbeille : erreur {0}",

        // ---------- Fortschritt ----------
        ["Progress.FreedOf"] = "{0} libérés sur {1}",
        ["Progress.Freed"] = "{0} libérés",
        ["Progress.FilesDeleted"] = "{0} fichiers supprimés",
        ["Progress.InUse"] = "{0} en cours d'utilisation, conservés",
        ["Progress.Canceling"] = "annulation en cours …",
        ["Progress.CancelingButton"] = "Annulation en cours …",

        // ---------- Hauptfenster ----------
        ["Main.DriveBoxTip"] = "Lecteur ou dossier à analyser",
        ["Main.ShareBy"] = "Part selon",
        ["Main.BySizeTip"] = "Barres et ordre selon la taille logique",
        ["Main.ByAllocTip"] = "Barres et ordre selon l'espace occupé sur le disque",
        ["Main.Scan"] = "Analyser",
        ["Main.BrowseTip"] = "Analyser un dossier au lieu d'un lecteur",
        ["Main.Browse"] = "Choisir un dossier",
        ["Main.ExpandTip"] = "Développe en suivant à chaque niveau le plus gros dossier",
        ["Main.Expand"] = "Développer les plus gros",
        ["Main.CleanupTip"] = "Recommandations : fichiers temporaires, caches des navigateurs, Corbeille, WSL et plus",
        ["Main.Cleanup"] = "Libérer de l'espace",
        ["Main.Scanned"] = "Analysé",
        ["Main.AllocatedOnDisk"] = "Occupé sur le disque",
        ["Main.EmptyTitle"] = "Où est passé l'espace ?",
        ["Main.EmptyText"] = "Choisissez un lecteur ou un dossier, puis cliquez sur « Analyser ». L'arborescence affiche ensuite chaque dossier trié par taille.",
        ["Main.Ready"] = "Prêt.",
        ["Main.CleanedUp"] = "Nettoyage terminé : {0} libérés. Une nouvelle analyse affiche l'état actuel dans l'arborescence.",
        ["Main.FreeOf"] = "{0} libres sur {1}",
        ["Main.PickFolderTitle"] = "Choisir le dossier à analyser",
        ["Main.Done"] = "Terminé",
        ["Main.Canceled"] = "Annulé.",
        ["Main.Error"] = "Erreur : {0}",
        ["Main.Rescanned"] = "Nouvelle analyse :",
        ["Main.Scanning"] = "Analyse … {0} fichiers · {1} dossiers · {2} · {3} · {4}",
        ["Main.Denied"] = "{0} dossiers inaccessibles",
        ["Main.Summary"] = "{0} : {1} fichiers, {2} dossiers, {3} (occupé : {4}) en {5} s",
        ["Main.DriveUsage"] = "Lecteur {0}  ·  {1} utilisés  ·  {2} libres sur {3}",

        ["Drive.Fixed"] = "Disque local",
        ["Drive.Removable"] = "Disque amovible",
        ["Drive.Network"] = "Lecteur réseau",
        ["Drive.CdRom"] = "Lecteur optique",
        ["Drive.Other"] = "Lecteur",

        ["Col.Size"] = "Taille",
        ["Col.Allocated"] = "Occupé",
        ["Col.AllocatedTip"] = "Occupé sur le disque (GetCompressedFileSize, arrondi au cluster)",
        ["Col.Share"] = "Part",
        ["Col.Name"] = "Nom",
        ["Col.Modified"] = "Modifié",
        ["Col.Folder"] = "Dossier",
        ["Col.Type"] = "Type",
        ["Col.Files"] = "Fichiers",

        ["Menu.ShowInExplorer"] = "Afficher dans l'Explorateur de fichiers",
        ["Menu.CopyPath"] = "Copier le chemin",
        ["Menu.Rescan"] = "Réanalyser ce dossier",
        ["Menu.Recycle"] = "Placer dans la Corbeille",
        ["Menu.RecycleKey"] = "Suppr",
        ["Menu.DeletePermanently"] = "Supprimer définitivement …",
        ["Menu.DeleteKey"] = "Maj+Suppr",

        ["Tab.LargestFiles"] = "Plus gros fichiers",
        ["Tab.FileTypes"] = "Types de fichiers",

        ["Sel.None"] = "Aucune sélection",
        ["Sel.FolderInfo"] = "{0} · occupé : {1} · {2} fichiers · {3} dossiers",
        ["Sel.FileInfo"] = "{0} · occupé : {1} · modifié le {2}",

        ["Del.NotDeletableTitle"] = "Suppression impossible",
        ["Del.NotDeletableRoot"] = "DiskTree ne supprime pas le dossier analysé lui-même – choisissez un élément qu'il contient.",
        ["Del.ImpossibleTitle"] = "Suppression impossible",
        ["Del.WhatFolder"] = "Dossier contenant {0} fichiers et {1} sous-dossiers, {2}.",
        ["Del.WhatFile"] = "Fichier, {0}.",
        ["Del.WhatLink"] = "Lien – seul le lien est supprimé, pas sa cible.",
        ["Del.NoUndo"] = "Cette action est irréversible.",
        ["Del.Restorable"] = "Vous pourrez le restaurer depuis la Corbeille.",
        ["Del.SystemWarning"] = "Attention : cet élément se trouve dans un dossier système ou de programme. Des programmes ou Windows peuvent ensuite afficher des erreurs.",
        ["Del.TitlePermanent"] = "Supprimer définitivement « {0} » ?",
        ["Del.TitleRecycle"] = "Placer « {0} » dans la Corbeille ?",
        ["Del.ButtonPermanent"] = "Supprimer définitivement",
        ["Del.ButtonRecycle"] = "Placer dans la Corbeille",
        ["Del.Deleting"] = "Suppression de {0} …",
        ["Del.ProgressTitle"] = "Suppression",
        ["Del.Deleted"] = "Supprimé : {0} ({1})",
        ["Del.Recycled"] = "Placé dans la Corbeille : {0} ({1})",
        ["Del.PartialRescanned"] = "Suppression incomplète, nouvelle lecture effectuée :",
        ["Del.Partial"] = "Suppression incomplète ({0} fichiers en cours d'utilisation ou sans autorisation) : {1}",
        ["Del.NotDeleted"] = "Non supprimé : {0}",

        // ---------- Einstellungen ----------
        ["Settings.Tip"] = "Paramètres",
        ["Settings.Theme"] = "Thème",
        ["Settings.ThemeSystem"] = "Comme Windows",
        ["Settings.ThemeLight"] = "Clair",
        ["Settings.ThemeDark"] = "Sombre",
        ["Settings.Language"] = "Langue",
        ["Settings.LanguageSystem"] = "Comme Windows ({0})",
        ["Settings.About"] = "À propos de DiskTree",

        // ---------- Updates ----------
        ["Settings.AutoUpdate"] = "Rechercher automatiquement les mises à jour",
        ["Settings.CheckNow"] = "Rechercher les mises à jour maintenant",
        ["Update.Available"] = "DiskTree {0} est disponible – version installée : {1}.",
        ["Update.Install"] = "Installer",
        ["Update.Notes"] = "Nouveautés",
        ["Update.Skip"] = "Ignorer cette version",
        ["Update.Later"] = "Plus tard",
        ["Update.ConfirmTitle"] = "Installer DiskTree {0} ?",
        ["Update.ConfirmText"] = "DiskTree télécharge le programme d'installation depuis GitHub, vérifie sa somme de contrôle, se ferme, installe la mise à jour puis redémarre. Si le runtime .NET requis est absent, Windows demandera des droits d'administrateur.",
        ["Update.ConfirmButton"] = "Installer et redémarrer",
        ["Update.Downloading"] = "Téléchargement de la mise à jour",
        ["Update.DownloadingStage"] = "Téléchargement et vérification de DiskTree {0} …",
        ["Update.ChecksumMissing"] = "La version publiée ne contient pas de somme de contrôle pour le programme d'installation. La mise à jour n'a pas été installée.",
        ["Update.ChecksumFailed"] = "La somme de contrôle du programme d'installation téléchargé ne correspond pas. La mise à jour n'a pas été installée.",
        ["Update.Failed"] = "Échec de la mise à jour",
        ["Update.UpToDate"] = "DiskTree est à jour",
        ["Update.UpToDateText"] = "Vous disposez de la dernière version ({0}).",
        ["Update.CheckFailed"] = "Échec de la recherche de mises à jour",
        ["Update.CheckFailedText"] = "GitHub est injoignable ou n'a pas renvoyé de réponse valide.",

        // ---------- WSL-Monitor ----------
        ["Main.Wsl"] = "Moniteur WSL",
        ["Main.WslTip"] = "Suivre en direct la charge de la VM WSL et régler processeurs, mémoire et disque",
        ["Mon.WindowTitle"] = "Moniteur WSL – DiskTree",
        ["Mon.TitleSuffix"] = "  ·  Moniteur WSL",
        ["Mon.Title"] = "Moniteur WSL",
        ["Mon.Subtitle"] = "Charge en direct de la VM WSL 2, actualisée chaque seconde. Processeur et mémoire sont communs à toutes les distributions, le disque est celui de la distribution choisie.",
        ["Mon.Distro"] = "Distribution",
        ["Mon.Cpu"] = "Processeur",
        ["Mon.Memory"] = "Mémoire",
        ["Mon.Disk"] = "Disque",
        ["Mon.PerCpu"] = "Processeurs virtuels",
        ["Mon.Resources"] = "Ressources",
        ["Mon.Processors"] = "Processeurs",
        ["Mon.MemorySetting"] = "Mémoire",
        ["Mon.SwapSetting"] = "Mémoire d'échange (swap)",
        ["Mon.Save"] = "Enregistrer dans .wslconfig",
        ["Mon.Undo"] = "Annuler",
        ["Mon.Restart"] = "Redémarrer WSL",
        ["Mon.DiskSetting"] = "Taille max. du disque",
        ["Mon.Resize"] = "Redimensionner",
        ["Mon.CpuN"] = "vCPU {0}",
        ["Mon.UnknownCpu"] = "Type de processeur inconnu",
        ["Mon.Mhz"] = "{0} MHz",
        ["Mon.PerSec"] = "{0}/s",
        ["Mon.NoDistro"] = "Aucune distribution WSL 2 trouvée.",
        ["Mon.NotRunning"] = "{0} n'est pas démarrée",
        ["Mon.NotRunningText"] = "La mesure ne fonctionne que dans une distribution démarrée. « Démarrer » la démarre avec ses services et mesure tant que cette fenêtre est ouverte.",
        ["Mon.Connecting"] = "Connexion à {0} …",
        ["Mon.Stopped"] = "Mesure dans {0} terminée",
        ["Mon.CpuCount"] = "{0} sur {1} processeurs logiques attribués",
        ["Mon.MemOf"] = "sur {0} attribués · {1} · cache {2}",
        ["Mon.SwapOf"] = "Swap : {0} sur {1} utilisés",
        ["Mon.NoSwap"] = "Pas de swap",
        ["Mon.DiskOf"] = "{0} virtuels · {1} libres · {2}",
        ["Mon.Read"] = "Lecture {0}",
        ["Mon.Write"] = "Écriture {0}",
        ["Mon.Live"] = "En direct depuis {0}, {1}. Tant que la fenêtre est ouverte, un petit processus de mesure y tourne.",
        ["Mon.Gb"] = "{0} Go",
        ["Mon.IsDefault"] = "Valeur WSL par défaut",
        ["Mon.OfHost"] = "sur {0}",
        ["Mon.ResourcesHint"] = "S'applique à toute la VM WSL et est enregistré dans .wslconfig. Cet ordinateur : {0}, {1} processeurs logiques, {2} de mémoire. Les nouvelles valeurs prennent effet après un redémarrage de WSL.",
        ["Mon.SaveFailed"] = "Impossible d'enregistrer .wslconfig",
        ["Mon.PendingRunning"] = "La VM en cours a {0} processeurs et {1} ; les réglages indiquent {2} et {3}. Ils prendront effet après un redémarrage de WSL.",
        ["Mon.PendingSaved"] = "Enregistré. Les nouvelles valeurs prennent effet après un redémarrage de WSL.",
        ["Mon.NoneRunning"] = "aucune",
        ["Mon.RestartTitle"] = "Redémarrer WSL",
        ["Mon.RestartText"] = "Toutes les distributions et la VM WSL s'arrêtent immédiatement (en cours : {0}). Les programmes et services qu'elles contiennent – conteneurs, bases de données, clusters – sont interrompus.",
        ["Mon.DiskNeedsRunning"] = "La taille actuelle n'est connue que lorsque la distribution est démarrée.",
        ["Mon.NoResize"] = "Cette version de WSL ne peut pas redimensionner le disque (wsl --manage --resize absent). Solution : wsl --update.",
        ["Mon.DiskHint"] = "Disque virtuel de {0} : actuellement {1}, {2} utilisés. Le fichier VHDX ne grossit qu'avec les données, pas avec cette limite.",
        ["Mon.GrowText"] = "Le disque virtuel de {0} passera de {1} à {2}. {0} sera arrêtée pour cela.",
        ["Mon.ShrinkText"] = "Le disque virtuel de {0} sera réduit de {1} à {2}. {0} sera arrêtée pour cela. La réduction déplace des données dans le système de fichiers – faites d'abord une sauvegarde (wsl --export).",
        ["Mon.ResizeTitle"] = "Redimensionner le disque",
        ["Mon.ResizeDetail"] = "Les programmes et services en cours dans cette distribution sont interrompus.",
        ["Mon.Resizing"] = "Redimensionnement de {0} …",
        ["Mon.ResizeDone"] = "Le disque de {0} fait maintenant {1}.",
        ["Mon.ResizeFailed"] = "Le disque n'a pas pu être redimensionné.",
        ["Mon.StartShort"] = "Démarrer",
        ["Mon.StartTip"] = "Démarre la distribution choisie (et donc WSL) et la mesure",
        ["Mon.RestartShort"] = "Redémarrer",
        ["Mon.RestartTip"] = "Arrête WSL et redémarre la distribution choisie – les nouvelles valeurs de .wslconfig s'appliquent ensuite",
        ["Mon.Stop"] = "Arrêter",
        ["Mon.StopTip"] = "Arrête toutes les distributions et la VM WSL (wsl --shutdown)",
        ["Mon.StopTitle"] = "Arrêter WSL",
        ["Mon.StopDetail"] = "La VM WSL rend ensuite sa mémoire à Windows.",
        ["Mon.RestartDetail"] = "Ensuite, {0} redémarre avec les valeurs de .wslconfig.",
        ["Mon.Stopping"] = "Arrêt de WSL …",
        ["Mon.StoppedAll"] = "WSL est arrêté",
        ["Mon.StoppedAllText"] = "Toutes les distributions et la VM WSL sont arrêtées. « Démarrer » redémarre la distribution choisie.",


        // ---------- Info ----------
        ["About.WindowTitle"] = "À propos – DiskTree",
        ["About.TitleSuffix"] = "  ·  À propos",
        ["About.Tagline"] = "L'espace disque sous forme d'arborescence – voyez où part l'espace et libérez-le.",
        ["About.Version"] = "Version",
        ["About.Manufacturer"] = "Éditeur",
        ["About.License"] = "Licence",
        ["About.LicenseName"] = "Open source sous licence MIT",
        ["About.LicenseSummary"] = "Utilisation, modification et redistribution libres, y compris à des fins commerciales – à condition de conserver la mention de copyright et de licence. Sans garantie.",
        ["About.Runtime"] = "Runtime",
        ["About.Source"] = "Code source",
        ["About.ThirdParty"] = "Composants tiers",
        ["About.Trademarks"] = "Les noms de navigateurs, de programmes et de services sont des marques de leurs propriétaires. DiskTree ne les cite que pour désigner leurs dossiers de cache et n'est affilié à aucun d'eux.",
        ["About.LicenseTexts"] = "Textes de licence",
        ["About.LicenseOwn"] = "Licence MIT de DiskTree",
        ["About.NoticesFull"] = "Mentions relatives aux composants tiers (version complète)",
        ["About.CopyTip"] = "Copier la version et le runtime pour les rapports d'erreur",
        ["About.Copy"] = "Copier les infos de version",
        ["About.DotNetUsage"] = "Runtime et interface, y compris Fluent Design. Non fourni – le programme d'installation télécharge si nécessaire le package d'origine auprès de Microsoft. DiskTree.exe contient le lanceur .NET.",
        ["About.WixUsage"] = "Génère le MSI et le programme d'installation. Le moteur Burn, l'interface d'installation standard et la vérification de .NET sont intégrés au programme d'installation ou au MSI, sans modification. Code source à l'adresse indiquée (tag v5.0.2).",
        ["About.FontsUsage"] = "Icônes et police. Éléments de Windows, simplement utilisés et non redistribués.",
        ["About.WslUsage"] = "Appelés pour Sparse et la compression, non fournis.",
        ["About.VersionBuild"] = "{0} (build {1})",
        ["About.NotFound"] = "(introuvable)",

        // ---------- Aufraeum-Fenster ----------
        ["Cleanup.WindowTitle"] = "Nettoyage – DiskTree",
        ["Cleanup.TitleSuffix"] = "  ·  Nettoyage",
        ["Cleanup.Subtitle"] = "Seuls les éléments cochés sont supprimés – définitivement, sans passer par la Corbeille. Les fichiers en cours d'utilisation sont conservés.",
        ["Cleanup.Checking"] = "Vérification des zones …",
        ["Cleanup.CheckingShort"] = "Vérification …",
        ["Cleanup.Counting"] = "Comptage : {0}",
        ["Cleanup.MeasuredOf"] = "{0} sur {1}",
        ["Cleanup.Selected"] = "Sélectionné",
        ["Cleanup.Refresh"] = "Vérifier à nouveau",
        ["Cleanup.Clean"] = "Nettoyer",
        ["Cleanup.AdminTip"] = "Le dossier Temp de Windows, les rapports d'erreurs et les téléchargements de mises à jour nécessitent des droits d'administrateur",
        ["Cleanup.Admin"] = "Exécuter en tant qu'administrateur",
        ["Cleanup.NoAdmin"] = "Continuer sans droits d'administrateur.",
        ["Cleanup.Total"] = "Au total, {0} peuvent être libérés dans {1} zones.",
        ["Cleanup.OneArea"] = "1 zone",
        ["Cleanup.Areas"] = "{0} zones",
        ["Cleanup.ConfirmTitle"] = "Libérer {0} ?",
        ["Cleanup.ConfirmText"] = "Les zones cochées seront vidées définitivement – sans passer par la Corbeille. Les fichiers actuellement en cours d'utilisation sont conservés.",
        ["Cleanup.ProgressTitle"] = "Nettoyage en cours",
        ["Cleanup.SkippedDetail"] = "{0} fichiers étaient en cours d'utilisation ou sans autorisation et ont été conservés.",
        ["Cleanup.CanceledFreed"] = "Annulé – {0} libérés",
        ["Cleanup.FilesDeleted"] = "{0} fichiers supprimés.",
        ["Cleanup.StatusFreed"] = "{0} libérés ({1} fichiers).",

        ["Group.system"] = "Système",
        ["Group.browser"] = "Navigateurs",
        ["Group.dev"] = "Développement",
        ["Group.wsl"] = "WSL",
        ["Group.hints"] = "À vérifier vous-même",

        // ---------- Aufraeum-Bereiche ----------
        ["Clean.FilesRunning"] = "{0} fichiers …",
        ["Clean.OneElement"] = "1 élément",
        ["Clean.Elements"] = "{0} éléments",
        ["Clean.OneFile"] = "1 fichier",
        ["Clean.Files"] = "{0} fichiers",
        ["Clean.NoteRunning"] = "{0} est en cours d'exécution – fermez-le, puis cliquez sur « Vérifier à nouveau ».",
        ["Clean.TheProgram"] = "Le programme",
        ["Clean.NoteAdmin"] = "Partiellement réservé aux administrateurs – sans ces droits, seuls les fichiers accessibles sont comptés et supprimés.",
        ["Clean.NoteHibernateOff"] = "La mise en veille prolongée est désactivée – il n'y a rien à récupérer ici.",

        ["Clean.Temp"] = "Fichiers temporaires",
        ["Clean.TempDesc"] = "Restes d'installations et de programmes dans votre propre dossier Temp. Uniquement les fichiers inchangés depuis plus d'un jour.",
        ["Clean.WinTemp"] = "Fichiers temporaires de Windows",
        ["Clean.WinTempDesc"] = "Windows\\Temp, plus anciens qu'un jour.",
        ["Clean.Recycle"] = "Corbeille",
        ["Clean.RecycleDesc"] = "Fichiers supprimés de tous les lecteurs. Impossible de les restaurer ensuite.",
        ["Clean.Wer"] = "Rapports d'erreurs",
        ["Clean.WerDesc"] = "Rapports de plantage de programmes collectés par Windows (WER).",
        ["Clean.Dumps"] = "Vidages sur incident",
        ["Clean.DumpsDesc"] = "Vidages mémoire de programmes plantés et de Windows (Minidump, MEMORY.DMP). Utiles uniquement pour le diagnostic.",
        ["Clean.Thumbs"] = "Miniatures",
        ["Clean.ThumbsDesc"] = "Aperçus de l'Explorateur de fichiers. Recréés en cas de besoin ; l'Explorateur en garde certains ouverts.",
        ["Clean.Shaders"] = "Caches de shaders graphiques",
        ["Clean.ShadersDesc"] = "Shaders précompilés de DirectX et des pilotes graphiques. Les jeux les régénèrent au prochain lancement.",
        ["Clean.WinUpdate"] = "Téléchargements de Windows Update",
        ["Clean.WinUpdateDesc"] = "Packages de mise à jour déjà installés. Windows les retélécharge si nécessaire.",

        ["Clean.BrowserCache"] = "{0} – Cache",
        ["Clean.ChromiumDesc"] = "Pages, images et scripts mis en cache de tous les profils. Les favoris, l'historique, les mots de passe et les connexions sont conservés.",
        ["Clean.GeckoDesc"] = "Pages et images mises en cache de tous les profils. Les favoris, l'historique et les connexions sont conservés.",

        ["Clean.NuGet"] = "Packages NuGet",
        ["Clean.NuGetDesc"] = "Packages .NET téléchargés. Ils sont retéléchargés lors de la prochaine build – la première build sera alors plus longue.",
        ["Clean.NuGetInfo"] =
            "De quoi s'agit-il ?\n" +
            "Le dossier global de packages de NuGet (%USERPROFILE%\\.nuget\\packages) et son cache HTTP. Chaque projet .NET " +
            "de cet ordinateur y récupère ses packages au lieu de les retélécharger. Chaque version de chaque package " +
            "utilisée un jour y est conservée – c'est pourquoi le dossier grossit fortement au fil des ans.\n\n" +
            "Que se passe-t-il à la suppression ?\n" +
            "Rien n'est perdu : lors de la prochaine build ou de « dotnet restore », NuGet retélécharge les packages nécessaires depuis " +
            "nuget.org ou les flux configurés.\n\n" +
            "Risques\n" +
            "• La première build suivante est plus longue et nécessite Internet.\n" +
            "• Sans réseau (en déplacement, VPN désactivé), les projets ne se génèrent à nouveau que lorsque les flux sont accessibles.\n" +
            "• Les packages de flux internes qui n'y existent plus ne peuvent pas être restaurés.\n" +
            "• Si Visual Studio ou une build est en cours, les fichiers verrouillés sont conservés.\n\n" +
            "Équivalent : « dotnet nuget locals all --clear ».",
        ["Clean.Npm"] = "Cache npm",
        ["Clean.NpmDesc"] = "Cache de npm. Les projets eux-mêmes ne sont pas touchés.",
        ["Clean.NpmInfo"] =
            "De quoi s'agit-il ?\n" +
            "Le cache de npm (%LOCALAPPDATA%\\npm-cache). npm y stocke chaque archive de package téléchargée " +
            "afin que « npm install » n'ait pas à la retélécharger. Les dossiers node_modules des projets en sont distincts et " +
            "ne sont pas touchés.\n\n" +
            "Que se passe-t-il à la suppression ?\n" +
            "npm retélécharge les packages depuis le registre lors du prochain « npm install ». Les projets déjà installés continuent de fonctionner.\n\n" +
            "Risques\n" +
            "• Les installations suivantes sont plus lentes et nécessitent Internet.\n" +
            "• « npm install --offline » ne refonctionne qu'une fois le cache de nouveau rempli.\n" +
            "• Les outils exécutés via npx sont eux aussi retéléchargés.\n\n" +
            "Équivalent : « npm cache clean --force ».",
        ["Clean.Yarn"] = "Cache Yarn",
        ["Clean.YarnDesc"] = "Cache de Yarn.",
        ["Clean.Pip"] = "Cache pip",
        ["Clean.PipDesc"] = "Cache des packages Python.",
        ["Clean.PipInfo"] =
            "De quoi s'agit-il ?\n" +
            "Le cache de pip (%LOCALAPPDATA%\\pip\\cache) : packages Python téléchargés et wheels générés " +
            "localement. Les packages installés dans Python ou dans des environnements virtuels se trouvent ailleurs et ne sont pas touchés.\n\n" +
            "Que se passe-t-il à la suppression ?\n" +
            "pip retélécharge les packages depuis PyPI ou l'index configuré lors du prochain « pip install ».\n\n" +
            "Risques\n" +
            "• Les packages sans wheel prêt à l'emploi (extensions C) sont recompilés – cela peut prendre plusieurs minutes et " +
            "nécessiter un compilateur.\n" +
            "• Sans Internet, il est impossible de créer de nouveaux environnements.\n\n" +
            "Équivalent : « pip cache purge ».",
        ["Clean.Gradle"] = "Cache Gradle",
        ["Clean.GradleDesc"] = "Dépendances téléchargées des builds Gradle.",
        ["Clean.VisualStudio"] = "Cache Visual Studio",
        ["Clean.VisualStudioDesc"] = "Cache des composants de Visual Studio.",

        ["Clean.WslDisk"] = "{0} – disque virtuel",
        ["Clean.WslSparseOn"] = "Sparse est activé : l'espace libéré par Linux est rendu automatiquement à Windows par l'image disque.",
        ["Clean.WslSparseOff"] = "Sparse est désactivé : l'image disque grossit mais ne rétrécit jamais d'elle-même – les fichiers supprimés dans Linux continuent d'occuper de l'espace sous Windows.",
        ["Clean.WslCompact"] = "Compresser …",
        ["Clean.WslSparseDisable"] = "Désactiver Sparse …",
        ["Clean.WslSparseEnable"] = "Activer Sparse …",

        ["Clean.Downloads"] = "Téléchargements",
        ["Clean.DownloadsDesc"] = "Les programmes d'installation et les archives y restent souvent bien après avoir servi.",
        ["Clean.ShowInTree"] = "Afficher dans l'arborescence",
        ["Clean.Hiberfil"] = "Fichier de mise en veille prolongée (hiberfil.sys)",
        ["Clean.HiberfilDesc"] = "Aussi volumineux qu'une bonne partie de la mémoire vive. Si vous n'utilisez ni la mise en veille prolongée ni le démarrage rapide, désactivez-le en tant qu'administrateur avec « powercfg /hibernate off ».",
        ["Clean.WindowsOld"] = "Installation précédente de Windows",
        ["Clean.WindowsOldDesc"] = "Windows.old permet de revenir à la version précédente. Suppression via les Paramètres de Windows, sous Stockage › Fichiers temporaires.",
        ["Clean.StorageSense"] = "Assistant Stockage de Windows",
        ["Clean.StorageSenseDesc"] = "Windows peut nettoyer régulièrement de lui-même les fichiers temporaires, la Corbeille et les téléchargements.",
        ["Clean.OpenSettings"] = "Ouvrir les Paramètres",

        // ---------- WSL ----------
        ["Wsl.Info"] =
            "De quoi s'agit-il ?\n" +
            "WSL 2 stocke chaque distribution Linux dans un disque virtuel (ext4.vhdx). Le fichier grossit lorsque Linux " +
            "écrit des données. Lorsque Linux supprime des fichiers, l'espace reste normalement occupé sous Windows – le fichier ne rétrécit " +
            "pas de lui-même.\n\n" +
            "Sparse\n" +
            "Lorsque Sparse est activé, WSL rend en continu les blocs libérés à Windows ; le fichier occupe alors à peu près l'espace que " +
            "Linux utilise réellement. Le basculement n'est possible que lorsque la distribution est arrêtée. Les anciennes versions de WSL exigeaient pour cela " +
            "« --allow-unsafe », car des images endommagées avaient été signalées.\n\n" +
            "Compresser\n" +
            "Réduit le fichier une seule fois à la partie occupée (« wsl --manage … --compact »). Il grossit ensuite de nouveau.\n\n" +
            "Risques\n" +
            "• La distribution est arrêtée pour cela – tout ce qui s'y exécute (Docker, Kubernetes, bases de données, shells " +
            "ouverts) est fermé.\n" +
            "• Une interruption en cours d'opération (coupure de courant) peut endommager l'image. Sauvegardez d'abord avec : " +
            "« wsl --export <distribution> <fichier.tar> ».\n" +
            "• La compression nécessite temporairement de l'espace libre et peut prendre plusieurs minutes pour les grandes images.\n\n" +
            "Estimation\n" +
            "Espace occupé par le fichier sous Windows moins espace occupé dans Linux (« df / »). Possible uniquement si la " +
            "distribution est en cours d'exécution – DiskTree ne la démarre pas pour cela. La gestion du système de fichiers a un coût, " +
            "le gain réel est généralement un peu inférieur.",
        ["Wsl.ImageAllocated"] = "L'image occupe {0}",
        ["Wsl.NotRunning"] = ". Non démarrée actuellement – l'occupation dans Linux est inconnue, l'estimation est donc indisponible.",
        ["Wsl.DfFailed"] = ". L'occupation dans Linux n'a pas pu être lue.",
        ["Wsl.EstimateSparse"] = ", {0} occupés dans Linux. Sparse rend l'espace en continu – la compression rapporterait environ {1} (estimation).",
        ["Wsl.Estimate"] = ", {0} occupés dans Linux – la compression libérerait environ {1} (estimation).",
        ["Wsl.EstimateShort"] = "Espace libéré estimé : environ {0}.",
        ["Wsl.NoEstimate"] = "L'espace qui sera libéré ne peut pas être estimé à l'avance.",
        ["Wsl.StopWarning"] = "La distribution est arrêtée pour cela – tout ce qui s'y exécute est fermé (par ex. Docker, Kubernetes, bases de données, shells ouverts). Pour plus de sécurité, sauvegardez d'abord avec « wsl --export ».",
        ["Wsl.NoSparse"] = "Cette version de WSL ne connaît pas « --set-sparse ». Mettez WSL à jour : « wsl --update ».",
        ["Wsl.NoCompact"] = "Cette version de WSL ne connaît pas « --compact ». Mettez WSL à jour (« wsl --update ») ou lancez DiskTree en tant qu'administrateur – DiskTree compressera alors via diskpart.",
        ["Wsl.StopFailed"] = "La distribution n'a pas pu être arrêtée.",
        ["Wsl.ShutdownFailed"] = "WSL n'a pas pu être arrêté.",
        ["Wsl.Timeout"] = "Délai d'attente dépassé.",
        ["Wsl.ReportedError"] = "WSL a signalé une erreur.",
        ["Wsl.NotPossible"] = "Impossible",
        ["Wsl.CompactImpossibleTitle"] = "Compression impossible",
        ["Wsl.DiskpartFallback"] = "Cette version de WSL ne peut pas le faire elle-même ; DiskTree arrête donc entièrement WSL (toutes les distributions) et compresse avec diskpart.",
        ["Wsl.CompactTitle"] = "Compresser « {0} » ?",
        ["Wsl.CompactDuration"] = "Cela peut prendre plusieurs minutes pour les grandes images.",
        ["Wsl.CompactButton"] = "Arrêter et compresser",
        ["Wsl.CompactProgress"] = "Compression de l'image WSL",
        ["Wsl.CompactStage"] = "Arrêt et compression de {0} …",
        ["Wsl.CompactDone"] = "L'image de « {0} » est compressée.",
        ["Wsl.CompactFailed"] = "Échec de la compression",
        ["Wsl.SparseOnText"] = "WSL rendra ensuite en continu à Windows l'espace libéré par Linux.",
        ["Wsl.SparseOffText"] = "L'image ne fera ensuite que grossir et ne rétrécira plus d'elle-même.",
        ["Wsl.SparseUnsafe"] = "Cette version de WSL considère Sparse comme non sûr (images endommagées signalées) et exige pour cela « --allow-unsafe ». En confirmant, l'option sera transmise.",
        ["Wsl.SparseOnTitle"] = "Activer Sparse pour « {0} » ?",
        ["Wsl.SparseOffTitle"] = "Désactiver Sparse pour « {0} » ?",
        ["Wsl.SparseOnButton"] = "Arrêter et activer",
        ["Wsl.SparseOffButton"] = "Arrêter et désactiver",
        ["Wsl.SparseOnProgress"] = "Activation de Sparse",
        ["Wsl.SparseOffProgress"] = "Désactivation de Sparse",
        ["Wsl.Stopping"] = "Arrêt de {0} …",
        ["Wsl.SparseIsOn"] = "Sparse est activé",
        ["Wsl.SparseIsOff"] = "Sparse est désactivé",
        ["Wsl.SparseOnDone"] = "L'espace libéré sera désormais rendu en continu à Windows. L'espace déjà occupé ne sera libéré que par « Compresser ».",
        ["Wsl.SparseOffDone"] = "L'image ne rétrécit plus d'elle-même. « Compresser » libère de l'espace ponctuellement, au besoin.",
        ["Wsl.ToggleFailed"] = "Échec du basculement",
    };
}
