using System;
using System.Drawing;
using System.Reflection;
using System.Text;
using Aspose.Words.NS013;

namespace Aspose.Words.NS042
{
	// Token: 0x020003AE RID: 942
	[DefaultMember("Item")]
	internal class c0002a7 : c00028d
	{
		// Token: 0x06002143 RID: 8515 RVA: 0x000B0344 File Offset: 0x000AE544
		internal c0002a7() : base(false)
		{
		}

		// Token: 0x06002144 RID: 8516 RVA: 0x000B0350 File Offset: 0x000AE550
		internal c0002a7(string cssStyle) : this()
		{
			string[] array = cssStyle.Split(new char[]
			{
				';'
			});
			foreach (string p in array)
			{
				this.m0008a0(p);
			}
		}

		// Token: 0x06002146 RID: 8518 RVA: 0x000B05D8 File Offset: 0x000AE7D8
		internal void m00089f(c0002a7 p0)
		{
			int num = p0.Count;
			while (--num >= 0)
			{
				this.set_p000013(p0.m00006c(num), p0.get_p000013(num));
			}
		}

		// Token: 0x06002147 RID: 8519 RVA: 0x000B060C File Offset: 0x000AE80C
		private void m0008a0(string p0)
		{
			int num = p0.IndexOf(':');
			if (num < 0)
			{
				return;
			}
			int length = num;
			string p = c0002a7.m0008a1(p0.Substring(0, length));
			int num2 = num + 1;
			int length2 = p0.Length - num2;
			string text = c0002a7.m0008a1(p0.Substring(num2, length2));
			if (c0001c3.m00064e(p) && c0001c3.m00064e(text))
			{
				this.set_p000013(p, c0002c3.m000171(p, text));
			}
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x000B0678 File Offset: 0x000AE878
		private static string m0008a1(string p0)
		{
			return p0.Trim(c0002a7.f000ce5);
		}

		// Token: 0x06002149 RID: 8521 RVA: 0x000B0688 File Offset: 0x000AE888
		internal void m0008a2(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.set_p000013(p0, c0002c3.m0008cc(p1));
			}
		}

		// Token: 0x0600214A RID: 8522 RVA: 0x000B06A0 File Offset: 0x000AE8A0
		internal void m0008a3(string p0, string p1)
		{
			if (c0001c3.m00064e(p1))
			{
				this.set_p000013(p0, c0002c3.m0008cd(p1));
			}
		}

