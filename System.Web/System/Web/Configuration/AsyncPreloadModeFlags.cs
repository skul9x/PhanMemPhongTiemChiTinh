using System;

namespace System.Web.Configuration
{
	// Token: 0x0200069B RID: 1691
	[Flags]
	public enum AsyncPreloadModeFlags
	{
		// Token: 0x04002AFB RID: 11003
		None = 0,
		// Token: 0x04002AFC RID: 11004
		Form = 1,
		// Token: 0x04002AFD RID: 11005
		FormMultiPart = 2,
		// Token: 0x04002AFE RID: 11006
		NonForm = 4,
		// Token: 0x04002AFF RID: 11007
		AllFormTypes = 3,
		// Token: 0x04002B00 RID: 11008
		All = 7
	}
}
