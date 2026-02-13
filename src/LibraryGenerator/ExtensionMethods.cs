using System.Collections;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Readers;

namespace LibraryGenerator;

public static class ExtensionMethods
{
	extension(IEnumerable source)
	{
		public IEnumerable<TResult> OfExactType<TResult>()
		{
			ArgumentNullException.ThrowIfNull(source);

			return IsTypeIterator(source, typeof(TResult));

			static IEnumerable<TResult> IsTypeIterator(IEnumerable source, Type targetType)
			{
				foreach (object item in source)
				{
					if (item is TResult result && item.GetType() == targetType)
						yield return result;
				}
			}
		}
	}

	extension(OpenApiStreamReader reader)
	{
		public OpenApiDocument Read(Stream input)
		{
			ArgumentNullException.ThrowIfNull(reader);

			return reader.Read(input, out OpenApiDiagnostic _);
		}
	}
}
