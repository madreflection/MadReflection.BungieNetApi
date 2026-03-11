using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace LibraryGenerator;

public static class Program
{
	[DebuggerNonUserCode]
	public static async Task Main(string[] args)
	{
		HostApplicationBuilder builder = new HostApplicationBuilder();
		IHostEnvironment environment = builder.Environment;
		ConfigurationManager configuration = builder.Configuration;
		IServiceCollection services = builder.Services;

		//////////////////////////////////////////////////////////////////////////////////////////////

		services.AddScoped<Application>();

		//////////////////////////////////////////////////////////////////////////////////////////////

		var host = builder.Build();

		using IServiceScope scope = host.Services.CreateScope();

		try
		{
			Application application = scope.ServiceProvider.GetRequiredService<Application>();

			await application.RunAsync();
		}
		catch (Exception exception)
		{
			await Console.Error.WriteLineAsync(exception.Message);
			await Console.Error.WriteLineAsync(exception.StackTrace);

			for (Exception? innerException = exception.InnerException;
				innerException is not null;
				innerException = innerException.InnerException)
			{
				await Console.Error.WriteLineAsync(new string('-', 80));

				await Console.Error.WriteLineAsync(exception.Message);
				await Console.Error.WriteLineAsync(exception.StackTrace);
			}
		}
	}
}
