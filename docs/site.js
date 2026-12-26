'use strict'

const one = selector => document.querySelector(selector)
const all = selector => [...document.querySelectorAll(selector)]
const query = new URLSearchParams(location.search)
const peer = one('main').dataset.peer
const online = ['https:', 'http:'].includes(location.protocol)
const roles = all('[data-role]').map(button => button.dataset.role)
const modes = all('[data-mode]').map(button => button.dataset.mode)
let english = query.get('lang') === 'en'
let role = roles.includes(query.get('role')) ? query.get('role') : roles[0]
let network = modes.includes(query.get('net')) ? query.get('net') : 'lan'
let timer

// Only these three choices belong in a shared link.
function guideLink(target) {
  const url = new URL(location.pathname, location.origin)
  url.searchParams.set('role', target)
  url.searchParams.set('net', network)
  if (english) url.searchParams.set('lang', 'en')
  url.hash = 'play'
  return url
}

const labels = all('[data-en]').map(element => ({
  element, text: element.textContent, href: element.getAttribute('href')
}))
const images = all('[data-shot]').map(image => ({ image, alt: image.alt }))

function render(updateAddress = false) {
  if (network === 'local' && role !== 'host') network = 'lan'
  document.documentElement.lang = english ? 'en' : 'zh-CN'
  document.title = one('h1').textContent + (english ? ' · Setup guide' : ' · 联机指南')
  one('#lang').textContent = english ? '简体中文' : 'English'
  one('#offline').hidden = !online

  for (const { element, text, href } of labels) {
    element.textContent = english ? element.dataset.en : text
    if (element.dataset.hrefEn) element.href = english ? element.dataset.hrefEn : href
  }
  for (const { image, alt } of images) {
    image.alt = english ? image.dataset.altEn : alt
    image.src = './assets/' + image.dataset.shot + (english ? '-en.png' : '-zh.png')
    image.parentElement.setAttribute('aria-label', (english ? 'Enlarge · ' : '放大 · ') + image.alt)
  }
  for (const button of all('[data-role]')) button.setAttribute('aria-pressed', button.dataset.role === role)
  for (const button of all('[data-mode]')) button.setAttribute('aria-pressed', button.dataset.mode === network)
  for (const section of all('[data-for]')) section.hidden = section.dataset.for !== role
  for (const part of all('[data-net]')) part.hidden = !part.dataset.net.split(' ').includes(network)
  for (const part of all('[data-skip-local]')) part.hidden = network === 'local'

  if (online && updateAddress) {
    const url = guideLink(role)
    url.hash = location.hash
    history.replaceState(null, '', url)
  }
}

one('#lang').onclick = () => { english = !english; render(true) }
for (const button of all('[data-role]')) {
  button.onclick = () => { role = button.dataset.role; render(true) }
}
for (const button of all('[data-mode]')) {
  button.onclick = () => { network = button.dataset.mode; render(true) }
}

for (const button of all('[data-copy]')) {
  if (!online && button.dataset.copy === 'guide') button.hidden = true
  button.onclick = async () => {
    const value = button.dataset.copy === 'guide' ? guideLink(peer).href : 'ds3sc_launcher.exe'
    try {
      await navigator.clipboard.writeText(value)
      clearTimeout(timer)
      one('#feedback').textContent = english ? 'Copied' : '已复制'
      timer = setTimeout(() => { one('#feedback').textContent = '' }, 2000)
    } catch {
      window.prompt(english ? 'Copy this text' : '复制以下内容', value)
    }
  }
}

const viewer = one('#viewer')
for (const button of all('.zoom')) {
  button.onclick = () => {
    const source = button.querySelector('img')
    if (!viewer.showModal) {
      window.open(source.src, '_blank', 'noopener')
      return
    }
    const preview = viewer.querySelector('img')
    preview.src = source.src
    preview.alt = source.alt
    viewer.showModal()
  }
}
viewer.onclick = event => { if (event.target === viewer) viewer.close() }
render()
