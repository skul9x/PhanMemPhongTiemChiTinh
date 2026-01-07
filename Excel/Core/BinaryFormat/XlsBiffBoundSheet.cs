using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x0200000B RID: 11
	internal class XlsBiffBoundSheet : XlsBiffRecord
	{
		// Token: 0x0600001E RID: 30 RVA: 0x0000266F File Offset: 0x0000086F
		internal XlsBiffBoundSheet(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600001F RID: 31 RVA: 0x0000268C File Offset: 0x0000088C
		public uint StartOffset
		{
			get
			{
				return base.ReadUInt32(0);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000020 RID: 32 RVA: 0x00002695 File Offset: 0x00000895
		public XlsBiffBoundSheet.SheetType Type
		{
			get
			{
				return (XlsBiffBoundSheet.SheetType)base.ReadByte(4);
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000021 RID: 33 RVA: 0x0000269E File Offset: 0x0000089E
		public XlsBiffBoundSheet.SheetVisibility VisibleState
		{
			get
			{
				return (XlsBiffBoundSheet.SheetVisibility)(base.ReadByte(5) & 3);
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000026AC File Offset: 0x000008AC
		public string SheetName
		{
			get
			{
				ushort num = (ushort)base.ReadByte(6);
				int num2 = 8;
				if (!this.isV8)
				{
					return Encoding.Default.GetString(this.m_bytes, this.m_readoffset + num2 - 1, (int)num);
				}
				if (base.ReadByte(7) == 0)
				{
					return Encoding.Default.GetString(this.m_bytes, this.m_readoffset + num2, (int)num);
				}
				return this.m_UseEncoding.GetString(this.m_bytes, this.m_readoffset + num2, (int)(Helpers.IsSingleByteEncoding(this.m_UseEncoding) ? num : (num * 2)));
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002736 File Offset: 0x00000936
		// (set) Token: 0x06000024 RID: 36 RVA: 0x0000273E File Offset: 0x0000093E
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

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000025 RID: 37 RVA: 0x00002747 File Offset: 0x00000947
		// (set) Token: 0x06000026 RID: 38 RVA: 0x0000274F File Offset: 0x0000094F
		public bool IsV8
		{
			get
			{
				return this.isV8;
			}
			set
			{
				this.isV8 = value;
			}
		}

		// Token: 0x0400009E RID: 158
		private bool isV8 = true;

		// Token: 0x0400009F RID: 159
		private Encoding m_UseEncoding = Encoding.Default;

		// Token: 0x0200000C RID: 12
		public enum SheetType : byte
		{
			// Token: 0x040000A1 RID: 161
			Worksheet,
			// Token: 0x040000A2 RID: 162
			MacroSheet,
			// Token: 0x040000A3 RID: 163
			Chart,
			// Token: 0x040000A4 RID: 164
			VBModule = 6
		}

		// Token: 0x0200000D RID: 13
		public enum SheetVisibility : byte
		{
			// Token: 0x040000A6 RID: 166
			Visible,
			// Token: 0x040000A7 RID: 167
			Hidden,
			// Token: 0x040000A8 RID: 168
			VeryHidden
		}
	}
}
