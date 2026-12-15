# API notes: Restful-Booker Platform

Source: OpenAPI docs fetched 2026-12-15 from `/api/{room,booking,auth}/v3/api-docs` plus a few manual calls.
Base URL `https://automationintesting.online`. Swagger UIs: `/api/room/swagger-ui/index.html` (and `booking`, `auth`).
The spec documents only `200` responses for every operation, so error behaviour has to be characterised by hand.

| Area | Method and route | Auth | Notes |
|---|---|---|---|
| Room | GET `/api/room` | none | Seeded rooms 1 to 3 (101, 102, 103) |
| Room | GET `/api/room/{id}` | none | Unknown id gave **500** (BUG-1) |
| Room | POST `/api/room` | token cookie | Trailing slash `/api/room/` answers 308 redirect; use no slash |
| Room | PUT `/api/room/{id}` | token cookie | Not yet tested |
| Room | DELETE `/api/room/{id}` | token cookie | Returned 202 on a real delete |
| Booking | GET `/api/booking?roomid=` | token cookie | No token: 403 |
| Booking | POST `/api/booking` | none (expected) | Not yet tested |
| Booking | GET/PUT/DELETE `/api/booking/{id}` | token cookie (expected) | Not yet tested |
| Booking | GET `/api/booking/summary?roomid=` | none | 200, dates only |
| Booking | GET `/api/booking/unavailable` | unknown | 400 without params |
| Auth | POST `/api/auth/login` | none | Body `{username,password}`. 200 with **empty body**; token only in `Set-Cookie: token=` |
| Auth | POST `/api/auth/validate` | none | Body `{token}`; 200 for a valid token |
| Auth | POST `/api/auth/logout` | none | Not yet tested |

Models: `Room{roomid,roomName,type,accessible,image,description,features[],roomPrice}`,
`Booking{bookingid,roomid,firstname,lastname,depositpaid,email,phone,bookingdates{checkin,checkout}}`.
