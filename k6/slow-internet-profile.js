import http from 'k6/http';
import { sleep } from 'k6';
export const options = { vus: 5, duration: '5m' };
export default function () {
  const total = 2 * 1024 * 1024; // 2MB demo
  let res = http.post(`${__ENV.BASE_URL}/api/uploads?length=${total}`);
  const up = JSON.parse(res.body);
  const chunk = 256 * 1024;
  let sent = 0;
  while (sent < total) {
    const size = Math.min(chunk, total - sent);
    let tryN = 0;
    while (true) {
      const r = http.patch(`${__ENV.BASE_URL}/api/uploads/${up.uploadId}`, { data: 'x'.repeat(size) }, { headers: { 'Content-Type': 'application/octet-stream' } });
      if (r.status === 200) { sent += size; break; }
      if (++tryN > 3) break;
      sleep(Math.pow(2, tryN) * 0.2);
    }
  }
  http.post(`${__ENV.BASE_URL}/api/uploads/${up.uploadId}/complete?accountId=00000000-0000-0000-0000-000000000001&caption=hello`);
}
