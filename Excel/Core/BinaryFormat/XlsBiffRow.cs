using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000020 RID: 32
	internal class XlsBiffRow : XlsBiffRecord
	{
		// Token: 0x06000065 RID: 101 RVA: 0x00002EA1 File Offset: 0x000010A1
		internal XlsBiffRow(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x06000066 RID: 102 RVA: 0x00002EAC File Offset: 0x000010AC
		public ushort RowIndex
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002EB5 File Offset: 0x000010B5
		public ushort FirstDefinedColumn
		{
			get
			{
				return base.ReadUInt16(2);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002EBE File Offset: 0x000010BE
		public ushort LastDefinedColumn
		{
			get
			{
				return base.ReadUInt16(4);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002EC7 File Offset: 0x000010C7
		public uint RowHeight
		{
			get
			{
				return (uint)base.ReadUInt16(6);
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002ED0 File Offset: 0x000010D0
		public ushort Flags
		{
			get
			{
				return base.ReadUInt16(12);
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002EDA File Offset: 0x000010DA
		public ushort XFormat
		{
			get
			{
				return base.ReadUInt16(14);
			}
		}
	}
}
