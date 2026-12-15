# Take-home API testing: guide, checklist and practice plan

Builds on `Engineer-in-Test-prep-pack.md` (which has six exercises, panel prep and interview questions). This does not repeat them. **Status:** general preparation. What the real repo, framework and rubric are is TBC; assumptions are marked.

## 1. What "production-grade code" means here

The assessors have not defined it in anything I have seen, so this is my interpretation of what a rubric for an Engineer in Test would reward. Treat it as a hypothesis and ask the panel contact if you can.

Production-grade test code is code you would be happy for a team to inherit and run in a pipeline every day:

| Quality | In practice |
|---|---|
| Readable | Intent clear from names; small methods; builders instead of 30-line setup; no commented-out code |
| Reliable | Deterministic, independent tests; own data in, own data out; no sleeps; no order dependence |
| Meaningful | Asserts behaviour and side effects, not just "200 OK"; fails for the right reason |
| Maintainable | Layered (config, client, models, builders, tests); no duplication; one place to change a route |
| Safe | No secrets, no real data, config via environment; fails clearly if config is missing |
| Automated | One-command run, CI pipeline, published results, defined pass/fail gate |
| Explained | README, `TESTING.md`, recorded decisions and trade-offs, known defects tracked |
| Proportionate | Right level for the risk; not gold-plated, not 100% coverage for show |

It is the opposite of a "script that works on my machine".

## 2. Likely stack (assumption)

Raw C# with **NUnit** (or xUnit) and `HttpClient` or `RestSharp`, no Reqnroll, is a reasonable bet but unconfirmed. Your Selenium/Playwright + Reqnroll experience transfers: page objects become typed clients, step definitions become well-named test methods, `Background` becomes `[SetUp]`. If the repo already has a framework, follow its conventions rather than imposing yours.

NUnit quick map: `[Test]`, `[TestCase]`, `[TestCaseSource]`, `[SetUp]`/`[TearDown]` (per test), `[OneTimeSetUp]` (per fixture), `[Category]`, `[Parallelizable]`, `Assert.That(actual, Is.EqualTo(...))`, `Assert.Multiple`.

## 3. Step-by-step checklist for the take-home

**Before you start (10 min)**
- [ ] Note start time and the deadline; budget the window (explore 20%, plan 10%, build 50%, defects/CI 10%, README and panel notes 10%)
- [ ] Re-read the brief for what is explicitly asked, tools allowed, submission format
- [ ] New git repo/branch; first commit is the untouched starting point

**Explore (do not write tests yet)**
- [ ] Read README, csproj, appsettings, launch settings, existing tests, CI files, OpenAPI/Swagger
- [ ] Build and run; run existing tests; record baseline
- [ ] List endpoints with method, auth, inputs, outputs, status codes
- [ ] Hit the API by hand (Swagger UI, curl or `.http` file) and note surprises
- [ ] Ranked risk list

**Plan**
- [ ] `TESTING.md`: scope, risks, approach, exclusions, assumptions, open questions
- [ ] Decide level per risk (unit/in-memory API/real HTTP), and write one line why

**Build**
- [ ] Project skeleton: Config, Clients, Models, Builders, Tests; warnings as errors
- [ ] Happy-path CRUD first, with write-then-read verification
- [ ] Validation and boundary cases via `[TestCase]` tables
- [ ] Auth: none, invalid, wrong user (IDOR)
- [ ] Idempotency and repeat calls; illegal state transitions
- [ ] Concurrency test only where state integrity matters
- [ ] Contract validation against OpenAPI if present; demonstrate one drift caught
- [ ] Self-cleaning data; parallel run twice to confirm no collisions

**Defects**
- [ ] Timeboxed exploratory charter; notes
- [ ] Bug reports (template in the prep pack); failing tests marked as known defects with references

**Ship**
- [ ] CI YAML (build, test, publish TRX/coverage, secrets externalised)
- [ ] README: one-command run, decisions, trade-offs, known defects, next steps, AI-use disclosure
- [ ] Clean-clone test; secret scan (`git grep -iE "password|token|key"`); small tidy commits
- [ ] Submit early enough; keep confirmation

## 4. Understand it, do not just generate it

The panel will probe your choices. AI is allowed, so the differentiator is ownership.

