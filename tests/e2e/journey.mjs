// End-to-end UI journey for the Praiseboard app + screenshots for the README.
// Usage (app on :5181, docs served on :8080 for the external-site check):
//   cd tests/e2e && npm install && node journey.mjs [screenshotDir]
// Uses the locally installed Google Chrome (no browser download).
import { chromium } from 'playwright';
import path from 'node:path';
import { fileURLToPath } from 'node:url';

const APP = 'http://localhost:5181';
const OUT = process.argv[2] ?? fileURLToPath(new URL('../../docs/screenshots/', import.meta.url));
const ts = Date.now().toString().slice(-6);
const slug = `brew-and-bean-${ts}`;
const owner = { email: `owner${ts}@example.com`, pw: 'Passw0rd!' };
const results = [];
const check = (name, cond) => { results.push(`${cond ? '✅' : '❌'} ${name}`); if (!cond) process.exitCode = 1; };
const shot = (page, name, full = true) => page.screenshot({ path: path.join(OUT, `${name}.png`), fullPage: full });

const browser = await chromium.launch({ channel: 'chrome' });
const ctx = await browser.newContext({ viewport: { width: 1366, height: 860 } });
await ctx.grantPermissions(['clipboard-read', 'clipboard-write'], { origin: APP });
const page = await ctx.newPage();

// 1. Landing + register
await page.goto(APP);
await shot(page, '01-landing');
await page.getByRole('link', { name: 'Sign up free' }).click();
await page.fill('#Input_Email', owner.email);
await page.fill('#Input_Password', owner.pw);
await page.fill('#Input_ConfirmPassword', owner.pw);
await page.click('#registerSubmit');
await page.waitForURL('**/dashboard/settings');
check('Register → redirected to create-page settings', page.url().endsWith('/dashboard/settings'));

// 2. Create page
await page.fill('#Name', 'Brew & Bean Coffee');
await page.fill('#Slug', 'Bad Slug');
await page.click('main button[type=submit]');
check('Invalid slug shows validation error', await page.getByText('Use lowercase letters').first().isVisible());
await page.fill('#Slug', slug);
await page.fill('#Description', 'Small-batch roastery in the old town. Tell us how your coffee was!');
await page.fill('#BrandColor', '#b45309');
// Generate a small PNG logo in the browser and upload it
const logoB64 = await page.evaluate(() => {
  const c = document.createElement('canvas'); c.width = c.height = 128;
  const g = c.getContext('2d');
  g.fillStyle = '#b45309'; g.beginPath(); g.arc(64, 64, 60, 0, Math.PI * 2); g.fill();
  g.fillStyle = '#fff'; g.font = 'bold 44px sans-serif'; g.textAlign = 'center'; g.textBaseline = 'middle'; g.fillText('B&B', 64, 68);
  return c.toDataURL('image/png').split(',')[1];
});
await page.setInputFiles('#Logo', { name: 'logo.png', mimeType: 'image/png', buffer: Buffer.from(logoB64, 'base64') });
await shot(page, '02-create-page');
await page.click('main button[type=submit]');
await page.waitForURL(`${APP}/dashboard`);
check('Page created → dashboard with success message', await page.getByText('Your testimonial page is ready').isVisible());
await shot(page, '03-dashboard-empty');

// 3. Collect link + copy
await page.click('a.nav-link[href="/dashboard/collect"]');
await page.getByRole('button', { name: 'Copy' }).click();
const copied = await page.evaluate(() => navigator.clipboard.readText());
check('Copy button copies collection link', copied === `${APP}/collect/${slug}`);
await shot(page, '04-collect-link', false);

