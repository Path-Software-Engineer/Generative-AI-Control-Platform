import pytest

from generative_worker import AdapterRegistryError, resolve_adapter


def test_resolves_the_registered_controlled_replay_adapter() -> None:
    adapter = resolve_adapter(" Controlled-Evidence-Replay-V1 ")

    assert adapter.slug == "controlled-evidence-replay-v1"
    assert adapter.execution_mode == "controlled_evidence_replay"
    assert adapter.policy_version == "conditioned-evidence-policy/1.0"


def test_rejects_an_arbitrary_adapter() -> None:
    with pytest.raises(AdapterRegistryError, match="not registered"):
        resolve_adapter("download-and-execute-any-model")
