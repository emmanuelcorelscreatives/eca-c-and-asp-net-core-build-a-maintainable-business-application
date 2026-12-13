"""Static L42–43 checks only: no process, socket, service or SQLite connection."""
import importlib.util
import json
from pathlib import Path
import unittest

ROOT = Path(__file__).resolve().parents[2]
PLANS = ROOT / "practice/deployment-contracts"
spec = importlib.util.spec_from_file_location("plans", PLANS / "check_plan.py")
plans = importlib.util.module_from_spec(spec)
spec.loader.exec_module(plans)


def fixture(name):
    return json.loads((PLANS / f"{name}.json").read_text())


class DeploymentContracts(unittest.TestCase):
    def test_local_worked_plan_is_not_runtime_acceptance(self):
        result = plans.assess(fixture("worked-local"))
        self.assertEqual(result["classification"], "declared-plan-consistent")
        self.assertFalse(result["execution_permitted"])
        self.assertFalse(result["verified_deployment"])

    def test_saved_production_fixed_url_plan_cannot_be_pasted_into_local_lab(self):
        result = plans.assess(fixture("input-mixed-contract"))
        self.assertEqual(result["classification"], "contract-mismatch")
        self.assertEqual(len(result["issues"]), 6)
        self.assertTrue(any(x.startswith("ports:") for x in result["issues"]))

    def test_compose_missing_handoff_is_not_synthesized(self):
        result = plans.assess(fixture("input-compose-unprovisioned"))
        self.assertEqual(result["classification"], "prerequisites-missing")
        self.assertEqual(len(result["missing_references"]), 11)
        self.assertIn("previous_image_compatibility", result["missing_references"])
        self.assertFalse(result["execution_permitted"])

    def test_references_never_prove_a_real_deployment(self):
        plan = fixture("input-compose-unprovisioned")
        for key in plans.assess(plan)["missing_references"]:
            plan[key] = "fictional-record-only"
        result = plans.assess(plan)
        self.assertEqual(result["classification"], "declared-plan-consistent")
        self.assertFalse(result["verified_deployment"])

    def test_previous_equal_to_expected_does_not_seed_the_change(self):
        plan = fixture("input-compose-unprovisioned")
        plan["previous_image"] = plan["expected_image"]
        self.assertEqual(plans.assess(plan)["classification"], "contract-mismatch")

    def test_native_plan_requires_its_own_app_and_content_root(self):
        result = plans.assess({"schema":plans.SCHEMA, "lane":"saved-l42-native"})
        self.assertEqual(len(result["missing_references"]), 9)
        self.assertIn("production_compatible_application", result["missing_references"])
        self.assertIn("content_root_plan", result["missing_references"])

    def test_unsupported_health_route_and_port_are_detected(self):
        plan = fixture("worked-local")
        plan.update(ready_path="/healthz/ready", planned_port=-1)
        result = plans.assess(plan)
        self.assertEqual(len(result["issues"]), 2)

    def test_unknown_lane_and_wrong_schema_fail_closed(self):
        for value in (None, [], {}, {"schema":plans.SCHEMA,"lane":"production-everywhere"}):
            with self.assertRaises(ValueError): plans.assess(value)

    def test_integrated_source_still_contains_declared_guard_and_contract(self):
        source = (ROOT / "src/PurchaseRequests.Web/Program.cs").read_text()
        for anchor in ('!builder.Environment.IsDevelopment()', 'GetValue<bool>("Lab:Enabled")',
                       'GetValue<int?>("Lab:Port")', 'UseUrls($"http://127.0.0.1:{port}")',
                       'GetConnectionString("DefaultConnection")', 'GetConnectionString("LabIdentity")',
                       'MapGet("/health/ready"', 'MapGet("/version"'):
            self.assertIn(anchor, source)

    def test_original_contract_markers_are_retained_not_rewritten(self):
        root = ROOT / "modules/08/lessons"
        l42 = next(root.glob("42-*/resources/01-*.txt")).read_text()
        for anchor in ('ASPNETCORE_ENVIRONMENT=Production', 'ASPNETCORE_URLS=http://127.0.0.1:5187',
                       'ASPNETCORE_URLS=http://127.0.0.1:5188'):
            self.assertIn(anchor, l42)
        l43 = next(root.glob("43-*/resources/02-*.txt")).read_text()
        for anchor in ('docker compose up -d --no-deps app', 'psql', '__EFMigrationsHistory'):
            self.assertIn(anchor, l43)
        self.assertFalse((ROOT / 'compose.yaml').exists())
        self.assertNotIn('Npgsql', (ROOT / 'src/PurchaseRequests.Infrastructure/PurchaseRequests.Infrastructure.csproj').read_text())


if __name__ == "__main__":
    unittest.main()
