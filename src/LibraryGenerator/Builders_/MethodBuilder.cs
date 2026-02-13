namespace LibraryGenerator;

public class MethodBuilder : Builder
{
	public MethodBuilder(string name)
		: base(name)
	{
	}

	public required string Area { get; set; }

	public bool IsPost { get; set; }

	public bool IsStatsEndpoint { get; set; }

	public TypeReference ReturnType { get; set; }

	public List<ParameterBuilder> Parameters { get; set; } = [];

	public List<PathSegment> PathSegments { get; set; } = [];

	public bool IncludeTrailingSlash { get; set; }

	public List<ParameterBuilder> QueryItems { get; set; } = [];

	public override void Write(TextWriter writer)
	{
		base.Write(writer);
	}
}
