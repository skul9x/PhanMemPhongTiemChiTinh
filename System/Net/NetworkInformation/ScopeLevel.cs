using System;

namespace System.Net.NetworkInformation
{
	// Token: 0x020002A3 RID: 675
	[__DynamicallyInvokable]
	public enum ScopeLevel
	{
		// Token: 0x040018B5 RID: 6325
		[__DynamicallyInvokable]
		None,
		// Token: 0x040018B6 RID: 6326
		[__DynamicallyInvokable]
		Interface,
		// Token: 0x040018B7 RID: 6327
		[__DynamicallyInvokable]
		Link,
		// Token: 0x040018B8 RID: 6328
		[__DynamicallyInvokable]
		Subnet,
		// Token: 0x040018B9 RID: 6329
		[__DynamicallyInvokable]
		Admin,
		// Token: 0x040018BA RID: 6330
		[__DynamicallyInvokable]
		Site,
		// Token: 0x040018BB RID: 6331
		[__DynamicallyInvokable]
		Organization = 8,
		// Token: 0x040018BC RID: 6332
		[__DynamicallyInvokable]
		Global = 14
	}
}
