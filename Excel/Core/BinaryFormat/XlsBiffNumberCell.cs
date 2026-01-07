using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000013 RID: 19
	internal class XlsBiffNumberCell : XlsBiffBlankCell
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000029BE File Offset: 0x00000BBE
		internal XlsBiffNumberCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000029C9 File Offset: 0x00000BC9
		public double Value
		{
			get
			{
				return base.ReadDouble(6);
			}
		}
	}
}
