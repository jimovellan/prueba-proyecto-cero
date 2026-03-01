using System;
using System.Collections.Generic;
using System.Linq;

namespace PruebaProyecto.IntegrationTest.Architecture.Models
{
    /// <summary>
    /// Aggregated result of running architecture validation tests.
    /// Summarizes the overall validation status across all rules and projects.
    /// </summary>
    public class ArchitectureTestResult
    {
        /// <summary>
        /// Number of architecture rules that were validated
        /// </summary>
        public int TotalRulesValidated { get; set; }

        /// <summary>
        /// Number of projects that were analyzed
        /// </summary>
        public int TotalProjectsValidated { get; set; }

        /// <summary>
        /// Total number of violations found across all validations
        /// </summary>
        public int ViolationsFound { get; set; }

        /// <summary>
        /// All violations discovered during validation
        /// </summary>
        public List<ArchitectureViolation> Violations { get; set; }

        /// <summary>
        /// Whether all validation passed (ViolationsFound == 0)
        /// </summary>
        public bool AllTestsPassed { get; set; }

        /// <summary>
        /// How long the validation took to execute
        /// </summary>
        public TimeSpan ExecutionTime { get; set; }

        /// <summary>
        /// Creates a new ArchitectureTestResult with initialized collections
        /// </summary>
        public ArchitectureTestResult()
        {
            Violations = new List<ArchitectureViolation>();
            AllTestsPassed = true;
            ViolationsFound = 0;
        }

        /// <summary>
        /// Generates a failure message for xUnit Assert when validation fails
        /// </summary>
        public string GetFailureMessage()
        {
            if (AllTestsPassed)
            {
                return "No violations found. Test passed.";
            }

            var message = $@"Architecture validation FAILED

Summary:
  Rules Validated: {TotalRulesValidated}
  Projects Analyzed: {TotalProjectsValidated}
  Violations Found: {ViolationsFound}
  Execution Time: {ExecutionTime.TotalMilliseconds:F2}ms

Violations:
";

            foreach (var violation in Violations)
            {
                message += $@"
  [{violation.ViolatedRuleName}]
  → {violation.SourceProject} cannot reference {violation.ForbiddenReference}
  Location: {violation.CsprojPath}:{violation.LineNumber}
  Reason: {violation.Reason}
  Fix: {violation.SuggestedFix}
";
            }

            return message;
        }

        /// <summary>
        /// Generates a summary message for successful validation
        /// </summary>
        public string GetSummaryMessage()
        {
            return $@"Architecture validation PASSED

Summary:
  Rules Validated: {TotalRulesValidated}
  Projects Analyzed: {TotalProjectsValidated}
  Violations Found: 0
  Execution Time: {ExecutionTime.TotalMilliseconds:F2}ms

All architecture constraints are satisfied. ✓";
        }

        /// <summary>
        /// Updates validation status based on violations found
        /// </summary>
        public void UpdateStatus()
        {
            ViolationsFound = Violations.Count;
            AllTestsPassed = ViolationsFound == 0;
        }
    }
}
