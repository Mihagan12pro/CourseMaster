const sessionKey = 'cm.session';

function readSession() {
  try {
    const value = JSON.parse(sessionStorage.getItem(sessionKey));
    return value && value.jwt && value.id ? value : null;
  } catch {
    sessionStorage.removeItem(sessionKey);
    return null;
  }
}

export let user = readSession();

export function logout() {
  sessionStorage.removeItem(sessionKey);
  user = null;
}

async function request(path, method = 'GET', data) {
  const headers = {};
  if (user?.jwt) headers.Authorization = 'Bearer ' + user.jwt;

  let body = data;
  if (data !== undefined && !(data instanceof FormData)) {
    headers['Content-Type'] = 'application/json';
    body = JSON.stringify(data);
  }

  let response;
  try {
    response = await fetch('/api/' + path, {
      method, headers, body, cache: 'no-store'
    });
  } catch {
    throw new Error('Нет соединения с API CourseMaster. Проверьте запуск сервера и адрес прокси.');
  }

  if (response.status === 401 && user) {
    logout();
    window.dispatchEvent(new Event('sessionexpired'));
    throw new Error('Сеанс истёк. Войдите снова.');
  }

  if (!response.ok) {
    let serverMessage = '';
    try {
      const payload = await response.clone().json();
      serverMessage = payload.detail || payload.title ||
        (payload.errors && Object.values(payload.errors).flat().join(' ')) || '';
    } catch {
      try { serverMessage = (await response.clone().text()).trim(); } catch {}
    }

    const errors = {
      400: 'Сервер отклонил запрос. Проверьте введённые данные.',
      403: 'Недостаточно прав для этого действия.',
      404: 'Запрашиваемая запись не найдена.',
      413: 'Файл слишком большой.',
      415: 'Сервер не распознал формат файла.',
      502: 'API недоступен. Проверьте запуск CourseMaster и настройки прокси.'
    };

    if (path === 'auth/login' && [400, 401, 500].includes(response.status)) {
      throw new Error(serverMessage || 'Не удалось войти. Проверьте логин и пароль.');
    }

    throw new Error(serverMessage || errors[response.status] ||
      `Сервер не выполнил запрос (HTTP ${response.status}).`);
  }

  if (path.endsWith('/download')) return response.blob();
  const text = await response.text();
  if (!text) return undefined;
  try { return JSON.parse(text); } catch { return text; }
}

export async function login(login, password) {
  const jwt = await request('auth/login', 'POST', { login, password });
  let claims;
  try {
    const payload = jwt.split('.')[1].replaceAll('-', '+').replaceAll('_', '/');
    claims = JSON.parse(atob(payload.padEnd(Math.ceil(payload.length / 4) * 4, '=')));
    if (!['Teacher', 'Admin'].includes(claims.role) || !claims.sub) throw new Error();
  } catch {
    throw new Error('Сервер вернул токен с неизвестным форматом учётной записи.');
  }

  user = { login, role: claims.role, id: claims.sub, jwt };
  sessionStorage.setItem(sessionKey, JSON.stringify(user));
}

export function preview(role) {
  user = {
    role, demo: true,
    login: role === 'Admin' ? 'Мария Орлова' : 'Иван Петров'
  };
}

// API возвращает пагинированные DTO: Courses или Files содержат строки текущей страницы.
// Count в текущей реализации бэкенда также равен количеству строк на странице,
// поэтому окончание списка определяем по фактическому размеру страницы.
async function list(path, key) {
  const result = [];
  const pageSize = 100;

  for (let page = 1; ; page++) {
    const data = await request(`${path}?page=${page}&pageSize=${pageSize}`);
    const rows = data?.[key];

    if (!Array.isArray(rows)) {
      throw new Error(`Некорректный ответ API: ожидался список ${key}.`);
    }

    result.push(...rows);
    if (rows.length < pageSize) return result;
  }
}

export const api = {
  courses: tab => list('courses/' + tab, 'courses'),
  course: id => request(`courses/${id}/card/read`),
  create: () => request('courses/create', 'POST'),

  edit: (id, title, description) => request(
    `courses/${id}/card/edit`, 'POST',
    { title, desctiption: description }
  ),

  send: id => request(`courses/${id}/card/send`, 'POST'),
  reopen: id => request(`courses/moderated/${id}/reopen`, 'POST'),
  decision: id => request(`courses/moderated/${id}/last`),

  moderate: (id, isAccepted, comment) => request(
    `courses/${id}/card/moderate`, 'POST', { isAccepted, comment }
  ),

  users: () => list('users/all', 'courses'),
  add: (id, teacherId) => request(
    `courses/${id}/coauthors/add`, 'POST', teacherId
  ),

  async upload(id, file) {
    const form = new FormData();
    form.set('file', file);
    return request(`courses/${id}/files/upload`, 'POST', form);
  },

  // GetFileDto содержит собственный Id файла, FileName и Status.
  // Идентификатор не нужно восстанавливать по локальным данным браузера.
  files: courseId => list(
    courseId ? `courses/${courseId}/files` : 'files/your',
    'files'
  ),

  file: id => request(`files/${id}`),
  download: id => request(`files/${id}/download`),
  sendFile: id => request(`files/${id}/send`),
  moderateFile: (id, accepted) => request(
    `files/${id}/moderate`, 'PATCH', accepted
  )
};
