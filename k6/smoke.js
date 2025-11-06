import http from 'k6/http';
import { sleep, check } from 'k6';
export const options = { vus: 2, duration: '2m' };
export default function () {
  const res = http.get(`${__ENV.BASE_URL}/api/posts?limit=20`);
  check(res, { 'status 200': (r) => r.status === 200 });
  sleep(1);
}
