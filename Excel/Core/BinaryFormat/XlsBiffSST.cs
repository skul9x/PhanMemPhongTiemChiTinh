using System;
using System.Collections.Generic;
using System.Text;

namespace Excel.Core.BinaryFormat
{
	// Token: 0x02000022 RID: 34
	internal class XlsBiffSST : XlsBiffRecord
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00002EF8 File Offset: 0x000010F8
		internal XlsBiffSST(byte[] bytes, uint offset, ExcelBinaryReader reader) : base(bytes, offset, reader)
		{
			this.m_size = (uint)base.RecordSize;
			this.m_strings = new List<string>();
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002F25 File Offset: 0x00001125
		public uint Count
		{
			get
			{
				return base.ReadUInt32(0);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002F2E File Offset: 0x0000112E
		public uint UniqueCount
		{
			get
			{
				return base.ReadUInt32(4);
			}
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002F38 File Offset: 0x00001138
		public void ReadStrings()
		{
			uint num = (uint)(this.m_readoffset + 8);
			uint num2 = (uint)(this.m_readoffset + (int)base.RecordSize);
			int num3 = 0;
			uint num4 = this.UniqueCount;
			while (num < num2)
			{
				XlsFormattedUnicodeString xlsFormattedUnicodeString = new XlsFormattedUnicodeString(this.m_bytes, num);
				uint headSize = xlsFormattedUnicodeString.HeadSize;
				uint tailSize = xlsFormattedUnicodeString.TailSize;
				uint num5 = (uint)xlsFormattedUnicodeString.CharacterCount;
				uint num6 = headSize + tailSize + num5 + (xlsFormattedUnicodeString.IsMultiByte ? num5 : 0U);
				if (num + num6 > num2)
				{
					if (num3 >= this.continues.Count)
					{
						return;
					}
					uint num7 = this.continues[num3];
					byte @byte = Buffer.GetByte(this.m_bytes, (int)(num7 + 4U));
					byte[] array = new byte[num6 * 2U];
					Buffer.BlockCopy(this.m_bytes, (int)num, array, 0, (int)(num2 - num));
					if (@byte == 0 && xlsFormattedUnicodeString.IsMultiByte)
					{
						num5 -= (num2 - headSize - num) / 2U;
						string @string = Encoding.Default.GetString(this.m_bytes, (int)(num7 + 5U), (int)num5);
						byte[] bytes = Encoding.Unicode.GetBytes(@string);
						Buffer.BlockCopy(bytes, 0, array, (int)(num2 - num), bytes.Length);
						Buffer.BlockCopy(this.m_bytes, (int)(num7 + 5U + num5), array, (int)(num2 - num + num5 + num5), (int)tailSize);
						num = num7 + 5U + num5 + tailSize;
					}
					else if (@byte == 1 && !xlsFormattedUnicodeString.IsMultiByte)
					{
						num5 -= num2 - num - headSize;
						string string2 = Encoding.Unicode.GetString(this.m_bytes, (int)(num7 + 5U), (int)(num5 + num5));
						byte[] bytes2 = Encoding.Default.GetBytes(string2);
						Buffer.BlockCopy(bytes2, 0, array, (int)(num2 - num), bytes2.Length);
						Buffer.BlockCopy(this.m_bytes, (int)(num7 + 5U + num5 + num5), array, (int)(num2 - num + num5), (int)tailSize);
						num = num7 + 5U + num5 + num5 + tailSize;
					}
					else
					{
						Buffer.BlockCopy(this.m_bytes, (int)(num7 + 5U), array, (int)(num2 - num), (int)(num6 - num2 + num));
						num = num7 + 5U + num6 - num2 + num;
					}
					num2 = num7 + 4U + (uint)BitConverter.ToUInt16(this.m_bytes, (int)(num7 + 2U));
					num3++;
					xlsFormattedUnicodeString = new XlsFormattedUnicodeString(array, 0U);
				}
				else
				{
					num += num6;
					if (num == num2)
					{
						if (num3 < this.continues.Count)
						{
							uint num8 = this.continues[num3];
							num = num8 + 4U;
							num2 = num + (uint)BitConverter.ToUInt16(this.m_bytes, (int)(num8 + 2U));
							num3++;
						}
						else
						{
							num4 = 1U;
						}
					}
				}
				this.m_strings.Add(xlsFormattedUnicodeString.Value);
				num4 -= 1U;
				if (num4 == 0U)
				{
					return;
				}
			}
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000031B4 File Offset: 0x000013B4
		public string GetString(uint SSTIndex)
		{
			if ((ulong)SSTIndex < (ulong)((long)this.m_strings.Count))
			{
				return this.m_strings[(int)SSTIndex];
			}
			return string.Empty;
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000031D8 File Offset: 0x000013D8
		public void Append(XlsBiffContinue fragment)
		{
			this.continues.Add((uint)fragment.Offset);
			this.m_size += (uint)fragment.Size;
		}

		// Token: 0x040000B5 RID: 181
		private readonly List<uint> continues = new List<uint>();

		// Token: 0x040000B6 RID: 182
		private readonly List<string> m_strings;

		// Token: 0x040000B7 RID: 183
		private uint m_size;
	}
}
