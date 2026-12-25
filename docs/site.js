const $ = selector => document.querySelector(selector)
const params = new URLSearchParams(location.search)
let english = params.get('lang') === 'en'
let role = params.get('role') === 'phone' ? 'phone' : 'pc'
const items = document.querySelectorAll('[data-en]')
for (const item of items) {
  item.dataset.zh = item.textContent
  if (item.dataset.hrefEn) item.dataset.hrefZh = item.href
}
function render() {
  clearTimeout(timer)
  $('#pcIntro').hidden = role !== 'pc'
  $('#phoneIntro').hidden = role !== 'phone'
  document.documentElement.lang = english ? 'en' : 'zh-CN'
  document.title = 'DS3 GameHub Co-op · ' + (english ? 'Setup guide' : '安装指南')
  $('#lang').textContent = english ? '简体中文' : 'English'
  $('#feedback').textContent = ''
  for (const item of items) {
    item.textContent = english ? item.dataset.en : item.dataset.zh
    if (item.dataset.hrefEn) item.href = english ? item.dataset.hrefEn : item.dataset.hrefZh
  }
  $('#screen').src = english ? './assets/setup-en.png' : './assets/setup-zh.png'
  $('#screen').alt = english ? 'Windows app with example LAN addresses' : '电脑配对界面，使用示例内网地址'
  $('#screenLink').href = $('#screen').src
  for (const toggle of document.querySelectorAll('[data-panel]')) {
    const active = toggle.dataset.panel === role
    toggle.setAttribute('aria-pressed', String(active))
    document.getElementById(toggle.dataset.panel).hidden = !active
  }
}
function update() {
  const picker = document.querySelector('.picker')
  const before = picker.getBoundingClientRect().top
  render()
  if (before < 80) window.scrollBy(0, picker.getBoundingClientRect().top - before)
  if (location.protocol === 'file:') return
  const url = new URL(location.href)
  url.searchParams.set('lang', english ? 'en' : 'zh')
  url.searchParams.set('role', role)
  history.replaceState(null, '', url)
}
$('#lang').onclick = () => { english = !english; update() }
for (const toggle of document.querySelectorAll('[data-panel]')) {
  toggle.onclick = () => { role = toggle.dataset.panel; update() }
}
let timer
async function copy(value) {
  const info = $('#feedback')
  clearTimeout(timer)
  try {
    await navigator.clipboard.writeText(value)
    info.textContent = english ? 'Copied' : '已复制'
    timer = setTimeout(() => { info.textContent = '' }, 2300)
  } catch {
    window.prompt(english ? 'Copy this text' : '请复制以下内容', value)
  }
}
$('#copy').onclick = () => copy('ds3sc_launcher.exe')
$('#share').onclick = () => copy('https://sanssssssssssssssss.github.io/ds3-gamehub-coop/?lang=' + (english ? 'en' : 'zh') + '&role=phone#play')
function zoom() {
  $('#preview').src = $('#screen').src
  $('#preview').alt = $('#screen').alt
  $('#viewer').showModal()
}
if ($('#viewer').showModal) $('#zoom').onclick = zoom
else $('#zoom').hidden = true
$('#screenLink').onclick = event => {
  if ($('#viewer').showModal) { event.preventDefault(); zoom() }
}
$('#viewer').onclick = e => { if (e.target === $('#viewer')) $('#viewer').close() }
render()
