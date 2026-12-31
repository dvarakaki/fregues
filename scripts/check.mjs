// Checks the static pages: inline scripts must parse, local files must exist and nothing may load from the internet.
import { existsSync, readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import vm from 'node:vm';

const pages = ['index.html', 'painel.html'];
let failures = 0;
const fail = message => { failures++; console.error(`✗ ${message}`); };

for (const page of pages) {
  const html = readFileSync(page, 'utf8');
  const scripts = [...html.matchAll(/<script(?![^>]*\bsrc=)[^>]*>([\s\S]*?)<\/script>/g)];
  if (!scripts.length) fail(`${page}: no inline script found`);

  scripts.forEach(([, code], i) => {
    try { new vm.Script(code, { filename: `${page}#script-${i + 1}` }); }
    catch (error) { fail(`${page}: ${error.message}`); }
  });

  /* the app must open offline, so styles, scripts and pictures have to be in the repository */
  for (const [, url] of html.matchAll(/<(?:link rel="stylesheet"|script|img|iframe)[^>]*\b(?:href|src)="([^"$]+)"/g)) {
    if (/^(https?:)?\/\//.test(url)) fail(`${page}: loads ${url} from the internet`);
    else if (!url.startsWith('data:') && !existsSync(url.split(/[?#]/)[0])) fail(`${page}: missing file ${url}`);
  }

  if (!/<title>[^<]+<\/title>/.test(html)) fail(`${page}: missing title`);
  if (!/<html lang="pt-BR">/.test(html)) fail(`${page}: missing language`);
}

for (const [, url] of readFileSync('fontes/archivo.css', 'utf8').matchAll(/url\(([^)]+)\)/g)) if (!existsSync(join('fontes', url))) fail(`fontes/archivo.css: missing file ${url}`);

for (const doc of ['README.md', 'CONTRIBUTING.md', 'fotos/CREDITOS.md']) {
  const text = readFileSync(doc, 'utf8');
  const links = [...text.matchAll(/(?:\]\(|(?:src|srcset|href)=")(?!https?:|#|mailto:)([^)"#]+)/g)];
  for (const [, link] of links) if (!existsSync(join(dirname(doc), link))) fail(`${doc}: broken link to ${link}`);
}

if (failures) process.exit(1);
console.log(`✓ ${pages.length} pages checked`);
