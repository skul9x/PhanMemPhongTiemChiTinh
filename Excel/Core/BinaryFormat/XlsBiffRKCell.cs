using System;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001F RID: 31
	internal class XlsBiffRKCell : XlsBiffBlankCell
	{
		// Token: 0x06000062 RID: 98 RVA: 0x00002E38 File Offset: 0x00001038
		internal XlsBiffRKCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x06000063 RID: 99 RVA: 0x00002E43 File Offset: 0x00001043
		public double Value
		{
			get
			{
				return XlsBiffRKCell.NumFromRK(base.ReadUInt32(6));
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002E54 File Offset: 0x00001054
		public static double NumFromRK(uint rk)
		{
			double num;
			if ((rk & 2U) == 2U)
			{
				num = (double)(rk >> 2 | (((rk & 2147483648U) == 0U) ? 0U : 3221225472U));
			}
			else
			{
				num = Helpers.Int64BitsToDouble((long)((long)((ulong)(rk & 4294967292U)) << 32));
			}
			if ((rk & 1U) == 1U)
			{
				num /= 100.0;
			}
			return num;
		}
	}
}
