# ADR-003: SQLite Selection

## Status
Accepted

## Context
The CAD system requires local persistence for:
- Temporary design data
- Environment and configuration settings
- Offline operation during design work

The system is primarily a desktop application
used by individual users rather than a
concurrent multi-user server system.

Installation simplicity and maintenance cost
are important constraints.

## Decision
SQLite is selected as the primary database.

SQLite will be used as an embedded, file-based
database accessed through the Repository layer.

Direct SQL access from UI, ViewModel, or Service
layers is prohibited.

## Consequences
Positive:
- Zero installation and configuration cost
- Simple deployment (single file database)
- High performance for local workloads
- Suitable for offline usage

Negative:
- Limited concurrent write capability
- Not suitable for large-scale multi-user systems

## Alternatives considered
- PostgreSQL (rejected due to deployment and operational cost)
- SQL Server Express (rejected due to platform and licensing concerns)
- JSON files (rejected due to data integrity and scalability issues)