// 4. Visitor submissions (separate, anonymous context)
const visitorCtx = await browser.newContext({ viewport: { width: 1366, height: 860 } });
const v = await visitorCtx.newPage();
const submissions = [
  { text: 'Best flat white in town. The baristas remember my order and always have a smile ready.', name: 'Maya Chen', role: 'Product Designer', company: 'Northwind', email: 'maya@private.test', rating: 5 },
  { text: 'Their subscription beans arrive fresh every week. Ordering is simple and support answered within minutes.', name: 'Tom Okafor', role: 'Founder', company: 'Okafor Studio', email: 'tom@private.test', rating: 5 },
  { text: 'Cozy place to work for a few hours. Great Wi-Fi and the banana bread is dangerous.', name: 'Lena Fischer', role: 'Freelance writer', rating: 4 },
  { text: 'Coffee was fine but the queue on Saturday was very long.', name: 'Sam Rivera', email: 'sam@private.test', rating: 3 },
];
await v.goto(`${APP}/collect/${slug}`);
await shot(v, '05-collect-form');
// no consent → error
await v.fill('#Text', submissions[0].text);
await v.fill('#Name', submissions[0].name);
await v.click('button.btn-brand');
check('Submit without consent is blocked', await v.getByText('Please give permission').isVisible());
await shot(v, '06-collect-validation');
for (const s of submissions) {
  await v.goto(`${APP}/collect/${slug}`);
  await v.fill('#Text', s.text);
  await v.fill('#Name', s.name);
  if (s.role) await v.fill('#Role', s.role);
  if (s.company) await v.fill('#Company', s.company);
  if (s.email) await v.fill('#Email', s.email);
  await v.click(`label[for=rating${s.rating}]`);
  await v.check('#Consent');
  await v.click('button.btn-brand');
  await v.waitForURL('**/thanks');
}
check('Submission shows thank-you page', await v.getByText('Thank you!').isVisible());
await shot(v, '07-thank-you');
// 6th post from the same IP within a minute → rate limited
await v.goto(`${APP}/collect/${slug}`);
await v.fill('#Text', 'One more testimonial, too fast.'); await v.fill('#Name', 'Speedy'); await v.check('#Consent');
const [rl] = await Promise.all([v.waitForResponse(r => r.request().method() === 'POST'), v.click('button.btn-brand')]);
check('6th submission within a minute is rate limited (429)', rl.status() === 429);

// 5. Dashboard counts + list
await page.goto(`${APP}/dashboard`);
const count = async id => (await page.textContent(`[data-testid=${id}]`)).trim();
check('Dashboard counts: 4 total / 4 pending / 0 published',
  (await count('count-total')) === '4' && (await count('count-pending')) === '4' && (await count('count-published')) === '0');
await shot(page, '08-dashboard-pending');
await page.click('a.nav-link[href="/dashboard/testimonials"]');
await shot(page, '09-testimonials-pending');

// 6. Approve three via list, open Sam's details, edit + reject
for (const name of ['Maya Chen', 'Tom Okafor', 'Lena Fischer']) {
  const row = page.locator('tr', { hasText: name });
  await row.getByRole('button', { name: 'Approve' }).click();
  await page.waitForLoadState();
}
check('Approve shows success', await page.getByText('is now published').isVisible());
await page.getByRole('link', { name: 'Lena Fischer' }).click();
await page.fill('#SubmitterCompany', 'Self-employed');
await page.click('main form button:has-text("Save changes")');
check('Edit saves', await page.getByText('Testimonial updated.').isVisible());
await shot(page, '10-testimonial-details');
await page.goto(`${APP}/dashboard/testimonials`);
await page.locator('tr', { hasText: 'Sam Rivera' }).getByRole('button', { name: 'Reject' }).click();
await page.waitForLoadState();
await shot(page, '11-testimonials-moderated');
await page.goto(`${APP}/dashboard/testimonials?status=Published`);
check('Published filter shows 3 rows', (await page.locator('tbody tr').count()) === 3);
await page.goto(`${APP}/dashboard`);
check('Dashboard counts after moderation: 0 pending / 3 published',
  (await count('count-pending')) === '0' && (await count('count-published')) === '3');

