using System.Linq;
using NUnit.Framework;
using Shift.Game.Editor;

namespace Shift.Game.Tests
{
    /// <summary>
    /// Audit's own correctness tests. Finding repeated design patterns is
    /// intentionally not a gameplay acceptance pass or a Perfect certificate.
    /// </summary>
    public sealed class Post40NoveltyAuditTests
    {
        [Test]
        public void IdenticalBoardAndRouteIsAlwaysHighRisk()
        {
            var level = Chapter5Drafts.Get(91);
            Assert.That(level, Is.Not.Null);
            var finding = Post40NoveltyAudit.Compare(91, 91, level, level);
            Assert.That(finding, Is.Not.Null);
            Assert.That(finding.severity, Is.EqualTo("HIGH"));
            Assert.That(finding.placementSimilarity, Is.EqualTo(1f));
            Assert.That(finding.solutionSimilarity, Is.EqualTo(1f));
        }

        [Test]
        public void CrossChapterAuditIncludesAllDraftsAndIsReadOnly()
        {
            var report = Post40NoveltyAudit.BuildReport();
            Assert.That(report.levelsExamined, Is.EqualTo(60));
            Assert.That(report.comparisons, Is.EqualTo(1770));
            Assert.That(report.levelRhythms.Count, Is.EqualTo(60),
                "Each draft level needs a reaction-rhythm report.");
            foreach (var row in report.levelRhythms)
            {
                Assert.That(row.optimalTaps, Is.GreaterThan(0));
                Assert.That(row.longestSoloRun, Is.InRange(0, row.optimalTaps));
                Assert.That(row.multiPieceTapsInFinalThird,
                    Is.InRange(0, row.optimalTaps));
            }
            Assert.That(report.loadOrReplayErrors, Is.Empty,
                "Fix a missing asset or a BoardManager replay before reviewing similarities.");
            Assert.That(report.status, Does.Contain("NOT UNITY OR PLAYER CERTIFICATION"));
            foreach (var pair in report.findings)
            {
                Assert.That(pair.first, Is.InRange(41, 100));
                Assert.That(pair.second, Is.InRange(41, 100));
                Assert.That(pair.first, Is.LessThan(pair.second));
                Assert.That(pair.placementSimilarity, Is.InRange(0f, 1f));
                Assert.That(pair.solutionSimilarity, Is.InRange(0f, 1f));
                Assert.That(pair.decisionSimilarity, Is.InRange(0f, 1f));
            }
        }

        [Test]
        public void LevelNinetyCopyAndWorldMilestoneMatchTheSingleGate()
        {
            var level = Chapter5Drafts.Get(90);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.Placements.Count(p => p.type == PieceType.Gate),
                Is.EqualTo(1), "This copy-only repair does not invent a second gate.");
            Assert.That(level.Placements.Count(p => p.type == PieceType.Switch),
                Is.EqualTo(1));
            Assert.That(level.DisplayTitle, Is.EqualTo("90 - The Junction"));
            Assert.That(ChapterDraftLocalization.TryTitle(
                level, GameLanguage.Turkish, out string trTitle), Is.True);
            Assert.That(trTitle, Is.EqualTo("90 - Kavşak"));
            Assert.That(ChapterDraftLocalization.TryInstruction(
                level, GameLanguage.Turkish, out string trHint), Is.True);
            Assert.That(ChapterDraftLocalization.TryInstruction(
                level, GameLanguage.English, out string enHint), Is.True);
            Assert.That(trHint, Does.Contain("Tek kapıyı"));
            Assert.That(enHint, Does.Contain("single gate"));

            var chapter = ChapterJourneyCatalog.ForLevel(90);
            Assert.That(chapter, Is.Not.Null);
            var beat = chapter.beats.First(b => b.level == 90);
            Assert.That(beat.nameTr, Is.EqualTo("Kavşak"));
            Assert.That(beat.nameEn, Is.EqualTo("The Junction"));
            Assert.That(beat.worldEn, Does.Contain("single gateway"));
        }
    }
}
