using System;

namespace System.Text.RegularExpressions
{
	/// <summary>Provides enumerated values to use to set regular expression options.</summary>
	// Token: 0x020006A0 RID: 1696
	[Flags]
	[__DynamicallyInvokable]
	public enum RegexOptions
	{
		/// <summary>Specifies that no options are set.</summary>
		// Token: 0x04002E18 RID: 11800
		[__DynamicallyInvokable]
		None = 0,
		/// <summary>Specifies case-insensitive matching.</summary>
		// Token: 0x04002E19 RID: 11801
		[__DynamicallyInvokable]
		IgnoreCase = 1,
		/// <summary>Multiline mode. Changes the meaning of ^ and $ so they match at the beginning and end, respectively, of any line, and not just the beginning and end of the entire string.</summary>
		// Token: 0x04002E1A RID: 11802
		[__DynamicallyInvokable]
		Multiline = 2,
		/// <summary>Specifies that the only valid captures are explicitly named or numbered groups of the form (?&lt;name&gt;…). This allows unnamed parentheses to act as noncapturing groups without the syntactic clumsiness of the expression (?:…).</summary>
		// Token: 0x04002E1B RID: 11803
		[__DynamicallyInvokable]
		ExplicitCapture = 4,
		/// <summary>Specifies that the regular expression is compiled to an assembly. This yields faster execution but increases startup time. This value should not be assigned to the <see cref="P:System.Text.RegularExpressions.RegexCompilationInfo.Options" /> property when calling the <see cref="M:System.Text.RegularExpressions.Regex.CompileToAssembly(System.Text.RegularExpressions.RegexCompilationInfo[],System.Reflection.AssemblyName)" /> method. </summary>
		// Token: 0x04002E1C RID: 11804
		[__DynamicallyInvokable]
		Compiled = 8,
		/// <summary>Specifies single-line mode. Changes the meaning of the dot (.) so it matches every character (instead of every character except \n).</summary>
		// Token: 0x04002E1D RID: 11805
		[__DynamicallyInvokable]
		Singleline = 16,
		/// <summary>Eliminates unescaped white space from the pattern and enables comments marked with #. However, the <see cref="F:System.Text.RegularExpressions.RegexOptions.IgnorePatternWhitespace" /> value does not affect or eliminate white space in character classes. </summary>
		// Token: 0x04002E1E RID: 11806
		[__DynamicallyInvokable]
		IgnorePatternWhitespace = 32,
		/// <summary>Specifies that the search will be from right to left instead of from left to right.</summary>
		// Token: 0x04002E1F RID: 11807
		[__DynamicallyInvokable]
		RightToLeft = 64,
		/// <summary>Enables ECMAScript-compliant behavior for the expression. This value can be used only in conjunction with the <see cref="F:System.Text.RegularExpressions.RegexOptions.IgnoreCase" />, <see cref="F:System.Text.RegularExpressions.RegexOptions.Multiline" />, and <see cref="F:System.Text.RegularExpressions.RegexOptions.Compiled" /> values. The use of this value with any other values results in an exception.</summary>
		// Token: 0x04002E20 RID: 11808
		[__DynamicallyInvokable]
		ECMAScript = 256,
		/// <summary>Specifies that cultural differences in language is ignored. See Performing Culture-Insensitive Operations in the RegularExpressions Namespace for more information.</summary>
		// Token: 0x04002E21 RID: 11809
		[__DynamicallyInvokable]
		CultureInvariant = 512
	}
}
