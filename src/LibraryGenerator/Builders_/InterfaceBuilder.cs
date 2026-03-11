using LibraryGenerator.Writing;

namespace LibraryGenerator;

public class InterfaceBuilder : TypeBuilder
{
	public InterfaceBuilder(string name)
		: base(name)
	{
	}


	public required string Area { get; set; }

	public required List<MethodBuilder> Methods { get; set; }


	public override void Write(TextWriter writer, IndentationProvider indent)
	{
		writer.Write(indent);
		writer.WriteLine($"namespace {Constants.RootNamespace}.Api;");
		writer.WriteLine();

		writer.Write(indent);
		writer.WriteLine($"public interface {Name}");

		using (new CodeBlock(writer, indent))
		{
			foreach (var methodBuilder in Methods)
			{
				writer.Write(indent);
				methodBuilder.WriteSignature(writer, true);
				writer.WriteLine(";");
			}
		}

		writer.WriteLine();

		writer.Write(indent);
		writer.WriteLine("partial interface IBungieClient");

		using (new CodeBlock(writer, indent))
		{
			writer.Write(indent);
			writer.WriteLine($"global::{Constants.RootNamespace}.Api.{Name} {Area} {{ get; }}");
		}

		writer.WriteLine();

		writer.Write(indent);
		writer.WriteLine($"partial class BungieClient : global::{Constants.RootNamespace}.Api.{Name}");

		using (new CodeBlock(writer, indent))
		{
			writer.Write(indent);
			writer.WriteLine($"public global::{Constants.RootNamespace}.Api.{Name} {Area} => this;");
			writer.WriteLine();
			writer.WriteLine();

			foreach (var (methodIndex, methodBuilder) in Methods.Index())
			{
				if (methodIndex > 0)
					writer.WriteLine();

				methodBuilder.InterfaceName = Name;

				methodBuilder.Write(writer, indent);
			}
		}
	}
}
