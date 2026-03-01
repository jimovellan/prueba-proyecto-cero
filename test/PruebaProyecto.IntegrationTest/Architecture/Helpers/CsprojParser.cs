using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using PruebaProyecto.IntegrationTest.Architecture.Models;

namespace PruebaProyecto.IntegrationTest.Architecture.Helpers
{
    /// <summary>
    /// Parses .csproj files to extract project metadata and dependencies.
    /// Uses XPath to query the XML structure of .NET project files.
    /// </summary>
    public class CsprojParser
    {
        /// <summary>
        /// Loads a .csproj file and extracts all ProjectReference elements
        /// </summary>
        /// <param name="csprojPath">Path to the .csproj file to parse</param>
        /// <returns>Array of ProjectReference objects found in the project</returns>
        /// <exception cref="FileNotFoundException">If the .csproj file does not exist</exception>
        /// <exception cref="ArchitectureValidationException">If parsing fails</exception>
        public static ProjectReference[] LoadProjectReferences(string csprojPath)
        {
            if (!File.Exists(csprojPath))
            {
                throw new FileNotFoundException($"Project file not found: {csprojPath}");
            }

            try
            {
                var sourceProjectName = ExtractProjectName(csprojPath);
                var references = new List<ProjectReference>();

                using (var reader = XmlReader.Create(csprojPath))
                {
                    var document = new XmlDocument();
                    document.Load(csprojPath);

                    // Create namespace manager for proper XPath querying
                    var namespaceManager = new XmlNamespaceManager(document.NameTable);
                    namespaceManager.AddNamespace("msbuild", "http://schemas.microsoft.com/developer/msbuild/2003");

                    // Query ProjectReference elements using XPath
                    // Try both with and without namespace prefix for compatibility
                    XmlNodeList? projectReferences = null;

                    try
                    {
                        projectReferences = document.SelectNodes("//msbuild:ItemGroup/msbuild:ProjectReference", namespaceManager);
                    }
                    catch
                    {
                        // Fallback to query without namespace
                        projectReferences = document.SelectNodes("//ProjectReference");
                    }

                    if (projectReferences == null || projectReferences.Count == 0)
                    {
                        // If no namespace references found, try simpler XPath
                        projectReferences = document.SelectNodes("//ProjectReference");
                    }

                    int lineNumber = 0;
                    if (projectReferences != null)
                    {
                        foreach (XmlNode node in projectReferences)
                        {
                            if (node.NodeType == XmlNodeType.Element)
                            {
                                var includeAttr = node.Attributes?["Include"];
                                if (includeAttr != null)
                                {
                                    lineNumber++;
                                    var referencePath = includeAttr.Value;
                                    var targetProjectName = ExtractProjectNameFromReference(referencePath);
                                    var targetProjectFile = ResolveProjectPath(csprojPath, referencePath);

                                    var reference = new ProjectReference
                                    {
                                        SourceProjectName = sourceProjectName,
                                        SourceProjectFile = csprojPath,
                                        TargetProjectName = targetProjectName,
                                        TargetProjectFile = targetProjectFile,
                                        ReferencePath = referencePath,
                                        IsValid = true,
                                        LineNumber = lineNumber
                                    };

                                    references.Add(reference);
                                }
                            }
                        }
                    }
                }

                return references.ToArray();
            }
            catch (Exception ex) when (!(ex is FileNotFoundException))
            {
                throw new ArchitectureValidationException(
                    $"Failed to parse project file: {csprojPath}",
                    ex);
            }
        }

        /// <summary>
        /// Extracts the project name from a .csproj file path
        /// </summary>
        private static string ExtractProjectName(string csprojPath)
        {
            var fileName = Path.GetFileNameWithoutExtension(csprojPath);
            return fileName;
        }

        /// <summary>
        /// Extracts the project name from a ProjectReference path
        /// </summary>
        private static string ExtractProjectNameFromReference(string referencePath)
        {
            // Handle paths like "../PruebaProyecto.Infrastructure/PruebaProyecto.Infrastructure.csproj"
            var pathParts = referencePath.Replace("\\", "/").Split('/');

            foreach (var part in pathParts)
            {
                if (part.EndsWith(".csproj", StringComparison.OrdinalIgnoreCase))
                {
                    return Path.GetFileNameWithoutExtension(part);
                }
            }

            // If no .csproj file found, assume the last directory is the project name
            for (int i = pathParts.Length - 1; i >= 0; i--)
            {
                if (!string.IsNullOrWhiteSpace(pathParts[i]) && pathParts[i] != ".." && pathParts[i] != ".")
                {
                    return pathParts[i];
                }
            }

            throw new ArchitectureValidationException($"Could not extract project name from reference: {referencePath}");
        }

        /// <summary>
        /// Resolves a relative project reference path to an absolute path
        /// </summary>
        private static string ResolveProjectPath(string sourceProjectPath, string referencePath)
        {
            var sourceDir = Path.GetDirectoryName(sourceProjectPath) ?? sourceProjectPath;
            var resolvedPath = Path.Combine(sourceDir, referencePath);
            return Path.GetFullPath(resolvedPath);
        }
    }
}
