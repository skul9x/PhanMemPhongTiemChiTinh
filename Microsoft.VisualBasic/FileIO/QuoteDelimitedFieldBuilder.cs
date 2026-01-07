using System;
using System.Text;
using System.Text.RegularExpressions;

namespace Microsoft.VisualBasic.FileIO
{
	// Token: 0x02000040 RID: 64
	internal class QuoteDelimitedFieldBuilder
	{
		// Token: 0x0600026A RID: 618 RVA: 0x0000CC78 File Offset: 0x0000BC78
		public QuoteDelimitedFieldBuilder(Regex DelimiterRegex, string SpaceChars)
		{
			this.m_Field = new StringBuilder();
			this.m_DelimiterRegex = DelimiterRegex;
			this.m_SpaceChars = SpaceChars;
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600026B RID: 619 RVA: 0x0000CC9C File Offset: 0x0000BC9C
		public bool FieldFinished
		{
			get
			{
				return this.m_FieldFinished;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0000CCB0 File Offset: 0x0000BCB0
		public string Field
		{
			get
			{
				return this.m_Field.ToString();
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0000CCC8 File Offset: 0x0000BCC8
		public int Index
		{
			get
			{
				return this.m_Index;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600026E RID: 622 RVA: 0x0000CCDC File Offset: 0x0000BCDC
		public int DelimiterLength
		{
			get
			{
				return this.m_DelimiterLength;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x0600026F RID: 623 RVA: 0x0000CCF0 File Offset: 0x0000BCF0
		public bool MalformedLine
		{
			get
			{
				return this.m_MalformedLine;
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000CD04 File Offset: 0x0000BD04
		public void BuildField(string Line, int StartAt)
		{
			this.m_Index = StartAt;
			int length = Line.Length;
			checked
			{
				while (this.m_Index < length)
				{
					if (Line[this.m_Index] == '"')
					{
						if (this.m_Index + 1 == length)
						{
							this.m_FieldFinished = true;
							this.m_DelimiterLength = 1;
							this.m_Index++;
							return;
						}
						if (!(this.m_Index + 1 < Line.Length & Line[this.m_Index + 1] == '"'))
						{
							Match match = this.m_DelimiterRegex.Match(Line, this.m_Index + 1);
							int num;
							if (!match.Success)
							{
								num = length - 1;
							}
							else
							{
								num = match.Index - 1;
							}
							int num2 = this.m_Index + 1;
							int num3 = num;
							for (int i = num2; i <= num3; i++)
							{
								if (this.m_SpaceChars.IndexOf(Line[i]) < 0)
								{
									this.m_MalformedLine = true;
									return;
								}
							}
							this.m_DelimiterLength = 1 + num - this.m_Index;
							if (match.Success)
							{
								this.m_DelimiterLength += match.Length;
							}
							this.m_FieldFinished = true;
							return;
						}
						this.m_Field.Append('"');
						this.m_Index += 2;
					}
					else
					{
						this.m_Field.Append(Line[this.m_Index]);
						this.m_Index++;
					}
				}
			}
		}

		// Token: 0x0400016F RID: 367
		private StringBuilder m_Field;

		// Token: 0x04000170 RID: 368
		private bool m_FieldFinished;

		// Token: 0x04000171 RID: 369
		private int m_Index;

		// Token: 0x04000172 RID: 370
		private int m_DelimiterLength;

		// Token: 0x04000173 RID: 371
		private Regex m_DelimiterRegex;

		// Token: 0x04000174 RID: 372
		private string m_SpaceChars;

		// Token: 0x04000175 RID: 373
		private bool m_MalformedLine;
	}
}
