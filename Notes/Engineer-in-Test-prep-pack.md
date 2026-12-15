# Engineer in Test: practice exercises and interview prep

**Status:** general preparation material. It is not insider knowledge of the actual assessment repository, rubric, pass mark or dates, all of which are TBC. Application deadline reported as **21 December 2026** (unconfirmed: verify with HR). Exercises use an invented betting-style domain with no real customer data or secrets.

---

## 1. How to approach it, and what a high score probably looks like

**Format (as understood):** Stage 1 is a take-home repo to test (same window for everyone, not invigilated, AI and search allowed), followed by a panel walkthrough of your choices and trade-offs. Stage 2 is a structured interview marked on a matrix.

**What a high score likely rewards** (inferred from the role description, so treat as a hypothesis):

| Theme | What good looks like |
|---|---|
| Risk-based thinking | A short test strategy stating what you test, what you deliberately do not, and why |
| Production-grade C# | Readable, deterministic, independent tests; clear naming; no sleeps; no shared state |
| Right layer | Unit for logic, API/integration for contracts and persistence, very few E2E |
| Exploratory depth | Boundary, fuzz and abuse cases that find real defects, with written findings |
| Defect quality | Reproducible bug reports with root-cause hypothesis and severity reasoning |
| CI quality gates | Tests wired into the pipeline with clear pass/fail criteria and fast feedback |
| Communication | Explaining risk to non-engineers; coaching tone, not gatekeeping |
| Smart AI use | Using AI to accelerate, then verifying; able to say where it was wrong |
| Regulated context | Awareness of UKGC LCCP, safer gambling, AML, data protection (UK GDPR) |

**Tactics for the take-home**

1. Spend the first 20 to 30 minutes reading the code, README and any OpenAPI file. Run it. Note smells and risks before writing a test.
2. Write a one-page `TESTING.md` first: scope, risks ranked, approach, what is out of scope, how to run.
3. Find real bugs and report them. Failing tests that expose genuine defects are worth more than 100% coverage of trivia. Mark known-bug tests clearly (for example a skipped test with a bug reference, or a separate category), so CI stays meaningful.
4. Keep commits small with clear messages. The panel will read your history.
5. Record decisions as you go (a `DECISIONS.md` or notes in the README). You will need them for the walkthrough.
6. If you use AI, say so, and note what you checked or corrected.
7. Stop on time. A tidy, explained submission beats an unfinished ambitious one.

---

## 2. Practice exercises (C#/.NET)

Domain for all exercises: a small fictional **Bet Service**. Use .NET 8 and xUnit (NUnit equivalents are fine). Suggested packages: `FluentAssertions`, `Moq` or `NSubstitute`, `Microsoft.AspNetCore.Mvc.Testing`, `Testcontainers` (optional), `Bogus`, `FsCheck` (property-based).

### Exercise 1: Unit tests for bet settlement and odds maths

**Brief.** Build or stub a `SettlementCalculator` with:

```csharp
public record Bet(decimal Stake, decimal DecimalOdds, BetType Type, EachWay? EachWay);
public enum Outcome { Won, Lost, Void, Placed, DeadHeat }  // adjust as needed
public interface ISettlementCalculator { decimal Settle(Bet bet, Outcome outcome); }
```

Rules to invent and document: win returns `stake * odds`; void returns stake; lost returns 0; rounding to 2 dp, away from zero or banker's (decide and justify); minimum and maximum stake; odds must be >= 1.01.

**Tasks**

- Write a table-driven test (`[Theory]` with `[InlineData]` or `MemberData`) covering normal, boundary and invalid values.
- Cover rounding (for example stake 0.01, odds 1.01; stake 3.33, odds 3.0).
- Add a property-based test with FsCheck: settlement of a winning bet is never less than the stake; void always equals stake.
- Show at least one test written to *fail first* (red, green, refactor) and describe it in your notes.

