import http from 'k6/http';
import { check, sleep } from 'k6';

export let options = {
  stages: [
    { duration: "30s", target: 500 },
    { duration: "30s", target: 1000 },
    { duration: "30s", target: 2000 },
    { duration: "30s", target: 0 },
  ],
  thresholds: {
    http_req_failed: ["rate<0.02"],
    http_req_duration: ["p(95)<500"],
  },
};

export default function () {

  const url = 'https://localhost:7022/api/Account/1';

  const params = {
    headers: {
      'Authorization': 'Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJuYW1laWQiOiIxIiwiZW1haWwiOiJ0YWhhNTQwNTBAZ21haWwuY29tIiwicm9sZSI6IkN1c3RvbWVyIiwibmJmIjoxNzY2NDg2MzY5LCJleHAiOjE3NjY1NDYzMDksImlhdCI6MTc2NjQ4NjM2OSwiaXNzIjoiR292ZXJubWVudCIsImF1ZCI6IkN1c3RvbWVycyJ9.QgSk2lzOxeGCZmDFtVuOuUY9aXD2uvRjdUL45Tj0lW0'
    }
  };

  const res = http.get(url, params);

  check(res, {
    'status is 200': (r) => r.status === 200,
  });

  sleep(1);
}

