#!/usr/bin/env node
// Installiert DiskTree aus dem mitgelieferten Setup (Version = Paketversion) und startet es.
// Kein postinstall: Ausgefuehrt wird nur, was der Nutzer mit "npx disktree-win" bzw. "disktree" aufruft.
'use strict';
const { spawnSync, spawn } = require('node:child_process');
const crypto = require('node:crypto');
const fs = require('node:fs');
const path = require('node:path');

const pkg = require('../package.json');
const args = process.argv.slice(2);
const has = (...names) => names.some((n) => args.includes(n));

if (has('-h', '--help')) {
  console.log(`DiskTree ${pkg.version}

  disktree              install or update if needed, then start
  disktree --install    install or update only
  disktree --force      run the setup even if this version is installed
  disktree --version    version of this package`);
  process.exit(0);
}
if (has('-v', '--version')) { console.log(pkg.version); process.exit(0); }
if (process.platform !== 'win32') { console.error('DiskTree is available for Windows only.'); process.exit(1); }

const exe = path.join(process.env.LOCALAPPDATA || '', 'Programs', 'DiskTree', 'DiskTree.exe');

function installedVersion() {
  if (!fs.existsSync(exe)) return null;
  // ProductVersion z. B. "1.4.0+c0c5ba6..." - nur der Teil vor "+"
  const r = spawnSync('powershell.exe', ['-NoProfile', '-NonInteractive', '-Command',
    `(Get-Item -LiteralPath '${exe.replace(/'/g, "''")}').VersionInfo.ProductVersion`], { encoding: 'utf8' });
  return r.status === 0 ? r.stdout.trim().split('+')[0] : null;
}

function install() {
  const setup = path.join(__dirname, '..', 'setup', 'DiskTree-Setup.exe');
  const expected = fs.readFileSync(path.join(__dirname, '..', 'setup', 'SHA256'), 'utf8').trim().toLowerCase();
  const actual = crypto.createHash('sha256').update(fs.readFileSync(setup)).digest('hex');
  if (actual !== expected) { console.error('Setup checksum mismatch - aborting.'); process.exit(1); }
  console.log(`DiskTree ${pkg.version}: installing ...`);
  const r = spawnSync(setup, ['/passive', '/norestart'], { stdio: 'inherit' });
  if (r.status !== 0 && r.status !== 3010) { console.error(`Setup exited with code ${r.status}.`); process.exit(r.status || 1); }
}

const current = installedVersion();
if (has('--force') || current !== pkg.version) {
  if (current && current !== pkg.version) console.log(`Installed: ${current} - updating to ${pkg.version}.`);
  install();
} else {
  console.log(`DiskTree ${current} is already installed.`);
}

if (!has('--install')) {
  if (!fs.existsSync(exe)) { console.error(`Not found: ${exe}`); process.exit(1); }
  // Eigener Ordner als Arbeitsordner - sonst bleibt der Ordner gesperrt, aus dem npx aufgerufen wurde
  spawn(exe, [], { cwd: path.dirname(exe), detached: true, stdio: 'ignore' }).unref();
}
