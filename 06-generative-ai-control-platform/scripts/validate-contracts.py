from __future__ import annotations

import json
import re
import sys
from datetime import datetime
from pathlib import Path
from typing import Any
from uuid import UUID

ROOT = Path(__file__).resolve().parents[1]
HTTP_CONTRACT = ROOT / "contracts" / "http" / "openapi.json"
MESSAGE_CONTRACT = ROOT / "contracts" / "messages" / "asyncapi.json"
SCHEMA_DIR = ROOT / "contracts" / "messages" / "schemas"
EXAMPLE_DIR = ROOT / "contracts" / "messages" / "examples"


class ContractError(ValueError):
    pass


def load_json(path: Path) -> dict[str, Any]:
    try:
        value = json.loads(path.read_text(encoding="utf-8"))
    except (OSError, json.JSONDecodeError) as exc:
        raise ContractError(f"Cannot read JSON contract {path}: {exc}") from exc
    if not isinstance(value, dict):
        raise ContractError(f"Contract root must be an object: {path}")
    return value


def resolve_pointer(document: dict[str, Any], pointer: str) -> Any:
    value: Any = document
    for token in pointer.removeprefix("#/").split("/"):
        value = value[token.replace("~1", "/").replace("~0", "~")]
    return value


def validate_references(value: Any, current_file: Path, root_document: dict[str, Any]) -> None:
    if isinstance(value, dict):
        reference = value.get("$ref")
        if isinstance(reference, str):
            if reference.startswith("#/"):
                resolve_pointer(root_document, reference)
            else:
                target = (current_file.parent / reference.split("#", 1)[0]).resolve()
                if not target.is_relative_to(ROOT) or not target.is_file():
                    raise ContractError(
                        f"Invalid or missing reference {reference} from {current_file}"
                    )
                load_json(target)
        for nested in value.values():
            validate_references(nested, current_file, root_document)
    elif isinstance(value, list):
        for nested in value:
            validate_references(nested, current_file, root_document)


def resolve_schema(schema: dict[str, Any], schema_file: Path) -> tuple[dict[str, Any], Path]:
    reference = schema.get("$ref")
    if not isinstance(reference, str):
        return schema, schema_file
    if reference.startswith("#/"):
        return resolve_pointer(load_json(schema_file), reference), schema_file
    target = (schema_file.parent / reference).resolve()
    return load_json(target), target


def validate_instance(
    instance: Any,
    schema: dict[str, Any],
    schema_file: Path,
    path: str = "$",
) -> None:
    schema, schema_file = resolve_schema(schema, schema_file)
    for branch in schema.get("allOf", []):
        validate_instance(instance, branch, schema_file, path)

    expected = schema.get("type")
    type_matches = {
        "object": isinstance(instance, dict),
        "array": isinstance(instance, list),
        "string": isinstance(instance, str),
        "integer": isinstance(instance, int) and not isinstance(instance, bool),
        "number": isinstance(instance, int | float) and not isinstance(instance, bool),
        "boolean": isinstance(instance, bool),
    }
    if expected and not type_matches.get(expected, True):
        raise ContractError(f"{path} must be {expected}")
    if "const" in schema and instance != schema["const"]:
        raise ContractError(f"{path} must equal {schema['const']!r}")
    if "enum" in schema and instance not in schema["enum"]:
        raise ContractError(f"{path} must be one of {schema['enum']!r}")

    if isinstance(instance, dict):
        required = schema.get("required", [])
        missing = [key for key in required if key not in instance]
        if missing:
            raise ContractError(f"{path} is missing required fields: {', '.join(missing)}")
        properties = schema.get("properties", {})
        if schema.get("additionalProperties") is False:
            unknown = sorted(set(instance) - set(properties))
            if unknown:
                raise ContractError(f"{path} has unknown fields: {', '.join(unknown)}")
        for key, child_schema in properties.items():
            if key in instance:
                validate_instance(instance[key], child_schema, schema_file, f"{path}.{key}")
    elif isinstance(instance, list):
        minimum_items = schema.get("minItems")
        if minimum_items is not None and len(instance) < minimum_items:
            raise ContractError(f"{path} requires at least {minimum_items} items")
        for index, child in enumerate(instance):
            validate_instance(child, schema.get("items", {}), schema_file, f"{path}[{index}]")
    elif isinstance(instance, str):
        minimum_length = schema.get("minLength", 0)
        maximum_length = schema.get("maxLength", sys.maxsize)
        if len(instance) < minimum_length or len(instance) > maximum_length:
            raise ContractError(f"{path} has an invalid length")
        pattern = schema.get("pattern")
        if pattern and re.fullmatch(pattern, instance) is None:
            raise ContractError(f"{path} does not match {pattern}")
        if schema.get("format") == "uuid":
            try:
                UUID(instance)
            except ValueError as exc:
                raise ContractError(f"{path} is not a UUID") from exc
        if schema.get("format") == "date-time":
            try:
                datetime.fromisoformat(instance.replace("Z", "+00:00"))
            except ValueError as exc:
                raise ContractError(f"{path} is not an ISO-8601 timestamp") from exc
    elif isinstance(instance, int | float) and not isinstance(instance, bool):
        minimum = schema.get("minimum", instance)
        maximum = schema.get("maximum", instance)
        if instance < minimum or instance > maximum:
            raise ContractError(f"{path} is outside the allowed range")


