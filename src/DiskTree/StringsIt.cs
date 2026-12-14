namespace DiskTree;

/// <summary>Testi italiani. Segnaposto {0}, {1} ... come string.Format.</summary>
internal static class StringsIt
{
    public static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>
    {
        // ---------- Formate ----------
        ["Fmt.Units"] = "B|KB|MB|GB|TB|PB",
        ["Fmt.Percent"] = "{0}%",

        // ---------- Allgemein ----------
        ["Common.Cancel"] = "Annulla",
        ["Common.Ok"] = "OK",
        ["Common.Close"] = "Chiudi",
        ["Common.Canceled"] = "annullato",
        ["Common.Freed"] = "{0} liberati",

        ["Caption.Minimize"] = "Riduci a icona",
        ["Caption.Maximize"] = "Ingrandisci",
        ["Caption.Restore"] = "Ripristina giù",
        ["Caption.Close"] = "Chiudi",

        // ---------- Baum ----------
        ["Tree.LinkNotCounted"] = "Collegamento – non conteggiato",
        ["Tree.FilesFolders"] = "{0} file · {1} cartelle",
        ["Tree.NoAccess"] = "nessun accesso",
        ["Ext.File"] = "File",
        ["Ext.None"] = "(nessuna)",

        // ---------- Loeschen (Kern) ----------
        ["Delete.RefuseDrive"] = "Un'intera unità non viene eliminata.",
        ["Delete.RefuseSystem"] = "Questa è una cartella di sistema di Windows o del tuo profilo. Non viene eliminata.",
        ["Delete.WindowsError"] = "Windows segnala l'errore {0}",
        ["Delete.RecycleBinError"] = "Cestino: errore {0}",

        // ---------- Fortschritt ----------
        ["Progress.FreedOf"] = "{0} di {1} liberati",
        ["Progress.Freed"] = "{0} liberati",
        ["Progress.FilesDeleted"] = "{0} file eliminati",
        ["Progress.InUse"] = "{0} in uso, non vengono toccati",
        ["Progress.Canceling"] = "annullamento in corso…",
        ["Progress.CancelingButton"] = "Annullamento in corso…",

        // ---------- Hauptfenster ----------
        ["Main.DriveBoxTip"] = "Unità o cartella da analizzare",
        ["Main.ShareBy"] = "Quota per",
        ["Main.BySizeTip"] = "Barre e ordine in base alla dimensione logica",
        ["Main.ByAllocTip"] = "Barre e ordine in base allo spazio occupato su disco",
        ["Main.Scan"] = "Analizza",
        ["Main.BrowseTip"] = "Analizza una cartella invece di un'unità",
        ["Main.Browse"] = "Scegli cartella",
        ["Main.ExpandTip"] = "Espande seguendo la cartella più grande a ogni livello",
        ["Main.Expand"] = "Espandi le più grandi",
        ["Main.CleanupTip"] = "Suggerimenti: file temporanei, cache dei browser, Cestino, WSL e altro",
        ["Main.Cleanup"] = "Libera spazio",
        ["Main.Scanned"] = "Analizzato",
        ["Main.AllocatedOnDisk"] = "Occupato su disco",
        ["Main.EmptyTitle"] = "Dov'è finito lo spazio?",
        ["Main.EmptyText"] = "Scegli un'unità o una cartella e premi «Analizza». L'albero mostrerà poi ogni cartella ordinata per dimensione.",
        ["Main.Ready"] = "Pronto.",
        ["Main.CleanedUp"] = "Pulizia completata: {0} liberati. Una nuova analisi mostra lo stato aggiornato nell'albero.",
        ["Main.FreeOf"] = "{0} liberi su {1}",
        ["Main.PickFolderTitle"] = "Scegli la cartella da analizzare",
        ["Main.Done"] = "Fatto",
        ["Main.Canceled"] = "Annullato.",
        ["Main.Error"] = "Errore: {0}",
        ["Main.Rescanned"] = "Analizzato di nuovo:",
        ["Main.Scanning"] = "Analisi in corso… {0} file · {1} cartelle · {2} · {3} · {4}",
        ["Main.Denied"] = "{0} cartelle senza accesso",
        ["Main.Summary"] = "{0}: {1} file, {2} cartelle, {3} (occupati {4}) in {5} s",
        ["Main.DriveUsage"] = "Unità {0}  ·  {1} occupati  ·  {2} liberi su {3}",

        ["Drive.Fixed"] = "Disco locale",
        ["Drive.Removable"] = "Disco rimovibile",
        ["Drive.Network"] = "Unità di rete",
        ["Drive.CdRom"] = "Unità ottica",
        ["Drive.Other"] = "Unità",

        ["Col.Size"] = "Dimensione",
        ["Col.Allocated"] = "Occupato",
        ["Col.AllocatedTip"] = "Occupato su disco (GetCompressedFileSize, arrotondato ai cluster)",
        ["Col.Share"] = "Quota",
        ["Col.Name"] = "Nome",
        ["Col.Modified"] = "Modificato",
        ["Col.Folder"] = "Cartella",
        ["Col.Type"] = "Tipo",
        ["Col.Files"] = "File",

        ["Menu.ShowInExplorer"] = "Mostra in Esplora file",
        ["Menu.CopyPath"] = "Copia percorso",
        ["Menu.Rescan"] = "Analizza di nuovo questa cartella",
        ["Menu.Recycle"] = "Sposta nel Cestino",
        ["Menu.RecycleKey"] = "Canc",
        ["Menu.DeletePermanently"] = "Elimina definitivamente…",
        ["Menu.DeleteKey"] = "Maiusc+Canc",

        ["Tab.LargestFiles"] = "File più grandi",
        ["Tab.FileTypes"] = "Tipi di file",

        ["Sel.None"] = "Nessuna selezione",
        ["Sel.FolderInfo"] = "{0} · occupati {1} · {2} file · {3} cartelle",
        ["Sel.FileInfo"] = "{0} · occupati {1} · modificato {2}",

        ["Del.NotDeletableTitle"] = "Impossibile eliminare",
        ["Del.NotDeletableRoot"] = "DiskTree non elimina la cartella analizzata stessa: scegli un elemento al suo interno.",
        ["Del.ImpossibleTitle"] = "Eliminazione non possibile",
        ["Del.WhatFolder"] = "Cartella con {0} file e {1} sottocartelle, {2}.",
        ["Del.WhatFile"] = "File, {0}.",
        ["Del.WhatLink"] = "Collegamento – viene eliminato solo il collegamento, non la sua destinazione.",
        ["Del.NoUndo"] = "Questa operazione non può essere annullata.",
        ["Del.Restorable"] = "Il ripristino è possibile dal Cestino.",
        ["Del.SystemWarning"] = "Attenzione: si trova in una cartella di sistema o di programmi. In seguito programmi o Windows potrebbero mostrare errori.",
        ["Del.TitlePermanent"] = "Eliminare definitivamente «{0}»?",
        ["Del.TitleRecycle"] = "Spostare «{0}» nel Cestino?",
        ["Del.ButtonPermanent"] = "Elimina definitivamente",
        ["Del.ButtonRecycle"] = "Sposta nel Cestino",
        ["Del.Deleting"] = "Eliminazione di {0}…",
        ["Del.ProgressTitle"] = "Eliminazione",
        ["Del.Deleted"] = "Eliminato: {0} ({1})",
        ["Del.Recycled"] = "Spostato nel Cestino: {0} ({1})",
        ["Del.PartialRescanned"] = "Non tutto è stato eliminato, riletto:",
        ["Del.Partial"] = "Non tutto è stato eliminato ({0} file in uso o senza autorizzazione): {1}",
        ["Del.NotDeleted"] = "Non eliminato: {0}",

        // ---------- Einstellungen ----------
        ["Settings.Tip"] = "Impostazioni",
        ["Settings.Theme"] = "Aspetto",
        ["Settings.ThemeSystem"] = "Come Windows",
        ["Settings.ThemeLight"] = "Chiaro",
        ["Settings.ThemeDark"] = "Scuro",
        ["Settings.Language"] = "Lingua",
        ["Settings.LanguageSystem"] = "Come Windows ({0})",
        ["Settings.About"] = "Informazioni su DiskTree",

        // ---------- Updates ----------
        ["Settings.AutoUpdate"] = "Cerca aggiornamenti automaticamente",
        ["Settings.CheckNow"] = "Cerca aggiornamenti ora",
        ["Update.Available"] = "È disponibile DiskTree {0} – installata: {1}.",
        ["Update.Install"] = "Installa",
        ["Update.Notes"] = "Novità",
        ["Update.Skip"] = "Salta questa versione",
        ["Update.Later"] = "Più tardi",
        ["Update.ConfirmTitle"] = "Installare DiskTree {0}?",
        ["Update.ConfirmText"] = "DiskTree scarica il programma di installazione da GitHub, ne verifica il checksum, si chiude, installa l'aggiornamento e poi si riavvia. Se manca il runtime .NET necessario, Windows chiederà i diritti di amministratore.",
        ["Update.ConfirmButton"] = "Installa e riavvia",
        ["Update.Downloading"] = "Download dell'aggiornamento",
        ["Update.DownloadingStage"] = "Download e verifica di DiskTree {0} …",
        ["Update.ChecksumMissing"] = "Nella release manca il checksum del programma di installazione. L'aggiornamento non è stato installato.",
        ["Update.ChecksumFailed"] = "Il checksum del programma di installazione scaricato non corrisponde. L'aggiornamento non è stato installato.",
        ["Update.Failed"] = "Aggiornamento non riuscito",
        ["Update.UpToDate"] = "DiskTree è aggiornato",
        ["Update.UpToDateText"] = "Hai la versione più recente ({0}).",
        ["Update.CheckFailed"] = "Ricerca aggiornamenti non riuscita",
        ["Update.CheckFailedText"] = "GitHub non è raggiungibile o non ha inviato una risposta valida.",

        // ---------- WSL-Monitor ----------
        ["Main.Wsl"] = "Monitor WSL",
        ["Main.WslTip"] = "Vedere in tempo reale il carico della VM WSL e impostare processori, memoria e disco",
        ["Mon.WindowTitle"] = "Monitor WSL – DiskTree",
        ["Mon.TitleSuffix"] = "  ·  Monitor WSL",
        ["Mon.Title"] = "Monitor WSL",
        ["Mon.Subtitle"] = "Carico in tempo reale della VM WSL 2, aggiornato ogni secondo. Processore e memoria sono comuni a tutte le distribuzioni, il disco è quello della distribuzione scelta.",
        ["Mon.Distro"] = "Distribuzione",
        ["Mon.Cpu"] = "Processore",
        ["Mon.Memory"] = "Memoria",
        ["Mon.Disk"] = "Disco",
        ["Mon.PerCpu"] = "Processori virtuali",
        ["Mon.Resources"] = "Risorse",
        ["Mon.Processors"] = "Processori",
        ["Mon.MemorySetting"] = "Memoria",
        ["Mon.SwapSetting"] = "Swap",
        ["Mon.Save"] = "Salva in .wslconfig",
        ["Mon.Undo"] = "Annulla",
        ["Mon.Restart"] = "Riavvia WSL",
        ["Mon.DiskSetting"] = "Dimensione max. disco",
        ["Mon.Resize"] = "Ridimensiona",
        ["Mon.CpuN"] = "vCPU {0}",
        ["Mon.UnknownCpu"] = "Tipo di processore sconosciuto",
        ["Mon.Mhz"] = "{0} MHz",
        ["Mon.PerSec"] = "{0}/s",
        ["Mon.NoDistro"] = "Nessuna distribuzione WSL 2 trovata.",
        ["Mon.NotRunning"] = "{0} non è in esecuzione",
        ["Mon.NotRunningText"] = "La misura funziona solo in una distribuzione in esecuzione. «Avvia» la avvia insieme ai suoi servizi e misura finché questa finestra è aperta.",
        ["Mon.Connecting"] = "Connessione a {0} …",
        ["Mon.Stopped"] = "Misura in {0} terminata",
        ["Mon.CpuCount"] = "{0} di {1} processori logici assegnati",
        ["Mon.MemOf"] = "di {0} assegnati · {1} · cache {2}",
        ["Mon.SwapOf"] = "Swap: {0} di {1} in uso",
        ["Mon.NoSwap"] = "Nessuno swap",
        ["Mon.DiskOf"] = "{0} virtuali · {1} liberi · {2}",
        ["Mon.Read"] = "Lettura {0}",
        ["Mon.Write"] = "Scrittura {0}",
        ["Mon.Live"] = "In tempo reale da {0}, {1}. Finché la finestra è aperta, lì gira un piccolo processo di misura.",
        ["Mon.Gb"] = "{0} GB",
        ["Mon.IsDefault"] = "Predefinito WSL",
        ["Mon.OfHost"] = "di {0}",
        ["Mon.ResourcesHint"] = "Vale per l'intera VM WSL ed è salvato in .wslconfig. Questo computer: {0}, {1} processori logici, {2} di memoria. I nuovi valori hanno effetto dopo il riavvio di WSL.",
        ["Mon.SaveFailed"] = "Impossibile salvare .wslconfig",
        ["Mon.PendingRunning"] = "La VM in esecuzione ha {0} processori e {1}; le impostazioni indicano {2} e {3}. Avranno effetto dopo il riavvio di WSL.",
        ["Mon.PendingSaved"] = "Salvato. I nuovi valori hanno effetto dopo il riavvio di WSL.",
        ["Mon.NoneRunning"] = "nessuna",
        ["Mon.RestartTitle"] = "Riavvia WSL",
        ["Mon.RestartText"] = "Tutte le distribuzioni e la VM WSL si arrestano subito (in esecuzione: {0}). Programmi e servizi al loro interno – container, database, cluster – vengono interrotti.",
        ["Mon.DiskNeedsRunning"] = "La dimensione attuale è nota solo con la distribuzione in esecuzione.",
        ["Mon.NoResize"] = "Questa versione di WSL non può ridimensionare il disco (manca wsl --manage --resize). Soluzione: wsl --update.",
        ["Mon.DiskHint"] = "Disco virtuale di {0}: attualmente {1}, {2} in uso. Il file VHDX cresce solo con i dati, non con questo limite.",
        ["Mon.GrowText"] = "Il disco virtuale di {0} passerà da {1} a {2}. Per farlo {0} verrà arrestata.",
        ["Mon.ShrinkText"] = "Il disco virtuale di {0} verrà ridotto da {1} a {2}. Per farlo {0} verrà arrestata. La riduzione sposta dati nel file system: fai prima un backup (wsl --export).",
        ["Mon.ResizeTitle"] = "Ridimensiona disco",
        ["Mon.ResizeDetail"] = "Programmi e servizi in esecuzione in questa distribuzione vengono interrotti.",
        ["Mon.Resizing"] = "Ridimensionamento di {0} …",
        ["Mon.ResizeDone"] = "Il disco di {0} ora ha {1}.",
        ["Mon.ResizeFailed"] = "Impossibile ridimensionare il disco.",
        ["Mon.StartShort"] = "Avvia",
        ["Mon.StartTip"] = "Avvia la distribuzione scelta (e quindi WSL) e la misura",
        ["Mon.RestartShort"] = "Riavvia",
        ["Mon.RestartTip"] = "Arresta WSL e riavvia la distribuzione scelta: dopo valgono i nuovi valori di .wslconfig",
        ["Mon.Stop"] = "Arresta",
        ["Mon.StopTip"] = "Arresta tutte le distribuzioni e la VM WSL (wsl --shutdown)",
        ["Mon.StopTitle"] = "Arresta WSL",
        ["Mon.StopDetail"] = "La VM WSL restituisce poi la sua memoria a Windows.",
        ["Mon.RestartDetail"] = "Dopo, {0} si riavvia con i valori di .wslconfig.",
        ["Mon.Stopping"] = "Arresto di WSL …",
        ["Mon.StoppedAll"] = "WSL è arrestato",
        ["Mon.StoppedAllText"] = "Tutte le distribuzioni e la VM WSL sono arrestate. «Avvia» riavvia la distribuzione scelta.",


        // ---------- Info ----------
        ["About.WindowTitle"] = "Informazioni – DiskTree",
        ["About.TitleSuffix"] = "  ·  Informazioni",
        ["About.Tagline"] = "Lo spazio su disco come albero – vedi dove va a finire lo spazio e liberalo.",
        ["About.Version"] = "Versione",
        ["About.Manufacturer"] = "Produttore",
        ["About.License"] = "Licenza",
        ["About.LicenseName"] = "Open source con licenza MIT",
        ["About.LicenseSummary"] = "Uso, modifica e distribuzione liberi, anche a fini commerciali, purché vengano conservati l'avviso di copyright e di licenza. Senza alcuna garanzia.",
        ["About.Runtime"] = "Runtime",
        ["About.Source"] = "Codice sorgente",
        ["About.ThirdParty"] = "Componenti di terze parti",
        ["About.Trademarks"] = "I nomi di browser, programmi e servizi sono marchi dei rispettivi proprietari. DiskTree li cita solo per indicare le loro cartelle della cache e non ha alcun legame con nessuno di essi.",
        ["About.LicenseTexts"] = "Testi delle licenze",
        ["About.LicenseOwn"] = "Licenza MIT di DiskTree",
        ["About.NoticesFull"] = "Note sui componenti di terze parti (complete)",
        ["About.CopyTip"] = "Copia versione e runtime per le segnalazioni di errore",
        ["About.Copy"] = "Copia informazioni sulla versione",
        ["About.DotNetUsage"] = "Runtime e interfaccia, incluso il Fluent Design. Non incluso: il programma di installazione scarica all'occorrenza il pacchetto originale da Microsoft. DiskTree.exe contiene l'avviatore di .NET.",
        ["About.WixUsage"] = "Crea MSI e programma di installazione. Burn engine, interfaccia di installazione standard e controllo di .NET sono contenuti nel programma di installazione o nell'MSI, invariati. Codice sorgente all'indirizzo indicato (tag v5.0.2).",
        ["About.FontsUsage"] = "Simboli e caratteri. Fanno parte di Windows, vengono solo usati e non distribuiti.",
        ["About.WslUsage"] = "Vengono richiamati per Sparse e Comprimi, non distribuiti.",
        ["About.VersionBuild"] = "{0} (build {1})",
        ["About.NotFound"] = "(non trovato)",

        // ---------- Aufraeum-Fenster ----------
        ["Cleanup.WindowTitle"] = "Pulizia – DiskTree",
        ["Cleanup.TitleSuffix"] = "  ·  Pulizia",
        ["Cleanup.Subtitle"] = "Viene eliminato solo ciò che è selezionato – in modo definitivo, senza passare dal Cestino. I file in uso non vengono toccati.",
        ["Cleanup.Checking"] = "Controllo delle aree…",
        ["Cleanup.CheckingShort"] = "Controllo…",
        ["Cleanup.Counting"] = "Conteggio: {0}",
        ["Cleanup.MeasuredOf"] = "{0} di {1}",
        ["Cleanup.Selected"] = "Selezionato",
        ["Cleanup.Refresh"] = "Ricontrolla",
        ["Cleanup.Clean"] = "Pulisci",
        ["Cleanup.AdminTip"] = "Temp di Windows, segnalazioni di errore e download degli aggiornamenti richiedono i diritti di amministratore",
        ["Cleanup.Admin"] = "Esegui come amministratore",
        ["Cleanup.NoAdmin"] = "Continua senza diritti di amministratore.",
        ["Cleanup.Total"] = "In totale si possono liberare {0} in {1} aree.",
        ["Cleanup.OneArea"] = "1 area",
        ["Cleanup.Areas"] = "{0} aree",
        ["Cleanup.ConfirmTitle"] = "Liberare {0}?",
        ["Cleanup.ConfirmText"] = "Le aree selezionate verranno svuotate in modo definitivo, senza passare dal Cestino. I file attualmente in uso non vengono toccati.",
        ["Cleanup.ProgressTitle"] = "Pulizia in corso",
        ["Cleanup.SkippedDetail"] = "{0} file erano in uso o senza autorizzazione e sono rimasti.",
        ["Cleanup.CanceledFreed"] = "Annullato – {0} liberati",
        ["Cleanup.FilesDeleted"] = "{0} file eliminati.",
        ["Cleanup.StatusFreed"] = "{0} liberati ({1} file).",

        ["Group.system"] = "Sistema",
        ["Group.browser"] = "Browser",
        ["Group.dev"] = "Sviluppo",
        ["Group.wsl"] = "WSL",
        ["Group.hints"] = "Da controllare manualmente",

        // ---------- Aufraeum-Bereiche ----------
        ["Clean.FilesRunning"] = "{0} file…",
        ["Clean.OneElement"] = "1 elemento",
        ["Clean.Elements"] = "{0} elementi",
        ["Clean.OneFile"] = "1 file",
        ["Clean.Files"] = "{0} file",
        ["Clean.NoteRunning"] = "{0} è in esecuzione – chiudilo e seleziona «Ricontrolla».",
        ["Clean.TheProgram"] = "Il programma",
        ["Clean.NoteAdmin"] = "In parte solo con i diritti di amministratore – senza, vengono contati ed eliminati solo i file raggiungibili.",
        ["Clean.NoteHibernateOff"] = "L'ibernazione è disattivata – qui non c'è nulla da recuperare.",

        ["Clean.Temp"] = "File temporanei",
        ["Clean.TempDesc"] = "Resti di installazioni e programmi nella propria cartella Temp. Solo file non modificati da più di un giorno.",
        ["Clean.WinTemp"] = "File temporanei di Windows",
        ["Clean.WinTempDesc"] = "Windows\\Temp, più vecchi di un giorno.",
        ["Clean.Recycle"] = "Cestino",
        ["Clean.RecycleDesc"] = "File eliminati di tutte le unità. Dopo non sono più ripristinabili.",
        ["Clean.Wer"] = "Segnalazioni di errore",
        ["Clean.WerDesc"] = "Segnalazioni degli arresti anomali dei programmi raccolte da Windows (WER).",
        ["Clean.Dumps"] = "Dump di arresto anomalo",
        ["Clean.DumpsDesc"] = "Dump di memoria di programmi e di Windows arrestati in modo anomalo (Minidump, MEMORY.DMP). Servono solo per la diagnosi degli errori.",
        ["Clean.Thumbs"] = "Anteprime",
        ["Clean.ThumbsDesc"] = "Miniature di Esplora file. Vengono ricreate all'occorrenza; Esplora file ne tiene aperte alcune.",
        ["Clean.Shaders"] = "Cache degli shader grafici",
        ["Clean.ShadersDesc"] = "Shader precompilati di DirectX e dei driver grafici. I giochi li ricreano al successivo avvio.",
        ["Clean.WinUpdate"] = "Download di Windows Update",
        ["Clean.WinUpdateDesc"] = "Pacchetti di aggiornamento già installati. Windows li scarica di nuovo all'occorrenza.",

        ["Clean.BrowserCache"] = "{0} – cache",
        ["Clean.ChromiumDesc"] = "Pagine, immagini e script memorizzati nella cache di tutti i profili. Preferiti, cronologia, password e accessi vengono conservati.",
        ["Clean.GeckoDesc"] = "Pagine e immagini memorizzate nella cache di tutti i profili. Preferiti, cronologia e accessi vengono conservati.",

        ["Clean.NuGet"] = "Pacchetti NuGet",
        ["Clean.NuGetDesc"] = "Pacchetti .NET scaricati. Vengono scaricati di nuovo alla build successiva – la prima build richiederà più tempo.",
        ["Clean.NuGetInfo"] =
            "Che cos'è?\n" +
            "La cartella globale dei pacchetti di NuGet (%USERPROFILE%\\.nuget\\packages) e la relativa cache HTTP. Ogni progetto .NET " +
            "su questo computer prende da qui i suoi pacchetti invece di scaricarli di nuovo. Di ogni pacchetto sono presenti tutte le " +
            "versioni usate in passato – per questo la cartella cresce molto nel corso degli anni.\n\n" +
            "Cosa succede eliminandola?\n" +
            "Non si perde nulla: alla build successiva o con «dotnet restore» NuGet scarica di nuovo i pacchetti necessari da " +
            "nuget.org o dai feed configurati.\n\n" +
            "Rischi\n" +
            "• La prima build successiva richiede più tempo e una connessione a Internet.\n" +
            "• Senza rete (in viaggio, VPN disattivata) i progetti non si compilano finché i feed non sono raggiungibili.\n" +
            "• I pacchetti di feed interni che non esistono più non possono essere ripristinati.\n" +
            "• Se Visual Studio o una build è in esecuzione, i file bloccati non vengono toccati.\n\n" +
            "Equivalente: «dotnet nuget locals all --clear».",
        ["Clean.Npm"] = "Cache di npm",
        ["Clean.NpmDesc"] = "Cache di npm. I progetti stessi non vengono toccati.",
        ["Clean.NpmInfo"] =
            "Che cos'è?\n" +
            "La cache di npm (%LOCALAPPDATA%\\npm-cache). npm vi salva ogni archivio di pacchetto scaricato, " +
            "così «npm install» non deve scaricarlo di nuovo. Le cartelle node_modules dei progetti sono separate e " +
            "non vengono toccate.\n\n" +
            "Cosa succede eliminandola?\n" +
            "npm scarica di nuovo i pacchetti dal registry al successivo «npm install». I progetti già installati continuano a funzionare.\n\n" +
            "Rischi\n" +
            "• Le installazioni successive sono più lente e richiedono Internet.\n" +
            "• «npm install --offline» funziona di nuovo solo dopo che la cache è stata riempita.\n" +
            "• Anche gli strumenti eseguiti tramite npx vengono scaricati di nuovo.\n\n" +
            "Equivalente: «npm cache clean --force».",
        ["Clean.Yarn"] = "Cache di Yarn",
        ["Clean.YarnDesc"] = "Cache di Yarn.",
        ["Clean.Pip"] = "Cache di pip",
        ["Clean.PipDesc"] = "Cache dei pacchetti Python.",
        ["Clean.PipInfo"] =
            "Che cos'è?\n" +
            "La cache di pip (%LOCALAPPDATA%\\pip\\cache): pacchetti Python scaricati e wheel compilati " +
            "localmente. I pacchetti installati in Python o negli ambienti virtuali si trovano altrove e non vengono toccati.\n\n" +
            "Cosa succede eliminandola?\n" +
            "pip scarica di nuovo i pacchetti da PyPI o dall'indice configurato al successivo «pip install».\n\n" +
            "Rischi\n" +
            "• I pacchetti senza wheel precompilato (estensioni C) vengono ricompilati – può richiedere minuti e " +
            "un compilatore.\n" +
            "• Senza Internet non è possibile creare nuovi ambienti.\n\n" +
            "Equivalente: «pip cache purge».",
        ["Clean.Gradle"] = "Cache di Gradle",
        ["Clean.GradleDesc"] = "Dipendenze scaricate delle build Gradle.",
        ["Clean.VisualStudio"] = "Cache di Visual Studio",
        ["Clean.VisualStudioDesc"] = "Cache dei componenti di Visual Studio.",

        ["Clean.WslDisk"] = "{0} – disco virtuale",
        ["Clean.WslSparseOn"] = "Sparse è attivo: lo spazio liberato da Linux viene restituito automaticamente a Windows dall'immagine.",
        ["Clean.WslSparseOff"] = "Sparse è disattivato: l'immagine cresce ma non si riduce mai da sola – i file eliminati in Linux continuano a occupare spazio in Windows.",
        ["Clean.WslCompact"] = "Comprimi…",
        ["Clean.WslSparseDisable"] = "Disattiva Sparse…",
        ["Clean.WslSparseEnable"] = "Attiva Sparse…",

        ["Clean.Downloads"] = "Download",
        ["Clean.DownloadsDesc"] = "Programmi di installazione e archivi spesso restano qui molto tempo dopo che sono serviti.",
        ["Clean.ShowInTree"] = "Mostra nell'albero",
        ["Clean.Hiberfil"] = "File di ibernazione (hiberfil.sys)",
        ["Clean.HiberfilDesc"] = "Grande quanto buona parte della memoria RAM. Chi non usa ibernazione e avvio rapido può disattivarlo come amministratore con «powercfg /hibernate off».",
        ["Clean.WindowsOld"] = "Installazione precedente di Windows",
        ["Clean.WindowsOldDesc"] = "Windows.old consente di tornare alla versione precedente. Rimozione tramite Impostazioni di Windows in Archiviazione › File temporanei.",
        ["Clean.StorageSense"] = "Sensore memoria di Windows",
        ["Clean.StorageSenseDesc"] = "Windows può ripulire automaticamente e a intervalli regolari file temporanei, Cestino e download.",
        ["Clean.OpenSettings"] = "Apri Impostazioni",

        // ---------- WSL ----------
        ["Wsl.Info"] =
            "Che cos'è?\n" +
            "WSL 2 archivia ogni distribuzione Linux in un disco virtuale (ext4.vhdx). Il file cresce quando Linux " +
            "scrive dati. Se Linux elimina dei file, lo spazio in Windows di norma resta occupato – il file non si " +
            "riduce da solo.\n\n" +
            "Sparse\n" +
            "Con Sparse attivo, WSL restituisce continuamente a Windows i blocchi liberati; il file occupa allora circa quanto " +
            "Linux usa realmente. Il cambio è possibile solo con la distribuzione arrestata. Le versioni precedenti di WSL richiedevano a tale scopo " +
            "«--allow-unsafe», perché c'erano segnalazioni di immagini danneggiate.\n\n" +
            "Comprimi\n" +
            "Riduce il file una tantum alla parte occupata («wsl --manage … --compact»). In seguito cresce di nuovo.\n\n" +
            "Rischi\n" +
            "• A tale scopo la distribuzione viene arrestata – tutto ciò che vi è in esecuzione (Docker, Kubernetes, database, " +
            "shell aperte) viene terminato.\n" +
            "• Un'interruzione a metà dell'operazione (interruzione di corrente) può danneggiare l'immagine. Prima eseguire un backup: " +
            "«wsl --export <Distribuzione> <File.tar>».\n" +
            "• Comprimi richiede temporaneamente spazio libero e con immagini grandi può richiedere minuti.\n\n" +
            "Stima\n" +
            "Spazio occupato dal file in Windows meno spazio occupato in Linux («df /»). Possibile solo se la " +
            "distribuzione è in esecuzione – DiskTree non la avvia a tale scopo. La gestione del file system ha un costo, " +
            "quindi il guadagno reale è in genere un po' inferiore.",
        ["Wsl.ImageAllocated"] = "L'immagine occupa {0}",
        ["Wsl.NotRunning"] = ". Non è in esecuzione – l'occupazione in Linux è sconosciuta, quindi manca la stima.",
        ["Wsl.DfFailed"] = ". Non è stato possibile leggere l'occupazione in Linux.",
        ["Wsl.EstimateSparse"] = ", occupati in Linux {0}. Sparse restituisce spazio continuamente – Comprimi libera circa {1} (stima).",
        ["Wsl.Estimate"] = ", occupati in Linux {0} – Comprimi libera circa {1} (stima).",
        ["Wsl.EstimateShort"] = "Spazio liberabile stimato: circa {0}.",
        ["Wsl.NoEstimate"] = "Non è possibile stimare in anticipo quanto spazio verrà liberato.",
        ["Wsl.StopWarning"] = "A tale scopo la distribuzione viene arrestata – tutto ciò che vi è in esecuzione viene terminato (ad es. Docker, Kubernetes, database, shell aperte). Per sicurezza, esegui prima un backup con «wsl --export».",
        ["Wsl.NoSparse"] = "Questa versione di WSL non supporta «--set-sparse». Aggiorna WSL: «wsl --update».",
        ["Wsl.NoCompact"] = "Questa versione di WSL non supporta «--compact». Aggiorna WSL («wsl --update») oppure avvia DiskTree come amministratore – DiskTree comprimerà allora tramite diskpart.",
        ["Wsl.StopFailed"] = "Non è stato possibile arrestare la distribuzione.",
        ["Wsl.ShutdownFailed"] = "Non è stato possibile terminare WSL.",
        ["Wsl.Timeout"] = "Tempo scaduto.",
        ["Wsl.ReportedError"] = "WSL ha segnalato un errore.",
        ["Wsl.NotPossible"] = "Non possibile",
        ["Wsl.CompactImpossibleTitle"] = "Compressione non possibile",
        ["Wsl.DiskpartFallback"] = "Questa versione di WSL non può farlo da sola; per questo DiskTree termina l'intero WSL (tutte le distribuzioni) e comprime con diskpart.",
        ["Wsl.CompactTitle"] = "Comprimere «{0}»?",
        ["Wsl.CompactDuration"] = "Con immagini grandi può richiedere diversi minuti.",
        ["Wsl.CompactButton"] = "Arresta e comprimi",
        ["Wsl.CompactProgress"] = "Compressione dell'immagine WSL",
        ["Wsl.CompactStage"] = "{0} viene arrestata e compressa…",
        ["Wsl.CompactDone"] = "L'immagine di «{0}» è stata compressa.",
        ["Wsl.CompactFailed"] = "Compressione non riuscita",
        ["Wsl.SparseOnText"] = "In seguito WSL restituirà continuamente a Windows lo spazio liberato da Linux.",
        ["Wsl.SparseOffText"] = "In seguito l'immagine tornerà solo a crescere e non si ridurrà più da sola.",
        ["Wsl.SparseUnsafe"] = "Questa versione di WSL considera Sparse non sicuro (segnalazioni di immagini danneggiate) e richiede a tale scopo «--allow-unsafe». Confermando, viene aggiunto.",
        ["Wsl.SparseOnTitle"] = "Attivare Sparse per «{0}»?",
        ["Wsl.SparseOffTitle"] = "Disattivare Sparse per «{0}»?",
        ["Wsl.SparseOnButton"] = "Arresta e attiva",
        ["Wsl.SparseOffButton"] = "Arresta e disattiva",
        ["Wsl.SparseOnProgress"] = "Attivazione di Sparse",
        ["Wsl.SparseOffProgress"] = "Disattivazione di Sparse",
        ["Wsl.Stopping"] = "{0} viene arrestata…",
        ["Wsl.SparseIsOn"] = "Sparse è attivo",
        ["Wsl.SparseIsOff"] = "Sparse è disattivato",
        ["Wsl.SparseOnDone"] = "Da ora lo spazio liberato viene restituito continuamente a Windows. Quello già occupato viene liberato solo da «Comprimi».",
        ["Wsl.SparseOffDone"] = "L'immagine non si riduce più da sola. «Comprimi» libera spazio una tantum, se necessario.",
        ["Wsl.ToggleFailed"] = "Cambio non riuscito",
    };
}