**Boundary list to cover:** stake 0, 0.01, max, max+0.01, negative, huge (`decimal.MaxValue`); odds 1.0, 1.01, 1000, `NaN` equivalents via parsing; culture issues (`"1,5"` vs `"1.5"`, test under `en-GB` and `en-ZA`).

**Self-score (tick each)**
- [ ] Tests are independent and deterministic
- [ ] Names read as behaviour (`Settle_VoidBet_ReturnsStake`)
- [ ] Boundaries and rounding covered with a stated rule
- [ ] Culture/locale handled
- [ ] Property-based test present and meaningful
- [ ] You can explain why you chose unit level here

### Exercise 2: API and integration tests with `WebApplicationFactory`

**Brief.** A minimal API with `POST /bets`, `GET /bets/{id}`, `POST /bets/{id}/cancel`. Use `WebApplicationFactory<Program>`, replace the database with in-memory SQLite or Testcontainers, and replace the external odds provider with a fake.

**Tasks**

- Happy path create then retrieve.
- Validation: missing fields, bad types, oversized payloads, wrong content type. Expect 400 with a problem-details body, not 500.
- Idempotency: the same request with the same `Idempotency-Key` twice must not create two bets. Test concurrency with `Task.WhenAll`.
- AuthN/AuthZ: customer A cannot read customer B's bet (expect 403/404; justify your choice).
- Resilience: odds provider times out or returns 500. What does the API do? Assert it.
- Time: inject `TimeProvider`/`IClock` so market-closed tests do not rely on the wall clock.

**Self-score**
- [ ] Each test arranges its own data and cleans up
- [ ] Asserts status code, body shape and side effects (database)
- [ ] Concurrency test is not flaky (no `Thread.Sleep`)
- [ ] Authorisation negative tests present
- [ ] Dependency faults simulated and explained
- [ ] No real credentials or hard-coded secrets (use user-secrets or environment variables)

### Exercise 3: Contract and OpenAPI testing

**Brief.** Given an `openapi.yaml` for the Bet API (write a small one), check the implementation conforms.

**Tasks**

- Validate responses against the schema (for example with `NJsonSchema` or `Microsoft.OpenApi.Readers`). Fail on undocumented fields, wrong types and missing required fields.
- Find drift deliberately: change a property from `integer` to `string` in the spec and show the test catches it.
- Write a consumer-driven contract (Pact.NET) for one consumer and one endpoint, or explain in two paragraphs when you would choose Pact versus schema validation.
- Backwards compatibility: describe what counts as a breaking change (removing a field, tightening validation, changing an enum) and how a pipeline step could detect it (for example `oasdiff`).

**Self-score**
- [ ] Spec drift caught by an automated test
- [ ] Breaking-change policy explained
- [ ] Consumer versus provider responsibilities clear

### Exercise 4: Exploratory, fuzz, boundary and abuse testing

**Brief.** Spend 60 minutes on a session-based exploratory charter against the Bet API: *"Explore bet placement with malformed and hostile input to discover failures in validation, state and data integrity."*

**Tasks**

- Write the charter, timebox and notes (what you tried, observed, questions raised).
- Fuzz inputs: Unicode and emoji, very long strings, SQL-like text, JSON with duplicate keys, null versus missing, numbers as strings, negative zero, scientific notation (`1e3`), leading zeros.
- Abuse cases within *functional* testing scope (the role excludes penetration testing): replay a request, change IDs (IDOR), send cancel twice, place a bet on a suspended market, race two cancels against a settlement.
- State machine: draw the bet lifecycle (Placed, Settled, Void, Cancelled) and test every illegal transition.
- Convert the best two findings into automated regression tests.
- Write two bug reports (format below).

**Bug report template**
```
Title: <short, specific>
Environment / build:
Severity (impact) and Priority (urgency), with reasoning:
Steps to reproduce (numbered, minimal):
Expected:
Actual:
Evidence: request/response, logs, correlation ID
Suspected root cause:
Customer / regulatory impact:
Suggested test to prevent regression:
```

