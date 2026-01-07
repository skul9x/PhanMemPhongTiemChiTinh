using System;
using System.Collections;
using System.IO;
using System.Text;
using Aspose.Words.NS013;
using Aspose.Words.NS057;

namespace Aspose.Words.NS040
{
	// Token: 0x02000399 RID: 921
	internal class c0001c8
	{
		// Token: 0x060020CC RID: 8396 RVA: 0x000ADB3C File Offset: 0x000ABD3C
		public c0001c8()
		{
		}

		// Token: 0x060020CD RID: 8397 RVA: 0x000ADB60 File Offset: 0x000ABD60
		public c0001c8(string filename)
		{
			using (Stream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
			{
				this.m00024c(stream);
			}
		}

		// Token: 0x060020CE RID: 8398 RVA: 0x000ADBBC File Offset: 0x000ABDBC
		public c0001c8(Stream stream)
		{
			this.m00024c(stream);
		}

		// Token: 0x060020CF RID: 8399 RVA: 0x000ADBE8 File Offset: 0x000ABDE8
		private void m00024c(Stream p0)
		{
			this.m000682(p0);
			Hashtable p = this.m000683();
			this.m000686(p);
			this.m000687();
		}

		// Token: 0x060020D0 RID: 8400 RVA: 0x000ADC10 File Offset: 0x000ABE10
		private void m000682(Stream p0)
		{
			c000510 c = new c000510(p0);
			c00050d c00050d;
			while ((c00050d = c.m000d67()) != null)
			{
				c0001f2 c0001f = new c0001f2(c0001c8.m000251(c00050d.p0000a1), "");
				this.f00053a.m000063(c0001f);
				c0001c3.m000646(c, c0001f.p0000a4);
				c0001f.p0000a4.Position = 0L;
			}
		}

		// Token: 0x060020D1 RID: 8401 RVA: 0x000ADC6C File Offset: 0x000ABE6C
		private Hashtable m000683()
		{
			Hashtable hashtable = new Hashtable();
			c0001f2 c0001f = this.m00068a("/[Content_Types].xml");
			c00029c c00029c = new c00029c(c0001f.p0000a4);
			while (c00029c.m000238("Types"))
			{
				string p0001e;
				if ((p0001e = c00029c.p0001e3) != null)
				{
					if (p0001e == "Default")
					{
						c0001c8.m000684(c00029c, hashtable);
						continue;
					}
					if (p0001e == "Override")
					{
						c0001c8.m000685(c00029c, hashtable);
						continue;
					}
				}
				c00029c.m00087d();
			}
			return hashtable;
		}

		// Token: 0x060020D2 RID: 8402 RVA: 0x000ADCE8 File Offset: 0x000ABEE8
		private static void m000684(c00029c p0, Hashtable p1)
		{
			string text = null;
			string text2 = null;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "Extension"))
					{
						if (p0001e == "ContentType")
						{
							text = p0.p000158;
						}
					}
					else
					{
						text2 = p0.p000158;
					}
				}
			}
			if (c0001c3.m00064e(text) && c0001c3.m00064e(text2))
			{
				p1[text2] = text;
			}
		}

		// Token: 0x060020D3 RID: 8403 RVA: 0x000ADD54 File Offset: 0x000ABF54
		private static void m000685(c00029c p0, Hashtable p1)
		{
			string text = null;
			string text2 = null;
			while (p0.m000881())
			{
				string p0001e;
				if ((p0001e = p0.p0001e3) != null)
				{
					if (!(p0001e == "PartName"))
					{
						if (p0001e == "ContentType")
						{
							text = p0.p000158;
						}
					}
					else
					{
						text2 = p0.p000158;
					}
				}
			}
			if (c0001c3.m00064e(text) && c0001c3.m00064e(text2))
			{
				p1[text2] = text;
			}
		}

		// Token: 0x060020D4 RID: 8404 RVA: 0x000ADDC0 File Offset: 0x000ABFC0
		private void m000686(Hashtable p0)
		{
			foreach (object obj in ((IEnumerable)this.f00053a))
			{
				c0001f2 c0001f = (c0001f2)obj;
				string text = (string)p0[c0001f.p0000a1];
				if (!c0001c3.m00064e(text))
				{
					text = (string)p0[c0001f.p0000a3];
				}
				c0001f.p00016a = text;
			}
		}

		// Token: 0x060020D5 RID: 8405 RVA: 0x000ADE48 File Offset: 0x000AC048
		private void m000687()
		{
			foreach (object obj in ((IEnumerable)this.f00053a))
			{
				c0001f2 c0001f = (c0001f2)obj;
				if (c0001f.p0000a3 == "rels")
				{
					string text = c0001f.p0000a1.Replace("/_rels", "").Replace(".rels", "");
					if (text == "/")
					{
						c0001c8.m000688(c0001f, this.f000949);
					}
					else
					{
						c0001c8.m000688(c0001f, this.m00068a(text).p000137);
					}
				}
			}
		}

		// Token: 0x060020D6 RID: 8406 RVA: 0x000ADF04 File Offset: 0x000AC104
		private static void m000688(c0001f2 p0, c0001cd p1)
		{
			c00029c c00029c = new c00029c(p0.p0000a4);
			while (c00029c.m000238("Relationships"))
			{
				string p0001e;
				if ((p0001e = c00029c.p0001e3) != null && p0001e == "Relationship")
				{
					string p2 = null;
					string p3 = null;
					string p4 = null;
					bool p5 = false;
					while (c00029c.m000881())
					{
						string p0001e2;
						if ((p0001e2 = c00029c.p0001e3) != null)
						{
							if (!(p0001e2 == "Id"))
							{
								if (!(p0001e2 == "Type"))
								{
									if (!(p0001e2 == "Target"))
									{
										if (p0001e2 == "TargetMode")
										{
											p5 = (c00029c.p000158 == "External");
										}
									}
									else
									{
										p4 = c00029c.p000158;
									}
								}
								else
								{
									p3 = c00029c.p000158;
								}
							}
							else
							{
								p2 = c00029c.p000158;
							}
						}
					}
					p1.m000063(p2, p3, p4, p5);
				}
				else
				{
					c00029c.m00087d();
				}
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x060020D7 RID: 8407 RVA: 0x000ADFF4 File Offset: 0x000AC1F4
		public c0001c7 p000089
		{
			get
			{
				return this.f00053a;
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x060020D8 RID: 8408 RVA: 0x000ADFFC File Offset: 0x000AC1FC
		public c0001cd p000137
		{
			get
			{
				return this.f000949;
			}
		}

		// Token: 0x060020D9 RID: 8409 RVA: 0x000AE004 File Offset: 0x000AC204
		public c0001f2 m000689(string p0)
		{
			return this.f00053a.get_p000013(p0);
		}

		// Token: 0x060020DA RID: 8410 RVA: 0x000AE014 File Offset: 0x000AC214
		public c0001f2 m00068a(string p0)
		{
			c0001f2 c0001f = this.m000689(p0);
			if (c0001f == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find part '{0}'."), p0));
			}
			return c0001f;
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x000AE048 File Offset: 0x000AC248
		public c0001f2 m00068b(c0001f2 p0, string p1)
		{
			c0001cd p2;
			string p3;
			if (p0 == null)
			{
				p2 = this.f000949;
				p3 = "/";
			}
			else
			{
				p2 = p0.p000137;
				p3 = p0.p0000a1;
			}
			c0001c9 c0001c = p2.m000692(p1);
			if (c0001c != null)
			{
				return this.m00068a(c0001c8.m00068f(p3, c0001c.p000138));
			}
			return null;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x000AE094 File Offset: 0x000AC294
		public c0001f2 m00068c(c0001f2 p0, string p1)
		{
			c0001f2 c0001f = this.m00068b(p0, p1);
			if (c0001f == null)
			{
				throw new InvalidOperationException(string.Format(string.Intern("Cannot find target of relationship '{0}'"), p1));
			}
			return c0001f;
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000AE0C8 File Offset: 0x000AC2C8
		public c0001f2 m00068d(c0001f2 p0, string p1, string p2, string p3)
		{
			string text;
			return this.m00068d(p0, p1, p2, p3, out text);
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x000AE0E4 File Offset: 0x000AC2E4
		public c0001f2 m00068d(c0001f2 p0, string p1, string p2, string p3, out string p4)
		{
			if (p0 != null)
			{
				p1 = c0001c8.m00068f(p0.p0000a1, p1);
			}
			c0001f2 c0001f = new c0001f2(p1, p2);
			this.f00053a.m000063(c0001f);
			c0001cd c0001cd = (p0 != null) ? p0.p000137 : this.f000949;
			p4 = c0001cd.m000063(p3, c0001f.p0000a1, false);
			return c0001f;
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x000AE13C File Offset: 0x000AC33C
		public void m00024e(Stream p0)
		{
			c00050c c00050c = new c00050c(p0);
			c00050c.m000963(5);
			foreach (object obj in ((IEnumerable)this.f00053a))
			{
				c0001f2 c0001f = (c0001f2)obj;
				c00050d p = new c00050d(c0001c8.m000250(c0001f.p0000a1));
				c00050c.m0013b3(p);
				c0001f.p0000a4.Position = 0L;
				c0001c3.m000646(c0001f.p0000a4, c00050c);
			}
			c00050c.Flush();
			c00050c.Finish();
		}

		// Token: 0x060020E0 RID: 8416 RVA: 0x000AE1DC File Offset: 0x000AC3DC
		private static string m000250(string p0)
		{
			return p0.TrimStart(new char[]
			{
				'/'
			});
		}

		// Token: 0x060020E1 RID: 8417 RVA: 0x000AE1FC File Offset: 0x000AC3FC
		private static string m000251(string p0)
		{
			return "/" + p0;
		}

		// Token: 0x060020E2 RID: 8418 RVA: 0x000AE20C File Offset: 0x000AC40C
		public static string m00068e(string p0, string p1)
		{
			if (!p1.StartsWith("/"))
			{
				return p1;
			}
			int num = 0;
			int num2 = Math.Min(p0.Length, p1.Length);
			for (int i = 0; i < num2; i++)
			{
				if (p0[i] == '/')
				{
					num = i;
				}
				if (p0[i] != p1[i])
				{
					break;
				}
			}
			int num3 = num + 1;
			StringBuilder stringBuilder = new StringBuilder();
			for (int j = num3; j < p0.Length; j++)
			{
				if (p0[j] == '/')
				{
					stringBuilder.Append("../");
				}
			}
			stringBuilder.Append(p1, num3, p1.Length - num3);
			return stringBuilder.ToString();
		}

		// Token: 0x060020E3 RID: 8419 RVA: 0x000AE2B8 File Offset: 0x000AC4B8
		public static string m00068f(string p0, string p1)
		{
			if (p1.StartsWith("/"))
			{
				return p1;
			}
			if (p1.ToUpper().Equals("NULL"))
			{
				return "";
			}
			string text = c0001c8.m000690(p0);
			int num = 0;
			for (;;)
			{
				int num2 = p1.IndexOf("../", num);
				if (num2 < num)
				{
					break;
				}
				if (num2 > num)
				{
					text += p1.Substring(num, num2 - num);
				}
				text = c0001c8.m000690(text);
				num = num2 + "../".Length;
			}
			return text + p1.Substring(num, p1.Length - num);
		}

		// Token: 0x060020E4 RID: 8420 RVA: 0x000AE348 File Offset: 0x000AC548
		private static string m000690(string p0)
		{
			if (!c0001c3.m00064e(p0))
			{
				return p0;
			}
			if (p0 == "/")
			{
				return p0;
			}
			int num = p0.Length - 1;
			for (int i = num; i >= 0; i--)
			{
				if (p0[i] == '/' && i < num)
				{
					return p0.Substring(0, i + 1);
				}
			}
			return "";
		}

		// Token: 0x04001CAC RID: 7340
		private const string f000947 = "/";

		// Token: 0x04001CAD RID: 7341
		private const string f000948 = "../";

		// Token: 0x04001CAE RID: 7342
		private readonly c0001cd f000949 = new c0001cd("/");

		// Token: 0x04001CAF RID: 7343
		private readonly c0001c7 f00053a = new c0001c7();
	}
}
