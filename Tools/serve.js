// Máy chủ tĩnh nhỏ để chơi bản WebGL tại máy.
// Dùng: node Tools/serve.js [thư mục] [cổng]
const http = require('http');
const fs = require('fs');
const path = require('path');

const root = path.resolve(process.argv[2] || path.join(__dirname, '..', 'BuildWebGL'));
const port = parseInt(process.argv[3] || '8000', 10);

const types = {
  '.html': 'text/html; charset=utf-8',
  '.js': 'application/javascript; charset=utf-8',
  '.mjs': 'application/javascript; charset=utf-8',
  '.wasm': 'application/wasm',
  '.data': 'application/octet-stream',
  '.unityweb': 'application/octet-stream',
  '.css': 'text/css; charset=utf-8',
  '.png': 'image/png',
  '.jpg': 'image/jpeg',
  '.svg': 'image/svg+xml',
  '.ico': 'image/x-icon',
  '.json': 'application/json; charset=utf-8'
};

if (!fs.existsSync(path.join(root, 'index.html'))) {
  console.error('Không tìm thấy bản build WebGL trong: ' + root);
  console.error('Hãy mở dự án bằng Unity và chọn menu Nông Trại > Build WebGL.');
  process.exit(1);
}

const server = http.createServer((req, res) => {
  let p = decodeURIComponent(req.url.split('?')[0]);
  if (p === '/') p = '/index.html';
  const file = path.join(root, p);
  if (!file.startsWith(root) || !fs.existsSync(file) || fs.statSync(file).isDirectory()) {
    res.writeHead(404, { 'Content-Type': 'text/plain; charset=utf-8' });
    res.end('Không tìm thấy: ' + p);
    return;
  }
  res.writeHead(200, {
    'Content-Type': types[path.extname(file).toLowerCase()] || 'application/octet-stream',
    'Cache-Control': 'no-store',
    'Cross-Origin-Opener-Policy': 'same-origin',
    'Cross-Origin-Embedder-Policy': 'require-corp'
  });
  fs.createReadStream(file).pipe(res);
});

server.on('error', err => {
  if (err.code === 'EADDRINUSE') {
    console.error('Cổng ' + port + ' đang được dùng. Hãy đóng chương trình khác hoặc chọn cổng khác.');
  } else {
    console.error(err);
  }
  process.exit(1);
});

server.listen(port, '127.0.0.1', () => {
  console.log('Nông Trại Nắng Mai đang chạy tại http://127.0.0.1:' + port + '/');
  console.log('Nhấn Ctrl+C để dừng.');
});