**Self-score**
- [ ] Charter and notes show structured thinking
- [ ] At least one finding is a genuine defect, not a nitpick
- [ ] Illegal state transitions enumerated
- [ ] Bug reports are reproducible by a stranger
- [ ] You stayed within functional testing scope

### Exercise 5: Responsible-gambling limits (regulated-domain scenario)

**Brief.** A `DepositLimitService` lets a customer set daily, weekly and monthly deposit limits. Rules to invent: lowering a limit applies immediately; raising a limit is delayed 24 hours; deposits above the limit are rejected; a self-exclusion blocks all deposits.

**Tasks**

- Derive tests from the rules, including the *delay* rule using a fake clock (no real waiting).
- Boundary: deposit exactly at limit, one penny over, across midnight and across a UK clock change (BST/GMT).
- Concurrency: two simultaneous deposits that together exceed the limit.
- Audit: assert an auditable event is written for each limit change and rejection (without personal data in test logs).
- Write a short note: why the *safer* behaviour must win when the system is uncertain, and what you would escalate to Compliance rather than decide yourself.

**Regulatory flags (verify currently with Compliance/Legal):** this touches UKGC LCCP social responsibility requirements, customer interaction and vulnerability, and data protection. In South Africa, flag POPIA and applicable provincial gambling rules. Testing may check the system enforces configured rules. Decisions on individual customers' vulnerability or affordability need human review under existing processes.

**Self-score**
- [ ] Time handled with an injected clock
- [ ] "Fail safe" behaviour tested
- [ ] Audit trail tested; no real personal data used
- [ ] Concurrency risk addressed
- [ ] You can state the boundary between testing the rule and deciding policy

### Exercise 6: CI quality gate, test-data tooling and log analysis

**6a. Azure DevOps pipeline (quality gate).** Write a pipeline that restores, builds, runs unit tests, then integration tests, publishes results and coverage, and fails the build on defined conditions.

```yaml
trigger:
  branches: { include: [ main ] }
pr:
  branches: { include: [ main ] }

pool:
  vmImage: ubuntu-latest

variables:
  buildConfiguration: Release

stages:
- stage: Build_and_Test
  jobs:
  - job: Test
    steps:
    - task: UseDotNet@2
      inputs: { packageType: sdk, version: 8.x }
    - script: dotnet restore
      displayName: Restore
    - script: dotnet build --no-restore -c $(buildConfiguration) -warnaserror
      displayName: Build (warnings as errors)
    - script: >
        dotnet test tests/Unit --no-build -c $(buildConfiguration)
        --logger trx --collect:"XPlat Code Coverage"
        --results-directory $(Agent.TempDirectory)/results
      displayName: Unit tests
    - script: >
        dotnet test tests/Integration --no-build -c $(buildConfiguration)
        --logger trx --results-directory $(Agent.TempDirectory)/results
      displayName: Integration tests
      env:
        ConnectionStrings__Default: $(TestDbConnection)   # from a secret variable or Key Vault, never in the repo
    - task: PublishTestResults@2
      condition: always()
      inputs:
        testResultsFormat: VSTest
        testResultsFiles: '**/*.trx'
        searchFolder: $(Agent.TempDirectory)/results
    - task: PublishCodeCoverageResults@2
      condition: always()
      inputs:
        summaryFileLocation: '$(Agent.TempDirectory)/results/**/coverage.cobertura.xml'
```

Explain in your notes: what blocks a merge (failed tests, build warnings, coverage drop on changed code, spec drift), what is advisory, how you keep the gate fast (test pyramid, parallelism, quarantine policy with an owner and expiry), and how you handle flaky tests (diagnose, do not retry blindly).

**6b. Test-data tooling.** Build a small builder/factory using Bogus that produces valid customers and bets, with deterministic seeds, and a helper that creates edge-case variants (for example stake at the minimum). Never use real customer data; synthetic only.

