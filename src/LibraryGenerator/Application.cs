using Microsoft.OpenApi;
using Microsoft.OpenApi.Reader;

namespace LibraryGenerator;

internal interface IApplication
{
	Task RunAsync();
}

internal class Application : IApplication
{
	public async Task RunAsync()
	{
		try
		{
			OpenApiDocument openapi = await LoadApiSpecification(typeof(Program).Namespace + ".Properties.openapi.json");

			CodeGenerator generator = new CodeGenerator(openapi);
			generator.ProcessDocument();
			generator.GenerateEntities(writeFiles: true);
			generator.GenerateClient(writeFiles: true);
		}
		catch (Exception exception)
		{
			Console.Error.WriteLine(exception.Message + Environment.NewLine + exception.StackTrace);
		}
	}

	private static async Task<OpenApiDocument> LoadApiSpecification(string name)
	{
		using Stream? stream = typeof(Program).Assembly.GetManifestResourceStream(name);
		if (stream is null)
		{
			OpenApiError error = new OpenApiError(null, "Unable to open the get rhe embedded resource.");
			throw new DocumentLoadException([error], []);
		}

		OpenApiReaderSettings settings = new OpenApiReaderSettings();

		var (document, diagnostic) = await OpenApiDocument.LoadAsync(stream, settings: settings);

		if (document is null)
			throw new DocumentLoadException(diagnostic?.Errors ?? [], diagnostic?.Warnings ?? []);

		return document;
	}
}
