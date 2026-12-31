// Prints the release title (--title) or notes of a version, taken from CHANGELOG.md.
// Usage: node scripts/release-notes.mjs v0.14.0 [--title]
import { readFileSync } from 'node:fs';

const [tag, flag] = process.argv.slice(2);
const repo = 'https://github.com/dvarakaki/fregues';
const entries = readFileSync('CHANGELOG.md', 'utf8').split(/^## /m).slice(1);
const i = entries.findIndex(entry => entry.startsWith(`[${tag?.replace(/^v/, '')}]`));
if (i < 0) { console.error(`✗ CHANGELOG.md has no entry for ${tag}`); process.exit(1); }

const [, name, changes] = entries[i].match(/\*\*(.+?)\*\*\s+([\s\S]+)/);
const previous = entries[i + 1]?.match(/^\[(.+?)\]/)[1];

if (flag === '--title') console.log(`${tag}: ${name}`);
else console.log([
  changes.trim(),
  '[Abrir a demonstração](https://dvarakaki.github.io/fregues/)',
  previous && `**Todas as mudanças:** ${repo}/compare/v${previous}...${tag}`
].filter(Boolean).join('\n\n'));
