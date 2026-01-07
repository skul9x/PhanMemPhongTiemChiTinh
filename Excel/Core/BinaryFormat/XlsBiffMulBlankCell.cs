using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001C RID: 28
	internal class XlsBiffMulBlankCell : XlsBiffBlankCell
	{
		// Token: 0x0600005A RID: 90 RVA: 0x00002D5B File Offset: 0x00000F5B
		internal XlsBiffMulBlankCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00002D66 File Offset: 0x00000F66
		public ushort LastColumnIndex
		{
			get
			{
				return base.ReadUInt16((int)(base.RecordSize - 2));
			}
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00002D78 File Offset: 0x00000F78
		public ushort GetXF(ushort ColumnIdx)
		{
			int num = (int)(4 + 6 * (ColumnIdx - base.ColumnIndex));
			if (num > (int)(base.RecordSize - 2))
			{
				return 0;
			}
			return base.ReadUInt16(num);
		}
	}
}
