// Данные живут только до перезагрузки страницы. Две роли работают с одним набором.
const courses = [
  ['Анализ данных на Python', 'Очистка данных в pandas, исследование выборок и наглядные графики для отчётов.', 'Published'],
  ['Основы веб-дизайна', 'Композиция, работа с цветом и типографикой. Создание первого макета в Figma.', 'Draft'],
  ['Базы данных и SQL', 'От проектирования таблиц до сложных запросов и оконных функций в PostgreSQL.', 'Pending'],
  ['Линейная алгебра', 'Векторы, матрицы и их применение в задачах компьютерной графики.', 'Rejected'],
  ['Компьютерные сети', 'Как устроены локальные сети, адресация и маршрутизация пакетов.', 'Published'],
  ['Алгоритмы и структуры данных', 'Сортировки, деревья и графы. Оценка сложности алгоритмов на практике.', 'Draft']
].map(([title, description, status], index) => ({
  id: String(index + 1), title, description, status, authors: new Set(),
  decision: {
    dateTime: new Date().toISOString(), isAccepted: status === 'Published',
    comment: status === 'Rejected' ? 'Добавьте примеры задач и критерии оценки.' : ''
  }
}));
const files = [
  { course: '1', status: 'AcceptedByAdmin', fileName: 'Программа курса.txt' },
  { course: '3', status: 'SentForModeration', fileName: 'План занятий.txt' }
].map(f => ({ ...f, id: crypto.randomUUID(), blob: new Blob([f.fileName + '\nДемонстрационный материал CourseMaster.'], { type: 'text/plain' }) }));
const course = id => courses.find(c => c.id === id);
const file = id => {
  const found = files.find(f => f.id === id);
  if (!found) throw new Error('В деморежиме файла с таким ID нет.');
  return found;
};
function transition(id, status, from, to) {
  course(id).status = status;
  for (const f of files) if (f.course === id && f.status === from) f.status = to;
}
export const demo = {
  courses: tab => courses.filter(c => tab === 'your' || c.status === (tab === 'pending' ? 'Pending' : 'Published')),
  course,
  create() {
    const id = crypto.randomUUID();
    courses.unshift({ id, status: 'Draft', authors: new Set() });
    return id;
  },
  edit: (id, title, description) => Object.assign(course(id), { title, description }),
  send: id => transition(id, 'Pending', 'AcceptedByAuthor', 'SentForModeration'),
  reopen: id => transition(id, 'Draft', 'RejectedByAdmin', 'AcceptedByAuthor'),
  decision: id => course(id).decision,
  moderate(id, isAccepted, comment) {
    course(id).decision = { isAccepted, comment, dateTime: new Date().toISOString() };
    transition(id, isAccepted ? 'Published' : 'Rejected', 'SentForModeration',
      isAccepted ? 'AcceptedByAdmin' : 'RejectedByAdmin');
  },
  users: () => ['Елена Соколова', 'Никита Волков', 'Анна Смирнова'].map(login => ({ login, id: login, role: 'Teacher' })),
  add(id, teacher) {
    if (course(id).authors.has(teacher)) throw new Error('Этот преподаватель уже добавлен.');
    course(id).authors.add(teacher);
  },
  files: id => files.filter(f => !id || f.course === id),
  file,
  upload(course, blob) {
    const id = crypto.randomUUID();
    files.push({ id, course, blob, fileName: blob.name, status: 'AcceptedByAuthor' });
    return id;
  },
  download: id => file(id).blob,
  sendFile: id => { file(id).status = 'SentForModeration'; },
  moderateFile: (id, accept) => { file(id).status = accept ? 'AcceptedByAdmin' : 'RejectedByAdmin'; }
};
