export async function getWechatSources() {
  const res = await fetch('/api/wechat-sources')
  return await res.json()
}
