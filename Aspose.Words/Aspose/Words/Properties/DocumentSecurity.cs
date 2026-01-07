using System;

namespace Aspose.Words.Properties
{
	// Token: 0x0200063C RID: 1596
	[Flags]
	public enum DocumentSecurity
	{
		// Token: 0x04002C30 RID: 11312
		None = 0,
		// Token: 0x04002C31 RID: 11313
		PasswordProtected = 1,
		// Token: 0x04002C32 RID: 11314
		ReadOnlyRecommended = 2,
		// Token: 0x04002C33 RID: 11315
		ReadOnlyEnforced = 4,
		// Token: 0x04002C34 RID: 11316
		ReadOnlyExceptAnnotations = 8
	}
}
