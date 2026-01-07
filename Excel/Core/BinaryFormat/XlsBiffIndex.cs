using System;
using System.Collections.Generic;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000017 RID: 23
	internal class XlsBiffIndex : XlsBiffRecord
	{
		// Token: 0x06000048 RID: 72 RVA: 0x00002BC6 File Offset: 0x00000DC6
		internal XlsBiffIndex(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002BD8 File Offset: 0x00000DD8
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public bool IsV8
		{
			get
			{
				return this.isV8;
			}
			set
			{
				this.isV8 = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002BE9 File Offset: 0x00000DE9
		public uint FirstExistingRow
		{
			get
			{
				if (!this.isV8)
				{
					return (uint)base.ReadUInt16(4);
				}
				return base.ReadUInt32(4);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x0600004C RID: 76 RVA: 0x00002C02 File Offset: 0x00000E02
		public uint LastExistingRow
		{
			get
			{
				if (!this.isV8)
				{
					return (uint)base.ReadUInt16(6);
				}
				return base.ReadUInt32(8);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002C1C File Offset: 0x00000E1C
		public uint[] DbCellAddresses
		{
			get
			{
				int recordSize = (int)base.RecordSize;
				int num = this.isV8 ? 16 : 12;
				if (recordSize <= num)
				{
					return new uint[0];
				}
				List<uint> list = new List<uint>((recordSize - num) / 4);
				for (int i = num; i < recordSize; i += 4)
				{
					list.Add(base.ReadUInt32(i));
				}
				return list.ToArray();
			}
		}

		// Token: 0x040000B3 RID: 179
		private bool isV8 = true;
	}
}
