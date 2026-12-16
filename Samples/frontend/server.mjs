// Локальный сервер фронтенда. Все запросы к API остаются на этом компьютере.
import http from 'node:http';
import { readFile } from 'node:fs/promises';

const port = Number(process.env.PORT || 5173);
const apiPort = Number(process.env.API_PORT || 5192);
const types = { html: 'text/html', css: 'text/css', js: 'text/javascript', svg: 'image/svg+xml' };

function proxy(req, res) {
  const headers = {};
  for (const name of ['authorization', 'content-type', 'content-length', 'accept']) {
    if (req.headers[name]) headers[name] = req.headers[name];
  }
  const upstream = http.request({
    hostname: '127.0.0.1', port: apiPort, method: req.method, path: req.url, headers
  }, response => {
    res.writeHead(response.statusCode, {
      'Content-Type': response.headers['content-type'] || 'application/octet-stream',
      'Content-Disposition': 'attachment'
    });
    response.on('error', () => res.destroy());
    response.pipe(res);
  });
  upstream.setTimeout(90000, () => upstream.destroy());
  upstream.on('error', () => {
    if (!res.headersSent) res.writeHead(502).end();
    else res.destroy();
  });
  res.on('close', () => upstream.destroy());
  req.pipe(upstream);
}

http.createServer(async (req, res) => {
  res.setHeader('Cache-Control', 'no-store');
  res.setHeader('X-Content-Type-Options', 'nosniff');
  res.setHeader('Content-Security-Policy', "default-src 'self'; frame-ancestors 'none'; base-uri 'none'; object-src 'none'; form-action 'self'");
  if (!['127.0.0.1:' + port, 'localhost:' + port].includes(req.headers.host)) {
    return res.writeHead(403).end();
  }
  if (req.url.startsWith('/api/')) {
    if (req.headers.origin && req.headers.origin !== 'http://' + req.headers.host) {
      return res.writeHead(403).end();
    }
    return proxy(req, res);
  }
  const path = req.url.split('?')[0];
  const file = path === '/' ? 'index.html' : path.slice(1);
  if (!/^[\w-]+\.(html|css|js|svg)$/.test(file)) return res.writeHead(404).end();
  try {
    const data = await readFile(new URL('./public/' + file, import.meta.url));
    res.writeHead(200, { 'Content-Type': types[file.split('.')[1]] + '; charset=utf-8' }).end(data);
  } catch {
    res.writeHead(404).end();
  }
}).listen(port, '127.0.0.1', () => {
  console.log('CourseMaster   http://127.0.0.1:' + port);
  console.log('Локальный API  http://127.0.0.1:' + apiPort);
});
