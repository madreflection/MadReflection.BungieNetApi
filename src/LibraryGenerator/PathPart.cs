namespace LibraryGenerator;

public abstract class PathPart
{
	protected PathPart(string value)
	{
		Value = value;
	}


	public abstract int PartType { get; }

	public string Value { get; }


	public static PathPart[] Parse(ReadOnlySpan<char> path)
	{
		List<PathPart> pathParts = [];

		while (path.Length > 0)
		{
			if (path.StartsWith('{'))
			{
				int end = path.IndexOf('}');
				if (end < 0)
					throw new ArgumentException("Unclosed placeholder.");
				++end;  // skip '}'

				string placeholder = path[0..end].ToString();
				string name = placeholder[1..^1];
				pathParts.Add(new PlaceholderPathPart(placeholder, name));
				path = path[end..];
				continue;
			}

			int brace = path.IndexOf("{");
			if (brace < 0)
				brace = path.Length;

			if (path.Length > 0)
				pathParts.Add(new LiteralPathPart(path[..brace].ToString()));
			path = path[brace..];
		}

		return pathParts.ToArray();
	}

}

internal sealed class LiteralPathPart : PathPart
{
	internal LiteralPathPart(string value)
		: base(value)
	{
	}


	public override int PartType => 0;
}

internal sealed class PlaceholderPathPart : PathPart
{
	internal PlaceholderPathPart(string value, string name)
		: base(value)
	{
		Name = name;
	}


	public override int PartType => 1;

	public string Name { get; }
}