**6c. Log and observability analysis.** Given a fictional log excerpt (write 30 lines of JSON logs yourself, or use this shape):

```
{"ts":"2026-12-01T19:02:11Z","level":"Error","svc":"bet-api","corrId":"a1","msg":"Odds provider timeout","ms":5003}
{"ts":"2026-12-01T19:02:12Z","level":"Warn","svc":"bet-api","corrId":"a2","msg":"Retry 2 of 3","ms":1200}
```

Tasks: group by error type and rate per minute; identify the likely incident window; rank risks by customer impact and regulatory impact; propose two new tests or alerts that would have caught it earlier; write a three-line update for a non-technical stakeholder.

**Self-score**
- [ ] Pipeline fails for the right reasons and publishes evidence
- [ ] Secrets are not in the YAML or repo
- [ ] Flaky-test policy is explained
- [ ] Data is synthetic and deterministic
- [ ] Log analysis ends in a ranked risk and a stakeholder summary

---

## 3. Panel walkthrough preparation

**Expect:** "Walk us through what you did, why, and what you would do with more time." Prepare a 10-minute structure.

1. **Context (1 min):** what the code does, what you judged risky.
2. **Strategy (2 min):** pyramid split and why; what you did not test and why.
3. **Walkthrough of 2 or 3 strong examples (4 min):** a bug you found, a design choice in the test framework, a quality gate.
4. **Trade-offs (2 min):** speed versus confidence, mocks versus real dependencies, coverage versus value.
5. **Next steps (1 min):** what you would do with another day or a team.

**Sample talking points**

- "I put most checks at unit and API level because they are fast and deterministic. I used one E2E journey only for the critical path, since UI tests are the slowest and flakiest."
- "I mocked the odds provider because I do not control it and want deterministic failure tests. I covered the real contract separately with schema validation."
- "I chose not to chase 100% coverage. I ranked risks by customer and regulatory impact and covered money movement and limits first."
- "This test is deliberately marked as a known defect with a bug reference, so CI stays green but the defect stays visible."
- "I used AI to draft the boundary tables, then I verified each by running it, and corrected two that were wrong (rounding rule)."
- "If I disagreed with a developer about a bug's severity, I would explain customer impact with evidence and agree priority with the product owner."
- "Quality is shared. My role is to make failures cheap to find and easy to understand, and to coach engineers, not to act as a gatekeeper."

**Likely challenges and how to handle them**

| Challenge | Approach |
|---|---|
| "Why not more E2E?" | Cost, flakiness, feedback time; E2E for critical journeys only |
| "Is this test flaky?" | Show determinism: injected clock, isolated data, no sleeps |
| "What if you had a week?" | Mutation testing, contract tests in CI, performance baseline, observability checks |
| "What did you get wrong?" | Be honest, name one real weakness and the fix; panels reward self-awareness |
| "Did AI write this?" | Say how you used it and how you verified; own every line |

---

## 4. Interview questions with strong-answer outlines

Use STAR (Situation, Task, Action, Result) for behavioural questions. Use real examples from your own experience; the outlines below say what a strong answer contains. Do not invent achievements.

### A. Test automation and C#

