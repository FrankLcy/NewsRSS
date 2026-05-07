// Playwright Worker 示例（需在合法授权范围内使用）
import { chromium } from 'playwright';

export async function crawlWechatList(entryUrl) {
  const browser = await chromium.launch({ headless: true });
  const page = await browser.newPage();

  await page.goto(entryUrl, { waitUntil: 'domcontentloaded' });
  await page.waitForLoadState('networkidle');

  const articles = await page.evaluate(() => {
    return Array.from(document.querySelectorAll('a'))
      .map((a) => ({
        title: (a.textContent || '').trim(),
        link: a.href,
      }))
      .filter((x) => x.title && x.link.includes('mp.weixin.qq.com'));
  });

  await browser.close();
  return articles;
}
