using System;

namespace PruebaProyecto.IntegrationTest.Architecture.Models
{
    /// <summary>
    /// Represents a violation of an architecture rule.
    /// Provides detailed information about what was violated, why, and how to fix it.
    /// </summary>
    public class ArchitectureViolation
    {
        /// <summary>
        /// The name of the rule that was violated (e.g., "Domain.NoInfrastructure")
        /// </summary>
        public string ViolatedRuleName { get; set; } = null!;

        /// <summary>
        /// The project that created the forbidden reference
        /// </summary>
        public string SourceProject { get; set; } = null!;

        /// <summary>
        /// The project that was forbidden from being referenced
        /// </summary>
        public string ForbiddenReference { get; set; } = null!;

        /// <summary>
        /// Path to the .csproj file containing the violation
        /// </summary>
        public string CsprojPath { get; set; } = null!;

        /// <summary>
        /// Approximate line number in the .csproj where the violation occurs
        /// </summary>
        public int LineNumber { get; set; }

        /// <summary>
        /// The rationale for why this reference is not allowed
        /// Copied from the ArchitectureRule that was violated
        /// </summary>
        public string Reason { get; set; } = null!;

        /// <summary>
        /// Suggested action to fix this violation
        /// </summary>
        public string SuggestedFix { get; set; } = null!;

        /// <summary>
        /// URL or path to relevant documentation
        /// </summary>
        public string? DocumentationLink { get; set; }

        /// <summary>
        /// Generates a detailed error message for this violation
        /// </summary>
        public string GetDetailedMessage()
        {
            var message = $@"
Architecture Violation Detected
================================
Rule Violated: {ViolatedRuleName}
Source Project: {SourceProject}
Forbidden Reference: {ForbiddenReference}
Location: {CsprojPath}:{LineNumber}

Why This Matters:
{Reason}

How to Fix:
{SuggestedFix}";

            if (!string.IsNullOrWhiteSpace(DocumentationLink))
            {
                message += $"\n\nFor more information: {DocumentationLink}";
            }

            return message;
        }
    }
}
