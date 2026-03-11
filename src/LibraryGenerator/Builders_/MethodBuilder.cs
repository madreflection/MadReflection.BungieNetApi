using LibraryGenerator.Writing;
using Microsoft.OpenApi;

namespace LibraryGenerator;

public class MethodBuilder : Builder
{
	private static readonly HashSet<string> _statsOperations =
	[
		// There's no metadata in the JSON that indicates this so it's hard-coded here.
		"Destiny2.GetPostGameCarnageReport"
	];


	public MethodBuilder(string name)
		: base(name)
	{
	}


	public required string Area { get; init; }

	public required HttpMethod HttpMethod { get; init; }

	public TypeReference ReturnType { get; set; }

	public ParameterBuilder[] Parameters { get; init; } = [];

	public PathPart[] PathParts { get; init; } = [];

	public ParameterBuilder[] QueryItems { get; init; } = [];

	public string InterfaceName { get; set; } = "";


	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		writer.Write(indent);
		WriteSignature(writer, false);
		writer.WriteLine();

		using (new CodeBlock(writer, indent))
		{
			WriteParameterNullGuards(writer, indent);

			writer.Write(indent);
			writer.Write($"global::{Constants.RootNamespace}.Api.PathPart[] pathParts =");

			if (PathParts.Length > 0)
			{
				writer.WriteLine();
				writer.Write(indent);
				using (new ExpressionBlock(writer, indent, "[]"))
				{
					foreach (var (pathPartIndex, pathPart) in PathParts.Index())
					{
						if (pathPartIndex > 0)
							writer.Write(",");
						writer.WriteLine();

						writer.Write(indent);
						writer.Write(pathPart switch
						{
							// TODO: Properly escape the value.
							LiteralPathPart lpp => $"global::{Constants.RootNamespace}.Api.PathPart.Literal(\"{lpp.Value}\")",
							PlaceholderPathPart ppp => $"global::{Constants.RootNamespace}.Api.PathPart.Parameter({ppp.Name})",
							_ => ""  // Not possible
						});
					}

					writer.WriteLine();
				}
			}
			else
			{
				writer.Write(" []");
			}
			writer.WriteLine(";");

			string queryItemsExpression = "null";
			if (QueryItems.Length > 0)
			{
				writer.Write(indent);
				writer.WriteLine($"global::System.Collections.Generic.List<global::{Constants.RootNamespace}.Api.QueryStringItem> queryItems = new()");

				writer.Write(indent);
				using (new ExpressionBlock(writer, indent))
				{
					foreach (var (queryItemIndex, queryItem) in QueryItems.Index())
					{
						if (queryItemIndex > 0)
							writer.Write(",");
						writer.WriteLine();

						writer.Write(indent);
						writer.Write($"global::{Constants.RootNamespace}.Api.QueryStringItem.Create(\"{queryItem.Name}\", {queryItem.Name})");
					}

					writer.WriteLine();
				}

				writer.WriteLine(";");

				queryItemsExpression = "queryItems";
			}

			string bungieEndpointBaseMember = _statsOperations.Contains(JsonName) ? "Stats" : "Default";

			writer.Write(indent);
			writer.WriteLine($"{typeof(Uri).QualifiedName} requestUri = GetEndpointUri(BungieEndpointBase.{bungieEndpointBaseMember}, pathParts, {queryItemsExpression});");

			writer.Write(indent);
			if (ReturnType.IsValid)
				writer.Write("return ");
			writer.Write("await SendAsync<");
			writer.Write(ReturnType.QualifiedName);
			writer.Write($">({typeof(HttpMethod).QualifiedName}.{(HttpMethod.AsPascalCase)}, requestUri, ");
			bool hasRequestBody = Parameters.Length > 0 && Parameters[0].Location == ParameterLocation.Body;
			writer.Write(hasRequestBody ? Parameters[0].Name : "null");
			writer.WriteLine(", cancellationToken).ConfigureAwait(false);");
		}
	}

	public void WriteSignature(TextWriter writer, bool declaration)
	{
		if (!declaration)
			writer.Write("async ");

		writer.Write($"global::System.Threading.Tasks.Task");
		if (ReturnType.IsValid)
			writer.Write($"<{ReturnType.QualifiedName}>");
		writer.Write(" ");
		if (!declaration)
			writer.Write($"global::{Constants.RootNamespace}.Api.{InterfaceName}.");
		writer.Write($"{Name}(");

		foreach (var parameterBuilder in Parameters)
		{
			//if (parameterBuilder.IsParams)
			//	writer.Write("params ");
			writer.Write(parameterBuilder.Type.QualifiedName);
			writer.Write(" ");

			writer.Write(parameterBuilder.Name);

			writer.Write(", ");
		}

		writer.Write("global::System.Threading.CancellationToken cancellationToken");
		if (declaration)
			writer.Write(" = default");

		writer.Write(")");
	}

	private void WriteParameterNullGuards(TextWriter writer, IndentationProvider indent)
	{
		foreach (var parameterBuilder in Parameters.Where(p => p.Location == ParameterLocation.Path))
		{
			TypeReference parameterType = parameterBuilder.Type;

			if (parameterType.Type is not null)
			{
				if (!parameterType.Type.IsValueType)
					WriteParameterNullGuard(writer, indent, parameterBuilder.Name);
			}
			else if (parameterType.TypeBuilder is not null)
			{
				if (parameterType.TypeBuilder is ClassBuilder classBuilder)
					WriteParameterNullGuard(writer, indent, parameterBuilder.Name);
			}
		}
	}

	private void WriteParameterNullGuard(TextWriter writer, IndentationProvider indent, string parameterName)
	{
		writer.Write(indent);
		writer.WriteLine($"if ({parameterName} is null)");
		using (indent.Increase())
		{
			writer.Write(indent);
			writer.WriteLine($"throw new {typeof(ArgumentNullException).QualifiedName}(nameof({parameterName}));");
		}
	}
}