def main() -> None:
    openapi = load_json(HTTP_CONTRACT)
    asyncapi = load_json(MESSAGE_CONTRACT)
    if openapi.get("openapi") != "3.1.0" or asyncapi.get("asyncapi") != "3.0.0":
        raise ContractError("OpenAPI 3.1.0 and AsyncAPI 3.0.0 are required")
    required_paths = {
        "/api/v1/catalog-summary",
        "/api/v1/model-families",
        "/api/v1/model-notes",
        "/api/v1/model-notes/{slug}",
        "/api/v1/safety-notes",
        "/api/v1/gan-progress/summary",
        "/api/v1/gan-progress/concepts",
        "/api/v1/gan-progress/runs",
        "/api/v1/gan-progress/runs/{slug}",
        "/api/v1/conditioned-generation/summary",
        "/api/v1/conditioned-generation/catalog",
        "/api/v1/conditioned-generation/jobs",
        "/api/v1/conditioned-generation/jobs/{id}",
        "/api/v1/conditioned-generation/comparisons",
    }
    if set(openapi.get("paths", {})) != required_paths:
        raise ContractError("The Sprint 1-3 HTTP surface differs from the allowlist")
    validate_references(openapi, HTTP_CONTRACT, openapi)
    validate_references(asyncapi, MESSAGE_CONTRACT, asyncapi)
    for schema_path in SCHEMA_DIR.glob("*.json"):
        schema = load_json(schema_path)
        validate_references(schema, schema_path, schema)

    requested_schema = SCHEMA_DIR / "generation-job-requested-v1.schema.json"
    requested_contract = load_json(requested_schema)
    valid_example = load_json(EXAMPLE_DIR / "generation-job-requested.valid.json")
    invalid_example = load_json(EXAMPLE_DIR / "generation-job-requested.invalid.json")
    validate_instance(valid_example, requested_contract, requested_schema)
    try:
        validate_instance(invalid_example, requested_contract, requested_schema)
    except ContractError:
        pass
    else:
        raise ContractError("The invalid message example was accepted")

    requested_v2_schema = SCHEMA_DIR / "generation-job-requested-v2.schema.json"
    requested_v2_contract = load_json(requested_v2_schema)
    valid_v2_example = load_json(EXAMPLE_DIR / "generation-job-requested-v2.valid.json")
    invalid_v2_example = load_json(EXAMPLE_DIR / "generation-job-requested-v2.invalid.json")
    validate_instance(valid_v2_example, requested_v2_contract, requested_v2_schema)
    try:
        validate_instance(invalid_v2_example, requested_v2_contract, requested_v2_schema)
    except ContractError:
        pass
    else:
        raise ContractError("The invalid conditioned-generation example was accepted")

    print("OK - OpenAPI 3.1, AsyncAPI 3.0, JSON Schema references and examples are valid")


if __name__ == "__main__":
    try:
        main()
    except ContractError as error:
        print(f"CONTRACT ERROR - {error}", file=sys.stderr)
        raise SystemExit(1) from error
