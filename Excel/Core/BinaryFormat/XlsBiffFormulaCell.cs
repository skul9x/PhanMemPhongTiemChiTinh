using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000014 RID: 20
	internal class XlsBiffFormulaCell : XlsBiffNumberCell
	{
		// Token: 0x0600003C RID: 60 RVA: 0x000029D2 File Offset: 0x00000BD2
		internal XlsBiffFormulaCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000029E8 File Offset: 0x00000BE8
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000029F0 File Offset: 0x00000BF0
		public Encoding UseEncoding
		{
			get
			{
				return this.m_UseEncoding;
			}
			set
			{
				this.m_UseEncoding = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000029F9 File Offset: 0x00000BF9
		public XlsBiffFormulaCell.FormulaFlags Flags
		{
			get
			{
				return (XlsBiffFormulaCell.FormulaFlags)base.ReadUInt16(14);
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002A03 File Offset: 0x00000C03
		public byte FormulaLength
		{
			get
			{
				return base.ReadByte(15);
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000041 RID: 65 RVA: 0x00002A10 File Offset: 0x00000C10
		public new object Value
		{
			get
			{
				long num = base.ReadInt64(6);
				if ((num & -281474976710656L) != -281474976710656L)
				{
					return Helpers.Int64BitsToDouble(num);
				}
				byte b = (byte)(num & 255L);
				byte b2 = (byte)(num >> 16 & 255L);
				switch (b)
				{
				case 0:
				{
					XlsBiffRecord record = XlsBiffRecord.GetRecord(this.m_bytes, (uint)(base.Offset + base.Size), this.reader);
					XlsBiffFormulaString xlsBiffFormulaString;
					if (record.ID == BIFFRECORDTYPE.SHRFMLA)
					{
						xlsBiffFormulaString = (XlsBiffRecord.GetRecord(this.m_bytes, (uint)(base.Offset + base.Size + record.Size), this.reader) as XlsBiffFormulaString);
					}
					else
					{
						xlsBiffFormulaString = (record as XlsBiffFormulaString);
					}
					if (xlsBiffFormulaString == null)
					{
						return string.Empty;
					}
					xlsBiffFormulaString.UseEncoding = this.m_UseEncoding;
					return xlsBiffFormulaString.Value;
				}
				case 1:
					return b2 != 0;
				case 2:
					return (FORMULAERROR)b2;
				default:
					return null;
				}
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002B14 File Offset: 0x00000D14
		public string Formula
		{
			get
			{
				byte[] array = base.ReadArray(16, (int)this.FormulaLength);
				return Encoding.Default.GetString(array, 0, array.Length);
			}
		}

		// Token: 0x040000AC RID: 172
		private Encoding m_UseEncoding = Encoding.Default;

		// Token: 0x02000015 RID: 21
		[Flags]
		public enum FormulaFlags : ushort
		{
			// Token: 0x040000AE RID: 174
			AlwaysCalc = 1,
			// Token: 0x040000AF RID: 175
			CalcOnLoad = 2,
			// Token: 0x040000B0 RID: 176
			SharedFormulaGroup = 8
		}
	}
}
