"""New focused offline checks, intentionally independent of accepted Identity tests."""
from contextlib import closing
import importlib.util
from pathlib import Path
import sqlite3
import tempfile
import unittest

ROOT = Path(__file__).resolve().parents[2]
spec = importlib.util.spec_from_file_location("recovery", ROOT / "practice/recovery/rehearse.py")
recovery = importlib.util.module_from_spec(spec)
spec.loader.exec_module(recovery)


class RecoveryChecks(unittest.TestCase):
    def test_end_to_end_baseline_restoration_and_cleanup(self):
        result = recovery.run()
        self.assertTrue(recovery.baseline(result["before"]))
        self.assertEqual(result["before"], result["backup"])
        self.assertEqual(result["before"], result["restored"])
        self.assertEqual(result["failed_state"]["columns"], recovery.BASE_COLUMNS + ["RecoveryNote"])
        self.assertEqual(result["writes_not_in_backup"], [])
        self.assertTrue(result["temporary_files_removed"])
        self.assertTrue(result["retained_failed_state_unchanged"])
        self.assertFalse(result["resume_application_authorized"])

    def test_later_write_is_preserved_in_failed_copy_not_magic_restored(self):
        result = recovery.run(late_write=True)
        self.assertEqual(result["writes_not_in_backup"], [[102, "Submitted", "post-backup-fixture"]])
        self.assertEqual(len(result["failed_state"]["rows"]), 2)
        self.assertEqual(result["restored"]["rows"], recovery.BASE_ROWS)
        self.assertTrue(result["temporary_files_removed"])

    def test_actual_saved_wrapper_is_not_executable_sql(self):
        with closing(sqlite3.connect(":memory:")) as db:
            with self.assertRaises(sqlite3.OperationalError):
                db.executescript((recovery.SOURCES / recovery.SEED).read_text())

    def test_extraction_preserves_sql_and_deliberate_error(self):
        seed = recovery.load_saved_sql(recovery.SOURCES / recovery.SEED, "seed.sql")
        change = recovery.load_saved_sql(recovery.SOURCES / recovery.CHANGE, "partial-change.sql")
        self.assertIn("NotAColumn", change)
        self.assertIn("-- Deliberate error", change)
        self.assertNotIn("Verified course plan", seed)
        self.assertNotIn("Purpose:", seed)
        with closing(sqlite3.connect(":memory:", isolation_level=None)) as db:
            db.executescript(seed)
            self.assertIn("NotAColumn", recovery.fail_partway(db, change))

    def test_unexpected_source_wrapper_fails_closed(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "fixture.sql"
            text = (recovery.SOURCES / recovery.SEED).read_text()
            for broken in (text.replace("Resource: seed.sql", "Resource: other.sql"),
                           text.replace(recovery.STAMP, "changed footer"),
                           "CREATE TABLE anything (id INTEGER);\n"):
                path.write_text(broken)
                with self.assertRaises(recovery.RehearsalError):
                    recovery.load_saved_sql(path, "seed.sql")

    def test_unrelated_sql_error_is_not_accepted_as_teaching_success(self):
        with closing(sqlite3.connect(":memory:", isolation_level=None)) as db:
            db.executescript(recovery.load_saved_sql(recovery.SOURCES / recovery.SEED, "seed.sql"))
            with self.assertRaisesRegex(recovery.RehearsalError, "Unexpected SQL error"):
                recovery.fail_partway(db, "INSERT INTO MissingTable VALUES (1);")

    def test_repaired_error_is_not_silently_counted_as_recovery(self):
        with closing(sqlite3.connect(":memory:", isolation_level=None)) as db:
            db.executescript(recovery.load_saved_sql(recovery.SOURCES / recovery.SEED, "seed.sql"))
            with self.assertRaisesRegex(recovery.RehearsalError, "unexpectedly succeeded"):
                recovery.fail_partway(db, "ALTER TABLE PurchaseRequests ADD COLUMN RecoveryNote TEXT;")

    def test_wrong_order_fails_without_accepting_expected_error_text(self):
        with closing(sqlite3.connect(":memory:", isolation_level=None)) as db:
            db.executescript(recovery.load_saved_sql(recovery.SOURCES / recovery.SEED, "seed.sql"))
            with self.assertRaisesRegex(recovery.RehearsalError, "partial DDL"):
                recovery.fail_partway(db, "INSERT INTO PurchaseRequests (NotAColumn) VALUES ('stop');")

    def test_corrupt_database_does_not_become_expected_failure(self):
        with tempfile.TemporaryDirectory() as temp:
            path = Path(temp) / "corrupt.db"
            path.write_bytes(b"not a SQLite database")
            with closing(sqlite3.connect(path)) as db:
                with self.assertRaises(sqlite3.DatabaseError):
                    recovery.state(db)


if __name__ == "__main__":
    unittest.main()
