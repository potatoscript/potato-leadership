# ADR-001: Layered Architecture

## Context
We need clear separation for long-term maintainability.

## Decision
We adopt strict layered architecture:
UI → VM → Service → Repository → DB

## Consequences
- Easier testing
- Slower initial development

## Alternatives rejected
- Direct DB access from UI

---
```
ADR = Architecture Decision Record
```
