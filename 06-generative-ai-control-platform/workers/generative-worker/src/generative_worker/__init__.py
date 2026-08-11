"""Contract boundary for the future out-of-process generative worker."""

from .message_envelope import MessageEnvelope, MessageValidationError

__all__ = ["MessageEnvelope", "MessageValidationError"]
