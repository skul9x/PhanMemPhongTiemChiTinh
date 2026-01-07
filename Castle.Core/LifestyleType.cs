using System;

namespace Castle.Core
{
	// Token: 0x0200003D RID: 61
	public enum LifestyleType
	{
		// Token: 0x04000036 RID: 54
		Undefined,
		// Token: 0x04000037 RID: 55
		Singleton,
		// Token: 0x04000038 RID: 56
		Thread,
		// Token: 0x04000039 RID: 57
		Transient,
		// Token: 0x0400003A RID: 58
		Pooled,
		// Token: 0x0400003B RID: 59
		Custom,
		// Token: 0x0400003C RID: 60
		PerWebRequest
	}
}
