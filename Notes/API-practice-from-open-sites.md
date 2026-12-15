# API practice from open test websites (network tab to typed C# tests)

Companion to `API-test-takehome-guide.md` (what good looks like, take-home checklist) and `Engineer-in-Test-prep-pack.md` (exercises, panel and interview prep). This file does not repeat them. It covers one thing: **discovering an API yourself from the browser, then testing it in plain C# with NUnit and `HttpClient`.** The working example in `prep/sample/` (BookerApiTests, with a local StubBooker) is the model to copy.

**Verification status:** I could not reach any of these sites from the cloud sandbox (blocked by network policy), so everything below about endpoints, payloads and behaviour is from general knowledge and **unverified**. Treat each "expected" line as a hypothesis to confirm in your own DevTools. Sites change or disappear; check each is still up before you plan around it.

## 1. Ground rules (apply to every site)

- Only use sites that exist for testing practice. Never aim this at a real betting, banking or retail site. You do not own it, and it breaches terms and likely the AI/IT acceptable use policy.
- No real credentials or personal data. Register throwaway accounts with fake details, and a password you use nowhere else.
- Shared public data: other people hit the same instance. Create your own records, assert only on them, clean up, and never assert on global counts or ordering.
- Be polite: no load or fuzz floods, no parallel hammering. A handful of requests per test is plenty.
- Some of these are demo backends that reset or sleep (free hosting). Expect slow first calls and occasional 5xx; that is a good reason to practise timeouts and sensible retries.
- Keep it separate from Betfred work: do it on a personal machine or approved setup, and put no Betfred data, code or details in the practice repo.

## 2. Recommended sites (pick two or three)

My ranking for this purpose: **1 Restful-Booker Platform, 2 Automation Exercise, 3 Conduit (RealWorld), 4 DemoQA Book Store.** Petstore is a fallback for reading an OpenAPI spec.

### A. Restful-Booker Platform (best match for CRUD, and matches `sample/`)
- URL (unverified): `https://automationintesting.online` (the "Platform" version, a hotel booking UI with rooms, bookings, messages and an admin area). The older API-only Restful-Booker at `restful-booker.herokuapp.com` has public documentation and is what `prep/sample/` is modelled on.
- Offers: public UI plus an admin login. Rooms, bookings, branding, messages. A fuller domain than a pet list.
- Finding endpoints: open DevTools (F12), Network tab, tick **Fetch/XHR**, tick **Preserve log**, load the page. Book a room in the UI, then log in to the admin area and create, edit and delete a room. Each action shows a call under `/api/...` (expected, unverified: `/api/booking`, `/api/room`, `/api/auth/login`).
- Auth (expected): POST credentials to a login endpoint, receive a token, sent back as a cookie or header. The old API-only version uses `POST /auth` returning a token, sent as `Cookie: token=...`. Confirm which one this site uses.
- Risks: shared database, admin credentials are published on the site (use only those, as they are meant for testing). Data may reset periodically.
- Checklist:
  - [ ] Capture login, create, read, update, delete for one resource
  - [ ] Typed client plus models plus builder
  - [ ] Happy-path CRUD with read-back verification
  - [ ] Negative: missing/invalid fields, bad dates, wrong types, unknown id (expect 4xx, not 500)
  - [ ] Boundary: field lengths, date ranges, check-out before check-in
  - [ ] Auth: no token, bad token, expired/invalid token on admin endpoints
  - [ ] Note any 500s or odd status codes as defects, in a `DEFECTS.md`

