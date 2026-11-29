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
        public void Level52MustUseBothGatesAndAvoidLevel47sCopiedRoute()
        {
            var level = Chapter3DraftAudit.Get(52);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(8));
            Assert.That(level.MoveLimit, Is.EqualTo(10));
            Assert.That(Chapter3AlternateSolutions.Get(52).Length,
                Is.EqualTo(9));
            Assert.That(level.ValidatePlayable(out string error), Is.True, error);
            Assert.That(LevelValidation.VerifySolution(level,
                out error, out _), Is.True, error);
            var proof = CampaignCertification.Prove(level, 52);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(8));
            Assert.That(Post40NoveltyAudit.Compare(47, 52,
                Chapter3DraftAudit.Get(47), level), Is.Null,
                "Level52 must not reproduce Level47's route and board.");

            var board = new BoardManager();
            board.Load(level);
            var gateOne = board.GetTerrain(new GridPosition(2, 2));
            var gateTwo = board.GetTerrain(new GridPosition(4, 3));
            Assert.That(gateOne.Type, Is.EqualTo(PieceType.Gate));
            Assert.That(gateTwo.Type, Is.EqualTo(PieceType.Gate));
            var openedSteps = new System.Collections.Generic.List<int>();
            var closedSteps = new System.Collections.Generic.List<int>();
            var redDeliveries = 0;
            var blueDeliveries = 0;
            int step = 0, multi = 0;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new System.Collections.Generic.HashSet<int>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.Move)
                        moved.Add(action.PieceId);
                    if (action.Type == BoardActionType.GateOpened)
                        openedSteps.Add(step);
                    if (action.Type == BoardActionType.GateClosed)
                        closedSteps.Add(step);
                    if (action.Type == BoardActionType.Deliver)
                    {
                        if (board.Pieces[action.PieceId].Color == PieceColor.Red)
                            redDeliveries++;
                        if (board.Pieces[action.PieceId].Color == PieceColor.Blue)
                            blueDeliveries++;
                    }
                }
                if (step == 5)
                    Assert.That(blueDeliveries, Is.EqualTo(1),
                        "Blue must clear gate two before it closes.");
                if (moved.Count >= 2) multi++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(openedSteps, Is.EqualTo(new[] { 1, 2 }));
            Assert.That(closedSteps, Is.EqualTo(new[] { 6 }));
            Assert.That(redDeliveries, Is.EqualTo(2));
            Assert.That(blueDeliveries, Is.EqualTo(1));
            Assert.That(multi, Is.GreaterThanOrEqualTo(3));

            var slower = new BoardManager();
            slower.Load(level);
            foreach (var tap in Chapter3AlternateSolutions.Get(52))
            {
                Assert.That(slower.RequestMove(tap), Is.True);
                Assert.That(slower.LastReactionWasCancelled, Is.False);
                Assert.That(slower.Actions.Count, Is.GreaterThan(0));
                slower.CompleteResolution();
            }
            Assert.That(slower.State, Is.EqualTo(GameState.Won));
        }

        [Test]
        public void Level56MustHaveColorHandoffAndAvoidTheLevel48Copy()
        {
            var level = Chapter3DraftAudit.Get(56);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(7));
            Assert.That(level.MoveLimit, Is.EqualTo(9));
            Assert.That(Chapter3AlternateSolutions.Get(56).Length,
                Is.EqualTo(8));
            Assert.That(level.ValidatePlayable(out string error), Is.True, error);
            Assert.That(LevelValidation.VerifySolution(level,
                out error, out _), Is.True, error);
            var proof = CampaignCertification.Prove(level, 56);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(7));
            Assert.That(Post40NoveltyAudit.Compare(48, 56,
                Chapter3DraftAudit.Get(48), level), Is.Null,
                "A red-to-yellow handoff must differ from the old copied board.");

            var board = new BoardManager();
            board.Load(level);
            int step = 0, redDeliveries = 0, yellowDeliveries = 0;
            int multi = 0;
            bool firstTapHandoff = false;
            bool firstTapOpenedGate = false;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new System.Collections.Generic.HashSet<int>();
                var movedColors = new System.Collections.Generic.HashSet<PieceColor>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.Move)
                    {
                        moved.Add(action.PieceId);
                        movedColors.Add(board.Pieces[action.PieceId].Color);
                    }
                    if (action.Type == BoardActionType.Deliver)
                    {
                        if (board.Pieces[action.PieceId].Color == PieceColor.Red)
                            redDeliveries++;
                        if (board.Pieces[action.PieceId].Color == PieceColor.Yellow)
                            yellowDeliveries++;
                    }
                    if (step == 1 && action.Type == BoardActionType.GateOpened)
                        firstTapOpenedGate = true;
                }
                if (step == 1)
                    firstTapHandoff = movedColors.Contains(PieceColor.Red) &&
                        movedColors.Contains(PieceColor.Yellow) &&
                        yellowDeliveries == 1;
                if (moved.Count >= 2) multi++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(firstTapHandoff, Is.True,
                "Red's push must redirect yellow and deliver a yellow target.");
            Assert.That(firstTapOpenedGate, Is.True);
            Assert.That(redDeliveries, Is.EqualTo(2));
            Assert.That(yellowDeliveries, Is.EqualTo(2));
            Assert.That(multi, Is.GreaterThanOrEqualTo(3));

            var slower = new BoardManager();
            slower.Load(level);
            foreach (var tap in Chapter3AlternateSolutions.Get(56))
            {
                Assert.That(slower.RequestMove(tap), Is.True);
                Assert.That(slower.LastReactionWasCancelled, Is.False);
                Assert.That(slower.Actions.Count, Is.GreaterThan(0));
                slower.CompleteResolution();
            }
            Assert.That(slower.State, Is.EqualTo(GameState.Won));
        }

        [Test]
        public void Level57MustRewardGateFirstAndASharedConvoyInsteadOfLevel45Copy()
        {
            var level = Chapter3DraftAudit.Get(57);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(7));
            Assert.That(level.MoveLimit, Is.EqualTo(9));
            Assert.That(Chapter3AlternateSolutions.Get(57).Length,
                Is.EqualTo(8));
            Assert.That(level.ValidatePlayable(out string error), Is.True, error);
            Assert.That(LevelValidation.VerifySolution(level,
                out error, out _), Is.True, error);
            var proof = CampaignCertification.Prove(level, 57);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(7));
            Assert.That(Post40NoveltyAudit.Compare(45, 57,
                Chapter3DraftAudit.Get(45), level), Is.Null,
                "The new puzzle must not share Level45's opening lane.");

            var board = new BoardManager();
            board.Load(level);
            int step = 0, deliveredTargets = 0, multiPieceTaps = 0;
            int otherDeliveries = 0;
            bool openedOnFirstTap = false;
            bool thirdTapConvoy = false;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new System.Collections.Generic.HashSet<int>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.Move)
                        moved.Add(action.PieceId);
                    if (step == 1 && action.Type == BoardActionType.GateOpened)
                        openedOnFirstTap = true;
                    if (action.Type == BoardActionType.Deliver)
                    {
                        if (level.IsTargetColor(board.Pieces[action.PieceId].Color))
                            deliveredTargets++;
                        else otherDeliveries++;
                    }
                }
                if (step == 3) thirdTapConvoy = moved.Count == 4;
                if (moved.Count >= 2) multiPieceTaps++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(openedOnFirstTap, Is.True);
            Assert.That(thirdTapConvoy, Is.True,
                "The red piece should set off a four-piece chain after preparation.");
            Assert.That(deliveredTargets, Is.EqualTo(3));
            Assert.That(otherDeliveries, Is.EqualTo(1));
            Assert.That(multiPieceTaps, Is.GreaterThanOrEqualTo(4));

            var alternative = new BoardManager();
            alternative.Load(level);
            foreach (var tap in Chapter3AlternateSolutions.Get(57))
            {
                Assert.That(alternative.RequestMove(tap), Is.True);
                Assert.That(alternative.LastReactionWasCancelled, Is.False);
                Assert.That(alternative.Actions.Count, Is.GreaterThan(0));
                alternative.CompleteResolution();
            }
            Assert.That(alternative.State, Is.EqualTo(GameState.Won));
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
