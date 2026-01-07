using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000018 RID: 24
	internal class XlsBiffIntegerCell : XlsBiffBlankCell
	{
		// Token: 0x0600004E RID: 78 RVA: 0x00002C74 File Offset: 0x00000E74
		internal XlsBiffIntegerCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002C7F File Offset: 0x00000E7F
		public uint Value
		{
			get
			{
				return (uint)base.ReadUInt16(6);
			}
		}
	}
}
