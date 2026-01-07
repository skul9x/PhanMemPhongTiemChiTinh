using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200000E RID: 14
	internal class XlsBiffContinue : XlsBiffRecord
	{
		// Token: 0x06000027 RID: 39 RVA: 0x00002758 File Offset: 0x00000958
		internal XlsBiffContinue(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}
	}
}
