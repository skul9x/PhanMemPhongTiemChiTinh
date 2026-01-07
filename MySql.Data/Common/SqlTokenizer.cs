using System;
using System.Text;

namespace MySql.Data.Common
{
	// Token: 0x02000002 RID: 2
	internal class SqlTokenizer
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000010D0
		public SqlTokenizer(string input)
		{
			this.input = input;
			this.index = -1;
			this.backslashEscapes = true;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000002 RID: 2 RVA: 0x000020ED File Offset: 0x000010ED
		// (set) Token: 0x06000003 RID: 3 RVA: 0x000020F5 File Offset: 0x000010F5
		public bool AnsiQuotes
		{
			get
			{
				return this.ansiQuotes;
			}
			set
			{
				this.ansiQuotes = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000004 RID: 4 RVA: 0x000020FE File Offset: 0x000010FE
		// (set) Token: 0x06000005 RID: 5 RVA: 0x00002106 File Offset: 0x00001106
		public bool BackslashEscapes
		{
			get
			{
				return this.backslashEscapes;
			}
			set
			{
				this.backslashEscapes = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000006 RID: 6 RVA: 0x0000210F File Offset: 0x0000110F
		public bool IsSize
		{
			get
			{
				return this.isSize;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x00002117 File Offset: 0x00001117
		public bool Quoted
		{
			get
			{
				return this.quoted;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000008 RID: 8 RVA: 0x0000211F File Offset: 0x0000111F
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x06000009 RID: 9 RVA: 0x00002128 File Offset: 0x00001128
		public string NextToken()
		{
			char c = '\0';
			bool flag = false;
			char c2 = '\0';
			StringBuilder stringBuilder = new StringBuilder();
			bool flag2 = false;
			bool flag3 = false;
			this.quoted = (this.isSize = false);
			while (this.index + 1 < this.input.Length)
			{
				char c3 = this.input[++this.index];
				if (flag)
				{
					stringBuilder.Append(c3);
					flag = false;
				}
				else
				{
					if (c3 == c2)
					{
						this.quoted = true;
						return stringBuilder.ToString();
					}
					if (c2 != '\0')
					{
						stringBuilder.Append(c3);
					}
					else if ((c3 == '`' || c3 == '\'' || (c3 == '"' && this.AnsiQuotes)) && !this.inSize)
					{
						c2 = c3;
					}
					else if (c3 == '/' && c == '*' && flag2)
					{
						flag2 = false;
					}
					else if (c3 == '*' && c == '/')
					{
						flag2 = true;
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
					}
					else if (flag2 || flag3)
					{
						if (flag3 && c3 == '\n')
						{
							flag3 = false;
						}
					}
					else if (c3 == '\\' && this.BackslashEscapes)
					{
						flag = true;
						stringBuilder.Append(c3);
					}
					else if (c3 == '#')
					{
						flag3 = true;
					}
					else if (c3 == '-' && c == '-')
					{
						stringBuilder.Remove(stringBuilder.Length - 1, 1);
						flag3 = true;
					}
					else
					{
						if ((c3 == ',' || c3 == ')' || c3 == '(') && stringBuilder.Length == 0)
						{
							this.inParamters = true;
							return c3.ToString();
						}
						if (char.IsWhiteSpace(c3) || c3 == '(' || c3 == ')' || (c3 == ',' && !this.inSize))
						{
							if (c3 == ',' || (c3 == ')' && !this.inSize))
							{
								this.index--;
							}
							if (c3 == ')' && this.inSize)
							{
								this.isSize = true;
								this.inSize = false;
							}
							if (c3 == '(' && this.inParamters)
							{
								this.inSize = true;
							}
							if (stringBuilder.Length > 0)
							{
								return stringBuilder.ToString();
							}
						}
						else
						{
							stringBuilder.Append(c3);
						}
					}
				}
				c = c3;
			}
			if (stringBuilder.Length > 0)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x04000001 RID: 1
		private string input;

		// Token: 0x04000002 RID: 2
		private int index;

		// Token: 0x04000003 RID: 3
		private bool ansiQuotes;

		// Token: 0x04000004 RID: 4
		private bool backslashEscapes;

		// Token: 0x04000005 RID: 5
		private bool inSize;

		// Token: 0x04000006 RID: 6
		private bool isSize;

		// Token: 0x04000007 RID: 7
		private bool quoted;

		// Token: 0x04000008 RID: 8
		private bool inParamters;
	}
}
