const langSwitch = document.querySelector('#lang')
const feedback = document.querySelector('#feedback')
const artwork = document.querySelector('.cover img')
const label = artwork.alt
let english = new URLSearchParams(location.search).get('lang') === 'en'
for (const el of document.querySelectorAll('[data-en]')) {
  el.dataset.zh = el.textContent
  if (el.dataset.hrefEn) el.dataset.hrefZh = el.href
}
function render() {
  document.documentElement.lang = english ? 'en' : 'zh-CN'
  document.title = 'DS3 GameHub Co-op · ' + (english ? 'Two-player guide' : '双端操作卡')
  artwork.alt = english ? 'Two travelers meet on a bridge between a PC and a phone.' : label
  langSwitch.textContent = english ? '简体中文' : 'English'
  feedback.textContent = ''
  for (const el of document.querySelectorAll('[data-en]')) {
    el.textContent = english ? el.dataset.en : el.dataset.zh
    if (el.dataset.hrefEn) el.href = english ? el.dataset.hrefEn : el.dataset.hrefZh
  }
}
langSwitch.onclick = () => {
  english = !english
  render()
  if (location.protocol !== 'file:') history.replaceState(null, '', '?lang=' + (english ? 'en' : 'zh'))
}
for (const button of document.querySelectorAll('[data-panel]')) {
  button.onclick = () => {
    for (const other of document.querySelectorAll('[data-panel]')) {
      const active = other === button
      other.setAttribute('aria-pressed', String(active))
      document.getElementById(other.dataset.panel).hidden = !active
    }
  }
}
document.querySelector('#copy').onclick = async () => {
  const command = document.querySelector('#command')
  try {
    await navigator.clipboard.writeText(command.textContent)
    feedback.textContent = english ? 'Commands copied.' : '命令已复制。'
  } catch {
    const range = document.createRange()
    range.selectNodeContents(command)
    const selection = window.getSelection()
    selection.removeAllRanges()
    selection.addRange(range)
    feedback.textContent = english ? 'Commands selected. Copy the selection.' : '已选中命令，请手动复制。'
  }
}
render()
