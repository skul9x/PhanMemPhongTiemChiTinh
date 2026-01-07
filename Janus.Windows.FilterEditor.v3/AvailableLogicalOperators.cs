using System;

namespace Janus.Windows.FilterEditor
{
	// Token: 0x02000015 RID: 21
	[Flags]
	public enum AvailableLogicalOperators
	{
		// Token: 0x04000081 RID: 129
		And = 1,
		// Token: 0x04000082 RID: 130
		AndNot = 2,
		// Token: 0x04000083 RID: 131
		Or = 4,
		// Token: 0x04000084 RID: 132
		OrNot = 8,
		// Token: 0x04000085 RID: 133
		Xor = 16,
		// Token: 0x04000086 RID: 134
		XorNot = 32,
		// Token: 0x04000087 RID: 135
		All = 63
	}
}
