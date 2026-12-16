const icons = {
  book: 'M12 6Q7 3 2 5v14q5-2 10 1 5-3 10-1V5q-5-2-10 1v14',
  grid: 'M3 3h7v7H3z M14 3h7v7h-7z M3 14h7v7H3z M14 14h7v7h-7z',
  folder: 'M3 5h7l2 3h9v12H3z',
  user: 'M5 21v-2a7 5 0 0 1 14 0v2M16 7a4 4 0 1 1-8 0 4 4 0 1 1 8 0',
  lock: 'M5 10h14v11H5zM8 10V7a4 4 0 0 1 8 0v3M12 14v3',
  eye: 'M2 12Q12-4 22 12 12 28 2 12ZM15 12a3 3 0 1 1-6 0 3 3 0 1 1 6 0',
  hide: 'M3 3l18 18M2 12q2-4 5-5m3-2q7-2 12 7l-3 4m-3 2q-8 4-14-6',
  exit: 'M10 4H4v16h6M9 12h12m-5-5 5 5-5 5',
  next: 'M4 12h16m-6-6 6 6-6 6',
  back: 'M20 12H4m6-6-6 6 6 6',
  plus: 'M5 12h14M12 5v14',
  search: 'M17 10a7 7 0 1 1-14 0 7 7 0 1 1 14 0M15 15l6 6',
  close: 'M5 5l14 14M5 19 19 5',
  edit: 'M4 16 17 3l4 4-13 13-5 1zM14 6l4 4',
  upload: 'M12 16V3L7 8M12 3l5 5M4 16v5h16v-5',
  download: 'M12 3v13l5-5M12 16l-5-5M4 16v5h16v-5',
  check: 'M4 13l5 5L20 6',
  file: 'M5 3h9l5 5v13H5zM14 3v6h5M9 13h6m-6 4h4',
  swap: 'M3 8h17l-4-4M21 16H4l4 4'
};

export const icon = name => `<svg class="icon" aria-hidden="true" viewBox="0 0 24 24" fill="none" stroke="currentColor"
  stroke-width="1.85" stroke-linecap="round" stroke-linejoin="round"><path d="${icons[name]}"/></svg>`;

// Геометрические обложки с постоянным рисунком для каждого курса.
const repeat = (n, draw) => Array.from({ length: n }, (_, i) => draw(i)).join('');
const covers = [
  ['#c5eadd','#116550','#92cabb',repeat(9, i => `<ellipse cx="288" cy="68" rx="98" ry="36" transform="rotate(${i * 13 - 84} 288 68)"/>`)],
  ['#ffe2c9','#ad4123','#ffad7c',repeat(8, i => `<rect x="225" y="-2" width="128" height="128" rx="30" transform="rotate(${i * 10} 289 62)"/>`)],
  ['#dfdeff','#5341a3','#b2abf8',repeat(10, i => `<ellipse cx="285" cy="${i * 13 + 8}" rx="76" ry="31" transform="rotate(-20 285 65)"/>`)],
  ['#f9dbe5','#a43158','#f2a4be', repeat(10, i => `<path d="M170 125L${240+i*14} -20 397 128Z"/>`)],
  ['#dae9ff','#2c55a0','#93bff7',repeat(10, i => `<circle cx="${230+12*i}" cy="68" r="52"/>`)],
  ['#f6edb8','#816208','#eed473',repeat(10, i => `<rect x="${185+13*i}" y="7" width="91" height="111" rx="6" transform="rotate(32 288 66)"/>`)]
];
export function cover(id) {
  const hash = [...id].reduce((sum, c) => sum + c.charCodeAt(0), -1);
  const [base, stroke, color, shape] = covers[hash % covers.length];
  return `<svg class="cover" aria-hidden="true" viewBox="0 0 380 132" preserveAspectRatio="xMidYMid slice">
    <rect width="380" height="132" fill="${base}"/>
    <circle cx="127" cy="151" r="77" fill="${color}"/>
    <circle cx="167" cy="48" r="7" fill="${stroke}"/>
    <g fill="none" stroke="${stroke}" stroke-width="1.6">${shape}</g></svg>`;
}
