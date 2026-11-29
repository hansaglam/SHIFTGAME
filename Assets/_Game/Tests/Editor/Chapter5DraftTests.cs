using System.Collections.Generic;
using NUnit.Framework;
using Shift.Game.Editor;

namespace Shift.Game.Tests
{
    // Engine-level proof contracts for 20 new design candidates.
    // Real player enjoyment and device acceptance are later release gates.
    public sealed class Chapter5DraftTests
    {
        [Test]
        public void TwentyLevelsMustHaveShortestProofAndLongerWinningRoute()
        {
            var layouts = new HashSet<string>();
            for (int n = 81; n <= 100; n++)
            {
                var level = Chapter5Drafts.Get(n);
                Assert.That(level, Is.Not.Null, "Missing Level " + n);
                Assert.That(level.ValidatePlayable(out string message), Is.True,
                    "Level " + n + ": " + message);
                Assert.That(level.MoveLimit, Is.EqualTo(level.KnownSolutionLength + 2));
                Assert.That(LevelValidation.VerifySolution(level, out message,
                    out int maxReactionDepth), Is.True, message);
                Assert.That(maxReactionDepth, Is.GreaterThanOrEqualTo(3),
                    "No meaningful chain presentation in " + n);
                var proof = CampaignCertification.Prove(level, n);
                Assert.That(proof.complete, Is.True,
                    "Level " + n + " not proven: " + proof.error);
                Assert.That(proof.minimum, Is.EqualTo(level.KnownSolutionLength),
                    "Level " + n + " recorded solution is not shortest.");
                Assert.That(Chapter5Drafts.CheckAlternate(level, n, out message),
                    Is.True, "Level " + n + ": " + message);
                Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                    level, level.KnownSolution), Is.GreaterThanOrEqualTo(1),
                    "The remote signal must move an actual normal piece: Level " + n);
                var definedChannels = new HashSet<int>();
                foreach (var placement in level.Placements)
                    if (placement.type == PieceType.Resonance)
                        definedChannels.Add(placement.channel);
                Assert.That(definedChannels.SetEquals(
                    Chapter5Drafts.ProductiveResonanceChannels(
                        level, level.KnownSolution)), Is.True,
                    "Every displayed Resonance pair must cause a real " +
                    "remote movement in Level " + n);
                var profile = Post40QualityAudit.AnalyzeRhythm(
                    level, level.KnownSolution);
                Assert.That(profile.longestSinglePieceRun, Is.LessThan(4),
                    "Long filler run in Level " + n);
                Assert.That(level.VerifiedOptimalMoveCount, Is.Null,
                    "Do not enable Perfect rewards for unreviewed content.");

