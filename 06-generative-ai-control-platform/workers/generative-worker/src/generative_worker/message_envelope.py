from __future__ import annotations

from dataclasses import dataclass
from datetime import datetime
from typing import Any
from uuid import UUID


class MessageValidationError(ValueError):
    """Raised before an unsupported or malformed message reaches a worker adapter."""


@dataclass(frozen=True, slots=True)
class MessageEnvelope:
    event_id: UUID
    message_type: str
    schema_version: str
    occurred_at: datetime
    correlation_id: UUID
    causation_id: UUID
    job_id: UUID
    attempt: int
    payload: dict[str, Any]

    @classmethod
    def from_mapping(cls, value: dict[str, Any]) -> MessageEnvelope:
        required = {
            "event_id",
            "message_type",
            "schema_version",
            "occurred_at",
            "correlation_id",
            "causation_id",
            "job_id",
            "attempt",
            "payload",
        }
        if set(value) != required:
            raise MessageValidationError("The message envelope fields differ from schema v1.")
        if value["schema_version"] != "1.0":
            raise MessageValidationError("Only message schema 1.0 is registered.")
        if value["message_type"] not in {
            "generation.job.requested.v1",
            "generation.job.requested.v2",
            "generation.job.progressed.v1",
        }:
            raise MessageValidationError(
                "The message type is not allowlisted for this worker boundary."
            )
        if not isinstance(value["attempt"], int) or value["attempt"] < 1:
            raise MessageValidationError("Attempt must be a positive integer.")
        if not isinstance(value["payload"], dict):
            raise MessageValidationError("Payload must be an object.")

        try:
            occurred_at = datetime.fromisoformat(str(value["occurred_at"]).replace("Z", "+00:00"))
            if occurred_at.tzinfo is None:
                raise ValueError
            return cls(
                event_id=UUID(str(value["event_id"])),
                message_type=str(value["message_type"]),
                schema_version="1.0",
                occurred_at=occurred_at,
                correlation_id=UUID(str(value["correlation_id"])),
                causation_id=UUID(str(value["causation_id"])),
                job_id=UUID(str(value["job_id"])),
                attempt=value["attempt"],
                payload=value["payload"],
            )
        except (TypeError, ValueError) as exc:
            raise MessageValidationError(
                "Envelope identifiers and timestamps must be valid."
            ) from exc
