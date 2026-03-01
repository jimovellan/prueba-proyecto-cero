using System;

namespace PruebaProyecto.IntegrationTest.Architecture.Models
{
    /// <summary>
    /// Represents a reference from one project to another in the .NET solution.
    /// Extracted from &lt;ProjectReference&gt; elements in .csproj files.
    /// </summary>
    public class ProjectReference
    {
        /// <summary>
        /// Name of the project containing the reference (e.g., "PruebaProyecto.Domain")
        /// </summary>
        public string SourceProjectName { get; set; } = null!;

        /// <summary>
        /// Path to the source project file (e.g., "src/PruebaProyecto.Domain/PruebaProyecto.Domain.csproj")
        /// </summary>
        public string SourceProjectFile { get; set; } = null!;

        /// <summary>
        /// Name of the project being referenced (e.g., "PruebaProyecto.Infrastructure")
        /// </summary>
        public string TargetProjectName { get; set; } = null!;

        /// <summary>
        /// Path to the target project file (e.g., "src/PruebaProyecto.Infrastructure/...")
        /// </summary>
        public string TargetProjectFile { get; set; } = null!;

        /// <summary>
        /// The Include attribute value from the ProjectReference element in the .csproj
        /// </summary>
        public string ReferencePath { get; set; } = null!;

        /// <summary>
        /// Whether this reference complies with all architecture rules
        /// </summary>
        public bool IsValid { get; set; }

        /// <summary>
        /// If IsValid is false, contains the validation error message
        /// </summary>
        public string? ValidationError { get; set; }

        /// <summary>
        /// Approximate line number in .csproj where reference was found
        /// </summary>
        public int LineNumber { get; set; }
    }
}
