using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000009 RID: 9
	internal class XlsBiffBlankCell : XlsBiffRecord
	{
		// Token: 0x06000013 RID: 19 RVA: 0x000025D9 File Offset: 0x000007D9
		internal XlsBiffBlankCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000014 RID: 20 RVA: 0x000025E4 File Offset: 0x000007E4
		public ushort RowIndex
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000015 RID: 21 RVA: 0x000025ED File Offset: 0x000007ED
		public ushort ColumnIndex
		{
			get
			{
				return base.ReadUInt16(2);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000016 RID: 22 RVA: 0x000025F6 File Offset: 0x000007F6
		public ushort XFormat
		{
			get
			{
				return base.ReadUInt16(4);
			}
		}
	}
}
