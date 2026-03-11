using Microsoft.OpenApi;

namespace LibraryGenerator;

public class ParameterBuilder : Builder
{
	public ParameterBuilder(string name)
		: base(name)
	{
	}


	public TypeReference Type { get; set; }

	public ParameterLocation Location { get; set; }

	public bool IsParams { get; set; }

	[Obsolete("Wrong responsibility.", true)]
	public string StringExpression
	{
		get
		{
			TypeReference parameterType = Type;

			if (parameterType.Type is not null)
			{
				if (parameterType.Type.IsArray)
				{

				}

				if (parameterType.Type.IsPrimative)
					return Name;

				if (parameterType.Type == typeof(string))
				{
					if (Location == ParameterLocation.Query)
						return $"({Name} ?? \"\")";

					return Name;
				}

				if (!parameterType.Type.IsValueType && Location == ParameterLocation.Query)
					return $"({Name}?.ToString() ?? \"\")";

				return Name + ".ToString()";
			}

			if (parameterType.TypeBuilder is TypeBuilder typeBuilder)
			{
				if (typeBuilder is EnumBuilder enumBuilder)
					//return $"(({Util.GetEnumUnderlyingTypeKeyword(enumBuilder.UnderlyingType)}){Name})";
					return $"{Name}";

				if (typeBuilder is ClassBuilder classBuilder)
				{
					if (Location == ParameterLocation.Query)
						return $"({Name}?.ToString())";

					return $"{Name}.ToString()";
				}

				if (typeBuilder is ArrayBuilder arrayBuilder)
					return $"string.Join(\",\", {Name})";

				throw new Exception("What happened?!");
			}

			if (parameterType.JsonPath is not null)
				throw new Exception("What happened?!");

			throw new Exception("What happened?!");
		}
	}
}
