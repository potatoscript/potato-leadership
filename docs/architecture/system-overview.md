# System Overview

## Layers
- UI (WPF)
- ViewModel
- Service
- Repository
- Database

## Rules
- UI never accesses DB directly
- All DB access via Repository
- Services contain business logic
