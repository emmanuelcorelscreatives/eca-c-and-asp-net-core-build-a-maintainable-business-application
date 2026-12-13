"""Structural source/material checks; no release, app, manual or independent PASS."""
from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[2]
CAP = ROOT / 'practice/capstone'
LESSONS = ROOT / 'modules/09/lessons'


class CapstoneMaterials(unittest.TestCase):
    def test_full_saved_requirement_ids_and_wording_preserved_in_map(self):
        original = next(LESSONS.glob('44-*/resources/*')).read_text()
        rows = [tuple(x.strip() for x in l.split('|')[1:3]) for l in original.splitlines()
                if l.startswith(('| J', '| S'))]
        mapped = (CAP / 'REQUIREMENTS.md').read_text()
        actual = [tuple(x.strip() for x in l.split('|')[1:3]) for l in mapped.splitlines()
                  if l.startswith(('| J', '| S'))]
        self.assertEqual(actual, rows)
        self.assertEqual(len(rows), 31)

    def test_all_six_lessons_have_specific_companion_and_limits(self):
        for number in range(44,50):
            page = next(LESSONS.glob(f'{number}-*/README.md')).read_text()
            self.assertIn('Integrated capstone companion', page)
            self.assertIn('does not establish candidate acceptance', page)
            self.assertIn('practice/capstone/', page)

    def test_all_new_and_changed_markdown_links_resolve(self):
        pages = list(CAP.rglob('*.md')) + [ROOT / 'README.md', ROOT / 'practice/EXERCISES.md']
        pages += [next(LESSONS.glob(f'{n}-*/README.md')) for n in range(44,50)]
        for page in pages:
            for link in re.findall(r'\]\(([^ )]+)\)', page.read_text()):
                if '://' not in link and not link.startswith('#'):
                    self.assertTrue((page.parent / link).exists(), (page,link))

    def test_five_release_document_roles_but_no_app_or_fabricated_commit_file(self):
        self.assertEqual({p.name for p in (CAP / 'release').iterdir()},
                         {'START-HERE.md','EVIDENCE.md','DECISIONS.md','RECOVERY.md','HANDOVER.md'})
        self.assertFalse((CAP / 'app').exists())
        self.assertFalse((CAP / 'commit.txt').exists())

    def test_candidate_ledger_has_seven_unrun_entries(self):
        ledger = (CAP / 'release/EVIDENCE.md').read_text()
        for n in range(1,8):
            row = next(line for line in ledger.splitlines() if line.startswith(f'| {n:02d} |'))
            self.assertIn('| Not run |', row)
        self.assertIn('Missing-token 400', ledger)
        self.assertIn('no decision/history or version change', ledger)

    def test_form_caveats_match_existing_source_without_claiming_accessibility(self):
        source = (ROOT / 'src/PurchaseRequests.Web/Pages/Admin/Requests/Review.cshtml').read_text()
        model = (ROOT / 'src/PurchaseRequests.Web/Pages/Admin/Requests/Review.cshtml.cs').read_text()
        for anchor in ('asp-validation-summary="All"', 'asp-for="Reason"', 'maxlength="500"', 'asp-for="Version"'):
            self.assertIn(anchor, source)
        self.assertIn('StatusMessage = $"Request {id}', model)
        notes = (CAP / 'KEYBOARD-REVIEW.md').read_text()
        self.assertIn('field and model', notes)
        self.assertIn('not run', notes)
        self.assertIn('server also', notes)

    def test_independent_attempt_cannot_be_replaced_by_paper_plan(self):
        review = (CAP / 'INDEPENDENT-REVIEW.md').read_text()
        for term in ('different person', 'scripted classifier', 'all hints', 'unaided', 'blocked', 'Eight-stage'):
            self.assertIn(term, review)
        for n in range(1,10):
            self.assertIn(f'| {n}.', review)

    def test_example_has_explicit_hold_not_synthetic_success(self):
        text = (CAP / 'README.md').read_text()
        for term in ('fictional', 'hold the candidate', 'revision A', 'revision B', 'two explicit contexts', 'not live output'):
            self.assertIn(term, text)

    def test_native_and_paired_restore_boundaries_are_retained(self):
        text = (CAP / 'release/RECOVERY.md').read_text()
        for term in ('standalone', 'both stores', 'not a known consistent pair', 'No tested paired-store', 'not backup restore', 'Neither release readiness'):
            self.assertIn(term, text)
        start = (CAP / 'release/START-HERE.md').read_text()
        self.assertIn('No publish command was run here', start)
        self.assertIn('source checkout and `dotnet run` do not', start)

    def test_no_executable_acceptance_classifier_is_added(self):
        self.assertTrue(all(p.suffix == '.md' for p in CAP.rglob('*') if p.is_file()))
        self.assertNotIn('release', (ROOT / '.gitignore').read_text().splitlines())


if __name__ == '__main__':
    unittest.main()
