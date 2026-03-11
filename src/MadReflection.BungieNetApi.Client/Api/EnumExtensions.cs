using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Reflection;

namespace BungieNet;

internal static class EnumExtensions
{
	extension<TEnum>(TEnum value)
		where TEnum : struct, Enum
	{
		public object GetUnderlyingValue()
		{
			FieldInfo[] fields = value.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			return fields[0].GetValue(value)!;
		}

		public string ToNumericString() => GetUnderlyingValue(value).ToString()!;
	}

	extension<TEnum>(IEnumerable<TEnum> values)
		where TEnum : struct, Enum
	{
		public string ToNumericCsv()
		{
			ArgumentNullException.ThrowIfNull(values);

			return string.Join(",", values.Select(v => v.GetUnderlyingValue()));
		}

		public string ToStringCsv()
		{
			if (values is null)
				return "";

			return string.Join(",", values.Select(v => v.ToString()));
		}
	}

	extension(HttpStatusCode hsc)
	{
		public bool IsRedirectCode() => hsc == HttpStatusCode.Moved || hsc == HttpStatusCode.MovedPermanently || hsc == HttpStatusCode.RedirectKeepVerb;
	}
}
