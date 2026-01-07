using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200001A RID: 26
	internal class XlsBiffLabelCell : XlsBiffBlankCell
	{
		// Token: 0x06000052 RID: 82 RVA: 0x00002C9C File Offset: 0x00000E9C
		internal XlsBiffLabelCell(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002CB2 File Offset: 0x00000EB2
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00002CBA File Offset: 0x00000EBA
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

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002CC3 File Offset: 0x00000EC3
		public ushort Length
		{
			get
			{
				return base.ReadUInt16(6);
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002CCC File Offset: 0x00000ECC
		public string Value
		{
			get
			{
				byte[] array;
				if (this.reader.isV8())
				{
					array = base.ReadArray(9, (int)(this.Length * (Helpers.IsSingleByteEncoding(this.m_UseEncoding) ? 1 : 2)));
				}
				else
				{
					array = base.ReadArray(2, (int)(this.Length * (Helpers.IsSingleByteEncoding(this.m_UseEncoding) ? 1 : 2)));
				}
				return this.m_UseEncoding.GetString(array, 0, array.Length);
			}
		}

		// Token: 0x040000B4 RID: 180
		private Encoding m_UseEncoding = Encoding.Default;
	}
}