### B. Automation Exercise (documents its own API, good for form-style and auth practice)
- URL (unverified): `https://automationexercise.com`, with an API list page (expected at `/api_list`) describing about 14 endpoints: products list, brands, search product, verify/create/update/delete account, get user detail by email.
- Offers: a published API list, so you can check what you discover against the documentation. Useful for spotting where docs and behaviour disagree.
- Finding endpoints: the website itself is mostly server-rendered, so the Network tab will show page loads (Doc filter) rather than lots of JSON. Practise both: read the **Doc** and **Fetch/XHR** filters, then use the API list as the contract and compare with what you observe.
- Auth (expected): no token. Account actions pass `email` and `password` as **form fields** (`application/x-www-form-urlencoded` or multipart), which is a good contrast to JSON APIs.
- Quirk worth knowing (unverified, check): the API reportedly returns HTTP 200 with the "real" status code inside the JSON body. Whether true or not, the exercise is: assert on both transport status and the body, and write down that this is a design smell.
- Risks: shared accounts keyed by email; use unique, throwaway emails (for example `test+{guid}@example.com`). Do not register real addresses. Possible rate limiting or ad/consent popups in the UI.
- Checklist:
  - [ ] Read the API list and mark each endpoint as docs-only, observed, or both
  - [ ] Client method per endpoint, using `FormUrlEncodedContent`
  - [ ] Create account, verify login, update, get by email, delete (full lifecycle, with teardown)
  - [ ] Negative: wrong password, duplicate email, missing parameter, wrong HTTP method (the docs list some deliberate wrong-method cases)
  - [ ] Compare status in body vs status on the wire and record the finding

