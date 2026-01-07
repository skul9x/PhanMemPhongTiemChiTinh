using System;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000029 RID: 41
	internal class XlsFormattedUnicodeString
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x00003795 File Offset: 0x00001995
		public XlsFormattedUnicodeString(byte[] bytes, uint offset)
		{
			this.m_bytes = bytes;
			this.m_offset = offset;
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060000A2 RID: 162 RVA: 0x000037AB File Offset: 0x000019AB
		public ushort CharacterCount
		{
			get
			{
				return BitConverter.ToUInt16(this.m_bytes, (int)this.m_offset);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060000A3 RID: 163 RVA: 0x000037BE File Offset: 0x000019BE
		public XlsFormattedUnicodeString.FormattedUnicodeStringFlags Flags
		{
			get
			{
				return (XlsFormattedUnicodeString.FormattedUnicodeStringFlags)Buffer.GetByte(this.m_bytes, (int)(this.m_offset + 2U));
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x000037D3 File Offset: 0x000019D3
		public bool HasExtString
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x000037D6 File Offset: 0x000019D6
		public bool HasFormatting
		{
			get
			{
				return (byte)(this.Flags & XlsFormattedUnicodeString.FormattedUnicodeStringFlags.HasFormatting) == 8;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000037E4 File Offset: 0x000019E4
		public bool IsMultiByte
		{
			get
			{
				return (byte)(this.Flags & XlsFormattedUnicodeString.FormattedUnicodeStringFlags.MultiByte) == 1;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060000A7 RID: 167 RVA: 0x000037F2 File Offset: 0x000019F2
		private uint ByteCount
		{
			get
			{
				return (uint)(this.CharacterCount * (this.IsMultiByte ? 2 : 1));
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x00003807 File Offset: 0x00001A07
		public ushort FormatCount
		{
			get
			{
				if (!this.HasFormatting)
				{
					return 0;
				}
				return BitConverter.ToUInt16(this.m_bytes, (int)(this.m_offset + 3U));
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060000A9 RID: 169 RVA: 0x00003826 File Offset: 0x00001A26
		public uint ExtendedStringSize
		{
			get
			{
				if (!this.HasExtString)
				{
					return 0U;
				}
				return (uint)BitConverter.ToUInt16(this.m_bytes, (int)(this.m_offset + (this.HasFormatting ? 5U : 3U)));
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003850 File Offset: 0x00001A50
		public uint HeadSize
		{
			get
			{
				return (this.HasFormatting ? 2U : 0U) + (this.HasExtString ? 4U : 0U) + 3U;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060000AB RID: 171 RVA: 0x0000386D File Offset: 0x00001A6D
		public uint TailSize
		{
			get
			{
				return (uint)(this.HasFormatting ? (4 * this.FormatCount) : 0) + (this.HasExtString ? this.ExtendedStringSize : 0U);
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060000AC RID: 172 RVA: 0x00003894 File Offset: 0x00001A94
		public uint Size
		{
			get
			{
				uint num = (uint)(this.HasFormatting ? (2 + this.FormatCount * 4) : 0) + (this.HasExtString ? (4U + this.ExtendedStringSize) : 0U) + 3U;
				if (!this.IsMultiByte)
				{
					return num + (uint)this.CharacterCount;
				}
				return num + (uint)(this.CharacterCount * 2);
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000038E8 File Offset: 0x00001AE8
		public string Value
		{
			get
			{
				if (!this.IsMultiByte)
				{
					return Encoding.Default.GetString(this.m_bytes, (int)(this.m_offset + this.HeadSize), (int)this.ByteCount);
				}
				return Encoding.Unicode.GetString(this.m_bytes, (int)(this.m_offset + this.HeadSize), (int)this.ByteCount);
			}
		}

		// Token: 0x040000CF RID: 207
		protected byte[] m_bytes;

		// Token: 0x040000D0 RID: 208
		protected uint m_offset;

		// Token: 0x0200002A RID: 42
		[Flags]
		public enum FormattedUnicodeStringFlags : byte
		{
			// Token: 0x040000D2 RID: 210
			MultiByte = 1,
			// Token: 0x040000D3 RID: 211
			HasExtendedString = 4,
			// Token: 0x040000D4 RID: 212
			HasFormatting = 8
		}
	}
}
