import { readFileSync } from 'node:fs';
import { Script } from 'node:vm';

const html = readFileSync(new URL('../site/index.html', import.meta.url), 'utf8');
const scripts = [...html.matchAll(/<script\b[^>]*>([\s\S]*?)<\/script>/gi)].map((match) => match[1]);

if (scripts.length === 0) throw new Error('site/index.html contains no inline script');
if (!html.includes('const normalizeInput') || !html.includes('replace(/^\\uFEFF/')) throw new Error('site normalizer missing BOM handling');
if (!html.includes("replace(/\\s+/g, '')")) throw new Error('site normalizer missing folded-link whitespace handling');
if (!html.includes('downloadBundle')) throw new Error('site download flow missing');
if (!html.includes('manualToConfig') || !html.includes('manualModels') || !html.includes('manualRemove')) throw new Error('manual builder flow missing');
if (!html.includes('id="manualMode" checked') || !html.includes('id="advancedJson"') || !html.includes('advancedJson').toString()) throw new Error('manual default mode controls missing');
if (!html.includes('const I18N') || !html.includes('ERROR_I18N') || !html.includes('languageSelect') || !html.includes('localStorage.getItem')) throw new Error('site i18n/language preference missing');
if (!html.includes("['zh-CN', 'en'].includes")) throw new Error('site language fallback validation missing');
if (/\binnerHTML\b/.test(scripts.join('\n'))) {
  throw new Error('Unsafe innerHTML assignment found in site script; use textContent/DOM nodes');
}

for (const [index, source] of scripts.entries()) {
  new Script(source, { filename: `site-inline-${index + 1}.js` });
}

console.log(`site script check OK (${scripts.length} inline script${scripts.length === 1 ? '' : 's'})`);
