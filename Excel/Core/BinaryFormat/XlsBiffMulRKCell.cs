using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001D RID: 29
	internal class XlsBiffMulRKCell : XlsBiffBlankCell
	{
		// Token: 0x0600005D RID: 93 RVA: 0x00002DA6 File Offset: 0x00000FA6
		internal XlsBiffMulRKCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600005E RID: 94 RVA: 0x00002DB1 File Offset: 0x00000FB1
		public ushort LastColumnIndex
		{
			get
			{
				return base.ReadUInt16((int)(base.RecordSize - 2));
			}
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002DC4 File Offset: 0x00000FC4
		public ushort GetXF(ushort ColumnIdx)
		{
			int num = (int)(4 + 6 * (ColumnIdx - base.ColumnIndex));
			if (num > (int)(base.RecordSize - 2))
			{
				return 0;
			}
			return base.ReadUInt16(num);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002DF4 File Offset: 0x00000FF4
		public double GetValue(ushort ColumnIdx)
		{
			int num = (int)(6 + 6 * (ColumnIdx - base.ColumnIndex));
			if (num > (int)base.RecordSize)
			{
				return 0.0;
			}
			return XlsBiffRKCell.NumFromRK(base.ReadUInt32(num));
		}
	}
}
