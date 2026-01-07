using System;
using System.Collections.Generic;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200000F RID: 15
	internal class XlsBiffDbCell : XlsBiffRecord
	{
		// Token: 0x06000028 RID: 40 RVA: 0x00002763 File Offset: 0x00000963
		internal XlsBiffDbCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000029 RID: 41 RVA: 0x0000276E File Offset: 0x0000096E
		public int RowAddress
		{
			get
			{
				return base.Offset - base.ReadInt32(0);
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002780 File Offset: 0x00000980
		public uint[] CellAddresses
		{
			get
			{
				int num = this.RowAddress - 20;
				List<uint> list = new List<uint>();
				for (int i = 4; i < (int)base.RecordSize; i += 4)
				{
					list.Add((uint)(num + (int)base.ReadUInt16(i)));
				}
				return list.ToArray();
			}
		}
	}
}
