using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;

namespace Aspose.Words.NS055
{
	// Token: 0x02000455 RID: 1109
	internal class c0004cc : c0004cf
	{
		// Token: 0x060027BD RID: 10173 RVA: 0x000DD878 File Offset: 0x000DBA78
		internal c0004cc()
		{
		}

		// Token: 0x060027BF RID: 10175 RVA: 0x000DD8A8 File Offset: 0x000DBAA8
		internal override void m0001af(FieldStart p0, FieldSeparator p1, FieldEnd p2)
		{
			base.m0001af(p0, p1, p2);
			this.m000171(base.GetFieldCode());
		}

		// Token: 0x060027C0 RID: 10176 RVA: 0x000DD8C0 File Offset: 0x000DBAC0
		internal void m000171(string p0)
		{
			this.f001f18 = "";
			this.f001f19 = "";
			string[] array = p0.Split(new char[]
			{
				'\\'
			});
			Match match = c0004cc.f00174f.Match(array[0].Trim());
			c0004cf.m000c9c(match.Groups[1].Value, out this.f001f16, out this.f001f17);
			for (int i = 1; i < array.Length; i++)
			{
				string text = array[i];
				if (text.Length > 0)
				{
					string strA = c0004cc.m0013ad(text);
					char c = text[0];
					if (c <= '*')
					{
						if (c != '#')
						{
							if (c == '*')
							{
								if (string.Compare(strA, "Upper", true) == 0)
								{
									this.f001f1c = enum0004cd.f00172d;
								}
								else if (string.Compare(strA, "Lower", true) == 0)
								{
									this.f001f1c = enum0004cd.f00172e;
								}
								else if (string.Compare(strA, "Caps", true) == 0)
								{
									this.f001f1c = enum0004cd.f00172f;
								}
								else if (string.Compare(strA, "FirstCap", true) == 0)
								{
									this.f001f1c = enum0004cd.f001730;
								}
							}
						}
						else
						{
							this.f001f1a = strA;
						}
					}
					else if (c != '@')
					{
						if (c != 'b')
						{
							if (c == 'f')
							{
								this.f001f19 = strA;
							}
						}
						else
						{
							this.f001f18 = strA;
						}
					}
					else
					{
						this.f001f1b = strA;
					}
				}
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x060027C1 RID: 10177 RVA: 0x000DDA24 File Offset: 0x000DBC24
		internal override string p0001e2
		{
			get
			{
				return this.f001f16;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x060027C2 RID: 10178 RVA: 0x000DDA2C File Offset: 0x000DBC2C
		internal override string p00035e
		{
			get
			{
				return this.f001f17;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x060027C3 RID: 10179 RVA: 0x000DDA34 File Offset: 0x000DBC34
		internal override string p000362
		{
			get
			{
				return this.f001f18;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x060027C4 RID: 10180 RVA: 0x000DDA3C File Offset: 0x000DBC3C
		internal override string p000363
		{
			get
			{
				return this.f001f19;
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x060027C5 RID: 10181 RVA: 0x000DDA44 File Offset: 0x000DBC44
		internal override string p00035f
		{
			get
			{
				return this.f001f1a;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x060027C6 RID: 10182 RVA: 0x000DDA4C File Offset: 0x000DBC4C
		internal override string p000360
		{
			get
			{
				return this.f001f1b;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x060027C7 RID: 10183 RVA: 0x000DDA54 File Offset: 0x000DBC54
		internal override enum0004cd p000361
		{
			get
			{
				return this.f001f1c;
			}
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x000DDA5C File Offset: 0x000DBC5C
		private static string m0013ad(string p0)
		{
			string text = p0.Remove(0, 1);
			text = text.Trim();
			return text.Trim(c0004cc.f001f1d);
		}

		// Token: 0x040020B5 RID: 8373
		private string f001f16;

		// Token: 0x040020B6 RID: 8374
		private string f001f17;

		// Token: 0x040020B7 RID: 8375
		private string f001f18;

		// Token: 0x040020B8 RID: 8376
		private string f001f19;

		// Token: 0x040020B9 RID: 8377
		private string f001f1a;

		// Token: 0x040020BA RID: 8378
		private string f001f1b;

		// Token: 0x040020BB RID: 8379
		private enum0004cd f001f1c;

		// Token: 0x040020BC RID: 8380
		private static readonly Regex f00174f = new Regex("\\S+\\s+\"?([^\"]*)\"?");

		// Token: 0x040020BD RID: 8381
		private static char[] f001f1d = new char[]
		{
			'"',
			'“',
			'”'
		};
	}
}
