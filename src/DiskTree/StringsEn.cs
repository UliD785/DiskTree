namespace DiskTree;

/// <summary>English texts. Placeholders {0}, {1} ... as in string.Format.</summary>
internal static class StringsEn
{
    public static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>
    {
        // ---------- Formate ----------
        ["Fmt.Units"] = "B|KB|MB|GB|TB|PB",
        ["Fmt.Percent"] = "{0}%",

        // ---------- Allgemein ----------
        ["Common.Cancel"] = "Cancel",
        ["Common.Ok"] = "OK",
        ["Common.Close"] = "Close",
        ["Common.Canceled"] = "canceled",
        ["Common.Freed"] = "{0} freed",

        ["Caption.Minimize"] = "Minimize",
        ["Caption.Maximize"] = "Maximize",
        ["Caption.Restore"] = "Restore Down",
        ["Caption.Close"] = "Close",

        // ---------- Baum ----------
        ["Tree.LinkNotCounted"] = "Link – not counted",
        ["Tree.FilesFolders"] = "{0} files · {1} folders",
        ["Tree.NoAccess"] = "access denied",
        ["Ext.File"] = "File",
        ["Ext.None"] = "(none)",

        // ---------- Loeschen (Kern) ----------
        ["Delete.RefuseDrive"] = "An entire drive will not be deleted.",
        ["Delete.RefuseSystem"] = "This is a system folder of Windows or your profile. It will not be deleted.",
        ["Delete.WindowsError"] = "Windows reported error {0}",
        ["Delete.RecycleBinError"] = "Recycle Bin: error {0}",

        // ---------- Fortschritt ----------
        ["Progress.FreedOf"] = "{0} of {1} freed",
        ["Progress.Freed"] = "{0} freed",
        ["Progress.FilesDeleted"] = "{0} files deleted",
        ["Progress.InUse"] = "{0} in use, left in place",
        ["Progress.Canceling"] = "canceling …",
        ["Progress.CancelingButton"] = "Canceling …",

        // ---------- Hauptfenster ----------
        ["Main.DriveBoxTip"] = "Drive or folder to scan",
        ["Main.ShareBy"] = "Share by",
        ["Main.BySizeTip"] = "Bars and order by logical size",
        ["Main.ByAllocTip"] = "Bars and order by space allocated on disk",
        ["Main.Scan"] = "Scan",
        ["Main.BrowseTip"] = "Scan a folder instead of a drive",
        ["Main.Browse"] = "Choose folder",
        ["Main.ExpandTip"] = "Expands along the largest folder at each level",
        ["Main.Expand"] = "Expand largest",
        ["Main.CleanupTip"] = "Recommendations: temp files, browser caches, Recycle Bin, WSL and more",
        ["Main.Cleanup"] = "Free up space",
        ["Main.Scanned"] = "Scanned",
        ["Main.AllocatedOnDisk"] = "Allocated on disk",
        ["Main.EmptyTitle"] = "Where did the space go?",
        ["Main.EmptyText"] = "Choose a drive or folder and click “Scan”. The tree then shows every folder sorted by size.",
        ["Main.Ready"] = "Ready.",
        ["Main.CleanedUp"] = "Cleaned up: {0} freed. Scan again to see the current state in the tree.",
        ["Main.FreeOf"] = "{0} free of {1}",
        ["Main.PickFolderTitle"] = "Choose folder to scan",
        ["Main.Done"] = "Done",
        ["Main.Canceled"] = "Canceled.",
        ["Main.Error"] = "Error: {0}",
        ["Main.Rescanned"] = "Rescanned:",
        ["Main.Scanning"] = "Scanning … {0} files · {1} folders · {2} · {3} · {4}",
        ["Main.Denied"] = "{0} folders without access",
        ["Main.Summary"] = "{0}: {1} files, {2} folders, {3} ({4} allocated) in {5} s",
        ["Main.DriveUsage"] = "Drive {0}  ·  {1} used  ·  {2} free of {3}",

        ["Drive.Fixed"] = "Local disk",
        ["Drive.Removable"] = "Removable drive",
        ["Drive.Network"] = "Network drive",
        ["Drive.CdRom"] = "Optical drive",
        ["Drive.Other"] = "Drive",

        ["Col.Size"] = "Size",
        ["Col.Allocated"] = "Allocated",
        ["Col.AllocatedTip"] = "Allocated on disk (GetCompressedFileSize, rounded up to clusters)",
        ["Col.Share"] = "Share",
        ["Col.Name"] = "Name",
        ["Col.Modified"] = "Modified",
        ["Col.Folder"] = "Folder",
        ["Col.Type"] = "Type",
        ["Col.Files"] = "Files",

        ["Menu.ShowInExplorer"] = "Show in File Explorer",
        ["Menu.CopyPath"] = "Copy path",
        ["Menu.Rescan"] = "Rescan this folder",
        ["Menu.Recycle"] = "Move to Recycle Bin",
        ["Menu.RecycleKey"] = "Del",
        ["Menu.DeletePermanently"] = "Delete permanently …",
        ["Menu.DeleteKey"] = "Shift+Del",

        ["Tab.LargestFiles"] = "Largest files",
        ["Tab.FileTypes"] = "File types",

        ["Sel.None"] = "No selection",
        ["Sel.FolderInfo"] = "{0} · {1} allocated · {2} files · {3} folders",
        ["Sel.FileInfo"] = "{0} · {1} allocated · modified {2}",

        ["Del.NotDeletableTitle"] = "Can’t delete",
        ["Del.NotDeletableRoot"] = "DiskTree doesn’t delete the scanned folder itself – please choose an item inside it.",
        ["Del.ImpossibleTitle"] = "Can’t delete",
        ["Del.WhatFolder"] = "Folder with {0} files and {1} subfolders, {2}.",
        ["Del.WhatFile"] = "File, {0}.",
        ["Del.WhatLink"] = "Link – only the link is deleted, not its target.",
        ["Del.NoUndo"] = "This can’t be undone.",
        ["Del.Restorable"] = "You can restore it from the Recycle Bin.",
        ["Del.SystemWarning"] = "Warning: This is in a system or program folder. Programs or Windows may show errors afterward.",
        ["Del.TitlePermanent"] = "Permanently delete “{0}”?",
        ["Del.TitleRecycle"] = "Move “{0}” to the Recycle Bin?",
        ["Del.ButtonPermanent"] = "Delete permanently",
        ["Del.ButtonRecycle"] = "Move to Recycle Bin",
        ["Del.Deleting"] = "Deleting {0} …",
        ["Del.ProgressTitle"] = "Deleting",
        ["Del.Deleted"] = "Deleted: {0} ({1})",
        ["Del.Recycled"] = "Moved to Recycle Bin: {0} ({1})",
        ["Del.PartialRescanned"] = "Not everything was deleted, rescanned:",
        ["Del.Partial"] = "Not everything was deleted ({0} files in use or without permission): {1}",
        ["Del.NotDeleted"] = "Not deleted: {0}",

        // ---------- Einstellungen ----------
        ["Settings.Tip"] = "Settings",
        ["Settings.Theme"] = "Appearance",
        ["Settings.ThemeSystem"] = "Use Windows setting",
        ["Settings.ThemeLight"] = "Light",
        ["Settings.ThemeDark"] = "Dark",
        ["Settings.Language"] = "Language",
        ["Settings.LanguageSystem"] = "Use Windows setting ({0})",
        ["Settings.About"] = "About DiskTree",

        // ---------- Updates ----------
        ["Settings.AutoUpdate"] = "Check for updates automatically",
        ["Settings.CheckNow"] = "Check for updates now",
        ["Update.Available"] = "DiskTree {0} is available – you have {1}.",
        ["Update.Install"] = "Install",
        ["Update.Notes"] = "What's new",
        ["Update.Skip"] = "Skip this version",
        ["Update.Later"] = "Later",
        ["Update.ConfirmTitle"] = "Install DiskTree {0}?",
        ["Update.ConfirmText"] = "DiskTree downloads the setup from GitHub, verifies its checksum, closes, installs the update and then restarts. If the required .NET runtime is missing, Windows will ask for administrator rights.",
        ["Update.ConfirmButton"] = "Install and restart",
        ["Update.Downloading"] = "Downloading update",
        ["Update.DownloadingStage"] = "Downloading and verifying DiskTree {0} …",
        ["Update.ChecksumMissing"] = "The release has no checksum for the setup. The update was not installed.",
        ["Update.ChecksumFailed"] = "The checksum of the downloaded setup does not match. The update was not installed.",
        ["Update.Failed"] = "Update failed",
        ["Update.UpToDate"] = "DiskTree is up to date",
        ["Update.UpToDateText"] = "You have the latest version ({0}).",
        ["Update.CheckFailed"] = "Update check failed",
        ["Update.CheckFailedText"] = "GitHub could not be reached or did not send a valid response.",

        // ---------- WSL-Monitor ----------
        ["Main.Wsl"] = "WSL monitor",
        ["Main.WslTip"] = "Watch the WSL VM live and set its processors, memory and disk size",
        ["Mon.WindowTitle"] = "WSL monitor – DiskTree",
        ["Mon.TitleSuffix"] = "  ·  WSL monitor",
        ["Mon.Title"] = "WSL monitor",
        ["Mon.Subtitle"] = "Live load of the WSL 2 VM, updated every second. Processor and memory are shared by all distributions, the disk belongs to the selected one.",
        ["Mon.Distro"] = "Distribution",
        ["Mon.Cpu"] = "Processor",
        ["Mon.Memory"] = "Memory",
        ["Mon.Disk"] = "Disk",
        ["Mon.PerCpu"] = "Virtual processors",
        ["Mon.Resources"] = "Resources",
        ["Mon.Processors"] = "Processors",
        ["Mon.MemorySetting"] = "Memory",
        ["Mon.SwapSetting"] = "Swap",
        ["Mon.Save"] = "Save to .wslconfig",
        ["Mon.Undo"] = "Revert",
        ["Mon.Restart"] = "Restart WSL",
        ["Mon.DiskSetting"] = "Max. disk size",
        ["Mon.Resize"] = "Resize",
        ["Mon.CpuN"] = "vCPU {0}",
        ["Mon.UnknownCpu"] = "Unknown processor type",
        ["Mon.Mhz"] = "{0} MHz",
        ["Mon.PerSec"] = "{0}/s",
        ["Mon.NoDistro"] = "No WSL 2 distribution found.",
        ["Mon.NotRunning"] = "{0} is not running",
        ["Mon.NotRunningText"] = "Monitoring only works in a running distribution. “Start” starts it, including its services, and monitors while this window is open.",
        ["Mon.Connecting"] = "Connecting to {0} …",
        ["Mon.Stopped"] = "Monitoring in {0} stopped",
        ["Mon.CpuCount"] = "{0} of {1} logical processors assigned",
        ["Mon.MemOf"] = "of {0} assigned · {1} · cache {2}",
        ["Mon.SwapOf"] = "Swap: {0} of {1} used",
        ["Mon.NoSwap"] = "No swap",
        ["Mon.DiskOf"] = "{0} virtual · {1} free · {2}",
        ["Mon.Read"] = "Read {0}",
        ["Mon.Write"] = "Write {0}",
        ["Mon.Live"] = "Live from {0}, {1}. While this window is open, a small monitoring process runs there.",
        ["Mon.Gb"] = "{0} GB",
        ["Mon.IsDefault"] = "WSL default",
        ["Mon.OfHost"] = "of {0}",
        ["Mon.ResourcesHint"] = "Applies to the whole WSL VM and is stored in .wslconfig. This computer: {0}, {1} logical processors, {2} memory. New values take effect after WSL restarts.",
        ["Mon.SaveFailed"] = "Could not save .wslconfig",
        ["Mon.PendingRunning"] = "The running VM has {0} processors and {1}; the settings say {2} and {3}. They take effect after WSL restarts.",
        ["Mon.PendingSaved"] = "Saved. The new values take effect after WSL restarts.",
        ["Mon.NoneRunning"] = "none",
        ["Mon.RestartTitle"] = "Restart WSL",
        ["Mon.RestartText"] = "All distributions and the WSL VM stop immediately (running: {0}). Programs and services inside them – containers, databases, clusters – are interrupted.",
        ["Mon.DiskNeedsRunning"] = "The current size is only known while the distribution is running.",
        ["Mon.NoResize"] = "This WSL version cannot resize disks (wsl --manage --resize is missing). Fix: wsl --update.",
        ["Mon.DiskHint"] = "Virtual disk of {0}: currently {1}, {2} used. The VHDX file only grows with the data, not with this limit.",
        ["Mon.GrowText"] = "The virtual disk of {0} will grow from {1} to {2}. {0} will be stopped for this.",
        ["Mon.ShrinkText"] = "The virtual disk of {0} will shrink from {1} to {2}. {0} will be stopped for this. Shrinking moves data within the file system – back up first (wsl --export).",
        ["Mon.ResizeTitle"] = "Resize disk",
        ["Mon.ResizeDetail"] = "Programs and services running in this distribution are interrupted.",
        ["Mon.Resizing"] = "Resizing {0} …",
        ["Mon.ResizeDone"] = "The disk of {0} is now {1}.",
        ["Mon.ResizeFailed"] = "The disk could not be resized.",
        ["Mon.StartShort"] = "Start",
        ["Mon.StartTip"] = "Starts the selected distribution (and with it WSL) and monitors it",
        ["Mon.RestartShort"] = "Restart",
        ["Mon.RestartTip"] = "Shuts down WSL and starts the selected distribution again – new values from .wslconfig apply afterwards",
        ["Mon.Stop"] = "Stop",
        ["Mon.StopTip"] = "Stops all distributions and the WSL VM (wsl --shutdown)",
        ["Mon.StopTitle"] = "Stop WSL",
        ["Mon.StopDetail"] = "The WSL VM then returns its memory to Windows.",
        ["Mon.RestartDetail"] = "Afterwards {0} starts again with the values from .wslconfig.",
        ["Mon.Stopping"] = "Shutting down WSL …",
        ["Mon.StoppedAll"] = "WSL is stopped",
        ["Mon.StoppedAllText"] = "All distributions and the WSL VM have stopped. “Start” starts the selected distribution again.",


        // ---------- Info ----------
        ["About.WindowTitle"] = "About – DiskTree",
        ["About.TitleSuffix"] = "  ·  About",
        ["About.Tagline"] = "Disk space as a tree – see where the space goes, and free it up.",
        ["About.Version"] = "Version",
        ["About.Manufacturer"] = "Manufacturer",
        ["About.License"] = "License",
        ["About.LicenseName"] = "Open source under the MIT License",
        ["About.LicenseSummary"] = "Free to use, modify and distribute, including commercially – as long as the copyright and license notice is retained. No warranty.",
        ["About.Runtime"] = "Runtime",
        ["About.Source"] = "Source code",
        ["About.ThirdParty"] = "Third-party components",
        ["About.Trademarks"] = "Names of browsers, programs and services are trademarks of their owners. DiskTree mentions them only to identify their cache folders and is not affiliated with any of them.",
        ["About.LicenseTexts"] = "License texts",
        ["About.LicenseOwn"] = "DiskTree MIT License",
        ["About.NoticesFull"] = "Third-party notices (complete)",
        ["About.CopyTip"] = "Copy version and runtime for error reports",
        ["About.Copy"] = "Copy version info",
        ["About.DotNetUsage"] = "Runtime and user interface, including Fluent design. Not bundled – Setup downloads the original package from Microsoft if needed. DiskTree.exe contains the .NET app host.",
        ["About.WixUsage"] = "Builds the MSI and Setup. The Burn engine, standard setup UI and .NET check are part of Setup or the MSI, unmodified. Source code at the address (tag v5.0.2).",
        ["About.FontsUsage"] = "Icons and font. Part of Windows, only used and not redistributed.",
        ["About.WslUsage"] = "Called for Sparse and Compact, not shipped.",
        ["About.VersionBuild"] = "{0} (Build {1})",
        ["About.NotFound"] = "(not found)",

        // ---------- Aufraeum-Fenster ----------
        ["Cleanup.WindowTitle"] = "Clean up – DiskTree",
        ["Cleanup.TitleSuffix"] = "  ·  Clean up",
        ["Cleanup.Subtitle"] = "Only checked items are deleted – permanently, not via the Recycle Bin. Files in use are left in place.",
        ["Cleanup.Checking"] = "Checking areas …",
        ["Cleanup.CheckingShort"] = "Checking …",
        ["Cleanup.Counting"] = "Counting: {0}",
        ["Cleanup.MeasuredOf"] = "{0} of {1}",
        ["Cleanup.Selected"] = "Selected",
        ["Cleanup.Refresh"] = "Check again",
        ["Cleanup.Clean"] = "Clean up",
        ["Cleanup.AdminTip"] = "Windows Temp, error reports and update downloads require administrator rights",
        ["Cleanup.Admin"] = "Run as administrator",
        ["Cleanup.NoAdmin"] = "Continue without administrator rights.",
        ["Cleanup.Total"] = "{0} can be cleaned up in {1} areas.",
        ["Cleanup.OneArea"] = "1 area",
        ["Cleanup.Areas"] = "{0} areas",
        ["Cleanup.ConfirmTitle"] = "Free up {0}?",
        ["Cleanup.ConfirmText"] = "The checked areas will be emptied permanently – not via the Recycle Bin. Files that are currently in use are left in place.",
        ["Cleanup.ProgressTitle"] = "Cleaning up",
        ["Cleanup.SkippedDetail"] = "{0} files were in use or without permission and were left in place.",
        ["Cleanup.CanceledFreed"] = "Canceled – {0} freed",
        ["Cleanup.FilesDeleted"] = "{0} files deleted.",
        ["Cleanup.StatusFreed"] = "{0} freed ({1} files).",

        ["Group.system"] = "System",
        ["Group.browser"] = "Browser",
        ["Group.dev"] = "Development",
        ["Group.wsl"] = "WSL",
        ["Group.hints"] = "Check yourself",

        // ---------- Aufraeum-Bereiche ----------
        ["Clean.FilesRunning"] = "{0} files …",
        ["Clean.OneElement"] = "1 item",
        ["Clean.Elements"] = "{0} items",
        ["Clean.OneFile"] = "1 file",
        ["Clean.Files"] = "{0} files",
        ["Clean.NoteRunning"] = "{0} is running – please close it and click “Check again”.",
        ["Clean.TheProgram"] = "The program",
        ["Clean.NoteAdmin"] = "Partly requires administrator rights – without them, only accessible files are counted and deleted.",
        ["Clean.NoteHibernateOff"] = "Hibernation is turned off – there is nothing to reclaim here.",

        ["Clean.Temp"] = "Temporary files",
        ["Clean.TempDesc"] = "Leftovers from installations and programs in your own Temp folder. Only files unchanged for more than a day.",
        ["Clean.WinTemp"] = "Windows temporary files",
        ["Clean.WinTempDesc"] = "Windows\\Temp, older than a day.",
        ["Clean.Recycle"] = "Recycle Bin",
        ["Clean.RecycleDesc"] = "Deleted files from all drives. They can’t be restored afterward.",
        ["Clean.Wer"] = "Error reports",
        ["Clean.WerDesc"] = "Reports of program crashes collected by Windows (WER).",
        ["Clean.Dumps"] = "Crash dumps",
        ["Clean.DumpsDesc"] = "Memory dumps of crashed programs and of Windows (minidump, MEMORY.DMP). Only needed for troubleshooting.",
        ["Clean.Thumbs"] = "Thumbnails",
        ["Clean.ThumbsDesc"] = "Preview images of File Explorer. Recreated as needed; File Explorer keeps some of them open.",
        ["Clean.Shaders"] = "Graphics shader caches",
        ["Clean.ShadersDesc"] = "Precompiled shaders from DirectX and graphics drivers. Games rebuild them on next launch.",
        ["Clean.WinUpdate"] = "Windows Update downloads",
        ["Clean.WinUpdateDesc"] = "Update packages that are already installed. Windows downloads them again if needed.",

        ["Clean.BrowserCache"] = "{0} – Cache",
        ["Clean.ChromiumDesc"] = "Cached pages, images and scripts of all profiles. Bookmarks, history, passwords and sign-ins are kept.",
        ["Clean.GeckoDesc"] = "Cached pages and images of all profiles. Bookmarks, history and sign-ins are kept.",

        ["Clean.NuGet"] = "NuGet packages",
        ["Clean.NuGetDesc"] = "Downloaded .NET packages. Downloaded again on the next build – the first build will then take longer.",
        ["Clean.NuGetInfo"] =
            "What is this?\n" +
            "NuGet’s global packages folder (%USERPROFILE%\\.nuget\\packages) and its HTTP cache. Every .NET project " +
            "on this computer gets its packages from here instead of downloading them again. Every version of every package " +
            "ever used is kept side by side – which is why the folder grows large over the years.\n\n" +
            "What happens when you delete it?\n" +
            "Nothing is lost: on the next build or “dotnet restore”, NuGet downloads the required packages again from " +
            "nuget.org or the configured feeds.\n\n" +
            "Risks\n" +
            "• The first build afterward takes longer and needs internet access.\n" +
            "• Without a network (on the road, VPN off), projects won’t build until the feeds are reachable.\n" +
            "• Packages from internal feeds that no longer exist there can’t be restored.\n" +
            "• If Visual Studio or a build is running, locked files are left in place.\n\n" +
            "Equivalent: “dotnet nuget locals all --clear”.",
        ["Clean.Npm"] = "npm cache",
        ["Clean.NpmDesc"] = "npm’s cache. Your projects themselves are not affected.",
        ["Clean.NpmInfo"] =
            "What is this?\n" +
            "npm’s cache (%LOCALAPPDATA%\\npm-cache). npm stores every downloaded package archive here " +
            "so that “npm install” doesn’t have to download it again. The projects’ node_modules folders are separate and " +
            "are not affected.\n\n" +
            "What happens when you delete it?\n" +
            "npm downloads packages from the registry again on the next “npm install”. Projects that are already installed keep working.\n\n" +
            "Risks\n" +
            "• Installs afterward are slower and need internet access.\n" +
            "• “npm install --offline” won’t work again until the cache is refilled.\n" +
            "• Tools run via npx are downloaded again as well.\n\n" +
            "Equivalent: “npm cache clean --force”.",
        ["Clean.Yarn"] = "Yarn cache",
        ["Clean.YarnDesc"] = "Yarn’s cache.",
        ["Clean.Pip"] = "pip cache",
        ["Clean.PipDesc"] = "Cache of Python packages.",
        ["Clean.PipInfo"] =
            "What is this?\n" +
            "pip’s cache (%LOCALAPPDATA%\\pip\\cache): downloaded Python packages and locally built " +
            "wheels. Packages installed in Python or in virtual environments are stored elsewhere and are not affected.\n\n" +
            "What happens when you delete it?\n" +
            "pip downloads packages from PyPI or the configured index again on the next “pip install”.\n\n" +
            "Risks\n" +
            "• Packages without a prebuilt wheel (C extensions) are compiled again – this can take minutes and may " +
            "require a compiler.\n" +
            "• Without internet access, new environments can’t be set up.\n\n" +
            "Equivalent: “pip cache purge”.",
        ["Clean.Gradle"] = "Gradle cache",
        ["Clean.GradleDesc"] = "Downloaded dependencies of Gradle builds.",
        ["Clean.VisualStudio"] = "Visual Studio cache",
        ["Clean.VisualStudioDesc"] = "Component cache of Visual Studio.",

        ["Clean.WslDisk"] = "{0} – virtual hard disk",
        ["Clean.WslSparseOn"] = "Sparse is on: Space that Linux frees is returned to Windows automatically.",
        ["Clean.WslSparseOff"] = "Sparse is off: The image grows but never shrinks on its own – files deleted in Linux keep taking up space in Windows.",
        ["Clean.WslCompact"] = "Compact …",
        ["Clean.WslSparseDisable"] = "Turn off Sparse …",
        ["Clean.WslSparseEnable"] = "Turn on Sparse …",

        ["Clean.Downloads"] = "Downloads",
        ["Clean.DownloadsDesc"] = "Installers and archives often stay here long after they’re needed.",
        ["Clean.ShowInTree"] = "View in tree",
        ["Clean.Hiberfil"] = "Hibernation file (hiberfil.sys)",
        ["Clean.HiberfilDesc"] = "As large as a good part of your RAM. If you don’t need hibernation and fast startup, turn it off as administrator with “powercfg /hibernate off”.",
        ["Clean.WindowsOld"] = "Previous Windows installation",
        ["Clean.WindowsOldDesc"] = "Windows.old lets you go back to the old version. Remove it in Windows Settings under Storage › Temporary files.",
        ["Clean.StorageSense"] = "Windows Storage Sense",
        ["Clean.StorageSenseDesc"] = "Windows can clean up temporary files, the Recycle Bin and Downloads on a regular basis by itself.",
        ["Clean.OpenSettings"] = "Open Settings",

        // ---------- WSL ----------
        ["Wsl.Info"] =
            "What is this?\n" +
            "WSL 2 stores each Linux distribution in a virtual hard disk (ext4.vhdx). The file grows when Linux " +
            "writes data. When Linux deletes files, the space normally stays allocated in Windows – the file doesn’t " +
            "shrink on its own.\n\n" +
            "Sparse\n" +
            "When Sparse is on, WSL continuously returns freed blocks to Windows; the file then takes up about as much as " +
            "Linux actually uses. It can only be switched while the distribution is stopped. Older WSL versions required " +
            "“--allow-unsafe” for this because there were reports of corrupted images.\n\n" +
            "Compact\n" +
            "Shrinks the file once to the part that is in use (“wsl --manage … --compact”). Afterward it grows again.\n\n" +
            "Risks\n" +
            "• The distribution is stopped for this – everything running in it (Docker, Kubernetes, databases, open " +
            "shells) is terminated.\n" +
            "• An interruption in the middle of the process (power failure) can corrupt the image. Back up first: " +
            "“wsl --export <distribution> <file.tar>”.\n" +
            "• Compacting temporarily needs free space and can take minutes for large images.\n\n" +
            "Estimate\n" +
            "Space the file takes up in Windows minus space used in Linux (“df /”). Only possible while the " +
            "distribution is running – DiskTree doesn’t start it for this. File system overhead costs some space, " +
            "so the actual gain is usually a little lower.",
        ["Wsl.ImageAllocated"] = "Image allocates {0}",
        ["Wsl.NotRunning"] = ". Not running right now – usage in Linux is unknown, so there is no estimate.",
        ["Wsl.DfFailed"] = ". Usage in Linux couldn’t be read.",
        ["Wsl.EstimateSparse"] = ", {0} used in Linux. Sparse returns space continuously – compacting would free an estimated {1}.",
        ["Wsl.Estimate"] = ", {0} used in Linux – compacting frees an estimated {1}.",
        ["Wsl.EstimateShort"] = "Estimated free: about {0}.",
        ["Wsl.NoEstimate"] = "How much will be freed can’t be estimated beforehand.",
        ["Wsl.StopWarning"] = "The distribution is stopped for this – everything running in it is terminated (e.g. Docker, Kubernetes, databases, open shells). To be on the safe side, back up first with “wsl --export”.",
        ["Wsl.NoSparse"] = "This WSL version doesn’t support “--set-sparse”. Please update WSL: “wsl --update”.",
        ["Wsl.NoCompact"] = "This WSL version doesn’t support “--compact”. Either update WSL (“wsl --update”) or start DiskTree as administrator – DiskTree then compacts via diskpart.",
        ["Wsl.StopFailed"] = "The distribution couldn’t be stopped.",
        ["Wsl.ShutdownFailed"] = "WSL couldn’t be shut down.",
        ["Wsl.Timeout"] = "Timed out.",
        ["Wsl.ReportedError"] = "WSL reported an error.",
        ["Wsl.NotPossible"] = "Not possible",
        ["Wsl.CompactImpossibleTitle"] = "Can’t compact",
        ["Wsl.DiskpartFallback"] = "This WSL version can’t do this itself; DiskTree therefore shuts down WSL entirely (all distributions) and compacts with diskpart.",
        ["Wsl.CompactTitle"] = "Compact “{0}”?",
        ["Wsl.CompactDuration"] = "This can take several minutes for large images.",
        ["Wsl.CompactButton"] = "Stop and compact",
        ["Wsl.CompactProgress"] = "Compacting WSL image",
        ["Wsl.CompactStage"] = "Stopping and compacting {0} …",
        ["Wsl.CompactDone"] = "The image of “{0}” has been compacted.",
        ["Wsl.CompactFailed"] = "Compacting failed",
        ["Wsl.SparseOnText"] = "Afterward, WSL continuously returns space that Linux frees to Windows.",
        ["Wsl.SparseOffText"] = "Afterward, the image only grows again and no longer shrinks on its own.",
        ["Wsl.SparseUnsafe"] = "This WSL version considers Sparse unsafe (reports of corrupted images) and requires “--allow-unsafe” for it. Confirming adds it.",
        ["Wsl.SparseOnTitle"] = "Turn on Sparse for “{0}”?",
        ["Wsl.SparseOffTitle"] = "Turn off Sparse for “{0}”?",
        ["Wsl.SparseOnButton"] = "Stop and turn on",
        ["Wsl.SparseOffButton"] = "Stop and turn off",
        ["Wsl.SparseOnProgress"] = "Turning on Sparse",
        ["Wsl.SparseOffProgress"] = "Turning off Sparse",
        ["Wsl.Stopping"] = "Stopping {0} …",
        ["Wsl.SparseIsOn"] = "Sparse is on",
        ["Wsl.SparseIsOff"] = "Sparse is off",
        ["Wsl.SparseOnDone"] = "Freed space is now returned to Windows continuously. Space that is already allocated is only freed by “Compact”.",
        ["Wsl.SparseOffDone"] = "The image no longer shrinks on its own. “Compact” frees space once when needed.",
        ["Wsl.ToggleFailed"] = "Switching failed",
    };
}
