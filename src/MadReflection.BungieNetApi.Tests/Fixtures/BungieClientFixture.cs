using BungieNet.Api;
using MadReflection.BungieNetApi.Tests.Fixtures;
using Microsoft.Extensions.Configuration;

[assembly: AssemblyFixture(typeof(BungieClientFixture))]

namespace MadReflection.BungieNetApi.Tests.Fixtures;

public class BungieClientFixture : IDisposable
{
	private bool _disposed;


	public BungieClientFixture()
	{
		string apiKey = GetApiKeyFromUserSecrets();

		Client = new BungieClient(new BungieApiKey(apiKey));
	}

	public void Dispose()
	{
		GC.SuppressFinalize(this);

		if (!_disposed)
		{
			(Client as IDisposable)?.Dispose();
			_disposed = true;
		}
	}


	public IBungieClient Client { get; }


	public static string GetApiKeyFromUserSecrets()
	{
		ConfigurationManager configurationManager = new ConfigurationManager();
		configurationManager.AddUserSecrets(typeof(Constants).Assembly, optional: false);
		IConfigurationRoot root = configurationManager;

		return configurationManager.GetValue<string>("BungieNetApi:ApiKey");
	}
}
