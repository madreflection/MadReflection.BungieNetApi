#if !NET8_0_OR_GREATER
using System.ComponentModel;

namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false, Inherited = false)]
[EditorBrowsable(EditorBrowsableState.Never)]
public sealed class RequiredMemberAttribute : Attribute
{
	public RequiredMemberAttribute()
	{
	}
}

[AttributeUsage(AttributeTargets.All, AllowMultiple = true, Inherited = false)]
public sealed class CompilerFeatureRequiredAttribute : Attribute
{
	public const string RefStructs = "RefStructs";

	public const string RequiredMembers = "RequiredMembers";

	public string FeatureName { get; }

	public bool IsOptional { get; init; }

	public CompilerFeatureRequiredAttribute(string featureName)
	{
		FeatureName = featureName;
	}
}

[EditorBrowsable(EditorBrowsableState.Never)]
public static class IsExternalInit
{
}
#endif
