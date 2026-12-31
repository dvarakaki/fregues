// Draws the installer background from the brand, in light and dark, at the size of each Windows display scale.
// Usage (Windows, with Microsoft Edge): node scripts/installer-images.mjs
import { spawn } from 'node:child_process';
import { existsSync, mkdtempSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { tmpdir } from 'node:os';
import { join, resolve } from 'node:path';
import { pathToFileURL } from 'node:url';

const edge = 'C:/Program Files (x86)/Microsoft/Edge/Application/msedge.exe';
const out = 'desktop/instalador';
const sizes = [[596, 432], [796, 576], [994, 720], [1193, 864], [1630, 1148]]; // 100, 125, 150, 175 and 250%
const W = 596, H = 432, column = 226, stripe = column / 6;

/* the awning of the logo becomes the shop front: same stripes, now across the whole column */
const awning = Array.from({ length: 6 }, (_, i) => {
  const x = i * stripe, r = stripe / 2;
  return `<path d="M${x} 0H${x + stripe}V46A${r} ${r} 0 0 1 ${x} 46Z" fill="${i % 2 ? '#ffc02e' : '#fff'}"/>`;
}).join('');
const logo = readFileSync('logo/nome-no-escuro.svg', 'utf8').replace('<svg ', `<svg x="33" y="${H / 2 - 28}" width="160" height="56" `);
const draw = paper => `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 ${W} ${H}" preserveAspectRatio="none" style="position:fixed;inset:0;width:100vw;height:100vh">
  <rect width="${W}" height="${H}" fill="${paper}"/><rect width="${column}" height="${H}" fill="#2140c4"/><rect width="${column}" height="46" fill="#fff"/>
  ${awning}${logo}</svg>`;

const temp = mkdtempSync(join(tmpdir(), 'fregues-'));
/* headless Edge sometimes hangs, so each picture has its own profile, a time limit and a few tries */
const shoot = (page, file, [w, h], profile) => new Promise((ok, no) => {
  const child = spawn(edge, ['--headless', '--disable-gpu', '--hide-scrollbars', '--force-device-scale-factor=1', `--user-data-dir=${join(temp, profile)}`,
    `--window-size=${w},${h}`, `--screenshot=${file}`, pathToFileURL(page).href], { stdio: 'ignore', timeout: 8000, killSignal: 'SIGKILL' });
  child.on('error', no).on('exit', code => code === 0 && existsSync(file) ? ok() : no(new Error(`Edge could not draw ${file}`)));
});
await Promise.all([['claro', '#ffffff'], ['escuro', '#15181e']].map(async ([name, paper]) => {
  const page = join(temp, `${name}.html`);
  writeFileSync(page, `<!DOCTYPE html><body style="margin:0">${draw(paper)}`);
  for (const size of sizes) {
    const file = resolve(out, `fundo-${name}-${size[0]}.png`);
    rmSync(file, { force: true });
    for (let attempt = 1; ; attempt++) {
      try { await shoot(page, file, size, `${name}-${size[0]}-${attempt}`); break; } catch (error) { if (attempt === 3) throw error; }
    }
  }
}));
rmSync(temp, { recursive: true, force: true, maxRetries: 10, retryDelay: 200 });
console.log(`✓ ${sizes.length * 2} images`);
