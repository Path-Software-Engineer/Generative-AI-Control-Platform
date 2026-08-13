import json
from pathlib import Path

import pytest

from generative_worker import MessageEnvelope, MessageValidationError

ROOT = Path(__file__).resolve().parents[3]


def test_valid_contract_example_maps_to_typed_envelope() -> None:
    example = json.loads(
        (ROOT / "contracts/messages/examples/generation-job-requested.valid.json").read_text(
            encoding="utf-8"
        )
    )

    envelope = MessageEnvelope.from_mapping(example)

    assert envelope.message_type == "generation.job.requested.v1"
    assert envelope.attempt == 1
    assert envelope.occurred_at.tzinfo is not None


def test_unknown_message_type_is_rejected() -> None:
    example = json.loads(
        (ROOT / "contracts/messages/examples/generation-job-requested.valid.json").read_text(
            encoding="utf-8"
        )
    )
    example["message_type"] = "python.execute.arbitrary.v1"

    with pytest.raises(MessageValidationError, match="not allowlisted"):
        MessageEnvelope.from_mapping(example)


def test_missing_correlation_is_rejected() -> None:
    example = json.loads(
        (ROOT / "contracts/messages/examples/generation-job-requested.valid.json").read_text(
            encoding="utf-8"
        )
    )
    del example["correlation_id"]

    with pytest.raises(MessageValidationError, match="fields differ"):
        MessageEnvelope.from_mapping(example)
