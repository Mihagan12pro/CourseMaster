const sessionKey = 'cm.session';
export let user = JSON.parse(sessionStorage.getItem(sessionKey));
const fileKey = () => 'cm.uploads.' + user.id;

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
    response = await fetch('/api/' + path, { method, headers, body, cache: 'no-store' });
  } catch {
    throw new Error('Нет соединения с сервером фронтенда. Проверьте подключение.');
  }
  if (response.status === 401 && user) {
    logout();
    window.dispatchEvent(new Event('sessionexpired'));
    throw new Error('Сеанс истёк. Войдите снова.');
  }
  if (!response.ok) {
    const errors = {
      400: 'Проверьте заполненные поля.',
      403: 'Недостаточно прав для этого действия.',
      404: 'Запись не найдена.',
      413: 'Файл слишком большой.',
      415: 'Сервер не распознал формат файла.',
      502: 'API недоступен. Проверьте запуск CourseMaster и порт API.'
    };
    if (path === 'auth/login' && [400, 401, 500].includes(response.status)) {
      throw new Error('Не удалось войти. Проверьте логин и пароль или доступность сервера.');
    }
    throw new Error(errors[response.status] || 'Сервер не выполнил запрос (HTTP ' + response.status + ').');
  }
  if (path.endsWith('/download')) return response.blob();
  const text = await response.text();
  if (!text) return;
  try { return JSON.parse(text); } catch { return text; }
}

export async function login(login, password) {
  const jwt = await request('auth/login', 'POST', { login, password });
  let claims;
  try {
    claims = JSON.parse(atob(jwt.split('.')[1].replaceAll('-', '+').replaceAll('_', '/')));
    if (!['Teacher', 'Admin'].includes(claims.role) || !claims.sub) throw new Error();
  } catch {
    throw new Error('Сервер вернул неизвестный формат учётной записи.');
  }
  user = { login, role: claims.role, id: claims.sub, jwt };
  sessionStorage.setItem(sessionKey, JSON.stringify(user));
}

export function preview(role) {
  user = { role, demo: true, login: role === 'Admin' ? 'Мария Орлова' : 'Иван Петров' };
}

// Count в ответах API — длина текущей страницы.
async function list(path, key = 'courses') {
  const result = [];
  const pageSize = 100;
  for (let page = 1; ; page++) {
    const data = await request(path + '?page=' + page + '&pageSize=' + pageSize);
    const rows = data[key];
    if (!Array.isArray(rows)) throw new Error('Не удалось прочитать список.');
    result.push(...rows);
    if (rows.length < pageSize) return result;
  }
}

export const api = {
  courses: tab => list('courses/' + tab),
  course: id => request('courses/' + id + '/card/read'),
  create: () => request('courses/create', 'POST'),
  edit: (id, title, description) => request('courses/' + id + '/card/edit', 'POST', {
    title, desctiption: description // Имя поля в CourseCardAttributesDto
  }),
  send: id => request('courses/' + id + '/card/send', 'POST'),
  reopen: id => request('courses/moderated/' + id + '/reopen', 'POST'),
  decision: id => request('courses/moderated/' + id + '/last'),
  moderate: (id, isAccepted, comment) =>
    request('courses/' + id + '/card/moderate', 'POST', { isAccepted, comment }),
  users: () => list('users/all'), // PaginatedUsersDto также содержит поле Courses
  add: (id, teacher) => request('courses/' + id + '/coauthors/add', 'POST', teacher),
  async upload(id, file) {
    const form = new FormData();
    form.set('file', file);
    const fileId = await request('courses/' + id + '/files/upload', 'POST', form);
    const saved = JSON.parse(sessionStorage.getItem(fileKey()) || '{}');
    saved[fileId] = { course: id, name: file.name };
    sessionStorage.setItem(fileKey(), JSON.stringify(saved));
    return fileId;
  },
  async files(course) {
    const rows = await list(course ? 'courses/' + course + '/files' : 'files/your', 'files');
    const saved = Object.entries(JSON.parse(sessionStorage.getItem(fileKey()) || '{}'));

    return rows.map(row => {
      // Новые ответы API могут содержать ID файла напрямую (id/fileId).
      // В старом контракте поле id содержало CourseId; тогда используем
      // сохранённый при загрузке ID файла, если сопоставление однозначно.
      const savedMatches = saved.filter(([, item]) =>
        item.course === (row.courseId ?? row.course ?? row.id) &&
        item.name === row.fileName
      );
      const legacyCourseId = row.courseId ?? row.course ??
        ((course && row.id === course) || savedMatches.length ? row.id : null);
      const uniqueMatch = savedMatches.length === 1;

      const fileId = row.fileId ??
        (legacyCourseId && row.id === legacyCourseId
          ? (uniqueMatch ? savedMatches[0][0] : null)
          : row.id);

      return { ...row, course: legacyCourseId ?? course ?? null, id: fileId };
    });
  },
  file: id => request('files/' + id),
  download: id => request('files/' + id + '/download'),
  sendFile: id => request('files/' + id + '/send'),
  moderateFile: (id, accept) => request('files/' + id + '/moderate', 'PATCH', accept)
};
