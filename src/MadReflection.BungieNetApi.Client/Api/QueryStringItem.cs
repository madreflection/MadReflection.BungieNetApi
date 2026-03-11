using System;
using System.Globalization;
using System.Net;
using System.Runtime.CompilerServices;

namespace BungieNet.Api;

internal readonly struct QueryStringItem
{
	private QueryStringItem(string name, string? value, bool encodeValue)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(value);

		Name = name;
		Value = value ?? "";
		EncodeValue = encodeValue;
	}


	public string Name { get; }

	public string Value { get; }

	public bool EncodeValue { get; }


	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, string? value) => new QueryStringItem(name, value, false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, bool? value) => new QueryStringItem(name, value is bool b ? b ? "true" : "false" : "", false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, short? value) => new QueryStringItem(name, value?.ToString(), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, int? value) => new QueryStringItem(name, value?.ToString(), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, long? value) => new QueryStringItem(name, value?.ToString(), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, ushort? value) => new QueryStringItem(name, value?.ToString(), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, float? value) => new QueryStringItem(name, value?.ToString(), true);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, double? value) => new QueryStringItem(name, value?.ToString(), true);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, decimal? value) => new QueryStringItem(name, value?.ToString(), true);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create(string name, DateTime? value) => new QueryStringItem(name, value?.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fffzzz", CultureInfo.InvariantCulture), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create<TEnum>(string name, TEnum value)
		where TEnum : struct, Enum
	{
		return new QueryStringItem(name, value.ToString(), false);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create<TEnum>(string name, TEnum? value)
		where TEnum : struct, Enum
	{
		return new QueryStringItem(name, value.ToString(), false);
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static QueryStringItem Create<TEnum>(string name, TEnum[] values)
		where TEnum : struct, Enum
	{
		return new QueryStringItem(name, string.Join(",", values), true);
	}


	public override string ToString() => $"{WebUtility.UrlEncode(Name)}={WebUtility.UrlEncode(Value)}";
}
