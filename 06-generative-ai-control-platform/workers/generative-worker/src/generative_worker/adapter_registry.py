from __future__ import annotations

from dataclasses import dataclass


class AdapterRegistryError(ValueError):
    """Raised when a worker request refers to an unregistered execution adapter."""


@dataclass(frozen=True, slots=True)
class RegisteredAdapter:
    slug: str
    model_version: str
    policy_version: str
    execution_mode: str


REGISTERED_ADAPTERS = {
    "controlled-evidence-replay-v1": RegisteredAdapter(
        slug="controlled-evidence-replay-v1",
        model_version="reference-fixture/1.0",
        policy_version="conditioned-evidence-policy/1.0",
        execution_mode="controlled_evidence_replay",
    )
}


def resolve_adapter(slug: str) -> RegisteredAdapter:
    """Resolve only an explicitly registered adapter; arbitrary execution is rejected."""
    normalized = slug.strip().lower()
    try:
        return REGISTERED_ADAPTERS[normalized]
    except KeyError as exc:
        raise AdapterRegistryError("The requested adapter is not registered.") from exc
