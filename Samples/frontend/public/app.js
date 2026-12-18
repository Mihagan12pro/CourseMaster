import { api, login, logout, preview, user } from './api.js';
import { demo } from './demo.js';
import { icon, cover } from './art.js';

const $ = selector => document.querySelector(selector);
const app = $('#app');
const dialog = $('dialog');
const brand = '<span class="brand"><img src="logo.svg" width="38" height="38" alt="">CourseMaster</span>';
const escape = value => String(value ?? '').replaceAll('&', '&amp;').replaceAll('<', '&lt;')
  .replaceAll('>', '&gt;').replaceAll('"', '&quot;').replaceAll("'", '&#39;');
const labels = {
  your: 'Мои курсы', published: 'Каталог', pending: 'На проверке', files: 'Мои файлы',
  Draft: 'Черновик', Pending: 'На проверке', Published: 'Опубликован', Rejected: 'На доработке',
  AcceptedByAuthor: 'Принят автором',
  SentForModeration: 'На проверке',
  AcceptedByAdmin: 'Одобрен администратором',
  RejectedByAdmin: 'Отклонён администратором',
  SendedToAuthor: 'Передан автору',
  RejectedByAuthor: 'Отклонён автором'
};
const badge = status => `<span class="badge ${escape(status)}">${escape(labels[status] || status)}</span>`;
const title = c => escape(c.title || 'Курс без названия');
const teacher = () => user.role === 'Teacher';
const home = () => teacher() ? 'your' : 'pending';
const service = () => user.demo ? demo : api;
let tab, current, version = 0, timer;
let query = '', filter = '', page = 1;
function notify(text) {
  const box = $('#notice');
  box.textContent = text;
  box.hidden = false;
  clearTimeout(timer);
  timer = setTimeout(() => { box.hidden = true; }, 4000);
}
function button(action, text, glyph, style = 'secondary') {
  return `<button type="button" class="${style}" data-action="${action}">${glyph ? icon(glyph) : ''}${text}</button>`;
}
function resetFilter() { query = ''; filter = ''; page = 1; }
function go(path = '') {
  if (location.hash.slice(1) === path) render();
  else location.hash = path;
}
function signOut() {
  logout();
  resetFilter();
  history.replaceState(null, '', location.pathname);
  render();
}
window.addEventListener('sessionexpired', signOut);
window.addEventListener('hashchange', render);

function signIn() {
  document.title = 'Вход · CourseMaster';
  app.innerHTML = `<main class="login">
    <section class="poster">
      ${brand}
      <img class="books" src="books.svg" alt="">
      <div class="slogan">От черновика<br>до <em>публикации</em></div>
      <p>Создавайте курсы, добавляйте материалы<br>и проверяйте работы коллег в одном месте.</p>
    </section>
    <section class="access">
      <div class="entry">${brand}
        <h1>Вход в кабинет</h1>
        <p>Используйте учётную запись CourseMaster</p>
        <form id="login">
          <label>Логин<span class="field">${icon('user')}<input name="login" autocomplete="username" required placeholder="Введите логин"></span></label>
          <label>Пароль<span class="field">${icon('lock')}<input name="password" type="password" autocomplete="current-password" required placeholder="Введите пароль">
            <button type="button" class="plain" data-action="eye" aria-label="Показать пароль">${icon('eye')}</button></span></label>
          <div class="error" role="alert"></div>
          <button class="primary">Войти ${icon('next')}</button>
        </form>
        <div class="divider">Деморежим</div>
        <div class="demos">${button('teacher', 'Преподаватель', 'book')}${button('admin', 'Администратор', 'user')}</div>
        <small>Без аккаунта. Изменения сохраняются до перезагрузки.</small>
      </div>
    </section>
  </main>`;
  onSubmit($('#login'), async form => {
    const name = form.get('login').trim();
    if (!name) throw new Error('Введите логин.');
    await login(name, form.get('password'));
    resetFilter();
    go(home());
  });
}

