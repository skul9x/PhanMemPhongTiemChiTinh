using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001E RID: 30
	internal class XlsBiffQuickTip : XlsBiffRecord
	{
		// Token: 0x06000061 RID: 97 RVA: 0x00002E2D File Offset: 0x0000102D
		internal XlsBiffQuickTip(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}
	}
}
