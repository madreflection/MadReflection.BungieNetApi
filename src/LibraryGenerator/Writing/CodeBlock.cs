namespace LibraryGenerator.Writing;

public class CodeBlock : IDisposable
{
	private TextWriter? _writer;
	private IDisposable? _indentationLevel;
	private IndentationProvider _indent;

	public CodeBlock(TextWriter writer, IndentationProvider indent)
	{
		ArgumentNullException.ThrowIfNull(writer);
		ArgumentNullException.ThrowIfNull(indent);

		_writer = writer;
		_indent = indent;

		_writer.Write(_indent);
		_writer.WriteLine("{");

		_indentationLevel = indent.Increase();
	}


	void IDisposable.Dispose()
	{
		(TextWriter? writer, _writer) = (_writer, null);
		(IDisposable? indentationLevel, _indentationLevel) = (_indentationLevel, null);

		indentationLevel?.Dispose();

		if (writer is not null)
		{
			writer.Write(_indent);
			writer.WriteLine("}");
		}
	}
}
