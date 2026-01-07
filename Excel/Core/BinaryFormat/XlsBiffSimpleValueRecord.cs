using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000021 RID: 33
	internal class XlsBiffSimpleValueRecord : XlsBiffRecord
	{
		// Token: 0x0600006C RID: 108 RVA: 0x00002EE4 File Offset: 0x000010E4
		internal XlsBiffSimpleValueRecord(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002EEF File Offset: 0x000010EF
		public ushort Value
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}
	}
}
