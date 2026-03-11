namespace LibraryGenerator.Writing;

public class ExpressionBlock : IDisposable
{
	private TextWriter? _writer;
	private IDisposable? _indentationLevel;
	private IndentationProvider _indent;
	private readonly char _endChar;

	public ExpressionBlock(TextWriter writer, IndentationProvider indent, string chars = "{}")
	{
		ArgumentNullException.ThrowIfNull(writer);
		ArgumentNullException.ThrowIfNull(indent);
		ArgumentNullException.ThrowIfNull(chars);
		if (chars.Length != 2)
			throw new ArgumentException("The 'chars' argument must be 2 in length.");

		_writer = writer;
		_indent = indent;

		_writer.Write(chars[0]);

		_indentationLevel = indent.Increase();
		_endChar = chars[1];
	}


	void IDisposable.Dispose()
	{
		(TextWriter? writer, _writer) = (_writer, null);
		(IDisposable? indentationLevel, _indentationLevel) = (_indentationLevel, null);

		indentationLevel?.Dispose();

		if (writer is not null)
		{
			writer.Write(_indent);
			writer.Write(_endChar);
		}
	}
}