// 7. Delete with confirmation modal
await page.goto(`${APP}/dashboard/testimonials?status=Rejected`);
await page.getByRole('link', { name: 'Sam Rivera' }).click();
await page.getByRole('button', { name: 'Delete' }).first().click();
await page.locator('#deleteModal.show').waitFor();
await shot(page, '12-delete-confirm', false);
await page.locator('#deleteModal button.btn-danger').click();
check('Delete removes testimonial', await page.getByText('Testimonial deleted.').isVisible());

// 8. Public wall (desktop + mobile) — only published, no emails
const wall = await visitorCtx.newPage();
await wall.goto(`${APP}/wall/${slug}`);
const html = await wall.content();
check('Wall shows 3 published testimonials', (await wall.locator('.wall-card').count()) === 3);
check('Wall never contains private emails', !/@private\.test/.test(html));
check('Wall shows uploaded logo', await wall.locator('img.logo').evaluate(img => img.complete && img.naturalWidth === 128));
check('Wall has SEO title + meta description', (await wall.title()).includes('Brew & Bean Coffee') && /<meta name="description"/.test(html));
await shot(wall, '13-wall-desktop');
await wall.setViewportSize({ width: 375, height: 812 });
await wall.reload();
const cols = await wall.evaluate(() => getComputedStyle(document.querySelector('.wall-grid')).columnCount);
check('Wall is single-column on mobile (375px)', cols === '1');
await shot(wall, '14-wall-mobile');

// 9. Embed page + copy + external site
await page.click('a.nav-link[href="/dashboard/embed"]');
await page.getByRole('button', { name: 'Copy code' }).click();
const snippet = await page.evaluate(() => navigator.clipboard.readText());
check('Embed code copied', snippet.includes(`src="${APP}/embed/wall/${slug}"`) && snippet.includes('<iframe'));
check('Copy shows "Copied!" feedback', await page.getByRole('button', { name: 'Copied!' }).isVisible());
await shot(page, '15-embed-code');
const ext = await visitorCtx.newPage();
await ext.goto(`http://localhost:8080/embed-test.html?slug=${slug}`);
const frame = ext.frameLocator('iframe');
await frame.locator('.wall-card').first().waitFor();
check('Embed renders inside an external site (other origin)', (await frame.locator('.wall-card').count()) === 3);
await shot(ext, '16-embed-external-site');

// 10. Ownership: second user can't see first user's testimonial
const testimonialId = await (async () => {
  await page.goto(`${APP}/dashboard/testimonials`);
  const href = await page.locator('tbody tr a').first().getAttribute('href');
  return href.split('/').pop();
})();
const otherCtx = await browser.newContext();
const o = await otherCtx.newPage();
await o.goto(`${APP}/Identity/Account/Register`);
await o.fill('#Input_Email', `intruder${ts}@example.com`);
await o.fill('#Input_Password', owner.pw);
await o.fill('#Input_ConfirmPassword', owner.pw);
await o.click('#registerSubmit');
await o.waitForURL('**/dashboard/settings');
await o.fill('#Name', 'Intruder Inc');
await o.fill('#Slug', `intruder-${ts}`);
await o.click('main button[type=submit]');
await o.waitForURL(`${APP}/dashboard`);
const resp = await o.goto(`${APP}/dashboard/testimonials/${testimonialId}`);
check(`Other user gets 404 for testimonial #${testimonialId}`, resp.status() === 404);
await shot(o, '17-ownership-404', false);
check("Other user's list doesn't show owner's testimonials", !(await (await o.goto(`${APP}/dashboard/testimonials`)).text()).includes('Maya Chen'));

// 11. Logout
await page.goto(`${APP}/dashboard`);
await page.getByRole('button', { name: 'Logout' }).click();
const after = await page.goto(`${APP}/dashboard`);
check('Logout → dashboard requires login again', page.url().includes('/Identity/Account/Login'));

await browser.close();
console.log(results.join('\n'));
console.log(`slug=${slug}`);
