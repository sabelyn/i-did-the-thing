const { chromium } = require('playwright-core');

const PHONE = { width: 390, height: 844, deviceScaleFactor: 2, mobile: true };
const DESKTOP = { width: 1400, height: 713, deviceScaleFactor: 1, mobile: false };

async function connect({ viewport = PHONE, port = 9222 } = {}) {
  const browser = await chromium.connectOverCDP(`http://localhost:${port}`);
  const page = browser.contexts()[0].pages()[0];
  const cdp = await page.context().newCDPSession(page);
  const setViewport = v => cdp.send('Emulation.setDeviceMetricsOverride', v);
  if (viewport) {
    await setViewport(viewport);
  }
  page.on('console', m => {
    if (m.type() === 'error' || m.type() === 'warning') {
      console.log(`[console.${m.type()}]`, m.text());
    }
  });
  page.on('pageerror', e => console.log('[pageerror]', e.message));
  const done = () => browser.close().catch(() => {});
  return { browser, page, cdp, setViewport, done };
}

async function goTo(page, tab) {
  await page.getByRole('link', { name: tab, exact: true }).click();
  await page.locator('h1').first().waitFor();
  await page.waitForTimeout(300);
}

function run(fn) {
  fn().catch(e => {
    console.error(e);
    process.exit(1);
  });
}

module.exports = { connect, goTo, run, PHONE, DESKTOP };