function onSubmit(form, handler) {
  form.onsubmit = async event => {
    event.preventDefault();
    const submit = event.submitter || form.querySelector('button:not([type="button"])');
    if (form.matches('[aria-busy]')) return;
    const error = form.querySelector('.error');
    error.textContent = '';
    form.setAttribute('aria-busy', 'true');
    const before = submit.innerHTML;
    submit.innerText = 'Подождите…';
    try {
      await handler(new FormData(form), submit.value);
    } catch (e) {
      if (form.isConnected && (!dialog.contains(form) || dialog.open)) error.textContent = e.message;
      else notify(e.message);
    } finally {
      submit.innerHTML = before;
      form.removeAttribute('aria-busy');
    }
  };
}
dialog.oncancel = event => {
  if (dialog.querySelector('[aria-busy]')) event.preventDefault();
};
function modal(heading, content, submit, handler) {
  dialog.innerHTML = `<div class="row"><h2 id="modal-title">${heading}</h2>
    <button class="plain" aria-label="Закрыть" data-action="close">${icon('close')}</button></div>
    <form>${content}<div class="error" role="alert"></div>
    <div class="actions">${button('close','Отмена')}${submit}</div></form>`;
  onSubmit(dialog.querySelector('form'), handler);
  if (!dialog.open) dialog.showModal();
}
const save = label => `<button class="primary">${label}</button>`;
function finish(message, path) {
  dialog.close();
  notify(message);
  if (path) go(path);
  else render();
}

async function render() {
  const turn = ++version;
  dialog.close();
  dialog.innerHTML = '';
  if (!user) return signIn();
  const tabs = teacher() ? { your: 'grid', published: 'book', files: 'folder' } : { pending: 'check', published: 'book' };
  const [route, id] = location.hash.slice(1).split('/');
  if (tab !== route) resetFilter();
  tab = Object.hasOwn(tabs, route) ? route : home();
  current = null;
  document.title = labels[tab] + ' · CourseMaster';
  app.innerHTML = `<header><div class="shell top">
    <a href="#${home()}">${brand}</a>
    <nav>${Object.entries(tabs).map(([key, glyph]) =>
      `<a href="#${key}" ${key === tab ? 'aria-current="page"' : ''}>${icon(glyph)}${labels[key]}</a>`).join('')}</nav>
    <div class="account">
      ${user.demo ? button('switch', 'Демо · Сменить роль', 'swap', 'switch') : ''}
      <b class="avatar">${escape(user.login[0].toUpperCase())}</b>
      <div class="name"><strong>${escape(user.login)}</strong><small>${teacher() ? 'Преподаватель' : 'Администратор'}</small></div>
      <button class="plain" data-action="out" title="Выйти" aria-label="Выйти">${icon('exit')}</button>
    </div>
  </div></header><main class="shell workspace"><div class="empty" role="status">Загрузка…</div></main>`;
  const main = $('main');
  try {
    if (tab === 'files') {
      main.innerHTML = `<div class="row"><h1>Мои файлы</h1>${button('lookup','Открыть по ID','search')}</div>
        <section class="panel">${fileRows(await service().files())}</section>`;
    } else if (id && /^[\da-f-]+$/i.test(id)) {
      const course = await service().course(id);
      if (turn !== version) return;
      current = course;
      await details(main, course);
    } else {
      const courses = await service().courses(tab);
      if (turn === version) catalog(main, courses);
    }
  } catch (e) {
    if (turn !== version) return;
    main.innerHTML = `<div class="empty" role="alert"><p>${escape(e.message)}</p>
      ${id ? button('back', 'К списку', 'back') : ''} ${button('retry','Повторить')}</div>`;
  }
}

