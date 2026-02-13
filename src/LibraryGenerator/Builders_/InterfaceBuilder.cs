namespace LibraryGenerator;

public class InterfaceBuilder : TypeBuilder
{
	public InterfaceBuilder(string name)
		: base(name)
	{
	}

	public required string Area { get; set; }

	public List<MethodBuilder> Methods { get; set; } = [];


	public override void Write(TextWriter writer)
	{
		writer.WriteLine("using System;");
		writer.WriteLine("using System.Threading.Tasks;");
		writer.WriteLine("using Newtonsoft.Json;");
		writer.WriteLine();

		writer.WriteLine("namespace BungieNet.Api");
		writer.WriteLine("{");

		writer.WriteLine($"\tpublic interface {Name}");
		writer.WriteLine("\t{");

		int lastIndex = Methods.Count - 1;

		for (int index = 0; index <= lastIndex; index++)
		{
			MethodBuilder methodBuilder = Methods[index];

			writer.Write("\t\t");
			WriteSignature(writer, methodBuilder);
			writer.WriteLine(";");

			writer.Write("\t\t");
			WriteAsyncSignature(writer, methodBuilder);
			writer.WriteLine(";");

			if (index < lastIndex)
				writer.WriteLine();
		}

		writer.WriteLine("\t}");

		writer.WriteLine();

		writer.WriteLine("\tpartial interface IBungieClient");
		writer.WriteLine("\t{");
		writer.WriteLine($"\t\t{Name} {Area} {{ get; }}");
		writer.WriteLine("\t}");

		writer.WriteLine();

		writer.WriteLine($"\tpartial class BungieClient : {Name}");
		writer.WriteLine("\t{");
		writer.WriteLine($"\t\tpublic {Name} {Area} => this;");
		writer.WriteLine();
		writer.WriteLine();

		for (int methodIndex = 0; methodIndex <= lastIndex; ++methodIndex)
		{
			MethodBuilder methodBuilder = Methods[methodIndex];

			writer.Write($"\t\t{methodBuilder.ReturnType.QualifiedName} {Name}.{methodBuilder.Name}(");
			WriteParameters(writer, methodBuilder.Parameters, typeDeclaration: true);
			writer.Write($") => {Area}.{methodBuilder.Name}Async(");
			WriteParameters(writer, methodBuilder.Parameters, typeDeclaration: false);
			writer.WriteLine(").GetAwaiter().GetResult();");


			writer.Write($"\t\tTask<{methodBuilder.ReturnType.QualifiedName}> {Name}.{methodBuilder.Name}Async(");
			WriteParameters(writer, methodBuilder.Parameters, typeDeclaration: true);
			writer.WriteLine($")");

			writer.WriteLine("\t\t{");

			WriteParameterNullGuards(writer, methodBuilder);

			writer.Write("\t\t\tstring[] pathSegments = new string[] { ");
			int lastPathSegmentIndex = methodBuilder.PathSegments.Count - 1;
			for (int pathSegmentIndex = 0; pathSegmentIndex <= lastPathSegmentIndex; ++pathSegmentIndex)
			{
				PathSegment pathSegment = methodBuilder.PathSegments[pathSegmentIndex];

				writer.Write(pathSegment.StringExpression);

				if (pathSegmentIndex < lastPathSegmentIndex)
					writer.Write(", ");
			}
			writer.WriteLine(" };");

			string includeTrailingSlashExpression = methodBuilder.IncludeTrailingSlash.ToString().ToLower();
			string queryItemsExpression = "null";
			if (methodBuilder.QueryItems.Count > 0)
			{
				writer.WriteLine("\t\t\tSystem.Collections.Generic.List<QueryStringItem> queryItems = new System.Collections.Generic.List<QueryStringItem>()");
				writer.WriteLine("\t\t\t{");

				int lastQueryItemIndex = methodBuilder.QueryItems.Count - 1;

				for (int queryItemIndex = 0; queryItemIndex <= lastQueryItemIndex; ++queryItemIndex)
				{
					var queryItem = methodBuilder.QueryItems[queryItemIndex];

					writer.Write($"\t\t\t\tnew QueryStringItem(\"{queryItem.Name}\", {queryItem.StringExpression})");

					if (queryItemIndex < lastQueryItemIndex)
						writer.Write(",");

					writer.WriteLine();
				}

				writer.WriteLine("\t\t\t};");

				queryItemsExpression = "queryItems";
			}

			string bungieEndpointBaseMember = methodBuilder.IsStatsEndpoint ? "Stats" : "Default";

			writer.WriteLine($"\t\t\tUri uri = GetEndpointUri(BungieEndpointBase.{bungieEndpointBaseMember}, pathSegments, {includeTrailingSlashExpression}, {queryItemsExpression});");

			writer.Write("\t\t\treturn ");
			string getOrPost = methodBuilder.IsPost ? "Post" : "Get";
			if (methodBuilder.ReturnType.IsArray)
			{
				if (methodBuilder.ReturnType.TypeBuilder is ArrayBuilder arrayBuilder)
				{
					var elementType = arrayBuilder.ElementType;
					writer.Write($"{getOrPost}EntityArrayAsync");
					writer.Write("<");
					if (methodBuilder.IsPost && methodBuilder.Parameters.Count > 0 && methodBuilder.Parameters[0].Location == BuilderParameterLocation.Body)
						writer.Write($"{methodBuilder.Parameters[0].Type.QualifiedName}, ");
					writer.Write($"{elementType.QualifiedName}>");
				}
				else if (methodBuilder.ReturnType.Type is Type arrayType)
				{
					var elementType = arrayType.GetElementType()!;
					writer.Write($"{getOrPost}EntityArrayAsync");
					writer.Write("<");
					if (methodBuilder.IsPost && methodBuilder.Parameters.Count > 0 && methodBuilder.Parameters[0].Location == BuilderParameterLocation.Body)
						writer.Write($"{methodBuilder.Parameters[0].Type.QualifiedName}, ");
					writer.Write($"{elementType.Name}>");
				}
			}
			else
			{
				writer.Write($"{getOrPost}EntityAsync");
				writer.Write("<");
				if (methodBuilder.IsPost && methodBuilder.Parameters.Count > 0 && methodBuilder.Parameters[0].Location == BuilderParameterLocation.Body)
					writer.Write($"{methodBuilder.Parameters[0].Type.QualifiedName}, ");
				writer.Write($"{methodBuilder.ReturnType.QualifiedName}>");
			}
			writer.Write("(uri");
			if (methodBuilder.IsPost && methodBuilder.Parameters.Count > 0 && methodBuilder.Parameters[0].Location == BuilderParameterLocation.Body)
				writer.Write($", {methodBuilder.Parameters[0].Name}");
			writer.WriteLine(");");

			writer.WriteLine("\t\t}");

			if (methodIndex < lastIndex)
				writer.WriteLine();
		}

		writer.WriteLine("\t}");

		writer.WriteLine("}");
	}

