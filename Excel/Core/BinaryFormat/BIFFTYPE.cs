using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000005 RID: 5
	internal enum BIFFTYPE : ushort
	{
		// Token: 0x04000011 RID: 17
		WorkbookGlobals = 5,
		// Token: 0x04000012 RID: 18
		VBModule,
		// Token: 0x04000013 RID: 19
		Worksheet = 16,
		// Token: 0x04000014 RID: 20
		Chart = 32,
		// Token: 0x04000015 RID: 21
		v4MacroSheet = 64,
		// Token: 0x04000016 RID: 22
		v4WorkbookGlobals = 256
	}
}