function catalog(main, courses) {
  const mine = tab === 'your';
  main.innerHTML = `<div class="row">
      <h1>${labels[tab]} <span class="count">${courses.length}</span></h1>
      ${mine ? button('create','Создать курс','plus','primary') : ''}
    </div>
    <div class="tools">
      <div class="filters">${mine ? ['', 'Draft', 'Pending', 'Published', 'Rejected'].map(key =>
        `<button data-status="${key}">${({ Draft:'Черновики', Pending:'На проверке', Published:'Опубликованы', Rejected:'На доработке' })[key] || 'Все'}</button>`).join('') : ''}</div>
      <span class="field">${icon('search')}<input type="search" aria-label="Поиск курсов" placeholder="Поиск курсов" value="${escape(query)}"></span>
    </div>
    <div id="results"></div><div class="pages"></div>`;
  const controls = main.querySelectorAll('[data-status]');
  function draw() {
    controls.forEach(b => b.setAttribute('aria-pressed', b.dataset.status === filter));
    const matches = courses.filter(c => (!filter || filter === c.status)
      && ((c.title || 'Курс без названия') + ' ' + (c.description || '')).toLowerCase().includes(query.trim().toLowerCase()));
    const pages = Math.ceil(matches.length / 9);
    page = Math.max(1, Math.min(page, pages));
    $('#results').innerHTML = matches.length ? `<div class="cards">${matches.slice((page-1)*9,page*9).map(c =>
      `<a class="card" href="#${tab}/${escape(c.id)}">
        <div class="picture">${cover(c.id)}${badge(c.status)}</div>
        <div class="body"><h2>${title(c)}</h2><p>${escape(c.description || 'Описание пока не добавлено')}</p>
          <span>Открыть курс ${icon('next')}</span>
        </div></a>`).join('')}</div>` :
      `<div class="empty"><h2>${courses.length ? 'Ничего не найдено' : 'Курсов пока нет'}</h2>
      <p>${courses.length ? 'Измените запрос или выберите другой статус.' : mine ? 'Создайте первый курс, чтобы начать работу.' : 'Здесь появятся доступные курсы.'}</p></div>`;
    $('.pages').innerHTML = pages > 1 ? `<button id="prev" aria-label="Назад" ${page === 1 ? 'disabled' : ''}>${icon('back')}</button>
      ${page} из ${pages}<button id="next" aria-label="Вперёд" ${page === pages ? 'disabled' : ''}>${icon('next')}</button>` : '';
    if (pages > 1) {
      $('#prev').onclick = () => { page--; draw(); window.scrollTo(0,0); };
      $('#next').onclick = () => { page++; draw(); window.scrollTo(0,0); };
    }
  }
  $('input[type=search]').oninput = e => { query = e.target.value; page = 1; draw(); };
  for (const b of controls) b.onclick = () => { filter = b.dataset.status; page = 1; draw(); };
  draw();
}

async function details(main, c) {
  const author = tab === 'your';
  const editable = author && ['Draft', 'Published'].includes(c.status);
  const review = !teacher() && c.status === 'Pending';
  document.title = (c.title || 'Курс без названия') + ' · CourseMaster';
  main.innerHTML = `${button('back', labels[tab], 'back', 'back')}
    <section class="panel detail">
      ${badge(c.status)}<h1>${title(c)}</h1>
      <p class="description">${escape(c.description || 'Описание пока не добавлено')}</p>
      <div id="decision"></div>
      <div class="actions">
        ${editable ? button('edit','Редактировать','edit') + button('add','Добавить соавтора','user') : ''}
        ${author && c.status === 'Draft' ? button('send','На проверку','next','primary') : ''}
        ${author && c.status === 'Rejected' ? button('reopen','Вернуть в черновики','edit','primary') : ''}
        ${review ? button('moderate','Принять решение','check','primary') : ''}
      </div>
    </section>
    <section class="panel">
      <div class="row"><h2>Материалы курса</h2><div class="actions">
        ${button('lookup','Открыть по ID','search')}${editable ? button('upload','Загрузить','upload') : ''}
      </div></div>
      <div id="materials">Загрузка…</div>
    </section>`;
  const materials = main.querySelector('#materials');
  const decision = main.querySelector('#decision');
  if (['Published','Rejected'].includes(c.status) && (author || !teacher())) {
    Promise.resolve().then(() => service().decision(c.id)).then(d => {
      decision.innerHTML = `<aside><strong>${d.isAccepted ? 'Одобрено' : 'Возвращено на доработку'} ·
        ${new Date(d.dateTime).toLocaleDateString('ru-RU')}</strong>
        ${d.comment ? '<p>' + escape(d.comment) + '</p>' : ''}</aside>`;
    }).catch(() => { decision.textContent = 'Комментарий модератора недоступен.'; });
  }
  try {
    materials.innerHTML = fileRows(await service().files(c.id));
  } catch (e) {
    materials.innerHTML = `<p role="alert">${escape(e.message)}</p>${button('retry','Обновить')}`;
  }
}

