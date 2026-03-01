using System;
using System.Collections.Generic;

namespace PruebaProyecto.IntegrationTest.Architecture.Models
{
    /// <summary>
    /// Result of validating a single project against one or more architecture rules.
    /// Contains detailed information about all references found and any violations.
    /// </summary>
    public class ProjectDependencyValidation
    {
        /// <summary>
        /// Path to the .csproj file that was validated
        /// </summary>
        public string ProjectFile { get; set; } = null!;

        /// <summary>
        /// Name of the project (extracted from .csproj)
        /// </summary>
        public string ProjectName { get; set; } = null!;

        /// <summary>
        /// When the validation was performed
        /// </summary>
        public DateTime ValidatedAt { get; set; }

        /// <summary>
        /// All project references found in this project's .csproj
        /// </summary>
        public List<ProjectReference> ReferencesToProjects { get; set; }

        /// <summary>
        /// Architecture violations found (should be empty if IsCompliant is true)
        /// </summary>
        public List<ArchitectureViolation> Violations { get; set; }

        /// <summary>
        /// Whether this project complies with all applicable architecture rules
        /// True if Violations.Count == 0
        /// </summary>
        public bool IsCompliant { get; set; }

        /// <summary>
        /// Summary message for logs or test output
        /// </summary>
        public string DiagnosticsMessage { get; set; } = null!;

        /// <summary>
        /// Creates a new ProjectDependencyValidation with initialized collections
        /// </summary>
        public ProjectDependencyValidation()
        {
            ReferencesToProjects = new List<ProjectReference>();
            Violations = new List<ArchitectureViolation>();
            ValidatedAt = DateTime.UtcNow;
            IsCompliant = true;
        }

        /// <summary>
        /// Generates a diagnostics message summarizing the validation result
        /// </summary>
        public void GenerateDiagnosticsMessage()
        {
            if (IsCompliant)
            {
                DiagnosticsMessage = $"✓ {ProjectName} ({ReferencesToProjects.Count} refs) : COMPLIANT";
            }
            else
            {
                var violationCount = Violations.Count;
                DiagnosticsMessage = $"✗ {ProjectName} ({ReferencesToProjects.Count} refs) : {violationCount} VIOLATION{(violationCount != 1 ? "S" : "")} FOUND";
            }
        }
    }
}
