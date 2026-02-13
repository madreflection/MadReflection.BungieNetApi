using Microsoft.OpenApi.Models;

namespace LibraryGenerator;

internal class DocumentLoadException : Exception
{
	public DocumentLoadException(IList<OpenApiError> errors, IList<OpenApiError> warnings)
	{
		Errors = errors;
		Warnings = warnings;
	}

	public IList<OpenApiError> Errors { get; }

	public IList<OpenApiError> Warnings { get; }
}
