using System.Collections;
using Microsoft.OpenApi.Models;
using Microsoft.OpenApi.Readers;

namespace LibraryGenerator;

public static class ExtensionMethods
{
	public static void Deconstruct<TKey, TValue>(this KeyValuePair<TKey, TValue> pair, out TKey key, out TValue value)
	{
		key = pair.Key;
		value = pair.Value;
	}

	public static IEnumerable<TResult> IsType<TResult>(this IEnumerable source)
	{
		ArgumentNullException.ThrowIfNull(source);

		return IsTypeIterator<TResult>(source, typeof(TResult));
	}

	public static IEnumerable<TResult> IsTypeIterator<TResult>(IEnumerable source, Type targetType)
	{
		foreach (object item in source)
		{
			if (item is TResult result && item.GetType() == targetType)
				yield return result;
		}
	}

	public static OpenApiDocument Read(this OpenApiStreamReader reader, Stream input)
	{
		ArgumentNullException.ThrowIfNull(reader);

		return reader.Read(input, out OpenApiDiagnostic _);
	}
}
