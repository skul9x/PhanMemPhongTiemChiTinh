using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000025 RID: 37
	internal class XlsBiffUncalced : XlsBiffRecord
	{
		// Token: 0x06000080 RID: 128 RVA: 0x00003580 File Offset: 0x00001780
		internal XlsBiffUncalced(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}
	}
}