function fileRows(files) {
  if (!files.length) return '<p>Здесь пока нет материалов.</p>';
  const rows = files.map(f => `<div class="file">
    ${icon('file')}<strong>${escape(f.fileName)}</strong>${badge(f.status)}
    ${f.id ? button('file/' + escape(f.id),'Открыть','next') : button('lookup','Указать ID')}
  </div>`).join('');
  return rows + (files.some(f => !f.id)
    ? '<p class="hint">Для некоторых материалов ID файла недоступен. Если вы загружали файл ранее, укажите ID из окна загрузки.</p>' : '');
}

function editor(c) {
  let id = c?.id;
  modal(c ? 'Редактировать курс' : 'Новый курс',
    `<label>Название курса<input autofocus name="title" value="${escape(c?.title)}" required placeholder="Например, Основы статистики"></label>
     <label>Описание<textarea name="description" rows="5" required placeholder="Чему научатся слушатели?">${escape(c?.description)}</textarea></label>`,
    save(c ? 'Сохранить' : 'Создать черновик'), async form => {
      const title = form.get('title').trim(), description = form.get('description').trim();
      if (!title || !description) throw new Error('Заполните название и описание.');
      // При повторном сохранении после сбоя редактируем уже созданный черновик.
      if (!id) id = await service().create();
      await service().edit(id, title, description);
      if (!c) resetFilter();
      finish('Курс сохранён', 'your/' + id);
    });
}

async function coauthor(c) {
  const users = (await service().users()).filter(u => String(u.role).toLowerCase() === 'teacher' && !u.areYou);
  if (current !== c) return;
  if (!users.length) return notify('Других преподавателей нет.');
  modal('Добавить соавтора', `<label>Преподаватель<select name="teacher" required>
    <option value="">Выберите преподавателя</option>
    ${users.map(u => `<option value="${escape(u.id)}">${escape(u.login)}</option>`).join('')}</select></label>
    <p>Соавтор сможет редактировать курс и добавлять материалы.</p>`, save('Добавить'), async form => {
    await service().add(c.id, form.get('teacher'));
    finish('Соавтор добавлен');
  });
}