	private static void WriteParameterNullGuards(TextWriter writer, MethodBuilder methodBuilder)
	{
		foreach (var parameterBuilder in methodBuilder.Parameters.Where(p => p.Location == BuilderParameterLocation.Path))
		{
			TypeReference parameterType = parameterBuilder.Type;

			if (parameterType.Type is not null)
			{
				if (!parameterType.Type.IsValueType)
					WriteParameterNullGuard(writer, parameterBuilder.Name);
			}
			else if (parameterType.TypeBuilder is not null)
			{
				if (parameterType.TypeBuilder is ClassBuilder classBuilder)
					WriteParameterNullGuard(writer, parameterBuilder.Name);
			}
		}
	}

	private static void WriteParameterNullGuard(TextWriter writer, string parameterName)
	{
		writer.WriteLine($"\t\t\tif ({parameterName} is null)");
		writer.WriteLine($"\t\t\t\tthrow new ArgumentNullException(nameof({parameterName}));");
	}

	private void WriteSignature(TextWriter writer, MethodBuilder methodBuilder)
	{
		writer.Write($"{methodBuilder.ReturnType.QualifiedName} {methodBuilder.Name}(");
		WriteParameters(writer, methodBuilder.Parameters, true);
		writer.Write(")");
	}

	private void WriteAsyncSignature(TextWriter writer, MethodBuilder methodBuilder)
	{
		writer.Write($"Task<{methodBuilder.ReturnType.QualifiedName}> {methodBuilder.Name}Async(");
		WriteParameters(writer, methodBuilder.Parameters, true);
		writer.Write(")");
	}

	private void WriteParameters(TextWriter writer, List<ParameterBuilder> parameters, bool typeDeclaration)
	{
		int lastParameterIndex = parameters.Count - 1;

		for (int parameterIndex = 0; parameterIndex <= lastParameterIndex; ++parameterIndex)
		{
			ParameterBuilder parameterBuilder = parameters[parameterIndex];

			if (typeDeclaration)
			{
				if (parameterBuilder.IsParams)
					writer.Write("params ");
				writer.Write(parameterBuilder.Type.QualifiedName);
				writer.Write(" ");
			}
			writer.Write(parameterBuilder.Name);

			if (parameterIndex < lastParameterIndex)
				writer.Write(", ");
		}
	}
}
