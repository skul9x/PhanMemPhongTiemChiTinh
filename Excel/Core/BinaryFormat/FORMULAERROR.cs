using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000007 RID: 7
	internal enum FORMULAERROR : byte
	{
		// Token: 0x04000094 RID: 148
		NULL,
		// Token: 0x04000095 RID: 149
		DIV0 = 7,
		// Token: 0x04000096 RID: 150
		VALUE = 15,
		// Token: 0x04000097 RID: 151
		REF = 23,
		// Token: 0x04000098 RID: 152
		NAME = 29,
		// Token: 0x04000099 RID: 153
		NUM = 36,
		// Token: 0x0400009A RID: 154
		NA = 42
	}
}
