using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace BungieNet.Api;

internal readonly struct PathPart
{
	private readonly string _value;
	private readonly bool _encode;


	private PathPart(string value, bool encode)
	{
		_value = value;
		_encode = value is not null && encode;
	}


	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Literal(string value) => new PathPart(value ?? throw new ArgumentNullException(nameof(value)), false);

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(string value) => new PathPart(value ?? throw new ArgumentNullException(nameof(value)), true);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(bool value) => new PathPart(value ? "true" : "false", false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(int value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(uint value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(long value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(float value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), true);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(double value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), true);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(decimal value) => new PathPart(value.ToString(CultureInfo.InvariantCulture), false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter(DateTime value) => new PathPart(value.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fffzzz", CultureInfo.InvariantCulture), false);
	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public static PathPart Parameter<TEnum>(TEnum value) where TEnum : struct, Enum => new PathPart(value.ToString(), false);


	public override string ToString() => _encode ? Uri.EscapeDataString(_value) : _value ?? "";
}
