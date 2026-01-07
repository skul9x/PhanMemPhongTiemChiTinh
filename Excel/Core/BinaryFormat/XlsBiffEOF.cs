using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000011 RID: 17
	internal class XlsBiffEOF : XlsBiffRecord
	{
		// Token: 0x06000033 RID: 51 RVA: 0x00002857 File Offset: 0x00000A57
		internal XlsBiffEOF(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}
	}
}
