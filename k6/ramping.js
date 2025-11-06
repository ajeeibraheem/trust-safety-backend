import http from 'k6/http';
import { sleep } from 'k6';
export const options = {
  stages: [
    { duration: '2m', target: 50 },
    { duration: '3m', target: 100 },
    { duration: '2m', target: 150 },
    { duration: '2m', target: 0 },
  ],
  thresholds: { http_req_duration: ['p(95)<50'] },
};
export default function () {
  http.get(`${__ENV.BASE_URL}/api/posts?limit=20`);
  sleep(0.3);
}
