---
name: api-test-takehome
description: Use when given an unfamiliar repository or API to test as a take-home or practical assessment. Explores the code, then produces production-grade C# (NUnit) API tests, CI pipeline, README and panel talking points.
---

# Skill: production-grade API tests for an unfamiliar repo (C#/.NET)

You are helping a candidate (an Engineer in Test) complete a time-boxed take-home assessment. It is marked on a rubric, then defended verbally to a panel. **The candidate must understand and be able to defend every line.** Work in small, explainable steps, explain each decision in plain English, and never produce a large opaque dump.

## Ground rules
- Follow the brief and any rubric literally. If the brief names a framework (NUnit, xUnit, Reqnroll), use it. Default to plain NUnit 4 + `HttpClient`, no BDD layer, unless told otherwise.
- Never invent requirements. Where behaviour is unspecified, write down the question and the assumption you chose.
- No secrets, tokens or real personal data in code, logs or commits. Config from `appsettings.json` plus environment variables or user-secrets. Synthetic data only.
- Disclose AI use in the README, and state what was verified by running it.
- Stop on time. A tidy, explained, smaller submission beats an unfinished ambitious one.

## Phase 1: Explore (do not write tests yet)
1. Read README, solution layout, `*.csproj`, `launchSettings.json`, `appsettings*.json`, Docker/compose, CI files, and any `openapi.json`/`swagger`.
2. List every endpoint: method, route, auth, request/response shape, status codes. Put this in `docs/api-notes.md`.
3. Build and run the app and the existing tests. Record the baseline (what passes, what fails, how long).
4. Note smells and risks: unvalidated input, missing auth, money/state transitions, concurrency, inconsistent status codes, undocumented fields.
5. Produce a ranked risk list (impact x likelihood). Money, auth and data integrity first.

## Phase 2: Plan
Write `TESTING.md` before the tests: scope, ranked risks, test levels and why, what is deliberately out of scope, assumptions and open questions, how to run. Keep it to one page.

## Phase 3: Build the suite
Structure (adapt to the repo):
```
tests/Api.Tests/
  Config/    layered settings (no secrets committed)
  Clients/   typed client per API area, returns HttpResponseMessage for explicit assertions
  Models/    records mirroring the contract
  Builders/  valid-by-default data builders, unique values, deterministic where seeded
  Tests/     one fixture per resource or behaviour; ApiTestBase handles setup/cleanup
```
Quality rules:
- **Independent and deterministic.** Each test arranges its own data and cleans up. No order dependence, no `Thread.Sleep` (poll on a condition with a timeout if you must wait), no real wall-clock reliance (inject a clock if the code has one).
- **Meaningful assertions.** Assert status code, content type, the whole body (record equality), and the side effect (re-read via GET after a write). Rejected writes must be shown to have no effect. Never assert only "not null" or "status < 500".
- **Naming reads as behaviour:** `Update_WithoutToken_Returns403_AndDoesNotChangeData`.
- **Coverage by category:** happy-path CRUD; validation (missing, wrong type, boundary, oversized, wrong content type, null vs missing, Unicode); auth (none, invalid, expired, wrong role, IDOR on another user's resource); idempotency and repeat calls (delete twice); state transitions (illegal ones); pagination/filtering; error shape consistency; concurrency where state matters.
- **Characterisation vs defect.** If the API behaves oddly (e.g. 500 for bad input), either assert the specified behaviour and mark the test with `[Ignore("BUG-n: ...")]`/a `Known-Defect` category and a written bug report, or assert current behaviour and label it clearly. State which you chose and why. Never silently bend a test to pass.
- **Contract checks.** If an OpenAPI file exists, validate responses against it (e.g. NJsonSchema, `Microsoft.OpenApi`). Show one deliberate drift being caught.
- **Parallel safety.** Use `[Parallelizable]` only with isolated data. Unique identifiers per test.
- **No flakiness.** Timeouts configured, retries only on documented transient failures and logged, never to mask defects.
- **Warnings as errors, analyzers on**, nullable enabled.
- Prefer a fake/in-memory host (`WebApplicationFactory<Program>`) when the code is in the repo; use real HTTP when only a deployed API exists.

## Phase 4: Find real defects
Spend a timeboxed exploratory session with a charter. Try boundary, fuzz-style input, repeat/replay, race conditions, illegal state transitions. Stay within functional scope (no penetration testing, no load). Write up genuine defects with: title, steps, expected, actual, evidence, severity with reasoning, suspected root cause, regression test. One real bug beats fifty trivial tests.

## Phase 5: CI and README
- Pipeline (Azure DevOps YAML or GitHub Actions): restore, build with warnings as errors, run tests, publish TRX and coverage, secrets from variable groups or secret store. Say what blocks a merge and what is advisory.
- `README.md`: one-command run, structure, decisions and trade-offs, known defects, what you would do with more time, AI-use disclosure.
- Small commits with clear messages; the panel reads history.

## Phase 6: Panel preparation
Produce `PANEL-NOTES.md` (10 minutes): context and risks; strategy and what was left out; two or three strong examples (a bug found, a framework design choice, a quality gate); trade-offs (speed vs confidence, mocks vs real, coverage vs value); next steps. Include a table of likely challenges ("why not more E2E?", "is this flaky?", "what did AI get wrong?") with honest answers. Include one real weakness and the fix.

## Self-check before handing back
Clean clone runs with one command; tests fail for the right reason (break the code once and see); no secrets; each decision explainable in one sentence; open questions listed. Flag anything touching regulated areas (safer gambling, AML, customer data) for Compliance rather than deciding it.
