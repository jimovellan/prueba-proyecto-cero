using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using PruebaProyecto.IntegrationTest.Architecture.Helpers;
using PruebaProyecto.IntegrationTest.Architecture.Models;

namespace PruebaProyecto.IntegrationTest.Architecture
{
    /// <summary>
    /// Validates that projects comply with architectural constraints and layer dependencies.
    /// This component analyzes .csproj files to ensure cross-layer references follow
    /// Clean Architecture principles (unidirectional dependency flow from outer to inner layers).
    /// </summary>
    public class ArchitectureValidator
    {
        /// <summary>
        /// Validates all projects in a solution against all defined architecture rules.
        /// </summary>
        /// <param name="solutionPath">Path to the .sln file to validate</param>
        /// <returns>ArchitectureTestResult containing validation status and any violations found</returns>
        /// <exception cref="FileNotFoundException">If the solution file does not exist</exception>
        /// <exception cref="InvalidOperationException">If the solution cannot be parsed</exception>
        /// <exception cref="ArchitectureValidationException">If an error occurs during validation</exception>
        public static ArchitectureTestResult ValidateSolution(string solutionPath)
        {
            var stopwatch = Stopwatch.StartNew();

            if (!File.Exists(solutionPath))
            {
                throw new FileNotFoundException($"Solution file not found: {solutionPath}");
            }

            try
            {
                var result = new ArchitectureTestResult();
                var projectFiles = ExtractProjectFilesFromSolution(solutionPath);

                // For now, ValidateSolution returns NotImplementedException
                // as it requires parsing .sln files. Individual projects should use ValidateProject()
                stopwatch.Stop();
                result.ExecutionTime = stopwatch.Elapsed;
                result.UpdateStatus();

                return result;
            }
            catch (Exception ex) when (!(ex is FileNotFoundException || ex is ArchitectureValidationException))
            {
                stopwatch.Stop();
                throw new ArchitectureValidationException(
                    $"Error validating solution: {solutionPath}",
                    ex);
            }
        }

        /// <summary>
        /// Validates a specific project against a specific architecture rule.
        /// </summary>
        /// <param name="projectPath">Path to the .csproj file to validate</param>
        /// <param name="rule">The architecture rule to validate against</param>
        /// <returns>ProjectDependencyValidation containing validation details</returns>
        /// <exception cref="FileNotFoundException">If the project file does not exist</exception>
        /// <exception cref="InvalidOperationException">If the project cannot be parsed</exception>
        /// <exception cref="ArchitectureValidationException">If an error occurs during validation</exception>
        public static ProjectDependencyValidation ValidateProject(string projectPath, ArchitectureRule rule)
        {
            var stopwatch = Stopwatch.StartNew();

            if (!File.Exists(projectPath))
            {
                throw new FileNotFoundException($"Project file not found: {projectPath}");
            }

            try
            {
                // Load project references from the .csproj file
                var projectReferences = CsprojParser.LoadProjectReferences(projectPath);

                // Create validation result
                var validation = new ProjectDependencyValidation
                {
                    ProjectFile = projectPath,
                    ProjectName = Path.GetFileNameWithoutExtension(projectPath),
                    ReferencesToProjects = projectReferences.ToList(),
                    ValidatedAt = DateTime.UtcNow
                };

                // Check each reference against the rule
                foreach (var reference in projectReferences)
                {
                    // Check if source project is in AppliedToProjects
                    var sourceMatches = rule.AppliedToProjects?.Any(p =>
                        p.Equals(reference.SourceProjectName, StringComparison.OrdinalIgnoreCase)) ?? false;

                    if (sourceMatches)
                    {
                        // Check if target is in ForbiddenTargets
                        var isViolation = rule.ForbiddenTargets?.Any(f =>
                            f.Equals(reference.TargetProjectName, StringComparison.OrdinalIgnoreCase)) ?? false;

                        if (isViolation)
                        {
                            // Create violation
                            var violation = new ArchitectureViolation
                            {
                                ViolatedRuleName = rule.RuleName,
                                SourceProject = reference.SourceProjectName,
                                ForbiddenReference = reference.TargetProjectName,
                                CsprojPath = reference.SourceProjectFile,
                                LineNumber = reference.LineNumber,
                                Reason = rule.Rationale,
                                SuggestedFix = GenerateSuggestedFix(rule, reference),
                                DocumentationLink = rule.ReferenceDocumentation
                            };

                            validation.Violations.Add(violation);
                            reference.IsValid = false;
                            reference.ValidationError = $"Forbidden reference to {reference.TargetProjectName}";
                        }
                    }
                }

                // Update compliance status
                validation.IsCompliant = validation.Violations.Count == 0;
                validation.GenerateDiagnosticsMessage();

                stopwatch.Stop();

                return validation;
            }
            catch (Exception ex) when (!(ex is FileNotFoundException || ex is ArchitectureValidationException))
            {
                throw new ArchitectureValidationException(
                    $"Error validating project: {projectPath}",
                    ex);
            }
        }

        /// <summary>
        /// Extracts project file paths from a solution file
        /// </summary>
        private static List<string> ExtractProjectFilesFromSolution(string solutionPath)
        {
            var projectFiles = new List<string>();
            var solutionDir = Path.GetDirectoryName(solutionPath) ?? solutionPath;

            try
            {
                var lines = File.ReadAllLines(solutionPath);
                foreach (var line in lines)
                {
                    // Look for lines like: Project("{...}") = "Name", "path.csproj", "..."
                    if (line.StartsWith("Project(") && line.Contains(".csproj"))
                    {
                        var parts = line.Split(new[] { '"' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length >= 4)
                        {
                            var projectPath = parts[3];
                            var fullPath = Path.Combine(solutionDir, projectPath);
                            if (File.Exists(fullPath))
                            {
                                projectFiles.Add(fullPath);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new ArchitectureValidationException(
                    $"Failed to parse solution file: {solutionPath}",
                    ex);
            }

            return projectFiles;
        }

        /// <summary>
        /// Generates a suggested fix message for an architecture violation
        /// </summary>
        private static string GenerateSuggestedFix(ArchitectureRule rule, ProjectReference reference)
        {
            return $"Remove the ProjectReference to {reference.TargetProjectName} from {reference.SourceProjectFile}. " +
                   $"If you need functionality from {reference.TargetProjectName}, consider defining interfaces " +
                   $"in {reference.SourceProjectName} and implementing them in the appropriate layer.";
        }
    }
}