		// Token: 0x0600214B RID: 8523 RVA: 0x000B06B8 File Offset: 0x000AE8B8
		internal void m0008a4(string p0, c0002c2 p1)
		{
			if (p1.Count > 0)
			{
				this.set_p000013(p0, c0002c3.m0008d2(p1));
			}
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000B06D0 File Offset: 0x000AE8D0
		internal void m0008a5(string p0, double p1, double p2, double p3, double p4, enum0002be p5)
		{
			this.set_p000013(p0, c0002c3.m0008d3(p1, p2, p3, p4, p5));
		}

		// Token: 0x0600214D RID: 8525 RVA: 0x000B06E8 File Offset: 0x000AE8E8
		internal void m000718(string p0, double p1)
		{
			this.set_p000013(p0, c0002c3.m0008ce(p1));
		}

		// Token: 0x0600214E RID: 8526 RVA: 0x000B06F8 File Offset: 0x000AE8F8
		internal void m0008a6(string p0, double p1)
		{
			this.set_p000013(p0, c0002c3.m0008cf(p1));
		}

		// Token: 0x0600214F RID: 8527 RVA: 0x000B0708 File Offset: 0x000AE908
		internal void m0008a7(string p0, double p1, enum0002be p2)
		{
			this.set_p000013(p0, c0002c3.m0008d0(p1, p2));
		}

		// Token: 0x06002150 RID: 8528 RVA: 0x000B0718 File Offset: 0x000AE918
		internal void m0008a8(string p0, Color p1)
		{
			this.set_p000013(p0, c0002c3.m0008d1(p1));
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x000B0728 File Offset: 0x000AE928
		internal string m000129(string p0)
		{
			c0002c3 c0002c = this.get_p000013(p0);
			if (c0002c == null)
			{
				return string.Empty;
			}
			return c0002c.m000017();
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x000B074C File Offset: 0x000AE94C
		internal string m0008a9(bool p0)
		{
			string result = string.Empty;
			if (this.Count != 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				this.m0008a9(stringBuilder, p0);
				result = stringBuilder.ToString();
			}
			return result;
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x000B0780 File Offset: 0x000AE980
		internal void m0008a9(StringBuilder p0, bool p1)
		{
			int num = this.Count;
			if (num > 0)
			{
				if (p1 && num > 1)
				{
					c0002a7 c0002a = (c0002a7)base.MemberwiseClone();
					bool flag = false;
					foreach (string text in c0002a7.f000ce6)
					{
						c0002c3 c0002c = c0002a.get_p000013(text);
						if (c0002c != null)
						{
							if (flag)
							{
								p0.Append("; ");
							}
							flag = true;
							c0002a7.m0008aa(text, c0002c, p0);
							c0002a.Remove(text);
							if (--num <= 1)
							{
								break;
							}
						}
					}
					for (int j = 0; j < num; j++)
					{
						if (flag)
						{
							p0.Append("; ");
						}
						flag = true;
						c0002a7.m0008aa(c0002a.m00006c(j), c0002a.get_p000013(j), p0);
					}
					return;
				}
				c0002a7.m0008aa(this.m00006c(0), this.get_p000013(0), p0);
				for (int k = 1; k < num; k++)
				{
					p0.Append("; ");
					c0002a7.m0008aa(this.m00006c(k), this.get_p000013(k), p0);
				}
			}
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x000B088C File Offset: 0x000AEA8C
		private static void m0008aa(string p0, c0002c3 p1, StringBuilder p2)
		{
			p2.Append(p0);
			p2.Append(":");
			p1.m0008a9(p2);
		}

		// Token: 0x06002155 RID: 8533 RVA: 0x000B08AC File Offset: 0x000AEAAC
		internal string m00006c(int p0)
		{
			return (string)base.GetKey(p0);
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x000B08BC File Offset: 0x000AEABC
		// (set) Token: 0x06002157 RID: 8535 RVA: 0x000B08CC File Offset: 0x000AEACC
		internal c0002c3 p000013
		{
			get
			{
				return (c0002c3)base[p0];
			}
			set
			{
				base[p0] = value;
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000B08D8 File Offset: 0x000AEAD8
		internal c0002c3 p000013
		{
			get
			{
				return (c0002c3)base.GetByIndex(p0);
			}
		}

		// Token: 0x04001D09 RID: 7433
		private static readonly char[] f000ce5 = new char[]
		{
			' ',
			'\r',
			'\n',
			'\t',
			'\f'
		};

		// Token: 0x04001D0A RID: 7434
		private static readonly string[] f000ce6 = new string[]
		{
			"size",
			"width",
			"height",
			"margin",
			"margin-top",
			"margin-right",
			"margin-left",
			"margin-bottom",
			"text-indent",
			"text-align",
			"page-break-before",
			"page-break-inside",
			"page-break-after",
			"line-height",
			"widows",
			"orphans",
			"writing-mode",
			"border",
			"border-style",
			"border-width",
			"border-color",
			"border-top",
			"border-top-style",
			"border-top-width",
			"border-top-color",
			"border-right",
			"border-right-style",
			"border-right-width",
			"border-right-color",
			"border-left",
			"border-left-style",
			"border-left-width",
			"border-left-color",
			"border-bottom",
			"border-bottom-style",
			"border-bottom-width",
			"border-bottom-color",
			"padding",
			"padding-top",
			"padding-right",
			"padding-left",
			"padding-bottom",
			"font",
			"font-family",
			"font-size",
			"font-weight",
			"font-style",
			"font-variant",
			"text-decoration",
			"text-transform",
			"letter-spacing",
			"vertical-align",
			"color",
			"background",
			"background-color",
			"display",
			"list-style",
			"list-style-type",
			"list-style-image",
			"list-style-position"
		};
	}
}