function upload(c) {
  modal('Загрузить материал', `<label>Файл<input type="file" required name="file" accept=".pdf,.docx,.pptx"></label>
    <p>PDF, Word или PowerPoint, до 50 МБ.</p>`, save('Загрузить'), async form => {
    const file = form.get('file');
    if (!file.size || file.size > 50 * 1024 * 1024 || !/\.(pdf|docx|pptx)$/i.test(file.name)) {
      throw new Error('Выберите непустой файл PDF, DOCX или PPTX размером до 50 МБ.');
    }
    const id = await service().upload(c.id, file);
    await render();
    if (user) modal('Материал загружен', `<p>Сохраните ID, чтобы открыть файл в другой вкладке или передать его модератору.</p>
      <label>ID файла<input readonly value="${escape(id)}"></label>`, save('Открыть файл'), () => fileDialog(id));
  });
}
function lookup() {
  modal('Открыть материал', '<label>ID файла<input autofocus required name="id" placeholder="Идентификатор из окна загрузки"></label>',
    save('Открыть'), form => {
      const id = form.get('id').trim();
      if (!/^[\da-f]{8}(-[\da-f]{4}){3}-[\da-f]{12}$/i.test(id)) throw new Error('Нужен ID файла в формате UUID.');
      return fileDialog(id);
    });
}
let selected;
async function fileDialog(id) {
  const turn = version;
  const f = await service().file(id);
  if (turn !== version) return;
  selected = f;
  let actions = '';
  // Бэкенд разрешает отправку только AcceptedByAuthor и только добавившему файл.
  if (teacher() && f.status === 'AcceptedByAuthor') {
    actions = save('Отправить на модерацию');
  }
  // Отдельная модерация материалов доступна администратору только после публикации курса.
  if (!teacher() && f.status === 'SentForModeration' && (!current || current.status === 'Published')) {
    actions = '<button class="danger" value="reject">Отклонить</button>' + save('Одобрить');
  }
  modal('Материал', `<h3>${escape(f.fileName)}</h3>${badge(f.status)}
    <label>ID файла<input readonly value="${escape(f.id)}"></label>
    ${button('download','Скачать файл','download')}
    ${current?.status === 'Draft' || current?.status === 'Pending' || current?.status === 'Rejected'
      ? '<p>Материалы проходят модерацию вместе с курсом. Отдельная модерация доступна для материалов опубликованного курса.</p>' : ''}`,
    actions, async (_, decision) => {
      if (!actions) return;
      if (teacher()) await service().sendFile(id);
      else await service().moderateFile(id, decision !== 'reject');
      finish('Статус материала обновлён');
    });
}
async function download(f) {
  const url = URL.createObjectURL(await service().download(f.id));
  const link = document.createElement('a');
  link.href = url;
  link.download = f.fileName;
  link.click();
  setTimeout(() => URL.revokeObjectURL(url), 30000);
}
function moderate(c) {
  modal('Решение по курсу', `<h3>${title(c)}</h3>
    <label>Комментарий<textarea name="comment" rows="4" placeholder="Что стоит доработать?"></textarea></label>
    <p>Решение также применяется к материалам на проверке.</p>`,
    '<button class="danger" value="reject">На доработку</button>' + save('Опубликовать'),
    async (form, action) => {
      const accepted = action !== 'reject';
      await service().moderate(c.id, accepted, form.get('comment').trim() || null);
      finish(accepted ? 'Курс опубликован' : 'Курс возвращён на доработку', 'pending');
    });
}
function submitCourse(c) {
  if (!c.title || !c.description) return editor(c);
  modal('Отправить на проверку?', `<p>После отправки курса «${title(c)}» редактирование будет недоступно до решения администратора.</p>`,
    save('Отправить'), async () => {
      await service().send(c.id);
      finish('Курс отправлен на проверку');
    });
}

const actions = {
  eye(b) {
    const field = $('[name=password]');
    const show = field.type === 'password';
    field.type = show ? 'text' : 'password';
    b.innerHTML = icon(show ? 'hide' : 'eye');
    b.setAttribute('aria-label', show ? 'Скрыть пароль' : 'Показать пароль');
  },
  teacher: () => startDemo('Teacher'),
  admin: () => startDemo('Admin'),
  switch: () => startDemo(teacher() ? 'Admin' : 'Teacher'),
  out: signOut,
  close: () => { if (!dialog.querySelector('[aria-busy]')) dialog.close(); },
  back: () => go(tab),
  retry: render,
  create: () => editor(),
  edit: () => editor(current),
  add: () => coauthor(current),
  send: () => submitCourse(current),
  moderate: () => moderate(current),
  reopen: async () => {
    await service().reopen(current.id);
    finish('Курс снова доступен для редактирования');
  },
  upload: () => upload(current),
  lookup,
  file: (_, id) => fileDialog(id),
  download: () => download(selected)
};
function startDemo(role) {
  preview(role);
  resetFilter();
  go(home());
}
document.addEventListener('click', async event => {
  const b = event.target.closest('button[data-action]');
  if (!b || b.disabled) return;
  const [action, id] = b.dataset.action.split('/');
  b.disabled = true;
  try {
    await actions[action](b, id);
  } catch (e) {
    if (dialog.open) dialog.querySelector('.error').textContent = e.message;
    else notify(e.message);
  } finally { b.disabled = false; }
});
render();
