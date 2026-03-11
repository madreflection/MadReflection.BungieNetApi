using System.Collections;
using Microsoft.OpenApi;

namespace LibraryGenerator;

public static class ExtensionMethods
{
	extension<T>(IEnumerable<T?> source)
		where T : notnull
	{
		public IEnumerable<T> WhereNotNull()
		{
			foreach (T? item in source)
			{
				if (item is not null)
					yield return item;
			}
		}
	}

	extension(HttpMethod method)
	{
		public string AsPascalCase
		{
			get
			{
				ArgumentNullException.ThrowIfNull(method);

				string verb = method.Method;

				return verb switch
				{
					"GET" => "Get",
					"POST" => "Post",
					// GET and POST are the only ones used.
					_ => string.Concat(char.ToUpperInvariant(verb[0]), verb[1..].ToLowerInvariant())
				};

			}
		}
	}

	extension(ParameterLocation)
	{
		public static ParameterLocation Body => (ParameterLocation)(-1);
	}

	extension(Type type)
	{
		public string QualifiedName => ((TypeReference)type).QualifiedName;

		public bool IsPrimative
		{
			get
			{
				return type == typeof(bool) ||
					type == typeof(short) ||
					type == typeof(int) ||
					type == typeof(long) ||
					type == typeof(uint) ||
					type == typeof(float) ||
					type == typeof(double) ||
					type == typeof(decimal);
			}
		}
	}
}
