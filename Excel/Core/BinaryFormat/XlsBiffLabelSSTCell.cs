using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001B RID: 27
	internal class XlsBiffLabelSSTCell : XlsBiffBlankCell
	{
		// Token: 0x06000057 RID: 87 RVA: 0x00002D39 File Offset: 0x00000F39
		internal XlsBiffLabelSSTCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000058 RID: 88 RVA: 0x00002D44 File Offset: 0x00000F44
		public uint SSTIndex
		{
			get
			{
				return base.ReadUInt32(6);
			}
		}

		// Token: 0x06000059 RID: 89 RVA: 0x00002D4D File Offset: 0x00000F4D
		public string Text(XlsBiffSST sst)
		{
			return sst.GetString(this.SSTIndex);
		}
	}
}
