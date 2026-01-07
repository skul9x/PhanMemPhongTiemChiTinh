using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200000A RID: 10
	internal class XlsBiffBOF : XlsBiffRecord
	{
		// Token: 0x06000017 RID: 23 RVA: 0x000025FF File Offset: 0x000007FF
		internal XlsBiffBOF(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000260A File Offset: 0x0000080A
		public ushort Version
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x00002613 File Offset: 0x00000813
		public BIFFTYPE Type
		{
			get
			{
				return (BIFFTYPE)base.ReadUInt16(2);
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000261C File Offset: 0x0000081C
		public ushort CreationID
		{
			get
			{
				if (base.RecordSize < 6)
				{
					return 0;
				}
				return base.ReadUInt16(4);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002630 File Offset: 0x00000830
		public ushort CreationYear
		{
			get
			{
				if (base.RecordSize < 8)
				{
					return 0;
				}
				return base.ReadUInt16(6);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002644 File Offset: 0x00000844
		public uint HistoryFlag
		{
			get
			{
				if (base.RecordSize < 12)
				{
					return 0U;
				}
				return base.ReadUInt32(8);
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002659 File Offset: 0x00000859
		public uint MinVersionToOpen
		{
			get
			{
				if (base.RecordSize < 16)
				{
					return 0U;
				}
				return base.ReadUInt32(12);
			}
		}
	}
}
