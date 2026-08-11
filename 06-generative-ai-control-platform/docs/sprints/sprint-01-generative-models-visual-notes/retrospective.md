# Sprint 1 retrospective

## Keep

- Treat conceptual diagrams as versioned evidence instead of generated results.
- Keep HTTP presentation thin and PostgreSQL authoritative.
- Use deterministic seeds, stable slugs and integrity hashes.
- Fail release governance honestly when a validation tool is unavailable.

## Improve

- Provision bUnit in the dependency cache before the next frontend sprint.
- Run browser accessibility checks earlier once Docker is reachable.
- Add CI so dependency retrieval and browser infrastructure are not tied to one managed workstation.

## Do not start in Sprint 2 without

- a closed Sprint 1 tag;
- reviewed job state machine and resource limits;
- a real outbox/inbox and RabbitMQ topology;
- explicit Python adapter allowlists;
- real runtime evidence rather than UI placeholders.
