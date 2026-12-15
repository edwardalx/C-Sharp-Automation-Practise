# Progress report: Restful-Booker Platform API tests

Date: 2026-12-15. Stage: **scaffold complete, first test slice running; most coverage still to build.**

## 1. Where we are against the skill's phases

| Phase | Status | Evidence |
|---|---|---|
| 1 Explore | Done for rooms and auth, partial for bookings | [api-notes.md](api-notes.md): OpenAPI fetched, endpoints listed, manual probes |
| 2 Plan (TESTING.md) | **Not started** | Risks and scope below are a draft to become TESTING.md |
| 3 Build suite | In progress (scaffold plus 7 tests) | See sections 2 and 3 |
| 4 Find defects | Started, 3 findings | Section 5 |
| 5 CI and README | README done; **CI pipeline not started** | |
| 6 Panel notes | Not started | |

## 2. What is implemented

- Project `RestfulBooker.Tests` (net10.0, NUnit 4.6.1, `Microsoft.NET.Test.Sdk`, NUnit analyzers), warnings as errors, nullable on, analyzers on.
- `Config/TestSettings`: `appsettings.json` plus `RBP_` environment variables, validated base URL. No secrets committed.
- `Clients/`: `ApiClientBase`, `AuthClient`, `RoomClient`. Return `HttpResponseMessage`; no assertions inside.
- `Models/`: `Room`, `RoomList`, `LoginRequest`. `Builders/RoomBuilder` (valid by default, unique name).
- `Tests/ApiTestBase`: one `HttpClient`, admin login once per fixture, `Track()` plus teardown cleanup, `RequireAdmin()` skips with a message when credentials are absent.
- `.editorconfig`: CA1707 off on purpose so test names read as behaviour (`Method_Condition_Expected`).

## 3. Test cases

Latest run: no credentials 4 passed, 3 skipped. With admin credentials 6 passed, 1 ignored (known defect). Eight consecutive runs after the fixes in section 4: seven passed, one failed once and could not be reproduced (section 5, item 3).

| Test | Level | Needs admin | State |
|---|---|---|---|
| `GetAllRooms_Returns200Json_WithWellFormedRooms` | Read | No | Passing |
| `GetRoomById_ForAListedRoom_ReturnsTheSameRoomAsTheList` | Read | No | Passing |
| `GetRoomById_ForUnknownId_Returns404` | Read | No | Ignored: BUG-1 (500 observed) |
| `Login_WithInvalidCredentials_Returns403_AndNoToken` | Auth | No | Passing |
| `Login_WithValidCredentials_ReturnsAToken_ThatValidates` | Auth | Yes | Passing with credentials |
| `CreateRoom_WithoutToken_IsRejected_AndRoomIsNotCreated` | Auth, side effect | No | Passing |
| `CreateRoom_AsAdmin_ThenGetById_ReturnsWhatWasSent` | CRUD, read-back | Yes | Passing with credentials |

Note the login test name says "ReturnsAToken" but it only checks that the token validates; rename or strengthen.

## 4. Problems found in our own harness (fixed)

1. **Cookie jar leak.** The default `HttpClient` stored the admin cookie and sent it on "no token" calls, so an unauthenticated create returned 201 and left a room behind. Fixed with `UseCookies = false`. Lesson: a passing auth test is meaningless if the client carries state. This is a good panel example.
2. **`"roomid": null` on create** produced 400 before auth was checked. Fixed by ignoring nulls when serialising.
3. **Trailing slash.** `/api/room/` answers 308; `/api/room` works. Routes updated.
4. I deleted the one stray room (id 5) that bug 1 left on the shared site. Seeded rooms 1 to 3 untouched.

## 5. Observed API behaviour and defect candidates (verify before reporting)

1. **BUG-1, unknown room id returns 500, expected 404.** `GET /api/room/999999` returned 500 on 2026-12-15. Test written and ignored. Decision needed: assert the spec'd behaviour (current), or characterise.
2. **Spec drift.** OpenAPI says login returns a `Token` body; the real response is 200 with an empty body and the token in `Set-Cookie`. Spec lists only 200 for every operation. Candidate for the contract-drift demonstration.
3. **One unexplained failure.** `CreateRoom_AsAdmin_ThenGetById...` failed once on the first run after the cookie fix and passed seven times since. The message was not captured. Suspects: the leftover room from bug 4.1 on the shared site, or the list-then-`Single` lookup. Treat as open; do not call the suite stable yet. Next step: rerun in a loop and log the response body on failure.
4. `GET /api/booking/unavailable` without parameters returns 400 (likely fine, confirm the required parameters).

## 6. Draft risk ranking (becomes TESTING.md)

1. Auth and authorisation on write endpoints (rooms, bookings): unauthenticated or other-role writes must be rejected and have no effect.
2. Booking integrity: overlapping dates, check-out before check-in, double booking the same room.
3. Input validation: missing, wrong type, boundary, oversized, Unicode; expect 4xx not 5xx.
4. Error handling consistency (BUG-1 pattern, status codes, error body shape).
5. Contract fidelity against OpenAPI.

## 7. Next steps (priority order)

1. Decide BUG-1 policy; capture and fix item 5.3 (flake) before adding more tests.
2. Room CRUD: update (PUT), delete then GET, delete twice, PUT without token, validation table (`[TestCase]`).
3. Booking client, model and builder; create, read-back, update, delete; date validation; overlap; admin vs public views.
4. Contract check against the three OpenAPI documents; one deliberate drift caught.
5. `DEFECTS.md`, `TESTING.md`, CI YAML (build, test with TRX, secrets from the pipeline store), `PANEL-NOTES.md`, `DECISIONS.md`.
6. Commit in small steps; nothing has been committed yet.

## 8. Assumptions, risks and open questions

- Assumption: the published admin credentials on the site are intended for practice. They are read from environment variables only. Confirm the site's terms of use (listed as unverified in the practice guide).
- Shared public data: other people use this instance; the site may reset or change. Tests assert only on their own records. The 500 on unknown id and the empty login body are observations from one day and may change.
- No Betfred data or code is involved. No regulated-domain content (safer gambling, AML) applies; bridge to bets and wallets verbally only.
- AI use: scaffolded by Claude Code; everything marked "observed" was run against the live site. Edward still needs to read and be able to explain each file before using this for rehearsal.