1. **How do you decide what to automate and at which level?** Risk, stability, frequency, cost. Pyramid; unit for logic, API for contracts, thin E2E. Give an example of something you chose *not* to automate.
2. **What makes a test suite maintainable?** Independent tests, clear names, builders/fixtures, no shared state, small helpers rather than deep inheritance, deterministic time and data.
3. **How do you handle flaky tests?** Measure, isolate, find root cause (timing, shared data, environment), fix or delete; quarantine with owner and expiry; never mask with blanket retries.
4. **Explain xUnit lifecycle and shared fixtures.** Constructor per test, `IClassFixture`, `ICollectionFixture`, `IAsyncLifetime`; why parallelism matters for shared resources.
5. **Mock, stub, fake: when do you use each?** Fake for behaviour you control (in-memory repo), mock to verify interactions sparingly, avoid over-mocking internals.
6. **How would you test async code and concurrency?** `await` properly, no `Thread.Sleep`, `TaskCompletionSource`, barriers, assert invariants not timing.
7. **How do you test code that uses time or randomness?** Inject `TimeProvider`/clock and seeded randomness.
8. **What is property-based testing and when is it useful?** Generates inputs to check invariants; good for maths, parsers, state machines.
9. **How do you extend a shared test framework without breaking other teams?** Backwards-compatible changes, versioning, docs, PR review, deprecation path, consult consumers.
10. **Code-review a test: what do you look for?** Does it test behaviour, would it fail for the right reason, naming, duplication, hidden dependencies.

### B. API, integration and E2E

11. **How do you test an API beyond the happy path?** Validation, authZ, idempotency, concurrency, pagination, error shape, timeouts, backwards compatibility.
12. **Contract testing versus integration testing?** Contracts catch interface drift cheaply; integration confirms real wiring. Mention Pact and schema validation.
13. **How do you keep E2E tests reliable?** Stable selectors, API set-up for data, wait on conditions not time, few journeys, parallel-safe data.
14. **How do you manage test environments and data?** Synthetic data, ephemeral environments or containers, resetting state, no production data (UK GDPR / POPIA).
15. **How do you test third-party dependencies you do not control?** Fakes plus contract checks; simulate faults (timeouts, 500s, malformed responses).

### C. CI/CD and quality gates

16. **What belongs in a quality gate?** Build, unit and integration tests, static analysis, coverage on changed code, contract checks, security scanning where relevant. Explain blocking versus advisory.
17. **How do you keep pipelines fast?** Pyramid, parallel jobs, caching, running slow suites on schedule or pre-release, test selection.
18. **A gate is blocking release and the team wants to bypass it. What do you do?** Understand the failure, assess risk with evidence, escalate with a clear recommendation; bypass only through an agreed, recorded process. Support, do not gatekeep.
19. **Azure DevOps experience?** Pipelines YAML, variable groups and Key Vault, test result publishing, branch policies. Be honest if experience is partial and say how you would learn it.

### D. Exploratory, defects and root cause

20. **How do you run an exploratory session?** Charter, timebox, notes, heuristics (boundaries, state, interruptions, configuration), debrief.
21. **Give an example of a defect you investigated to root cause (STAR).** Evidence from logs and reproduction, hypothesis testing, fix verification, regression test, prevention.
22. **How do you prioritise a pile of defects?** Customer impact, likelihood, regulatory exposure, workaround, effort; agree with product and engineering.
23. **What is fuzzing and how would you use it in functional testing?** Randomised or malformed inputs to find crashes and validation gaps; stay within agreed scope (not penetration testing).
24. **How do you write a bug report developers act on?** Minimal repro, expected versus actual, evidence, impact, suspected cause.

### E. Logs, observability and risk

25. **How do you use logs and metrics to decide where to test?** Error rates, latency, incident history, support tickets; turn recurring failures into tests and alerts.
26. **Walk through investigating an incident with only logs.** Correlation IDs, timeline, blast radius, first failing component, hypothesis, evidence, what monitoring would have caught it.
27. **What would you want observable in a new service before release?** Structured logs with correlation IDs, key metrics, health checks, alerts, no personal data in logs.

### F. Communication, coaching and stakeholders

28. **Explain a technical risk to a non-technical stakeholder (STAR).** Plain language, impact on customers and money, options with recommendation, no jargon.
29. **How do you coach developers to write better tests?** Pairing, review comments that teach, shared examples, short sessions, celebrate wins; avoid blame.
30. **Tell me about a disagreement with a developer or product owner (STAR).** Listen first, use evidence, find shared goal, agree a decision, maintain the relationship.
31. **How do you handle pressure to ship with known defects?** Quantify risk, propose mitigations, document the decision and the decision-maker; you inform, you do not veto.
32. **How would you work in a team where quality is a shared responsibility rather than a separate QA function?** Embed in the delivery team, shift left (earlier involvement in refinement), make quality visible, support not police.

