using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000012 RID: 18
	internal class XlsBiffFormatString : XlsBiffRecord
	{
		// Token: 0x06000034 RID: 52 RVA: 0x00002862 File Offset: 0x00000A62
		internal XlsBiffFormatString(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000035 RID: 53 RVA: 0x00002878 File Offset: 0x00000A78
		// (set) Token: 0x06000036 RID: 54 RVA: 0x00002880 File Offset: 0x00000A80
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

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000288C File Offset: 0x00000A8C
		public ushort Length
		{
			get
			{
				BIFFRECORDTYPE id = base.ID;
				if (id == BIFFRECORDTYPE.FORMAT_V23)
				{
					return (ushort)base.ReadByte(0);
				}
				return base.ReadUInt16(2);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000028B4 File Offset: 0x00000AB4
		public string Value
		{
			get
			{
				if (this.m_value == null)
				{
					BIFFRECORDTYPE id = base.ID;
					if (id != BIFFRECORDTYPE.FORMAT_V23)
					{
						if (id == BIFFRECORDTYPE.FORMAT)
						{
							int num = this.m_readoffset + 5;
							byte b = base.ReadByte(3);
							this.m_UseEncoding = (((b & 1) == 1) ? Encoding.Unicode : Encoding.Default);
							if ((b & 4) == 1)
							{
								num += 4;
							}
							if ((b & 8) == 1)
							{
								num += 2;
							}
							this.m_value = (this.m_UseEncoding.IsSingleByte ? this.m_UseEncoding.GetString(this.m_bytes, num, (int)this.Length) : this.m_UseEncoding.GetString(this.m_bytes, num, (int)(this.Length * 2)));
						}
					}
					else
					{
						this.m_value = this.m_UseEncoding.GetString(this.m_bytes, this.m_readoffset + 1, (int)this.Length);
					}
				}
				return this.m_value;
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x06000039 RID: 57 RVA: 0x0000299C File Offset: 0x00000B9C
		public ushort Index
		{
			get
			{
				BIFFRECORDTYPE id = base.ID;
				if (id == BIFFRECORDTYPE.FORMAT_V23)
				{
					return 0;
				}
				return base.ReadUInt16(0);
			}
		}

		// Token: 0x040000AA RID: 170
		private Encoding m_UseEncoding = Encoding.Default;

		// Token: 0x040000AB RID: 171
		private string m_value;
	}
}
