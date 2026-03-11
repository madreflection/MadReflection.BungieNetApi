using LibraryGenerator.Writing;

namespace LibraryGenerator;

public abstract class Builder
{
	public Builder(string name)
	{
		Name = name;
	}


	public string Name { get; }

	public string JsonName { get; set; } = "";

	public string? Description { get; set; }


	public virtual void Write(TextWriter writer, IndentationProvider indent)
	{
	}
}
