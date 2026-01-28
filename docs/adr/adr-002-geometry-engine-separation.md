# ADR-002: Geometry Engine Separation

## Status
Accepted

## Context
The CAD system handles geometric operations such as
line creation, beam generation, offset calculation,
scaling, and coordinate transformation.

Embedding geometry logic directly in the UI or ViewModel
causes the following problems:
- Difficult testing of geometric correctness
- Tight coupling between UI and math logic
- Increased risk when modifying or extending geometry features
- Poor reusability for future 3D or export functionality

As the system grows, geometry logic is expected to
become more complex and performance-sensitive.

## Decision
We introduce a dedicated Geometry Engine layer.

All geometric calculations and shape generation
must be implemented inside this layer.

Layer responsibility:
- UI: user input, rendering, interaction
- ViewModel: state, commands, data binding
- Service: business rules and workflow control
- Geometry Engine: pure geometric calculations
- Repository: persistence

UI and ViewModel are strictly prohibited from
performing geometric calculations.

## Consequences
Positive:
- Clear separation of concerns
- Geometry logic can be tested independently
- Easier future extension (3D, export, optimization)
- Reduced risk when refactoring UI

Negative:
- Slightly increased number of classes
- Initial development may feel slower

## Alternatives considered
- Implement geometry logic in ViewModel (rejected due to coupling)
- Implement geometry logic in UI code-behind (rejected due to testability issues)
- Use external CAD kernel library for all geometry (rejected for complexity at this stage)