1. **Prompt in small pieces.** Ask for one layer at a time (config, then client, then one test) and read each before continuing.
2. **Explain each file back in your own words**, out loud, in one or two sentences. If you cannot, ask the AI to explain it simpler, or rewrite it yourself.
3. **Break it on purpose.** Change the API or a value, confirm the test fails with a clear message. A test that never failed is unproven.
4. **Keep a decisions log** (`DECISIONS.md`): decision, alternatives, why, trade-off. Add one line each time you accept or reject AI output.
5. **Record where AI was wrong** (it will be somewhere: invented status codes, wrong NUnit API, over-mocking). This is your best panel answer to "did AI write this?".
6. **Be able to answer for each file:** why does it exist, what happens if I delete it, what would you change with a week?
7. **Rehearse the walkthrough** (prep pack section 3), using this sample as a dry run.

Questions to be ready for: Why NUnit (or xUnit)? Why typed client over raw strings? Why builders? Why record equality? How do you keep tests parallel-safe? Why did you mark that test as a known defect? What would you not automate?

## 5. Free public practice APIs

**Reachability caveat:** my build environment blocked these hosts, so I could not verify any of them today. Details below are from general knowledge and may be out of date. Check each yourself before relying on it.

| API | Key needed? | Good for | Watch out for |
|---|---|---|---|
| Restful-Booker (`restful-booker.herokuapp.com`) | No; token via `POST /auth` with the demo credentials in its docs | Full CRUD, auth, deliberate quirks (odd status codes, 500 on bad input) | Shared public data, periodically reset; others' bookings appear in lists |
| JSONPlaceholder (`jsonplaceholder.typicode.com`) | No | Fast GET/POST/PUT/PATCH/DELETE, nested resources | Writes are faked and not persisted: re-reading after a write will not show it |
| Swagger Petstore (`petstore.swagger.io/v2`) | Demo key for delete | OpenAPI contract testing, file upload, models | Shared and sometimes flaky or slow; data can vanish |
| Fake Store API (`fakestoreapi.com`) | No | Products, carts, users, JWT login | Mostly simulated writes |
| GoRest (`gorest.co.in/public/v2`) | Free access token (bearer) for writes | Real persistence, pagination, auth, validation messages | Token is personal: keep out of source (user-secrets) |
| ReqRes (`reqres.in`) | I believe a free API key is now required (unverified) | Login, pagination, delayed responses | Check current terms |

Only use these with synthetic data. Do not use company data or accounts.

## 6. Practice plan (CRUD focused, additive to the prep pack)

Use the proven sample in `sample/` as the starting point. Run `README.md` there first.

| Step | Task | Done when |
|---|---|---|
| P1 (45 min) | Run the sample against real Restful-Booker. Note every assertion that fails versus the stub | List of differences, each classified: my assumption wrong, API quirk, or defect |
| P2 (60 min) | Add `PATCH` (partial update), filtering (`GET /booking?firstname=`), and delete-twice tests | Each with a write-then-read check |
| P3 (45 min) | Add boundary tables: empty strings, 10,000-char names, Unicode, bad date formats, checkout before checkin | `[TestCase]` table; one bug report |
| P4 (45 min) | Auth matrix: no token, bad token, header `Authorization: Basic` vs cookie | Table of expected vs actual |
| P5 (60 min) | GoRest: users CRUD with bearer token from user-secrets; pagination and duplicate-email validation | No token in repo; cleanup works |
| P6 (60 min) | Petstore: download the OpenAPI document, validate responses against schema, add a deliberate drift | Drift caught by an automated test |
| P7 (45 min) | JSONPlaceholder: explain in `DECISIONS.md` why write-then-read cannot work here and what you would assert instead | Written trade-off |
| P8 (30 min) | Add GitHub Actions or Azure DevOps YAML running the suite, publishing TRX | Green pipeline, secrets from variables |
| P9 (30 min) | Timed mock: 3 hours on a new API, `TESTING.md` first, then 10-minute panel rehearsal | Recorded run-through |

Suggested order given time: P1, P2, P4, P8, then P5/P6, then P9 as the dress rehearsal.

## 7. Using the SKILL.md

`SKILL.md` is written for an AI assistant (for example as a project skill or pasted into the start of a session). It forces explore-before-write, a risk plan, layered structure, meaningful assertions, defect reporting, CI, README and panel notes. Before using it on the real task, check your employer's AI Acceptable Use Policy and the assessment's own rules on AI, and do not paste confidential material into unapproved tools. The assessment repo itself is Betfred's: use only the approved Claude environment.

## 8. CV (item 1 in your message)

Not started in this thread. A separate pass with the JD and your experience would suit; the "evidence sheet" idea in the prep pack day 1 is a good input. Deadline of 21 December is unconfirmed: verify with HR.
