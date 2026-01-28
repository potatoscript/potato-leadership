# ADR-001: Layered Architecture

## Status
Accepted

## Context
The CAD system will grow in size and contributors.
Direct DB access from UI and ViewModel increases
maintenance cost and risk.

## Decision
We adopt a strict layered architecture:

UI → ViewModel → Service → Geometry → Repository → DB

Direct access across layers is prohibited.

## Consequences
- Clear responsibility boundaries
- Easier testing and refactoring
- Slightly slower initial development

## Alternatives considered
- Allow ViewModel to access DB directly (rejected)
- Use active record pattern (rejected)


---
```
ADR = Architecture Decision Record
```
