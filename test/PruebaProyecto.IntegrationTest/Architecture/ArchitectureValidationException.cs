using System;

namespace PruebaProyecto.IntegrationTest.Architecture
{
    /// <summary>
    /// Exception thrown when an error occurs during architecture validation.
    /// Indicates problems with parsing projects, reading files, or unexpected validation errors.
    /// </summary>
    public class ArchitectureValidationException : Exception
    {
        /// <summary>
        /// Creates a new ArchitectureValidationException with a message
        /// </summary>
        public ArchitectureValidationException(string message) : base(message)
        {
        }

        /// <summary>
        /// Creates a new ArchitectureValidationException with a message and inner exception
        /// </summary>
        public ArchitectureValidationException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