                // Layout must actually be different, not a new file name
                // attached to identical tiles from a prior draft level.
                var signature = level.Width + "x" + level.Height + ":";
                foreach (var tile in level.Placements)
                    signature += (int)tile.type + "," + (int)tile.color +
                        "," + (int)tile.direction + "," + tile.position.x +
                        "," + tile.position.y + "," + tile.channel + "," +
                        tile.initialOpen + ";";
                Assert.That(layouts.Add(signature), Is.True,
                    "Duplicated Chapter 5 board at level " + n);
            }
        }

        [Test]
        public void DifficultyShouldRiseThroughChoicesNotHugeMoveBudgets()
        {
            for (int n = 81; n <= 100; n++)
            {
                var l = Chapter5Drafts.Get(n);
                Assert.That(l, Is.Not.Null);
                Assert.That(l.Width, Is.LessThanOrEqualTo(8));
                Assert.That(l.Height, Is.LessThanOrEqualTo(8));
                Assert.That(l.KnownSolutionLength, Is.InRange(7, 10));
                Assert.That(l.MoveLimit, Is.LessThanOrEqualTo(12));
                Assert.That(l.ResolvedTargetColors.Count, Is.InRange(2, 3));
            }
        }

        [Test]
        public void Level93MustOpenTheGateBeforeTheSecondPulseMovesYellow()
        {
            var level = Chapter5Drafts.Get(93);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(9));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(93).Length,
                Is.EqualTo(10));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            Assert.That(Chapter5Drafts.CheckAlternate(
                level, 93, out error), Is.True, error);
            var proof = CampaignCertification.Prove(level, 93);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(9));
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                level, level.KnownSolution), Is.EqualTo(2));
            Assert.That(Chapter5Drafts.ProductiveResonanceChannels(
                level, level.KnownSolution).SetEquals(new[] { 1 }), Is.True);

            var board = new BoardManager();
            board.Load(level);
            var gate = board.GetTerrain(new GridPosition(3, 4));
            Assert.That(gate, Is.Not.Null);
            Assert.That(gate.Type, Is.EqualTo(PieceType.Gate));
            Assert.That(gate.Channel, Is.EqualTo(2));
            Assert.That(gate.GateOpen, Is.False);
            int step = 0, usefulPulses = 0;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                if (step == 1)
                {
                    Assert.That(board.GetOccupant(new GridPosition(3, 3)),
                        Is.Not.Null, "Yellow must stop at the closed gate.");
                    Assert.That(gate.GateOpen, Is.False);
                }
                if (step == 2)
                {
                    int openIndex = -1, pulseIndex = -1,
                        remoteMoveIndex = -1;
                    for (int i = 0; i < board.Actions.Count; i++)
                    {
                        var action = board.Actions[i];
                        if (action.Type == BoardActionType.GateOpened &&
                            action.PieceId == gate.Id) openIndex = i;
                        if (action.Type == BoardActionType.ResonancePulse &&
                            action.To == new GridPosition(3, 3)) pulseIndex = i;
                        if (action.Type == BoardActionType.Move &&
                            action.PieceId == 2 &&
                            action.From == new GridPosition(3, 3) &&
                            action.To == new GridPosition(3, 4))
                            remoteMoveIndex = i;
                    }
                    Assert.That(openIndex, Is.GreaterThanOrEqualTo(0));
                    Assert.That(pulseIndex, Is.GreaterThan(openIndex));
                    Assert.That(remoteMoveIndex, Is.GreaterThan(pulseIndex),
                        "The same decision must open the gate, signal yellow, " +
                        "and move it remotely through the gate.");
                    usefulPulses++;
                }
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(usefulPulses, Is.EqualTo(1));
        }

        [Test]
        public void Level99SecondGateMustBeOpenedBeforeRedCanCrossIt()
        {
            var level = Chapter5Drafts.Get(99);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(10));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            Assert.That(Chapter5Drafts.CheckAlternate(
                level, 99, out error), Is.True, error);
            var proof = CampaignCertification.Prove(level, 99);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(10));

            var board = new BoardManager();
            board.Load(level);
            var gate = board.GetTerrain(new GridPosition(3, 3));
            Assert.That(gate, Is.Not.Null);
            Assert.That(gate.Type, Is.EqualTo(PieceType.Gate));
            Assert.That(gate.Channel, Is.EqualTo(2));
            Assert.That(gate.GateOpen, Is.False);
            bool openedOnSecondTap = false;
            bool crossedOnFourthTap = false;
            int step = 0;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                foreach (var action in board.Actions)
                {
                    if (step == 2 &&
                        action.Type == BoardActionType.GateOpened &&
                        action.PieceId == gate.Id)
                        openedOnSecondTap = true;
                    if (step == 4 &&
                        action.Type == BoardActionType.Move &&
                        action.To == new GridPosition(3, 3) &&
                        action.PieceId == 1)
                        crossedOnFourthTap = true;
                }
                if (step == 2) Assert.That(gate.GateOpen, Is.True);
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(openedOnSecondTap, Is.True);
            Assert.That(crossedOnFourthTap, Is.True,
                "Level99 second gate must constrain the red route, " +
                "not merely animate a switch.");
        }

        [Test]
        public void Level91MustDeliverBlueViaTheSecondRemoteChannel()
        {
            var level = Chapter5Drafts.Get(91);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(8));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(91).Length,
                Is.EqualTo(9));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            var proof = CampaignCertification.Prove(level, 91);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(8));
            Assert.That(Chapter5Drafts.CheckAlternate(level, 91,
                out error), Is.True, error);
            Assert.That(Chapter5Drafts.ProductiveResonanceChannels(
                level, level.KnownSolution).SetEquals(new[] { 1, 2 }),
                Is.True);
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                level, level.KnownSolution), Is.EqualTo(2));

            var board = new BoardManager();
            board.Load(level);
            var pulseSteps = new List<int>();
            var opened = new HashSet<int>();
            bool remoteBlueDeliveredOnFourthTap = false;
            int multi = 0, step = 0;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new HashSet<int>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.ResonancePulse)
                        pulseSteps.Add(step);
                    if (action.Type == BoardActionType.GateOpened)
                        opened.Add(board.Pieces[action.PieceId].Channel);
                    if (action.Type == BoardActionType.Move)
                        moved.Add(action.PieceId);
                    if (step == 4 &&
                        action.Type == BoardActionType.Deliver &&
                        action.PieceId == 14)
                        remoteBlueDeliveredOnFourthTap = true;
                }
                if (moved.Count >= 2) multi++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(pulseSteps, Is.EqualTo(new[] { 1, 4 }));
            Assert.That(opened.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(remoteBlueDeliveredOnFourthTap, Is.True);
            Assert.That(multi, Is.GreaterThanOrEqualTo(4));
        }

        [Test]
        public void Level92MustOpenTwoDifferentGateChannelsFromDistinctDecisions()
        {
            var level = Chapter5Drafts.Get(92);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(8));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(92).Length,
                Is.EqualTo(9));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            var proof = CampaignCertification.Prove(level, 92);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(8));
            Assert.That(Chapter5Drafts.CheckAlternate(level, 92,
                out error), Is.True, error);
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                level, level.KnownSolution), Is.EqualTo(2));

            var board = new BoardManager();
            board.Load(level);
            int step = 0;
            var openedChannels = new HashSet<int>();
            var openingSteps = new List<int>();
            var pulseSteps = new List<int>();
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.ResonancePulse)
                        pulseSteps.Add(step);
                    if (action.Type == BoardActionType.GateOpened)
                    {
                        openingSteps.Add(step);
                        openedChannels.Add(board.Pieces[action.PieceId].Channel);
                    }
                }
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(openedChannels.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(pulseSteps, Is.EqualTo(new[] { 1, 3 }));
            Assert.That(openingSteps, Is.EqualTo(new[] { 3, 4 }),
                "Remote yellow should open the first gate before the yellow " +
                "helper opens the second.");
            var overlaps = Chapter5Drafts.ScanMotifSimilarities(.75f);
            Assert.That(overlaps.candidatePairs.Exists(pair =>
                pair.first == 85 && pair.second == 92), Is.False,
                "Prevent a return to the Level85 decision motif.");
        }

        [Test]
        public void Level95MustUseOrderedGatesAndARealTwoColorFinalHandoff()
        {
            var level = Chapter5Drafts.Get(95);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(7));
            Assert.That(level.MoveLimit, Is.EqualTo(9));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(95).Length,
                Is.EqualTo(8));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            Assert.That(Chapter5Drafts.CheckAlternate(level, 95,
                out error), Is.True, error);
            var proof = CampaignCertification.Prove(level, 95);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(7),
                "New board's optimality must be proven inside Unity.");

            Assert.That(Chapter5Drafts.ProductiveResonanceChannels(
                level, level.KnownSolution).SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                level, level.KnownSolution), Is.EqualTo(2));
            Assert.That(Post40QualityAudit.AnalyzeRhythm(
                level, level.KnownSolution).longestSinglePieceRun,
                Is.LessThanOrEqualTo(3));
            Assert.That(Post40NoveltyAudit.Compare(91, 95,
                Chapter5Drafts.Get(91), level), Is.Null,
                "Level95 must not revert to Level91's board or path.");

            var board = new BoardManager();
            board.Load(level);
            var gateOne = board.GetTerrain(new GridPosition(5, 4));
            var gateTwo = board.GetTerrain(new GridPosition(2, 2));
            Assert.That(gateOne, Is.Not.Null);
            Assert.That(gateOne.Type, Is.EqualTo(PieceType.Gate));
            Assert.That(gateOne.Channel, Is.EqualTo(1));
            Assert.That(gateTwo, Is.Not.Null);
            Assert.That(gateTwo.Type, Is.EqualTo(PieceType.Gate));
            Assert.That(gateTwo.Channel, Is.EqualTo(2));
            Assert.That(gateOne.GateOpen, Is.False);
            Assert.That(gateTwo.GateOpen, Is.False);

            int step = 0;
            var pulses = new List<int>();
            var openedChannels = new HashSet<int>();
            int penultimateRedDeliveries = 0;
            int lastTapBlueAndYellowDeliveries = 0;
            foreach (var tap in level.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var deliveredColors = new HashSet<PieceColor>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.ResonancePulse)
                        pulses.Add(step);
                    if (action.Type == BoardActionType.GateOpened)
                        openedChannels.Add(board.Pieces[action.PieceId].Channel);
                    if (action.Type == BoardActionType.Deliver)
                        deliveredColors.Add(board.Pieces[action.PieceId].Color);
                }
                if (step == 1) Assert.That(gateOne.GateOpen, Is.True,
                    "Yellow preparation must open gate one.");
                if (step == 3) Assert.That(gateTwo.GateOpen, Is.True,
                    "Blue must open gate two before the red push.");
                if (step == 4 && deliveredColors.Contains(PieceColor.Red))
                    penultimateRedDeliveries++;
                if (step == 7 &&
                    deliveredColors.Contains(PieceColor.Blue) &&
                    deliveredColors.Contains(PieceColor.Yellow))
                    lastTapBlueAndYellowDeliveries++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(pulses, Is.EqualTo(new[] { 2, 7 }));
            Assert.That(openedChannels.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(penultimateRedDeliveries, Is.EqualTo(1));
            Assert.That(lastTapBlueAndYellowDeliveries, Is.EqualTo(1),
                "Final blue signal should both deliver blue and move yellow to its exit.");
            Assert.That(Chapter5Drafts.AlternateWinningRoute(95)[2],
                Is.EqualTo(new GridPosition(6, 0)),
                "The slower route may manually advance the distant yellow receiver.");
        }

        [Test]
        public void Level97MustUseBothRemoteSignalsAndTheYellowConvoy()
        {
            var level = Chapter5Drafts.Get(97);
            Assert.That(level, Is.Not.Null);
            Assert.That(level.KnownSolutionLength, Is.EqualTo(9));
            Assert.That(level.MoveLimit, Is.EqualTo(11));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(97).Length,
                Is.EqualTo(10));
            Assert.That(LevelValidation.VerifySolution(level,
                out string error, out _), Is.True, error);
            Assert.That(Chapter5Drafts.CheckAlternate(level, 97,
                out error), Is.True, error);
            var proof = CampaignCertification.Prove(level, 97);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(9));
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                level, level.KnownSolution), Is.EqualTo(2));

            var board = new BoardManager();
            board.Load(level);
            var signalChannels = new HashSet<int>();
            var pulseSteps = new List<int>();
            var yellowDeliveries = new List<int>();
            int multi = 0, yellowTargets = 0, tapNumber = 0;
            foreach (var p in level.Placements)
                if (p.type == PieceType.Normal &&
                    p.color == PieceColor.Yellow)
                    yellowTargets++;
            Assert.That(yellowTargets, Is.EqualTo(2));
            foreach (var tap in level.KnownSolution)
            {
                tapNumber++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new HashSet<int>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.Move)
                        moved.Add(action.PieceId);
                    if (action.Type == BoardActionType.ResonancePulse)
                    {
                        signalChannels.Add(board.Pieces[action.PieceId].Channel);
                        pulseSteps.Add(tapNumber);
                    }
                    if (action.Type == BoardActionType.Deliver &&
                        board.Pieces[action.PieceId].Color == PieceColor.Yellow)
                        yellowDeliveries.Add(tapNumber);
                }
                if (moved.Count > 1) multi++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(multi, Is.GreaterThanOrEqualTo(5));
            Assert.That(signalChannels.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(pulseSteps, Is.EqualTo(new[] { 1, 6 }));
            Assert.That(yellowDeliveries, Is.EqualTo(new[] { 8, 9 }));
            Assert.That(Post40QualityAudit.AnalyzeRhythm(
                level, level.KnownSolution).longestSinglePieceRun,
                Is.LessThanOrEqualTo(2));
            var overlap = Chapter5Drafts.ScanMotifSimilarities(.75f);
            Assert.That(overlap.candidatePairs.Exists(pair =>
                pair.first == 95 && pair.second == 97), Is.False,
                "Do not restore identical 95/97 player-decision rhythms.");
        }

        [Test]
        public void HundredMustProduceTripleDeliveryAfterTwoMeaningfulRemoteDependencies()
        {
            var l = Chapter5Drafts.Get(100);
            Assert.That(l, Is.Not.Null);
            Assert.That(l.KnownSolutionLength, Is.EqualTo(8));
            Assert.That(l.MoveLimit, Is.EqualTo(10));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(100).Length,
                Is.EqualTo(9));
            Assert.That(l.ResolvedTargetColors.Count, Is.EqualTo(3));
            Assert.That(LevelValidation.VerifySolution(l,
                out string error, out _), Is.True, error);
            Assert.That(Chapter5Drafts.CheckAlternate(
                l, 100, out error), Is.True, error);
            var proof = CampaignCertification.Prove(l, 100);
            Assert.That(proof.complete, Is.True, proof.error);
            Assert.That(proof.minimum, Is.EqualTo(8),
                "The new finale's exact shortest path needs Unity proof.");

            var resonance = new HashSet<int>();
            var switches = new HashSet<int>();
            var gates = new HashSet<int>();
            int targets = 0;
            foreach (var p in l.Placements)
            {
                if (p.type == PieceType.Resonance) resonance.Add(p.channel);
                if (p.type == PieceType.Switch) switches.Add(p.channel);
                if (p.type == PieceType.Gate) gates.Add(p.channel);
                if (p.type == PieceType.Normal && l.IsTargetColor(p.color)) targets++;
            }
            Assert.That(resonance.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(switches.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(gates.SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(targets, Is.EqualTo(5));
            Assert.That(Chapter5Drafts.ProductiveResonanceChannels(
                l, l.KnownSolution).SetEquals(new[] { 1, 2 }), Is.True);
            Assert.That(Post40QualityAudit.CountProductiveResonanceMoves(
                l, l.KnownSolution), Is.EqualTo(2));
            Assert.That(Post40NoveltyAudit.Compare(80, 100,
                Chapter4ResonanceExtendedDrafts.Get(80), l), Is.Null,
                "Level100 must not reuse Level80's exact board or tap route.");

            var board = new BoardManager();
            board.Load(l);
            var pulseSteps = new List<int>();
            var openedSteps = new List<int>();
            var targetDeliverySteps = new List<int>();
            int helperDeliveries = 0, multiPieceTaps = 0, step = 0;
            bool secondGateEnabledByPush = false;
            bool finalBluePairDelivered = false;
            bool finalYellowDelivered = false;
            foreach (var tap in l.KnownSolution)
            {
                step++;
                Assert.That(board.RequestMove(tap), Is.True);
                Assert.That(board.LastReactionWasCancelled, Is.False);
                var moved = new HashSet<int>();
                var finalBlueIds = new HashSet<int>();
                foreach (var action in board.Actions)
                {
                    if (action.Type == BoardActionType.Move)
                    {
                        moved.Add(action.PieceId);
                        if (step == 5 && action.PieceId == 6 &&
                            action.From == new GridPosition(4, 4) &&
                            action.To == new GridPosition(4, 5))
                            secondGateEnabledByPush = true;
                    }
                    if (action.Type == BoardActionType.ResonancePulse)
                        pulseSteps.Add(step);
                    if (action.Type == BoardActionType.GateOpened)
                        openedSteps.Add(step);
                    if (action.Type == BoardActionType.Deliver)
                    {
                        var color = board.Pieces[action.PieceId].Color;
                        if (l.IsTargetColor(color))
                        {
                            targetDeliverySteps.Add(step);
                            if (step == 8 && color == PieceColor.Blue)
                                finalBlueIds.Add(action.PieceId);
                            if (step == 8 && color == PieceColor.Yellow)
                                finalYellowDelivered = true;
                        }
                        else helperDeliveries++;
                    }
                }
                if (step == 8) finalBluePairDelivered = finalBlueIds.Count == 2;
                if (moved.Count >= 2) multiPieceTaps++;
                board.CompleteResolution();
            }
            Assert.That(board.State, Is.EqualTo(GameState.Won));
            Assert.That(pulseSteps, Is.EqualTo(new[] { 2, 8 }));
            Assert.That(openedSteps, Is.EqualTo(new[] { 2, 5 }));
            Assert.That(secondGateEnabledByPush, Is.True);
            Assert.That(multiPieceTaps, Is.GreaterThanOrEqualTo(3));
            Assert.That(helperDeliveries, Is.EqualTo(1));
            Assert.That(targetDeliverySteps, Is.EqualTo(
                new[] { 2, 7, 8, 8, 8 }),
                "Last tap must deliver both blue targets and yellow together.");
            Assert.That(finalBluePairDelivered, Is.True);
            Assert.That(finalYellowDelivered, Is.True);
            Assert.That(Post40QualityAudit.AnalyzeRhythm(
                l, l.KnownSolution).finalThirdMultiPieceTaps,
                Is.GreaterThanOrEqualTo(1));
            Assert.That(Chapter5Drafts.AlternateWinningRoute(100)[0],
                Is.EqualTo(new GridPosition(6, 1)),
                "The longer route manually advances the remote switch helper.");
        }

    }
}
