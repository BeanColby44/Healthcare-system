# Delivery roadmap

Target repository: `BeanColby44/Healthcare-system`.
Each row is a proposed pull request, with scope adjusted when implementation
reveals a better boundary. Include relevant tests with each feature.

| # | Deliverable | Status |
| --- | --- | --- |
| 1 | Solution structure, API metadata, and liveness endpoint | [PR #1](https://github.com/BeanColby44/Healthcare-system/pull/1) |
| 2 | Entity Framework Core database and migrations | Planned |
| 3 | Automated build and test workflow | Planned |
| 4 | Synthetic demo data and local setup | Planned |
| 5 | User authentication | Planned |
| 6 | Staff roles and permissions | Planned |
| 7 | Staff administration | Planned |
| 8 | Audit logging | Planned |
| 9 | Patient registration | Planned |
| 10 | Patient profile editing | Planned |
| 11 | Patient search and pagination | Planned |
| 12 | Patient history view | Planned |
| 13 | Doctor directory | Planned |
| 14 | Doctor availability | Planned |
| 15 | Appointment booking | Planned |
| 16 | Double-booking prevention | Planned |
| 17 | Appointment rescheduling and cancellation | Planned |
| 18 | Check-in queue | Planned |
| 19 | Encounter notes | Planned |
| 20 | Visit summaries | Planned |
| 21 | Clinic dashboard | Planned |
| 22 | Appointment reports | Planned |
| 23 | End-to-end workflow tests | Planned |
| 24 | Deployment packaging and user guide | Planned |

Introduce the Blazor interface with authentication and extend it with each
workflow. Add database concurrency protection before booking is released for use.

## Achievement tracking

Existing qualifying count: not verified.
Project pull requests: see [the merged PR list](https://github.com/BeanColby44/Healthcare-system/pulls?q=is%3Apr+is%3Amerged).
Codex co-author eligibility: not verified.

Record actual PR links, merge dates, and visible attribution after merging.
Do not equate prepared changes or an attribution trailer with badge progress.

PR #1 validation: Release build passed with zero warnings and errors; live HTTP
checks passed for metadata, liveness, and unknown routes. GitHub recognizes
`BeanColby44` and `codex` as authors of the implementation commit.
