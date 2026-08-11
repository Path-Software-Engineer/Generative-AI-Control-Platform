# Visual exploration

## Hierarchy

1. Product boundary and evidence level.
2. Model family choice.
3. Ordered mechanism stages.
4. Interpretation boundary and provenance.
5. Cross-family comparison and safety.

## Component contract

- `FamilyCard`: identity, mechanism, version and deep link.
- `NoteCard`: concise summary and evidence boundary.
- `FlowDiagram`: ordered textual stages that remain understandable without color.
- `ComparisonColumn`: parallel mechanisms without a winner.
- `SafetyCard`: risk, control and remaining boundary.
- `LoadingPanel` / `ErrorPanel`: explicit non-success states.

## Accessibility criteria

- Semantic headings and landmarks.
- Visible keyboard focus and genuine links/forms.
- Accent color never carries meaning alone.
- Responsive columns collapse without horizontal page overflow.
- Reduced-motion preference disables decorative transitions.
- Diagrams retain ordered text for screen readers.
