using System;

namespace log4net.Core
{
	// Token: 0x0200008A RID: 138
	[Flags]
	public enum FixFlags
	{
		// Token: 0x0400013D RID: 317
		[Obsolete("Replaced by composite Properties")]
		Mdc = 1,
		// Token: 0x0400013E RID: 318
		Ndc = 2,
		// Token: 0x0400013F RID: 319
		Message = 4,
		// Token: 0x04000140 RID: 320
		ThreadName = 8,
		// Token: 0x04000141 RID: 321
		LocationInfo = 16,
		// Token: 0x04000142 RID: 322
		UserName = 32,
		// Token: 0x04000143 RID: 323
		Domain = 64,
		// Token: 0x04000144 RID: 324
		Identity = 128,
		// Token: 0x04000145 RID: 325
		Exception = 256,
		// Token: 0x04000146 RID: 326
		Properties = 512,
		// Token: 0x04000147 RID: 327
		None = 0,
		// Token: 0x04000148 RID: 328
		All = 268435455,
		// Token: 0x04000149 RID: 329
		Partial = 844
	}
}
