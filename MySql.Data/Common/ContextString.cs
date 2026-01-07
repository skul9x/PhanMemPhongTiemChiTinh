using System;
using System.Collections;
using System.Text;

namespace MySql.Data.Common
{
	// Token: 0x0200001D RID: 29
	internal class ContextString
	{
		// Token: 0x0600013C RID: 316 RVA: 0x0000A45A File Offset: 0x0000945A
		public ContextString(string contextMarkers, bool escapeBackslash)
		{
			this.contextMarkers = contextMarkers;
			this.escapeBackslash = escapeBackslash;
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x0600013D RID: 317 RVA: 0x0000A470 File Offset: 0x00009470
		// (set) Token: 0x0600013E RID: 318 RVA: 0x0000A478 File Offset: 0x00009478
		public string ContextMarkers
		{
			get
			{
				return this.contextMarkers;
			}
			set
			{
				this.contextMarkers = value;
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000A481 File Offset: 0x00009481
		public int IndexOf(string src, string target)
		{
			return this.IndexOf(src, target, 0);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000A48C File Offset: 0x0000948C
		public int IndexOf(string src, string target, int startIndex)
		{
			int num = src.IndexOf(target, startIndex);
			while (num != -1 && this.IndexInQuotes(src, num, startIndex))
			{
				num = src.IndexOf(target, num + 1);
			}
			return num;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000A4C0 File Offset: 0x000094C0
		private bool IndexInQuotes(string src, int index, int startIndex)
		{
			char c = '\0';
			bool flag = false;
			for (int i = startIndex; i < index; i++)
			{
				char c2 = src[i];
				int num = this.contextMarkers.IndexOf(c2);
				if (num > -1 && c == this.contextMarkers[num] && !flag)
				{
					c = '\0';
				}
				else if (c == '\0' && num > -1 && !flag)
				{
					c = c2;
				}
				else if (c2 == '\\' && this.escapeBackslash)
				{
					flag = !flag;
				}
			}
			return c != '\0' || flag;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000A538 File Offset: 0x00009538
		public int IndexOf(string src, char target)
		{
			char c = '\0';
			bool flag = false;
			int num = 0;
			foreach (char c2 in src)
			{
				int num2 = this.contextMarkers.IndexOf(c2);
				if (num2 > -1 && c == this.contextMarkers[num2] && !flag)
				{
					c = '\0';
				}
				else if (c == '\0' && num2 > -1 && !flag)
				{
					c = c2;
				}
				else
				{
					if (c == '\0' && c2 == target)
					{
						return num;
					}
					if (c2 == '\\' && this.escapeBackslash)
					{
						flag = !flag;
					}
				}
				num++;
			}
			return -1;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000A5D0 File Offset: 0x000095D0
		public string[] Split(string src, string delimiters)
		{
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			bool flag = false;
			char c = '\0';
			foreach (char c2 in src)
			{
				if (delimiters.IndexOf(c2) != -1 && !flag)
				{
					if (c != '\0')
					{
						stringBuilder.Append(c2);
					}
					else if (stringBuilder.Length > 0)
					{
						arrayList.Add(stringBuilder.ToString());
						stringBuilder.Remove(0, stringBuilder.Length);
					}
				}
				else if (c2 == '\\' && this.escapeBackslash)
				{
					flag = !flag;
				}
				else
				{
					int num = this.contextMarkers.IndexOf(c2);
					if (!flag && num != -1)
					{
						if (num % 2 == 1)
						{
							if (c == this.contextMarkers[num - 1])
							{
								c = '\0';
							}
						}
						else if (c == this.contextMarkers[num + 1])
						{
							c = '\0';
						}
						else if (c == '\0')
						{
							c = c2;
						}
					}
					stringBuilder.Append(c2);
				}
			}
			if (stringBuilder.Length > 0)
			{
				arrayList.Add(stringBuilder.ToString());
			}
			return (string[])arrayList.ToArray(typeof(string));
		}

		// Token: 0x04000112 RID: 274
		private string contextMarkers;

		// Token: 0x04000113 RID: 275
		private bool escapeBackslash;
	}
}
