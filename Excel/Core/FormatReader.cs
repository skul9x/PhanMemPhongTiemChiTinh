using System;

namespace Excel.Core
{
	// Token: 0x0200002E RID: 46
	public class FormatReader
	{
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000DC RID: 220 RVA: 0x00003C89 File Offset: 0x00001E89
		// (set) Token: 0x060000DD RID: 221 RVA: 0x00003C91 File Offset: 0x00001E91
		public string FormatString { get; set; }

		// Token: 0x060000DF RID: 223 RVA: 0x00003CBC File Offset: 0x00001EBC
		public bool IsDateFormatString()
		{
			char[] array = new char[]
			{
				'y',
				'm',
				'd',
				's',
				'h',
				'Y',
				'M',
				'D',
				'S',
				'H'
			};
			if (this.FormatString.IndexOfAny(array) >= 0)
			{
				foreach (char c in array)
				{
					for (int j = this.FormatString.IndexOf(c); j > -1; j = this.FormatString.IndexOf(c, j + 1))
					{
						if (!this.IsSurroundedByBracket(c, j) && !this.IsPrecededByBackSlash(c, j) && !this.IsSurroundedByQuotes(c, j))
						{
							return true;
						}
					}
				}
			}
			return false;
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00003D50 File Offset: 0x00001F50
		private bool IsSurroundedByQuotes(char dateChar, int pos)
		{
			if (pos == this.FormatString.Length - 1)
			{
				return false;
			}
			int num = this.NumberOfUnescapedOccurances('"', this.FormatString.Substring(pos + 1));
			int num2 = this.NumberOfUnescapedOccurances('"', this.FormatString.Substring(0, pos));
			return num % 2 == 1 && num2 % 2 == 1;
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00003DAC File Offset: 0x00001FAC
		private bool IsPrecededByBackSlash(char dateChar, int pos)
		{
			return pos != 0 && this.FormatString[pos - 1].CompareTo('\\') == 0;
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003DDC File Offset: 0x00001FDC
		private bool IsSurroundedByBracket(char dateChar, int pos)
		{
			if (pos == this.FormatString.Length - 1)
			{
				return false;
			}
			int num = this.NumberOfUnescapedOccurances('[', this.FormatString.Substring(0, pos));
			int num2 = this.NumberOfUnescapedOccurances(']', this.FormatString.Substring(0, pos));
			num -= num2;
			int num3 = this.NumberOfUnescapedOccurances('[', this.FormatString.Substring(pos + 1));
			int num4 = this.NumberOfUnescapedOccurances(']', this.FormatString.Substring(pos + 1));
			num4 -= num3;
			return num % 2 == 1 && num4 % 2 == 1;
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003E6C File Offset: 0x0000206C
		private int NumberOfUnescapedOccurances(char value, string src)
		{
			int num = 0;
			char c = '\0';
			foreach (char c2 in src)
			{
				if (c2 == value && (c == '\0' || c.CompareTo('\\') != 0))
				{
					num++;
					c = c2;
				}
			}
			return num;
		}

		// Token: 0x040000EF RID: 239
		private const char escapeChar = '\\';
	}
}
