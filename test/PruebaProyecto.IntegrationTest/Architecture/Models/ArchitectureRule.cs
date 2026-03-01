using System;

namespace PruebaProyecto.IntegrationTest.Architecture.Models
{
    /// <summary>
    /// Represents an architecture rule that must be validated.
    /// Defines constraints on which projects can reference which other projects.
    /// </summary>
    public class ArchitectureRule
    {
        /// <summary>
        /// Unique identifier for this rule (e.g., "Domain.NoInfrastructure")
        /// </summary>
        public string RuleName { get; set; } = null!;

        /// <summary>
        /// Human-readable description of what this rule enforces
        /// </summary>
        public string Description { get; set; } = null!;

        /// <summary>
        /// Projects that this rule applies to (e.g., ["Domain", "Application"])
        /// </summary>
        public string[] AppliedToProjects { get; set; } = null!;

        /// <summary>
        /// Projects that AppliedToProjects cannot reference
        /// </summary>
        public string[] ForbiddenTargets { get; set; } = null!;

        /// <summary>
        /// Path or URL to documentation about why this rule exists
        /// </summary>
        public string? ReferenceDocumentation { get; set; }

        /// <summary>
        /// Explanation of the architecture principle this rule enforces
        /// </summary>
        public string Rationale { get; set; } = null!;

        /// <summary>
        /// When this rule was created
        /// </summary>
        public DateTime CreatedDate { get; set; }

        /// <summary>
        /// Validates whether a source project can reference a target project under this rule.
        /// </summary>
        /// <param name="sourceProjectName">The project that would be creating the reference</param>
        /// <param name="targetProjectName">The project being referenced</param>
        /// <returns>true if the reference is allowed, false if it violates the rule</returns>
        public bool IsReferenceAllowed(string sourceProjectName, string targetProjectName)
        {
            // If source project is not in AppliedToProjects, this rule doesn't apply
            var sourceInAppliedProjects = false;
            if (AppliedToProjects != null)
            {
                foreach (var project in AppliedToProjects)
                {
                    if (project.Equals(sourceProjectName, StringComparison.OrdinalIgnoreCase))
                    {
                        sourceInAppliedProjects = true;
                        break;
                    }
                }
            }

            if (!sourceInAppliedProjects)
            {
                return true; // Rule doesn't apply to this source project
            }

            // If target is in ForbiddenTargets, reference is not allowed
            if (ForbiddenTargets != null)
            {
                foreach (var forbidden in ForbiddenTargets)
                {
                    if (forbidden.Equals(targetProjectName, StringComparison.OrdinalIgnoreCase))
                    {
                        return false; // Violation found
                    }
                }
            }

            return true; // Reference is allowed
        }
    }
}
