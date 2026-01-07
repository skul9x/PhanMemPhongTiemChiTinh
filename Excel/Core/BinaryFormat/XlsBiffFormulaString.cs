using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000016 RID: 22
	internal class XlsBiffFormulaString : XlsBiffRecord
	{
		// Token: 0x06000043 RID: 67 RVA: 0x00002B3F File Offset: 0x00000D3F
		internal XlsBiffFormulaString(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002B55 File Offset: 0x00000D55
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00002B5D File Offset: 0x00000D5D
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

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002B66 File Offset: 0x00000D66
		public ushort Length
		{
			get
			{
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002B70 File Offset: 0x00000D70
		public string Value
		{
			get
			{
				if (base.ReadUInt16(1) != 0)
				{
					return Encoding.Unicode.GetString(this.m_bytes, this.m_readoffset + 3, (int)(this.Length * 2));
				}
				return this.m_UseEncoding.GetString(this.m_bytes, this.m_readoffset + 3, (int)this.Length);
			}
		}

		// Token: 0x040000B1 RID: 177
		private const int LEADING_BYTES_COUNT = 3;

		// Token: 0x040000B2 RID: 178
		private Encoding m_UseEncoding = Encoding.Default;
	}
}
