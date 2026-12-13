#!/usr/bin/env python3
"""Classify a synthetic L42–43 handoff plan, without executing any command.

This checks the declared contract, not whether an app/host/database exists or works.
"""
import argparse
import json
from pathlib import Path

SCHEMA = "csharp-stage7-plan-v1"


def assess(plan):
    if not isinstance(plan, dict) or plan.get("schema") != SCHEMA:
        raise ValueError("Expected a csharp-stage7-plan-v1 object")
    lane = plan.get("lane")
    if lane not in ("integrated-local", "saved-l42-native", "saved-l43-compose"):
        raise ValueError("Unknown lane; do not guess a deployment contract")
    issues = []
    if lane == "integrated-local":
        required = {
            "environment": "Development", "lab_enabled": True,
            "url_control": "Lab__Port", "bind": "127.0.0.1",
            "provider": "SQLite", "databases": ["DefaultConnection", "LabIdentity"],
            "contexts": ["AppDbContext", "LabIdentityDbContext"],
            "ready_path": "/health/ready", "version_path": "/version",
            "launch": "dotnet-run-project",
        }
        for key, expected in required.items():
            if plan.get(key) != expected:
                issues.append(f"{key}: expected {expected!r}")
        expected, actual = plan.get("expected_port"), plan.get("planned_port")
        if type(expected) is not int or type(actual) is not int or not (0 <= expected <= 65535 and 0 <= actual <= 65535):
            issues.append("ports: use integers 0–65535, not a URL or credential")
        elif expected == 0:
            if actual != 0:
                issues.append("ports: OS-assigned plan must read actual bound address; do not guess a fixed probe port")
        elif actual != expected:
            issues.append("ports: planned listener differs from expected probe port")
        missing = []
    else:
        # Required are evidence REFERENCES, not raw credentials or shell commands.
        required = ("deployment_record", "reviewed_recovery_procedure", "artifact_identity",
                    "target_configuration", "migration_inventory", "authenticated_smoke_procedure")
        if lane == "saved-l42-native":
            required += ("production_compatible_application", "content_root_plan", "port_ownership")
        else:
            required += ("compose_definition", "tested_image_identity", "previous_image_compatibility",
                         "postgresql_application_provider", "database_retention_plan")
        missing = [key for key in required if not isinstance(plan.get(key), str) or not plan[key].strip()]
        if lane == "saved-l43-compose" and plan.get("expected_image") == plan.get("previous_image"):
            issues.append("images: approved and previous references must differ to model the seeded mismatch")
    return {
        "lane": lane, "classification": "contract-mismatch" if issues else
        ("prerequisites-missing" if missing else "declared-plan-consistent"),
        "issues": issues, "missing_references": missing,
        "execution_permitted": False, "verified_deployment": False,
        "meaning": "Synthetic paper-plan assessment only; reference existence/content, runtime identity, health, migrations and business behavior are unverified.",
    }


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("input", type=Path, help="Synthetic JSON plan, never secrets or live configuration")
    args = parser.parse_args()
    try:
        result = assess(json.loads(args.input.read_text()))
    except (ValueError, OSError) as error:
        parser.exit(2, f"Invalid input: {error}\n")
    print(json.dumps(result, indent=2))
    # A classified bad teaching plan is a successful assessment, not a deployment pass.


if __name__ == "__main__":
    main()