### C. Conduit / RealWorld demo (best for JWT auth and a realistic REST API)
- URL (unverified, hosting has changed over time): search for "RealWorld demo app Conduit". The spec is at `realworld-docs` on GitHub, and the typical API root is `/api` with `/users`, `/user`, `/articles`, `/profiles`, `/tags`.
- Offers: a standard, documented spec with many implementations. Articles, comments, favourites, follows. Good for pagination and filtering (`?limit=`, `?offset=`, `?tag=`).
- Finding endpoints: register in the UI with a throwaway account, then watch Fetch/XHR while you create, edit and delete an article. Look at the `Authorization` header (spec: `Token <jwt>`; some implementations use `Bearer`).
- Auth: JWT from `POST /users/login` or `POST /users`. Good practice for a token-handling base class, expired/invalid token tests and ownership tests (can user B edit user A's article? expect 403).
- Risks: the public instance may be down or reset; you may need to run one of the open-source implementations locally instead, which is also a legitimate and safer practice setup. Shared tags/articles feed.
- Checklist:
  - [ ] Register and login helper that returns a token
  - [ ] Article CRUD with `slug` as the identifier (slug changes when the title changes: a good trap)
  - [ ] Auth: no token, malformed token, other user's token (IDOR)
  - [ ] Pagination boundaries: `limit=0`, negative, very large; `offset` past the end
  - [ ] Validation: empty title/body, very long title, duplicate title

### D. DemoQA Book Store (small, with Swagger, good for token auth and negative paths)
- URL (unverified): `https://demoqa.com/books`, with an API documented via Swagger (expected at `/swagger`). Endpoints expected under `/Account/v1/...` and `/BookStore/v1/...`.
- Offers: user creation and token generation, then adding and removing books for that user. Because there is a Swagger spec you can cross-check discovery against it.
- Finding endpoints: Network tab while logging in and adding a book to your collection.
- Auth (expected): `POST /Account/v1/GenerateToken`, `POST /Account/v1/Authorized`, bearer token for `POST /BookStore/v1/Books`.
- Risks: the site has had reliability, ad and bot-protection problems, and the password rules are strict. Use a throwaway user; delete it at teardown.
- Checklist:
  - [ ] Create user, generate token, authorise
  - [ ] Add a book, read the user's collection, remove it, confirm gone
  - [ ] Negative: weak password, duplicate username, bad ISBN, no token
  - [ ] Idempotency: add the same book twice (what does it return?)

### Fallback: Swagger Petstore
`https://petstore.swagger.io` (unverified). Useful only for reading an OpenAPI spec and generating a typed client (NSwag or `dotnet-openapi`). It is a shared, loosely governed demo with known odd behaviour, so do not draw conclusions about "good API design" from it.

## 3. Step-by-step workflow (any site)

1. **Set up capture (5 min).** Chrome or Edge, F12, Network tab. Tick **Preserve log**, **Disable cache**, filter **Fetch/XHR**. Clear the log before each action so each request maps to one user action.
2. **Drive the UI and record.** One user journey at a time: register, login, create, edit, delete. Write the action next to each request in a scratch table: action, method, URL, auth, request body, status, response body.
3. **Inspect each request.** Headers (content type, auth), Payload, Response, Timing. Note anything that is generated client-side (ids, timestamps) and any CSRF or anti-bot token.
4. **Copy as cURL.** Right-click the request, **Copy as cURL (bash)**. Paste into a terminal to prove it replays outside the browser. **Strip cookies and tokens before saving it anywhere**, and never commit them. Then look for what is required and what is optional by removing headers one at a time.
5. **Write a `.http` file** (VS Code REST Client or Rider) with the requests using variables for the base URL and token. This is your exploration record and a README exhibit.
6. **Translate to a typed client.** One method per endpoint returning a typed result. Follow `prep/sample/BookerApiTests/Clients/BookerClient.cs`: `HttpClient` injected, base URL from config, JSON via `System.Text.Json`, no assertions inside the client.
7. **Models and builders.** Records or classes for request/response; a builder with sensible defaults and unique data (`Guid`) so tests do not collide on a shared site.
8. **Tests, in this order.** (a) Happy-path CRUD with read-back. (b) Negative and validation via `[TestCase]` tables. (c) Boundaries. (d) Auth: none, invalid, wrong user. (e) Repeat calls and idempotency. (f) Contract: assert the response shape, not only the status.
9. **Isolation and cleanup.** Each test creates its own data and removes it in `[TearDown]` or a fixture. Assert only on your own records. No `Thread.Sleep`; poll with a timeout if you must wait.
10. **Record findings.** Anything surprising (500 on bad input, 200 with an error body, leaking fields) goes in `DEFECTS.md` with steps, expected and actual. A good defect report is itself assessable.
11. **README of decisions.** Scope, what you tested and did not, why plain `HttpClient` vs RestSharp, how to run, config and secrets approach, known flakiness caused by the shared host, what you would do next. Keep it to a page. Use the headings in the take-home guide.
12. **Time-box and rehearse.** Do one site in about 3 hours as if it were the real take-home, then spend 15 minutes explaining your choices aloud as if to the panel (see section 3 of the prep pack).

## 4. Config and secrets

- Base URL, usernames and passwords come from environment variables or user-secrets, with a clear failure message if absent (see `Config/TestSettings.cs` in the sample). Even though these are public test credentials, practise the habit.
- Never commit copied cURL commands that include real cookies or tokens.

## 5. How this ties to the existing kit

| Need | Where |
|---|---|
| What "production-grade" means, take-home checklist, README outline | `API-test-takehome-guide.md` |
| Layered project structure to copy | `sample/BookerApiTests` (Config, Clients, Models, Builders, Tests) |
| Run without internet or flakiness | `sample/StubBooker` (local stub of Restful-Booker) |
| Further exercises, panel and interview prep | `Engineer-in-Test-prep-pack.md` |
| Skill file for ongoing coaching | `SKILL.md` |

Suggested path: run the sample against its stub to refresh the pattern, then do Restful-Booker Platform (A) end to end, then Conduit (C) for JWT and ownership tests, then Automation Exercise (B) as a short comparison of docs against behaviour.

## 6. Regulated-domain note

These sites have no gambling content, so there is no safer-gambling or AML angle in the practice itself. When you explain choices to the panel, you can bridge it: the same techniques (auth and ownership checks, idempotency, boundary values, audit of state changes) map to bets, wallets and limits. Do not claim domain knowledge of Betfred systems that you have not got from supplied material.

## 7. Unverified items to check first (10 minutes)

- [ ] Each site loads, and the endpoints named above really exist
- [ ] Whether Restful-Booker Platform uses a token cookie or header
- [ ] Whether Automation Exercise really returns 200 with the status in the body
- [ ] Whether a public Conduit instance is still hosted (else run locally)
- [ ] DemoQA Swagger path and any bot protection
- [ ] Each site's terms or notice on use, and any published test credentials
