using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x02000256 RID: 598
	internal class LeadTokenizerHelper
	{
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x000045E0 File Offset: 0x000039E0
		public static CultureInfo InvariantEnglishUS
		{
			get
			{
				return LeadTokenizerHelper.a;
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x000045F4 File Offset: 0x000039F4
		public bool FoundSeparator
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return this.a;
			}
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x00004654 File Offset: 0x00003A54
		public LeadTokenizerHelper(string str, [MarshalAs(UnmanagedType.U2)] char quoteChar, [MarshalAs(UnmanagedType.U2)] char separator)
		{
			this.a(str, quoteChar, separator);
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x00004608 File Offset: 0x00003A08
		public LeadTokenizerHelper(string str, IFormatProvider formatProvider)
		{
			char c = ',';
			NumberFormatInfo instance = NumberFormatInfo.GetInstance(formatProvider);
			if (instance.NumberDecimalSeparator.Length > 0)
			{
				c = ((',' == instance.NumberDecimalSeparator[0]) ? ';' : c);
			}
			this.a(str, '\'', c);
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00004670 File Offset: 0x00003A70
		private void a(string A_1, [MarshalAs(UnmanagedType.U2)] char A_2, [MarshalAs(UnmanagedType.U2)] char A_3)
		{
			this.e = A_1;
			int num;
			if (A_1 == null)
			{
				num = 0;
			}
			else
			{
				num = A_1.Length;
			}
			this.a = num;
			this._currentTokenIndex = -1;
			this.a = A_2;
			this.b = A_3;
			if (this.b < num)
			{
				while (char.IsWhiteSpace(this.e, this.b))
				{
					this.b++;
					if (this.b >= this.a)
					{
						break;
					}
				}
			}
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x000046EC File Offset: 0x00003AEC
		public string GetCurrentToken()
		{
			int currentTokenIndex = this._currentTokenIndex;
			if (currentTokenIndex < 0)
			{
				return null;
			}
			return this.e.Substring(currentTokenIndex, this._currentTokenLength);
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00004718 File Offset: 0x00003B18
		public void LastTokenRequired()
		{
			if (this.b != this.a)
			{
				throw new InvalidOperationException(LeadTokenizerHelper.a);
			}
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00004808 File Offset: 0x00003C08
		[return: MarshalAs(UnmanagedType.U1)]
		public bool NextToken([MarshalAs(UnmanagedType.U1)] bool allowQuotedToken, [MarshalAs(UnmanagedType.U2)] char separator)
		{
			this._currentTokenIndex = -1;
			this.a = false;
			int num = this.b;
			if (num >= this.a)
			{
				return false;
			}
			char c = this.e[num];
			int num2 = 0;
			if (allowQuotedToken && c == this.a)
			{
				num2 = 1;
				this.b++;
			}
			num = this.b;
			int currentTokenIndex = num;
			int num3 = 0;
			if (num < this.a)
			{
				do
				{
					c = this.e[this.b];
					if (num2 > 0)
					{
						if (c == this.a)
						{
							num2 += -1;
							if (num2 == 0)
							{
								goto IL_B6;
							}
						}
					}
					else
					{
						if (char.IsWhiteSpace(c))
						{
							goto IL_C6;
						}
						if (c == separator)
						{
							goto IL_CA;
						}
					}
					this.b++;
					num3++;
				}
				while (this.b < this.a);
				goto IL_D1;
				IL_B6:
				this.b++;
				goto IL_D1;
				IL_C6:
				if (c != separator)
				{
					goto IL_D1;
				}
				IL_CA:
				this.a = true;
			}
			IL_D1:
			if (num2 > 0)
			{
				throw new InvalidOperationException(LeadTokenizerHelper.c);
			}
			this.a(separator);
			this._currentTokenIndex = currentTokenIndex;
			this._currentTokenLength = num3;
			if (num3 < 1)
			{
				throw new InvalidOperationException(LeadTokenizerHelper.d);
			}
			return true;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x000047EC File Offset: 0x00003BEC
		[return: MarshalAs(UnmanagedType.U1)]
		public bool NextToken([MarshalAs(UnmanagedType.U1)] bool allowQuotedToken)
		{
			return this.NextToken(allowQuotedToken, this.b);
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00004740 File Offset: 0x00003B40
		[return: MarshalAs(UnmanagedType.U1)]
		public bool NextToken()
		{
			return this.NextToken(false, this.b);
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x000047A4 File Offset: 0x00003BA4
		public string NextTokenRequired([MarshalAs(UnmanagedType.U1)] bool allowQuotedToken)
		{
			if (!this.NextToken(allowQuotedToken, this.b))
			{
				throw new InvalidOperationException(LeadTokenizerHelper.b);
			}
			int currentTokenIndex = this._currentTokenIndex;
			return (currentTokenIndex >= 0) ? this.e.Substring(currentTokenIndex, this._currentTokenLength) : null;
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0000475C File Offset: 0x00003B5C
		public string NextTokenRequired()
		{
			if (!this.NextToken(false, this.b))
			{
				throw new InvalidOperationException(LeadTokenizerHelper.b);
			}
			int currentTokenIndex = this._currentTokenIndex;
			return (currentTokenIndex >= 0) ? this.e.Substring(currentTokenIndex, this._currentTokenLength) : null;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0000491C File Offset: 0x00003D1C
		private void a([MarshalAs(UnmanagedType.U2)] char A_1)
		{
			int num = this.b;
			if (num < this.a)
			{
				char c = this.e[num];
				if (c != A_1 && !char.IsWhiteSpace(c))
				{
					throw new InvalidOperationException(LeadTokenizerHelper.a);
				}
				int num2 = 0;
				if (this.b < this.a)
				{
					do
					{
						c = this.e[this.b];
						if (c == A_1)
						{
							this.a = true;
							num2++;
							this.b++;
							if (num2 > 1)
							{
								goto IL_A5;
							}
						}
						else
						{
							if (!char.IsWhiteSpace(c))
							{
								break;
							}
							this.b++;
						}
					}
					while (this.b < this.a);
					goto IL_B0;
					IL_A5:
					throw new InvalidOperationException(LeadTokenizerHelper.d);
					IL_B0:
					if (num2 > 0 && this.b >= this.a)
					{
						throw new InvalidOperationException(LeadTokenizerHelper.d);
					}
				}
			}
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x000049F8 File Offset: 0x00003DF8
		[return: MarshalAs(UnmanagedType.U2)]
		public static char GetNumericListSeparator(IFormatProvider provider)
		{
			char c = ',';
			NumberFormatInfo instance = NumberFormatInfo.GetInstance(provider);
			if (instance.NumberDecimalSeparator.Length > 0)
			{
				c = ((',' == instance.NumberDecimalSeparator[0]) ? ';' : c);
			}
			return c;
		}

		// Token: 0x040007FC RID: 2044
		private static CultureInfo a = CultureInfo.ReadOnly(new CultureInfo("en-us", false));

		// Token: 0x040007FD RID: 2045
		private static readonly string a = "Extra data in encountered while parsing";

		// Token: 0x040007FE RID: 2046
		private static readonly string b = "Premature String^ termination encountered while parsing";

		// Token: 0x040007FF RID: 2047
		private static readonly string c = "Missing end quote encountered while parsing";

		// Token: 0x04000800 RID: 2048
		private static readonly string d = "Empty String^ encountered while parsing";

		// Token: 0x04000801 RID: 2049
		private char a;

		// Token: 0x04000802 RID: 2050
		private char b;

		// Token: 0x04000803 RID: 2051
		private string e;

		// Token: 0x04000804 RID: 2052
		private int a;

		// Token: 0x04000805 RID: 2053
		private int b;

		// Token: 0x04000806 RID: 2054
		internal int _currentTokenIndex;

		// Token: 0x04000807 RID: 2055
		internal int _currentTokenLength;

		// Token: 0x04000808 RID: 2056
		private bool a;
	}
}
