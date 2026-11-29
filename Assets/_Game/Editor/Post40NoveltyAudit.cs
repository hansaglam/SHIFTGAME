using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Shift.Game.Editor
{
    /// <summary>
    /// Read-only, cross-chapter design screening for draft Levels 41-100.
    /// Detects copied layouts, tap paths and BoardManager reaction motifs.
    /// Not a certification of difficulty, fun or production readiness.
    /// </summary>
    public static class Post40NoveltyAudit
    {
        [Serializable]
        public sealed class PairFinding
        {
            public int first, second;
            public bool sameDimensions;
            public int matchedPlacements, sharedSolutionTaps, commonOpeningTaps;
            public int sharedDecisionMotifs;
            public float placementSimilarity, solutionSimilarity, decisionSimilarity;
            public string severity, reason, nextAction;
        }

        [Serializable]
        public sealed class LevelRhythm
        {
            public int level, optimalTaps, moveLimit, longestSoloRun;
            public int multiPieceTapsInFinalThird, distinctPulseSteps;
            public int lastTapActions, lastTapDeliveries;
            public bool repetitiveSoloRun, quietFinaleTail, longQuietEnding;
        }

        [Serializable]
        public sealed class Report
        {
            public string status = "DRAFT DESIGN SCREENING - NOT UNITY OR PLAYER CERTIFICATION";
            public int levelsExamined, comparisons, highPriorityPairs, reviewPairs;
            public int repetitiveSoloLevels, quietFinaleTailLevels;
            public List<LevelRhythm> levelRhythms = new List<LevelRhythm>();
            public bool clearForDesignReview;
            public List<string> loadOrReplayErrors = new List<string>();
            public List<PairFinding> findings = new List<PairFinding>();
        }

        private static LevelData Get(int number)
        {
            if (number >= 41 && number <= 60) return Chapter3DraftAudit.Get(number);
            if (number >= 61 && number <= 65) return Chapter4ResonanceDrafts.Get(number);
            if (number >= 66 && number <= 80)
                return Chapter4ResonanceExtendedDrafts.Get(number);
            if (number >= 81 && number <= 100) return Chapter5Drafts.Get(number);
            return null;
        }

        // Include position, direction, color, channel and gate state;
        // comparing just the type count hides almost-identical boards.
        private static string PlacementKey(PiecePlacement p)
        {
            return (int)p.type + ":" + (int)p.color + ":" +
                (int)p.direction + ":" + p.position.x + ":" + p.position.y +
                ":" + p.channel + ":" + (p.initialOpen ? "1" : "0");
        }

        private static int SharedPlacements(LevelData a, LevelData b)
        {
            var counts = new Dictionary<string, int>();
            foreach (var placement in b.Placements)
            {
                string key = PlacementKey(placement);
                counts[key] = counts.TryGetValue(key, out int value) ? value + 1 : 1;
            }
            int shared = 0;
            foreach (var placement in a.Placements)
            {
                string key = PlacementKey(placement);
                if (!counts.TryGetValue(key, out int count) || count == 0) continue;
                counts[key] = count - 1;
                shared++;
            }
            return shared;
        }

        private static int DecisionLcs(IReadOnlyList<string> a, IReadOnlyList<string> b)
        {
            if (a == null || b == null) return 0;
            var previous = new int[b.Count + 1];
            for (int i = 0; i < a.Count; i++)
            {
                var current = new int[b.Count + 1];
                for (int j = 0; j < b.Count; j++)
                    current[j + 1] = a[i] == b[j]
                        ? previous[j] + 1 : Math.Max(previous[j + 1], current[j]);
                previous = current;
            }
            return previous[b.Count];
        }

        public static PairFinding Compare(int first, int second,
            LevelData a, LevelData b,
            IReadOnlyList<string> motifA = null, IReadOnlyList<string> motifB = null)
        {
            if (a == null || b == null ||
                a.KnownSolution == null || b.KnownSolution == null ||
                a.KnownSolution.Count == 0 || b.KnownSolution.Count == 0)
                return null;

            bool sameBoard = a.Width == b.Width && a.Height == b.Height;
            int placements = SharedPlacements(a, b);
            int taps = LevelRouteSimilarityAudit.LongestCommonSubsequence(
                a.KnownSolution, b.KnownSolution);
            int opening = LevelRouteSimilarityAudit.CommonOpening(
                a.KnownSolution, b.KnownSolution);
            int decisionMatches = DecisionLcs(motifA, motifB);
            float placeRatio = (float)placements /
                Math.Max(a.Placements.Count, b.Placements.Count);
            float tapRatio = (float)taps /
                Math.Max(a.KnownSolution.Count, b.KnownSolution.Count);
            float motifRatio = motifA != null && motifB != null &&
                motifA.Count > 0 && motifB.Count > 0
                ? (float)decisionMatches / Math.Max(motifA.Count, motifB.Count)
                : 0f;

            // Only an identical grid with very large layout reuse can be a
            // HIGH structural alert. Motifs/taps provide supporting evidence.
            // Lower-confidence coordinate or action matches remain REVIEW.
            bool high = sameBoard &&
                (placeRatio >= 0.90f ||
                (placeRatio >= 0.75f &&
                    (tapRatio >= 0.65f || motifRatio >= 0.75f)));
            bool review = high ||
                (sameBoard && placeRatio >= 0.55f &&
                    (tapRatio >= 0.50f || motifRatio >= 0.70f)) ||
                (taps >= 5 && tapRatio >= 0.70f) ||
                (opening >= 3 && tapRatio >= 0.55f) ||
                (decisionMatches >= 6 && motifRatio >= 0.85f);
            if (!review) return null;

            return new PairFinding
            {
                first = first, second = second, sameDimensions = sameBoard,
                matchedPlacements = placements,
                sharedSolutionTaps = taps, commonOpeningTaps = opening,
                sharedDecisionMotifs = decisionMatches,
                placementSimilarity = placeRatio,
                solutionSimilarity = tapRatio, decisionSimilarity = motifRatio,
                severity = high ? "HIGH" : "REVIEW",
                reason = high ? "Very high board reuse, with matching path or reaction structure."
                    : "Related tap path, chain-action motif or board geometry.",
                nextAction = "Annotate the required insight and player aha for BOTH levels. " +
                    "Redesign a genuine decision, not just coordinates; prove all routes " +
                    "again before considering promotion."
            };
        }

        public static Report BuildReport()
        {
            var report = new Report();
            var boards = new Dictionary<int, LevelData>();
            var motifs = new Dictionary<int, IReadOnlyList<string>>();
            for (int number = 41; number <= 100; number++)
            {
                LevelData level = Get(number);
                if (level == null)
                {
                    report.loadOrReplayErrors.Add("Missing draft Level " + number);
                    continue;
                }
                report.levelsExamined++;
                boards[number] = level;
                try
                {
                    var rhythm = Post40QualityAudit.AnalyzeRhythm(
                        level, level.KnownSolution);
                    var row = new LevelRhythm
                    {
                        level = number,
                        optimalTaps = level.KnownSolutionLength,
                        moveLimit = level.MoveLimit,
                        longestSoloRun = rhythm.longestSinglePieceRun,
                        multiPieceTapsInFinalThird = rhythm.finalThirdMultiPieceTaps,
                        distinctPulseSteps = rhythm.separatePulseSteps,
                        lastTapActions = rhythm.finalTapEvents,
                        lastTapDeliveries = rhythm.finalTapDeliveries,
                        repetitiveSoloRun = rhythm.longestSinglePieceRun >= 4,
                        quietFinaleTail = (number == 60 || number == 80 ||
                            number == 100) && rhythm.finalThirdMultiPieceTaps == 0,
                        longQuietEnding = level.KnownSolutionLength >= 9 &&
                            rhythm.finalThirdMultiPieceTaps == 0
                    };
                    report.levelRhythms.Add(row);
                    if (row.repetitiveSoloRun) report.repetitiveSoloLevels++;
                    if (row.quietFinaleTail) report.quietFinaleTailLevels++;
                }
                catch (Exception ex)
                {
                    report.loadOrReplayErrors.Add("Level " + number +
                        " rhythm replay failed: " + ex.Message);
                }
                try
                {
                    motifs[number] = Chapter5Drafts.DecisionMotif(level);
                }
                catch (Exception ex)
                {
                    report.loadOrReplayErrors.Add("Level " + number +
                        " reaction replay failed: " + ex.Message);
                }
            }

            for (int first = 41; first <= 100; first++)
                for (int second = first + 1; second <= 100; second++)
                {
                    if (!boards.TryGetValue(first, out LevelData a) ||
                        !boards.TryGetValue(second, out LevelData b))
                        continue;
                    report.comparisons++;
                    motifs.TryGetValue(first, out IReadOnlyList<string> ma);
                    motifs.TryGetValue(second, out IReadOnlyList<string> mb);
                    var finding = Compare(first, second, a, b, ma, mb);
                    if (finding == null) continue;
                    report.findings.Add(finding);
                    if (finding.severity == "HIGH") report.highPriorityPairs++;
                    else report.reviewPairs++;
                }

            report.findings.Sort((a, b) =>
            {
                int severity = (a.severity == "HIGH" ? 0 : 1)
                    .CompareTo(b.severity == "HIGH" ? 0 : 1);
                if (severity != 0) return severity;
                int placement = b.placementSimilarity.CompareTo(a.placementSimilarity);
                if (placement != 0) return placement;
                int taps = b.solutionSimilarity.CompareTo(a.solutionSimilarity);
                if (taps != 0) return taps;
                int first = a.first.CompareTo(b.first);
                return first != 0 ? first : a.second.CompareTo(b.second);
            });
            report.clearForDesignReview = report.levelsExamined == 60 &&
                report.loadOrReplayErrors.Count == 0 &&
                report.highPriorityPairs == 0;
            return report;
        }

        [MenuItem("SHIFT/Quality/Export Post40 Novelty Audit 41-100")]
        public static void Export()
        {
            var report = BuildReport();
            string directory = Path.Combine(Application.dataPath, "../Validation");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "post40_novelty_audit.json");
            File.WriteAllText(path, JsonUtility.ToJson(report, true));
            Debug.Log("SHIFT post40 novelty: " + report.levelsExamined +
                " levels, " + report.comparisons + " pairs, " +
                report.highPriorityPairs + " HIGH, " + report.reviewPairs +
                " REVIEW, " + report.repetitiveSoloLevels +
                " long solo runs, " + report.quietFinaleTailLevels +
                " quiet finale tails; " + report.loadOrReplayErrors.Count +
                " replay errors. Not a Unity proof or human fun score. " + path);
        }

        [MenuItem("SHIFT/Quality/Check Post40 Novelty Gate")]
        public static void CheckDesignGate()
        {
            var report = BuildReport();
            if (!report.clearForDesignReview)
            {
                Debug.LogError("SHIFT design review NOT CLEAR: " +
                    report.highPriorityPairs + " high-reuse pairs; " +
                    report.loadOrReplayErrors.Count + " missing/invalid replays. " +
                    "Run Export Post40 Novelty Audit 41-100 and redesign flagged pairs. " +
                    "This does NOT alter levels or block normal Editor work.");
                return;
            }
            Debug.Log("SHIFT design similarity gate clear. Still requires Unity " +
                "solver certification, chapter pacing and real-player testing.");
        }
    }
}
