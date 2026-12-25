const { test, expect } = require('@playwright/test');

// The pictures of a Custom HTML widget (#1777): its settings list, add and remove them, and its sandboxed page shows them.
const PNG = Buffer.from('iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAYAAAAfFcSJAAAADUlEQVR42mNk+M9QDwADhgGAWjR9awAAAABJRU5ErkJggg==', 'base64');
const HASH = 'ab'.repeat(32);
const URL_OF = (h, widget = 'html') => `/agent/api/widget-asset?page=home&widget=${widget}&h=${h}`;
const HTML = { id: 'html', type: 'html', x: 0, y: 0, w: 6, h: 6, options: { html: `<img id="p" src="${URL_OF(HASH).replace(/&/g, '&amp;')}">` } };
const STACK = { id: 'stack', type: 'stack', x: 6, y: 0, w: 6, h: 6, options: { widgets: [{ id: 'c1', type: 'html', options: { html: 'card' } }] } };

async function open(page) {
  await page.setViewportSize({ width: 1280, height: 1000 });
  await page.route('**/agent/api/widget-asset*', (route) => route.fulfill({ body: PNG, contentType: 'image/png' }));
  await page.goto('/panel/style.css');
  await page.evaluate((widgets) => {
    localStorage.clear();
    localStorage.setItem('pb-demo-config', JSON.stringify({ night: { enabled: false }, rules: [], shortcuts: [], display: { idleReturnSec: 0 },
      pages: [{ id: 'home', title: 'Home', enabled: true, widgets }] }));
  }, [HTML, STACK]);
}
// the demo has no agent: its list is answered inside the page
async function settings(page) {
  await page.goto('/settings/#pages');
  await page.waitForFunction(() => typeof cfg !== 'undefined' && cfg?.pages?.length);
  await page.evaluate(() => {
    const real = window.fetch;
    window.assets = {}; window.calls = [];
    window.fetch = async (url, options = {}) => {
      const u = new URL(url, location.href);
      if (u.pathname !== '/api/settings/widget-assets') return real(url, options);
      const widget = u.searchParams.get('widget'), method = options.method || 'GET', list = window.assets[widget] ||= [];
      window.calls.push(method + ' ' + widget);
      if (method === 'POST') {
        if (options.body.size > 1000) return Response.json({ error: 'The picture is larger than 1 MB' }, { status: 400 });
        const hash = String(list.length + 1).repeat(64);
        list.push({ hash, size: options.body.size, url: `/agent/api/widget-asset?page=${u.searchParams.get('page')}&widget=${widget}&h=${hash}` });
      }
      if (method === 'DELETE') window.assets[widget] = list.filter((a) => a.hash !== u.searchParams.get('h'));
      return Response.json({ assets: window.assets[widget] });
    };
  });
}
const select = (page, id) => page.evaluate((id) => { selWidget = cfg.pages[0].widgets.findIndex((w) => w.id === id); renderInspector(); }, id);

test("the widget's sandboxed page shows its picture", async ({ page }) => {
  await open(page);
  await page.goto('/panel/');
  const frame = page.frameLocator('.w-html iframe').first();
  await expect.poll(() => frame.locator('#p').evaluate((i) => i.naturalWidth)).toBe(1);
});

test('settings: pictures are added at once, a refused one does not stop the rest, and removed', async ({ page }) => {
  const errors = []; page.on('pageerror', (e) => errors.push(String(e)));
  await open(page);
  await settings(page);
  await select(page, 'html');
  const box = page.locator('.widget-pics');
  await expect(box).toHaveCount(1);
  await box.locator('input[type="file"]').setInputFiles([
    { name: 'big.png', mimeType: 'image/png', buffer: Buffer.alloc(2000) },
    { name: 'a.png', mimeType: 'image/png', buffer: PNG }, { name: 'b.png', mimeType: 'image/png', buffer: PNG }]);
  await expect(box.locator('.widget-pic')).toHaveCount(2);
  await expect(box.locator('img').first()).toHaveAttribute('src', URL_OF('1'.repeat(64)));
  await expect(page.locator('#save')).toBeDisabled(); // nothing for Save to keep
  await box.locator('.widget-pic').first().getByRole('button', { name: 'Remove' }).click();
  await expect(box.locator('.widget-pic')).toHaveCount(1);
  expect(await page.evaluate(() => window.assets.html.map((a) => a.hash[0]))).toEqual(['2']);
  expect(errors).toEqual([]);
});

test('settings: a Custom HTML card uses the pictures of its Smart Stack; an unsaved widget asks for a save first', async ({ page }) => {
  await open(page);
  await settings(page);
  await select(page, 'stack');
  await expect(page.locator('.widget-pics')).toHaveCount(0);
  await page.evaluate(() => { activeStackSubIdx = 0; renderInspector(); });
  await page.locator('.widget-pics input[type="file"]').setInputFiles({ name: 'a.png', mimeType: 'image/png', buffer: PNG });
  await expect(page.locator('.widget-pic')).toHaveCount(1);
  expect(await page.evaluate(() => window.calls.every((c) => c.endsWith(' stack')))).toBe(true);

  await page.evaluate(() => { cfg.pages[0].widgets.push({ type: 'html', x: 0, y: 0, w: 1, h: 1, options: {} }); selWidget = cfg.pages[0].widgets.length - 1; renderInspector(); });
  await expect(page.locator('.widget-pics')).toContainText('Save the settings once');
  await expect(page.locator('.widget-pics input[type="file"]')).toHaveCount(0);
});
