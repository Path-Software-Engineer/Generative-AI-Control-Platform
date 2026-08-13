"""Validated boundary for a future out-of-process generative worker."""

from .adapter_registry import AdapterRegistryError, RegisteredAdapter, resolve_adapter
from .message_envelope import MessageEnvelope, MessageValidationError

__all__ = [
    "AdapterRegistryError",
    "MessageEnvelope",
    "MessageValidationError",
    "RegisteredAdapter",
    "resolve_adapter",
]
