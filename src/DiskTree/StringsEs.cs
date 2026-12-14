namespace DiskTree;

/// <summary>Textos en español (España). Marcadores {0}, {1} ... como string.Format.</summary>
internal static class StringsEs
{
    public static readonly IReadOnlyDictionary<string, string> Map = new Dictionary<string, string>
    {
        // ---------- Formate ----------
        ["Fmt.Units"] = "B|KB|MB|GB|TB|PB",
        ["Fmt.Percent"] = "{0} %",

        // ---------- Allgemein ----------
        ["Common.Cancel"] = "Cancelar",
        ["Common.Ok"] = "Aceptar",
        ["Common.Close"] = "Cerrar",
        ["Common.Canceled"] = "cancelado",
        ["Common.Freed"] = "{0} liberados",

        ["Caption.Minimize"] = "Minimizar",
        ["Caption.Maximize"] = "Maximizar",
        ["Caption.Restore"] = "Restaurar",
        ["Caption.Close"] = "Cerrar",

        // ---------- Baum ----------
        ["Tree.LinkNotCounted"] = "Vínculo – no contabilizado",
        ["Tree.FilesFolders"] = "{0} archivos · {1} carpetas",
        ["Tree.NoAccess"] = "sin acceso",
        ["Ext.File"] = "Archivo",
        ["Ext.None"] = "(ninguna)",

        // ---------- Loeschen (Kern) ----------
        ["Delete.RefuseDrive"] = "No se elimina una unidad completa.",
        ["Delete.RefuseSystem"] = "Es una carpeta del sistema de Windows o de tu perfil. No se eliminará.",
        ["Delete.WindowsError"] = "Windows notifica el error {0}",
        ["Delete.RecycleBinError"] = "Papelera de reciclaje: error {0}",

        // ---------- Fortschritt ----------
        ["Progress.FreedOf"] = "{0} de {1} liberados",
        ["Progress.Freed"] = "{0} liberados",
        ["Progress.FilesDeleted"] = "{0} archivos eliminados",
        ["Progress.InUse"] = "{0} en uso, se conservan",
        ["Progress.Canceling"] = "cancelando…",
        ["Progress.CancelingButton"] = "Cancelando…",

        // ---------- Hauptfenster ----------
        ["Main.DriveBoxTip"] = "Unidad o carpeta que se va a analizar",
        ["Main.ShareBy"] = "Proporción según",
        ["Main.BySizeTip"] = "Barras y orden según el tamaño lógico",
        ["Main.ByAllocTip"] = "Barras y orden según el espacio ocupado en el disco",
        ["Main.Scan"] = "Analizar",
        ["Main.BrowseTip"] = "Analizar una carpeta en lugar de una unidad",
        ["Main.Browse"] = "Elegir carpeta",
        ["Main.ExpandTip"] = "Se expande siguiendo la carpeta más grande en cada nivel",
        ["Main.Expand"] = "Expandir las mayores",
        ["Main.CleanupTip"] = "Recomendaciones: archivos temporales, cachés del navegador, Papelera de reciclaje, WSL y más",
        ["Main.Cleanup"] = "Liberar espacio",
        ["Main.Scanned"] = "Analizado",
        ["Main.AllocatedOnDisk"] = "Ocupado en disco",
        ["Main.EmptyTitle"] = "¿Dónde se ha ido el espacio?",
        ["Main.EmptyText"] = "Elige una unidad o una carpeta y pulsa «Analizar». Después, el árbol mostrará cada carpeta ordenada por tamaño.",
        ["Main.Ready"] = "Listo.",
        ["Main.CleanedUp"] = "Limpieza completada: {0} liberados. Si vuelves a analizar, el árbol mostrará el estado actual.",
        ["Main.FreeOf"] = "{0} libres de {1}",
        ["Main.PickFolderTitle"] = "Elegir la carpeta que se va a analizar",
        ["Main.Done"] = "Listo",
        ["Main.Canceled"] = "Cancelado.",
        ["Main.Error"] = "Error: {0}",
        ["Main.Rescanned"] = "Analizado de nuevo:",
        ["Main.Scanning"] = "Analizando… {0} archivos · {1} carpetas · {2} · {3} · {4}",
        ["Main.Denied"] = "{0} carpetas sin acceso",
        ["Main.Summary"] = "{0}: {1} archivos, {2} carpetas, {3} (ocupado {4}) en {5} s",
        ["Main.DriveUsage"] = "Unidad {0}  ·  {1} ocupados  ·  {2} libres de {3}",

        ["Drive.Fixed"] = "Disco local",
        ["Drive.Removable"] = "Disco extraíble",
        ["Drive.Network"] = "Unidad de red",
        ["Drive.CdRom"] = "Unidad óptica",
        ["Drive.Other"] = "Unidad",

        ["Col.Size"] = "Tamaño",
        ["Col.Allocated"] = "Ocupado",
        ["Col.AllocatedTip"] = "Ocupado en disco (GetCompressedFileSize, redondeado a clústeres)",
        ["Col.Share"] = "Proporción",
        ["Col.Name"] = "Nombre",
        ["Col.Modified"] = "Modificado",
        ["Col.Folder"] = "Carpeta",
        ["Col.Type"] = "Tipo",
        ["Col.Files"] = "Archivos",

        ["Menu.ShowInExplorer"] = "Mostrar en el Explorador de archivos",
        ["Menu.CopyPath"] = "Copiar ruta de acceso",
        ["Menu.Rescan"] = "Volver a analizar esta carpeta",
        ["Menu.Recycle"] = "Enviar a la Papelera de reciclaje",
        ["Menu.RecycleKey"] = "Supr",
        ["Menu.DeletePermanently"] = "Eliminar definitivamente…",
        ["Menu.DeleteKey"] = "Mayús+Supr",

        ["Tab.LargestFiles"] = "Archivos más grandes",
        ["Tab.FileTypes"] = "Tipos de archivo",

        ["Sel.None"] = "Ninguna selección",
        ["Sel.FolderInfo"] = "{0} · ocupado {1} · {2} archivos · {3} carpetas",
        ["Sel.FileInfo"] = "{0} · ocupado {1} · modificado {2}",

        ["Del.NotDeletableTitle"] = "No se puede eliminar",
        ["Del.NotDeletableRoot"] = "DiskTree no elimina la propia carpeta analizada. Elige un elemento dentro de ella.",
        ["Del.ImpossibleTitle"] = "No se puede eliminar",
        ["Del.WhatFolder"] = "Carpeta con {0} archivos y {1} subcarpetas, {2}.",
        ["Del.WhatFile"] = "Archivo, {0}.",
        ["Del.WhatLink"] = "Vínculo – solo se elimina el vínculo, no su destino.",
        ["Del.NoUndo"] = "Esta acción no se puede deshacer.",
        ["Del.Restorable"] = "Puedes restaurarlo desde la Papelera de reciclaje.",
        ["Del.SystemWarning"] = "Atención: se encuentra en una carpeta del sistema o de programas. Después, los programas o Windows podrían mostrar errores.",
        ["Del.TitlePermanent"] = "¿Eliminar «{0}» definitivamente?",
        ["Del.TitleRecycle"] = "¿Enviar «{0}» a la Papelera de reciclaje?",
        ["Del.ButtonPermanent"] = "Eliminar definitivamente",
        ["Del.ButtonRecycle"] = "Enviar a la Papelera de reciclaje",
        ["Del.Deleting"] = "Eliminando {0}…",
        ["Del.ProgressTitle"] = "Eliminando",
        ["Del.Deleted"] = "Eliminado: {0} ({1})",
        ["Del.Recycled"] = "Enviado a la Papelera de reciclaje: {0} ({1})",
        ["Del.PartialRescanned"] = "No se ha eliminado todo, leído de nuevo:",
        ["Del.Partial"] = "No se ha eliminado todo ({0} archivos en uso o sin permiso): {1}",
        ["Del.NotDeleted"] = "No eliminado: {0}",

        // ---------- Einstellungen ----------
        ["Settings.Tip"] = "Configuración",
        ["Settings.Theme"] = "Apariencia",
        ["Settings.ThemeSystem"] = "Como Windows",
        ["Settings.ThemeLight"] = "Claro",
        ["Settings.ThemeDark"] = "Oscuro",
        ["Settings.Language"] = "Idioma",
        ["Settings.LanguageSystem"] = "Como Windows ({0})",
        ["Settings.About"] = "Acerca de DiskTree",

        // ---------- Updates ----------
        ["Settings.AutoUpdate"] = "Buscar actualizaciones automáticamente",
        ["Settings.CheckNow"] = "Buscar actualizaciones ahora",
        ["Update.Available"] = "DiskTree {0} está disponible; tienes la {1}.",
        ["Update.Install"] = "Instalar",
        ["Update.Notes"] = "Novedades",
        ["Update.Skip"] = "Omitir esta versión",
        ["Update.Later"] = "Más tarde",
        ["Update.ConfirmTitle"] = "¿Instalar DiskTree {0}?",
        ["Update.ConfirmText"] = "DiskTree descarga el instalador de GitHub, comprueba su suma de verificación, se cierra, instala la actualización y se vuelve a abrir. Si falta el entorno de ejecución de .NET necesario, Windows pedirá permisos de administrador.",
        ["Update.ConfirmButton"] = "Instalar y reiniciar",
        ["Update.Downloading"] = "Descargando actualización",
        ["Update.DownloadingStage"] = "Descargando y comprobando DiskTree {0} …",
        ["Update.ChecksumMissing"] = "Falta la suma de verificación del instalador en la versión publicada. No se ha instalado la actualización.",
        ["Update.ChecksumFailed"] = "La suma de verificación del instalador descargado no coincide. No se ha instalado la actualización.",
        ["Update.Failed"] = "Error al actualizar",
        ["Update.UpToDate"] = "DiskTree está actualizado",
        ["Update.UpToDateText"] = "Tienes la versión más reciente ({0}).",
        ["Update.CheckFailed"] = "Error al buscar actualizaciones",
        ["Update.CheckFailedText"] = "No se pudo conectar con GitHub o no devolvió una respuesta válida.",

        // ---------- WSL-Monitor ----------
        ["Main.Wsl"] = "Monitor de WSL",
        ["Main.WslTip"] = "Ver en directo la carga de la VM de WSL y ajustar procesadores, memoria y disco",
        ["Mon.WindowTitle"] = "Monitor de WSL – DiskTree",
        ["Mon.TitleSuffix"] = "  ·  Monitor de WSL",
        ["Mon.Title"] = "Monitor de WSL",
        ["Mon.Subtitle"] = "Carga en directo de la VM de WSL 2, actualizada cada segundo. El procesador y la memoria son comunes a todas las distribuciones; el disco es el de la seleccionada.",
        ["Mon.Distro"] = "Distribución",
        ["Mon.Cpu"] = "Procesador",
        ["Mon.Memory"] = "Memoria",
        ["Mon.Disk"] = "Disco",
        ["Mon.PerCpu"] = "Procesadores virtuales",
        ["Mon.Resources"] = "Recursos",
        ["Mon.Processors"] = "Procesadores",
        ["Mon.MemorySetting"] = "Memoria",
        ["Mon.SwapSetting"] = "Intercambio (swap)",
        ["Mon.Save"] = "Guardar en .wslconfig",
        ["Mon.Undo"] = "Deshacer",
        ["Mon.Restart"] = "Reiniciar WSL",
        ["Mon.DiskSetting"] = "Tamaño máx. del disco",
        ["Mon.Resize"] = "Cambiar tamaño",
        ["Mon.CpuN"] = "vCPU {0}",
        ["Mon.UnknownCpu"] = "Tipo de procesador desconocido",
        ["Mon.Mhz"] = "{0} MHz",
        ["Mon.PerSec"] = "{0}/s",
        ["Mon.NoDistro"] = "No se encontró ninguna distribución de WSL 2.",
        ["Mon.NotRunning"] = "{0} no se está ejecutando",
        ["Mon.NotRunningText"] = "Solo se mide en una distribución en ejecución. «Iniciar» la inicia junto con sus servicios y mide mientras esta ventana esté abierta.",
        ["Mon.Connecting"] = "Conectando con {0} …",
        ["Mon.Stopped"] = "Medición en {0} finalizada",
        ["Mon.CpuCount"] = "{0} de {1} procesadores lógicos asignados",
        ["Mon.MemOf"] = "de {0} asignados · {1} · caché {2}",
        ["Mon.SwapOf"] = "Swap: {0} de {1} en uso",
        ["Mon.NoSwap"] = "Sin swap",
        ["Mon.DiskOf"] = "{0} virtual · {1} libres · {2}",
        ["Mon.Read"] = "Lectura {0}",
        ["Mon.Write"] = "Escritura {0}",
        ["Mon.Live"] = "En directo desde {0}, {1}. Mientras la ventana esté abierta, allí se ejecuta un pequeño proceso de medición.",
        ["Mon.Gb"] = "{0} GB",
        ["Mon.IsDefault"] = "Predeterminado de WSL",
        ["Mon.OfHost"] = "de {0}",
        ["Mon.ResourcesHint"] = "Se aplica a toda la VM de WSL y se guarda en .wslconfig. Este equipo: {0}, {1} procesadores lógicos, {2} de memoria. Los valores nuevos se aplican tras reiniciar WSL.",
        ["Mon.SaveFailed"] = "No se pudo guardar .wslconfig",
        ["Mon.PendingRunning"] = "La VM en ejecución tiene {0} procesadores y {1}; la configuración indica {2} y {3}. Se aplicará tras reiniciar WSL.",
        ["Mon.PendingSaved"] = "Guardado. Los valores nuevos se aplican tras reiniciar WSL.",
        ["Mon.NoneRunning"] = "ninguna",
        ["Mon.RestartTitle"] = "Reiniciar WSL",
        ["Mon.RestartText"] = "Todas las distribuciones y la VM de WSL se detienen de inmediato (en ejecución: {0}). Los programas y servicios que contienen – contenedores, bases de datos, clústeres – se interrumpen.",
        ["Mon.DiskNeedsRunning"] = "El tamaño actual solo se conoce con la distribución en ejecución.",
        ["Mon.NoResize"] = "Esta versión de WSL no puede cambiar el tamaño del disco (falta wsl --manage --resize). Solución: wsl --update.",
        ["Mon.DiskHint"] = "Disco virtual de {0}: actualmente {1}, {2} en uso. El archivo VHDX solo crece con los datos, no con este límite.",
        ["Mon.GrowText"] = "El disco virtual de {0} se ampliará de {1} a {2}. Para ello se detendrá {0}.",
        ["Mon.ShrinkText"] = "El disco virtual de {0} se reducirá de {1} a {2}. Para ello se detendrá {0}. Reducirlo mueve datos dentro del sistema de archivos: haz antes una copia de seguridad (wsl --export).",
        ["Mon.ResizeTitle"] = "Cambiar tamaño del disco",
        ["Mon.ResizeDetail"] = "Los programas y servicios en ejecución en esta distribución se interrumpen.",
        ["Mon.Resizing"] = "Cambiando el tamaño de {0} …",
        ["Mon.ResizeDone"] = "El disco de {0} tiene ahora {1}.",
        ["Mon.ResizeFailed"] = "No se pudo cambiar el tamaño del disco.",
        ["Mon.StartShort"] = "Iniciar",
        ["Mon.StartTip"] = "Inicia la distribución seleccionada (y con ella WSL) y la mide",
        ["Mon.RestartShort"] = "Reiniciar",
        ["Mon.RestartTip"] = "Detiene WSL y vuelve a iniciar la distribución seleccionada; después se aplican los valores de .wslconfig",
        ["Mon.Stop"] = "Detener",
        ["Mon.StopTip"] = "Detiene todas las distribuciones y la VM de WSL (wsl --shutdown)",
        ["Mon.StopTitle"] = "Detener WSL",
        ["Mon.StopDetail"] = "La VM de WSL devuelve después su memoria a Windows.",
        ["Mon.RestartDetail"] = "Después {0} se vuelve a iniciar con los valores de .wslconfig.",
        ["Mon.Stopping"] = "Deteniendo WSL …",
        ["Mon.StoppedAll"] = "WSL está detenido",
        ["Mon.StoppedAllText"] = "Todas las distribuciones y la VM de WSL se han detenido. «Iniciar» vuelve a iniciar la distribución seleccionada.",


        // ---------- Info ----------
        ["About.WindowTitle"] = "Acerca de – DiskTree",
        ["About.TitleSuffix"] = "  ·  Acerca de",
        ["About.Tagline"] = "El espacio en disco como un árbol: ve dónde se va y libéralo.",
        ["About.Version"] = "Versión",
        ["About.Manufacturer"] = "Fabricante",
        ["About.License"] = "Licencia",
        ["About.LicenseName"] = "Código abierto bajo la licencia MIT",
        ["About.LicenseSummary"] = "Uso, modificación y distribución libres, también con fines comerciales, siempre que se conserve el aviso de copyright y de licencia. Sin garantía.",
        ["About.Runtime"] = "Entorno de ejecución",
        ["About.Source"] = "Código fuente",
        ["About.ThirdParty"] = "Componentes de terceros",
        ["About.Trademarks"] = "Los nombres de navegadores, programas y servicios son marcas de sus respectivos propietarios. DiskTree los menciona únicamente para designar sus carpetas de caché y no mantiene ninguna relación con ellos.",
        ["About.LicenseTexts"] = "Textos de licencia",
        ["About.LicenseOwn"] = "Licencia MIT de DiskTree",
        ["About.NoticesFull"] = "Avisos sobre componentes de terceros (completos)",
        ["About.CopyTip"] = "Copiar la versión y el entorno de ejecución para informes de errores",
        ["About.Copy"] = "Copiar información de versión",
        ["About.DotNetUsage"] = "Entorno de ejecución e interfaz, incluido Fluent Design. No se incluye: el instalador descarga el paquete original de Microsoft cuando hace falta. DiskTree.exe contiene el iniciador de .NET.",
        ["About.WixUsage"] = "Genera el MSI y el instalador. El motor Burn, la interfaz de instalación estándar y la comprobación de .NET se encuentran en el instalador o en el MSI, sin modificar. Código fuente en la dirección indicada (etiqueta v5.0.2).",
        ["About.FontsUsage"] = "Iconos y fuente. Forman parte de Windows; solo se utilizan y no se redistribuyen.",
        ["About.WslUsage"] = "Se invocan para Sparse y para comprimir; no se incluyen.",
        ["About.VersionBuild"] = "{0} (compilación {1})",
        ["About.NotFound"] = "(no encontrado)",

        // ---------- Aufraeum-Fenster ----------
        ["Cleanup.WindowTitle"] = "Limpieza – DiskTree",
        ["Cleanup.TitleSuffix"] = "  ·  Limpieza",
        ["Cleanup.Subtitle"] = "Solo se elimina lo que está marcado, de forma definitiva y sin pasar por la Papelera de reciclaje. Los archivos en uso se conservan.",
        ["Cleanup.Checking"] = "Comprobando áreas…",
        ["Cleanup.CheckingShort"] = "Comprobando…",
        ["Cleanup.Counting"] = "Contando: {0}",
        ["Cleanup.MeasuredOf"] = "{0} de {1}",
        ["Cleanup.Selected"] = "Seleccionado",
        ["Cleanup.Refresh"] = "Volver a comprobar",
        ["Cleanup.Clean"] = "Limpiar",
        ["Cleanup.AdminTip"] = "Los archivos temporales de Windows, los informes de errores y las descargas de actualizaciones requieren permisos de administrador",
        ["Cleanup.Admin"] = "Como administrador",
        ["Cleanup.NoAdmin"] = "Continuar sin permisos de administrador.",
        ["Cleanup.Total"] = "En total, se pueden liberar {0} en {1} áreas.",
        ["Cleanup.OneArea"] = "1 área",
        ["Cleanup.Areas"] = "{0} áreas",
        ["Cleanup.ConfirmTitle"] = "¿Liberar {0}?",
        ["Cleanup.ConfirmText"] = "Las áreas marcadas se vaciarán de forma definitiva, sin pasar por la Papelera de reciclaje. Los archivos que estén en uso se conservarán.",
        ["Cleanup.ProgressTitle"] = "Limpiando",
        ["Cleanup.SkippedDetail"] = "{0} archivos estaban en uso o sin permiso y se han conservado.",
        ["Cleanup.CanceledFreed"] = "Cancelado – {0} liberados",
        ["Cleanup.FilesDeleted"] = "{0} archivos eliminados.",
        ["Cleanup.StatusFreed"] = "{0} liberados ({1} archivos).",

        ["Group.system"] = "Sistema",
        ["Group.browser"] = "Navegador",
        ["Group.dev"] = "Desarrollo",
        ["Group.wsl"] = "WSL",
        ["Group.hints"] = "Comprobar manualmente",

        // ---------- Aufraeum-Bereiche ----------
        ["Clean.FilesRunning"] = "{0} archivos…",
        ["Clean.OneElement"] = "1 elemento",
        ["Clean.Elements"] = "{0} elementos",
        ["Clean.OneFile"] = "1 archivo",
        ["Clean.Files"] = "{0} archivos",
        ["Clean.NoteRunning"] = "{0} se está ejecutando: ciérralo y pulsa «Volver a comprobar».",
        ["Clean.TheProgram"] = "El programa",
        ["Clean.NoteAdmin"] = "En parte solo con permisos de administrador; sin ellos, solo se cuentan y eliminan los archivos accesibles.",
        ["Clean.NoteHibernateOff"] = "La hibernación está desactivada: aquí no hay nada que recuperar.",

        ["Clean.Temp"] = "Archivos temporales",
        ["Clean.TempDesc"] = "Restos de instalaciones y programas en tu propia carpeta Temp. Solo archivos sin cambios desde hace más de un día.",
        ["Clean.WinTemp"] = "Archivos temporales de Windows",
        ["Clean.WinTempDesc"] = "Windows\\Temp, con más de un día de antigüedad.",
        ["Clean.Recycle"] = "Papelera de reciclaje",
        ["Clean.RecycleDesc"] = "Archivos eliminados de todas las unidades. Después ya no se podrán restaurar.",
        ["Clean.Wer"] = "Informes de errores",
        ["Clean.WerDesc"] = "Informes de bloqueos de programas que recopila Windows (WER).",
        ["Clean.Dumps"] = "Volcados de memoria",
        ["Clean.DumpsDesc"] = "Volcados de memoria de programas bloqueados y de Windows (Minidump, MEMORY.DMP). Solo son necesarios para diagnosticar errores.",
        ["Clean.Thumbs"] = "Miniaturas",
        ["Clean.ThumbsDesc"] = "Imágenes de vista previa del Explorador de archivos. Se vuelven a crear cuando hace falta; el Explorador mantiene algunas abiertas.",
        ["Clean.Shaders"] = "Cachés de sombreadores gráficos",
        ["Clean.ShadersDesc"] = "Sombreadores precompilados de DirectX y de los controladores gráficos. Los juegos los regeneran en el siguiente inicio.",
        ["Clean.WinUpdate"] = "Descargas de Windows Update",
        ["Clean.WinUpdateDesc"] = "Paquetes de actualización ya instalados. Windows los vuelve a descargar cuando hace falta.",

        ["Clean.BrowserCache"] = "{0} – caché",
        ["Clean.ChromiumDesc"] = "Páginas, imágenes y scripts almacenados en caché de todos los perfiles. Los marcadores, el historial, las contraseñas y los inicios de sesión se conservan.",
        ["Clean.GeckoDesc"] = "Páginas e imágenes almacenadas en caché de todos los perfiles. Los marcadores, el historial y los inicios de sesión se conservan.",

        ["Clean.NuGet"] = "Paquetes de NuGet",
        ["Clean.NuGetDesc"] = "Paquetes de .NET descargados. Se vuelven a descargar en la siguiente compilación, que por ello tardará más.",
        ["Clean.NuGetInfo"] =
            "¿Qué es?\n" +
            "La carpeta global de paquetes de NuGet (%USERPROFILE%\\.nuget\\packages) y su caché HTTP. Cada proyecto de .NET " +
            "de este equipo obtiene de aquí sus paquetes en lugar de descargarlos de nuevo. De cada paquete se guarda cada " +
            "versión utilizada alguna vez, por lo que la carpeta crece mucho con los años.\n\n" +
            "¿Qué ocurre al eliminarla?\n" +
            "No se pierde nada: en la siguiente compilación o con «dotnet restore», NuGet vuelve a descargar los paquetes " +
            "necesarios de nuget.org o de los orígenes configurados.\n\n" +
            "Riesgos\n" +
            "• La primera compilación posterior tarda más y necesita Internet.\n" +
            "• Sin red (de viaje, con la VPN desactivada), los proyectos no se compilan hasta que los orígenes vuelvan a estar disponibles.\n" +
            "• Los paquetes de orígenes internos que ya no existan allí no se pueden recuperar.\n" +
            "• Si Visual Studio o una compilación están en ejecución, los archivos bloqueados se conservan.\n\n" +
            "Equivalente: «dotnet nuget locals all --clear».",
        ["Clean.Npm"] = "Caché de npm",
        ["Clean.NpmDesc"] = "Memoria caché de npm. Los proyectos en sí no se tocan.",
        ["Clean.NpmInfo"] =
            "¿Qué es?\n" +
            "La memoria caché de npm (%LOCALAPPDATA%\\npm-cache). npm guarda aquí cada archivo de paquete descargado " +
            "para que «npm install» no tenga que descargarlo de nuevo. Las carpetas node_modules de los proyectos son independientes y " +
            "no se tocan.\n\n" +
            "¿Qué ocurre al eliminarla?\n" +
            "En el siguiente «npm install», npm vuelve a descargar los paquetes del registro. Los proyectos ya instalados siguen funcionando.\n\n" +
            "Riesgos\n" +
            "• Las instalaciones posteriores son más lentas y necesitan Internet.\n" +
            "• «npm install --offline» no funcionará hasta que la caché se vuelva a llenar.\n" +
            "• Las herramientas que se ejecutan con npx también se descargan de nuevo.\n\n" +
            "Equivalente: «npm cache clean --force».",
        ["Clean.Yarn"] = "Caché de Yarn",
        ["Clean.YarnDesc"] = "Memoria caché de Yarn.",
        ["Clean.Pip"] = "Caché de pip",
        ["Clean.PipDesc"] = "Memoria caché de paquetes de Python.",
        ["Clean.PipInfo"] =
            "¿Qué es?\n" +
            "La memoria caché de pip (%LOCALAPPDATA%\\pip\\cache): paquetes de Python descargados y wheels " +
            "compilados localmente. Los paquetes instalados en Python o en entornos virtuales se encuentran en otro lugar y no se tocan.\n\n" +
            "¿Qué ocurre al eliminarla?\n" +
            "En el siguiente «pip install», pip vuelve a descargar los paquetes de PyPI o del índice configurado.\n\n" +
            "Riesgos\n" +
            "• Los paquetes sin wheel precompilado (extensiones en C) se compilan de nuevo; esto puede tardar minutos y " +
            "requerir un compilador.\n" +
            "• Sin Internet no se pueden crear entornos nuevos.\n\n" +
            "Equivalente: «pip cache purge».",
        ["Clean.Gradle"] = "Caché de Gradle",
        ["Clean.GradleDesc"] = "Dependencias descargadas de las compilaciones de Gradle.",
        ["Clean.VisualStudio"] = "Caché de Visual Studio",
        ["Clean.VisualStudioDesc"] = "Caché de componentes de Visual Studio.",

        ["Clean.WslDisk"] = "{0} – disco virtual",
        ["Clean.WslSparseOn"] = "Sparse está activado: lo que libera Linux, la imagen lo devuelve a Windows automáticamente.",
        ["Clean.WslSparseOff"] = "Sparse está desactivado: la imagen crece, pero nunca se reduce por sí sola; los archivos eliminados en Linux siguen ocupando espacio en Windows.",
        ["Clean.WslCompact"] = "Comprimir…",
        ["Clean.WslSparseDisable"] = "Desactivar Sparse…",
        ["Clean.WslSparseEnable"] = "Activar Sparse…",

        ["Clean.Downloads"] = "Descargas",
        ["Clean.DownloadsDesc"] = "Los instaladores y los archivos comprimidos suelen quedarse aquí mucho después de haberlos necesitado.",
        ["Clean.ShowInTree"] = "Ver en el árbol",
        ["Clean.Hiberfil"] = "Archivo de hibernación (hiberfil.sys)",
        ["Clean.HiberfilDesc"] = "Ocupa una buena parte del tamaño de la memoria RAM. Si no usas la hibernación ni el inicio rápido, desactívalo como administrador con «powercfg /hibernate off».",
        ["Clean.WindowsOld"] = "Instalación anterior de Windows",
        ["Clean.WindowsOldDesc"] = "Windows.old permite volver a la versión anterior. Se elimina desde la Configuración de Windows, en Almacenamiento › Archivos temporales.",
        ["Clean.StorageSense"] = "Sensor de almacenamiento de Windows",
        ["Clean.StorageSenseDesc"] = "Windows puede limpiar por sí mismo, de forma periódica, los archivos temporales, la Papelera de reciclaje y las descargas.",
        ["Clean.OpenSettings"] = "Abrir Configuración",

        // ---------- WSL ----------
        ["Wsl.Info"] =
            "¿Qué es?\n" +
            "WSL 2 guarda cada distribución de Linux en un disco virtual (ext4.vhdx). El archivo crece cuando Linux " +
            "escribe datos. Si Linux elimina archivos, el espacio normalmente sigue ocupado en Windows: el archivo no se " +
            "reduce por sí solo.\n\n" +
            "Sparse\n" +
            "Con Sparse activado, WSL devuelve continuamente a Windows los bloques liberados; el archivo ocupa entonces aproximadamente lo que " +
            "Linux usa realmente. Solo se puede cambiar con la distribución detenida. Las versiones anteriores de WSL requerían para ello " +
            "«--allow-unsafe», porque había informes de imágenes dañadas.\n\n" +
            "Comprimir\n" +
            "Reduce el archivo una sola vez a la parte ocupada («wsl --manage … --compact»). Después vuelve a crecer.\n\n" +
            "Riesgos\n" +
            "• Para ello se detiene la distribución: todo lo que se ejecuta en ella (Docker, Kubernetes, bases de datos, " +
            "shells abiertos) se cierra.\n" +
            "• Una interrupción durante el proceso (corte de corriente) puede dañar la imagen. Haz antes una copia de seguridad: " +
            "«wsl --export <Distribución> <Archivo.tar>».\n" +
            "• Comprimir necesita temporalmente espacio libre y, con imágenes grandes, puede tardar minutos.\n\n" +
            "Estimación\n" +
            "Espacio ocupado por el archivo en Windows menos el espacio ocupado en Linux («df /»). Solo es posible si la " +
            "distribución se está ejecutando; DiskTree no la inicia para ello. La administración del sistema de archivos consume algo de espacio, " +
            "por lo que la ganancia real suele ser algo menor.",
        ["Wsl.ImageAllocated"] = "La imagen ocupa {0}",
        ["Wsl.NotRunning"] = ". No se está ejecutando: se desconoce la ocupación en Linux, por lo que falta la estimación.",
        ["Wsl.DfFailed"] = ". No se pudo leer la ocupación en Linux.",
        ["Wsl.EstimateSparse"] = ", ocupado en Linux {0}. Sparse devuelve espacio continuamente; comprimir aporta, según la estimación, {1}.",
        ["Wsl.Estimate"] = ", ocupado en Linux {0}; comprimir libera, según la estimación, unos {1}.",
        ["Wsl.EstimateShort"] = "Espacio libre estimado: unos {0}.",
        ["Wsl.NoEstimate"] = "No se puede estimar de antemano cuánto espacio se liberará.",
        ["Wsl.StopWarning"] = "Para ello se detiene la distribución: todo lo que se ejecuta en ella se cierra (p. ej., Docker, Kubernetes, bases de datos, shells abiertos). Si quieres ir sobre seguro, haz antes una copia de seguridad con «wsl --export».",
        ["Wsl.NoSparse"] = "Esta versión de WSL no admite «--set-sparse». Actualiza WSL con «wsl --update».",
        ["Wsl.NoCompact"] = "Esta versión de WSL no admite «--compact». Actualiza WSL («wsl --update») o inicia DiskTree como administrador; entonces DiskTree comprime mediante diskpart.",
        ["Wsl.StopFailed"] = "No se pudo detener la distribución.",
        ["Wsl.ShutdownFailed"] = "No se pudo cerrar WSL.",
        ["Wsl.Timeout"] = "Tiempo de espera agotado.",
        ["Wsl.ReportedError"] = "WSL ha notificado un error.",
        ["Wsl.NotPossible"] = "No es posible",
        ["Wsl.CompactImpossibleTitle"] = "No se puede comprimir",
        ["Wsl.DiskpartFallback"] = "Esta versión de WSL no puede hacerlo por sí misma; por ello, DiskTree cierra WSL por completo (todas las distribuciones) y comprime con diskpart.",
        ["Wsl.CompactTitle"] = "¿Comprimir «{0}»?",
        ["Wsl.CompactDuration"] = "Con imágenes grandes, puede tardar varios minutos.",
        ["Wsl.CompactButton"] = "Detener y comprimir",
        ["Wsl.CompactProgress"] = "Comprimiendo la imagen de WSL",
        ["Wsl.CompactStage"] = "Deteniendo y comprimiendo {0}…",
        ["Wsl.CompactDone"] = "La imagen de «{0}» se ha comprimido.",
        ["Wsl.CompactFailed"] = "Error al comprimir",
        ["Wsl.SparseOnText"] = "Después, WSL devolverá continuamente a Windows el espacio que libere Linux.",
        ["Wsl.SparseOffText"] = "Después, la imagen solo crecerá y ya no se reducirá por sí sola.",
        ["Wsl.SparseUnsafe"] = "Esta versión de WSL considera Sparse poco seguro (informes de imágenes dañadas) y requiere para ello «--allow-unsafe». Al confirmar, se añade automáticamente.",
        ["Wsl.SparseOnTitle"] = "¿Activar Sparse para «{0}»?",
        ["Wsl.SparseOffTitle"] = "¿Desactivar Sparse para «{0}»?",
        ["Wsl.SparseOnButton"] = "Detener y activar",
        ["Wsl.SparseOffButton"] = "Detener y desactivar",
        ["Wsl.SparseOnProgress"] = "Activando Sparse",
        ["Wsl.SparseOffProgress"] = "Desactivando Sparse",
        ["Wsl.Stopping"] = "Deteniendo {0}…",
        ["Wsl.SparseIsOn"] = "Sparse está activado",
        ["Wsl.SparseIsOff"] = "Sparse está desactivado",
        ["Wsl.SparseOnDone"] = "A partir de ahora, el espacio liberado se devuelve continuamente a Windows. El espacio que ya está ocupado solo lo libera «Comprimir».",
        ["Wsl.SparseOffDone"] = "La imagen ya no se reduce por sí sola. «Comprimir» libera espacio una vez cuando haga falta.",
        ["Wsl.ToggleFailed"] = "Error al cambiar el modo",
    };
}
