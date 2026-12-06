# disktree-win

Installs and starts [DiskTree](https://github.com/UliD785/DiskTree) on Windows – disk usage as a tree
(like TreeSize), with cleanup suggestions for temp files, browser and developer caches and WSL disks.
Available in German, English, Spanish, French and Italian.

```
npx disktree-win
```

or install the command globally:

```
npm install -g disktree-win
disktree
```

| Command | |
|---|---|
| `disktree` | install or update if needed, then start |
| `disktree --install` | install or update only |
| `disktree --force` | run the setup even if this version is installed |

The package contains the setup of the matching DiskTree version and checks its SHA-256 before
running it. It runs nothing on `npm install` (no install scripts). The setup installs per user into
`%LOCALAPPDATA%\Programs\DiskTree` and, if missing, the .NET 10 Desktop Runtime from Microsoft
(this step may ask for administrator rights). Uninstall via Windows Settings › Apps.

Windows 10/11, x64. License: MIT – see `LICENSE` and `THIRD-PARTY-NOTICES.txt`.