### G. AI use

33. **How do you use AI in your testing work?** Drafting tests, boundary tables, data generation, explaining unfamiliar code. Always verify by running; never paste confidential or customer data into unapproved tools; follow the AI Acceptable Use Policy.
34. **Describe a time AI gave you a wrong or risky answer.** Name it, how you caught it, what you changed in your process.

### H. Regulated context and safer gambling

35. **What makes testing in a regulated gambling business different?** Compliance is a feature: accurate settlement, auditability, limits and self-exclusion enforcement, age and identity checks, fair and non-misleading advertising. Expect obligations under the Gambling Act 2005 and UKGC LCCP in Great Britain (verify current requirements); POPIA and local regulation in South Africa.
36. **How would you test a safer-gambling control (for example a deposit limit or reality check)?** Test the system enforces the configured rule, edge and failure cases, audit trail, fail-safe behaviour; you do not decide an individual customer's vulnerability or affordability outcome.
37. **You notice a defect that could let a self-excluded customer deposit. What do you do?** Treat as high severity, report immediately through the agreed channel, preserve evidence without using real customer data, involve Compliance. Do not wait for the sprint.
38. **How do you handle personal data in test environments?** Synthetic or properly anonymised data only, least privilege, data-protection obligations, no data in logs or screenshots.
39. **AML awareness:** what is your role if you spot unusual transaction behaviour while testing? Testing may verify that monitoring rules fire; outcomes on individual customers are for the AML team under existing processes. Escalate, do not investigate or decide.

### I. Motivation and fit

40. **Why this role and what do you bring?** Link your existing automation and domain knowledge to the role: .NET automation, quality gates, coaching, risk-based testing.
41. **What would you do in your first 90 days?** Learn the systems and pipelines, meet teams, fix a high-value flaky area, agree one measurable improvement.
42. **What is your biggest weakness as a tester or engineer?** Real, specific, with the steps you are taking.
43. **Questions to ask the panel:** How are engineers in test embedded in squads? What does a good first quarter look like? How is quality measured? What is the AI policy in practice?

---

## 5. One-week study plan

Adjust to your dates, which are TBC. If the application deadline of 21 December is close, finish the application first and use the rest as prep for stages 1 and 2.

| Day | Focus | Output |
|---|---|---|
| 1 | Role description review; map your experience to each competency | One-page evidence sheet (STAR stories, 6 to 8 of them) |
| 2 | Exercise 1 and 2 (unit, API tests); refresh xUnit and `WebApplicationFactory` | Working repo with notes |
| 3 | Exercise 3 and 4 (contract, exploratory) | Charter, two bug reports |
| 4 | Exercise 5 and 6 (limits, CI YAML, data, logs) | Pipeline and log analysis |
| 5 | Timed mock of the take-home (3 to 4 hours): `TESTING.md` first, then tests | Submission-style repo |
| 6 | Panel rehearsal: present Day 5 in 10 minutes, record yourself, refine trade-off answers | Talking-point notes |
| 7 | Interview questions: answer 15 aloud, tighten STAR stories; regulated-context revision (check current UKGC/POPIA guidance); rest | Final checklist |

**Final checklist for the real assessment**
- [ ] `TESTING.md` covers scope, risks, approach, exclusions, how to run
- [ ] Tests run from a clean clone with one command
- [ ] Real defects found and reported clearly
- [ ] No secrets, no real data, no leftover debug output
- [ ] AI use declared and verified
- [ ] Decisions recorded for the walkthrough
- [ ] Submitted before the deadline, with confirmation
