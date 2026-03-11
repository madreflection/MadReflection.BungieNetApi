using System.Runtime.CompilerServices;

namespace LibraryGenerator.Writing;

public class IndentationProvider
{
	private readonly object _indentCacheSyncRoot;
	private readonly Dictionary<int, string> _indentCache;
	private readonly string _indentChars;
	private int _level;
	private string? _current;


	public IndentationProvider(string? indentChars = null)
		: this(0, indentChars)
	{
	}

	public IndentationProvider(int initialLevel, string? indentChars = null)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(initialLevel);

		if (indentChars is not { Length: > 0 })
			indentChars = "\t";

		_indentCacheSyncRoot = new();
		_indentCache = [];
		_indentChars = indentChars;
		_level = initialLevel;
		_current = null;
	}

	private IndentationProvider(IndentationProvider predecessor)
	{
		_indentCacheSyncRoot = predecessor._indentCacheSyncRoot;
		_indentCache = predecessor._indentCache;
		_indentChars = predecessor._indentChars;
		_level = predecessor._level;
		_current = predecessor._current;
	}


	public string Indentation
	{
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		get => GetIndentation(_level);
	}

	private string GetIndentation(int indentLevel)
	{
		if (_current is null)
		{
			if (indentLevel == 0)
				return _current = "";

			if (indentLevel == 1)
				return _current = _indentChars;

			lock (_indentCacheSyncRoot)
			{
				if (!_indentCache.TryGetValue(indentLevel, out string? indent))
				{
					ReadOnlySpan<char> sourceChars = _indentChars;

					int indentLength = sourceChars.Length;

					Span<char> chars = stackalloc char[indentLevel * indentLength];

					for (int i = 0; i < chars.Length; i += indentLength)
						sourceChars.CopyTo(chars.Slice(i, indentLength));

					_indentCache[indentLevel] = indent = chars.ToString();
				}

				_current = indent;
			}
		}

		return _current;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public IDisposable Increase() => new IndentationContext(this);

	public override string ToString() => GetIndentation(_level);


	public struct IndentationContext : IDisposable
	{
		private IndentationProvider? _indentationProvider;


		public IndentationContext(IndentationProvider indentationProvider)
		{
			_indentationProvider = indentationProvider;

			++_indentationProvider._level;
			_indentationProvider._current = null;
		}

		public void Dispose()
		{
			if (_indentationProvider is not null)
			{
				--_indentationProvider._level;
				_indentationProvider._current = null;

				_indentationProvider = null;
			}
		}
	}
}
