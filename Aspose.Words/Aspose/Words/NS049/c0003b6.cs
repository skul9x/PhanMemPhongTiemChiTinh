using System;
using System.Collections;
using System.Text;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;
using Aspose.Words.NS044;
using Aspose.Words.NS045;
using Aspose.Words.NS047;
using Aspose.Words.Tables;

namespace Aspose.Words.NS049
{
	// Token: 0x02000419 RID: 1049
	internal class c0003b6 : c0003c1
	{
		// Token: 0x06002590 RID: 9616 RVA: 0x000CD49C File Offset: 0x000CB69C
		internal c0003b6(c0003c0 htmlWriter) : base(htmlWriter)
		{
			this.f0018c9 = new c000368(base.p000299.p00001f.Styles);
		}

		// Token: 0x06002592 RID: 9618 RVA: 0x000CD51C File Offset: 0x000CB71C
		internal override void m000b3e(Section p0)
		{
			base.m000b3e(p0);
			c0002a7 c0002a = new c0002a7();
			c0003c2.m000b4b(p0.PageSetup, c0002a, !p0.p0002fe && base.p00029b.p000337);
			base.m000b46(c0002a.m0008a9(base.p00029c));
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000CD56C File Offset: 0x000CB76C
		internal override void m000b3f(Paragraph p0, bool p1)
		{
			int p0002ee = p0.p00017d.p0002ee;
			string a = c0003c0.m001364(p0002ee);
			if (p0002ee != 0 && a == "p")
			{
				base.p00029a.m000710("class", this.f0018c9.m000a47(p0002ee));
			}
			double num;
			double p2;
			bool p3;
			p0.m00138c(out num, out p2, out p3);
			c0002a7 c0002a = new c0002a7();
			c0003b7.m000b1d(p0, c0002a, false, p2, p3, p1, base.p00029b.HtmlExportAllowNegativeLeftIndent);
			base.m000b46(c0002a.m0008a9(base.p00029c));
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000CD5F8 File Offset: 0x000CB7F8
		internal override void m000b40(Font p0, enum0001bd p1, bool p2)
		{
			int p0002ee = p0.p0002ee;
			if (p0002ee != 10)
			{
				base.p00029a.m00070b(" class=\"");
				base.p00029a.m00070f(this.f0018c9.m000a47(p0002ee));
				base.p00029a.m00070b("\"");
			}
			i0001ff p3 = p0.p000212;
			if (p3 != null)
			{
				c0002a7 c0002a = new c0002a7();
				c0003b7.m000b1e(p3, c0002a, p1, false, true, p2);
				base.m000b47(c0002a.m0008a9(base.p00029c));
			}
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000CD678 File Offset: 0x000CB878
		internal override void m000b41(ListLevel p0, double p1)
		{
			string p2 = c0003c2.m000b48(base.p000299, p0, p1);
			base.m000b46(p2);
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x000CD69C File Offset: 0x000CB89C
		internal override void m000b42(BorderCollection p0)
		{
			string p = c0003b3.m000afd(p0, false, true);
			base.m000b46(p);
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x000CD6BC File Offset: 0x000CB8BC
		internal override void m000b43(Table p0, double p1)
		{
			string p2 = c0003b5.m000b19(p0, p1);
			base.m000b46(p2);
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000CD6D8 File Offset: 0x000CB8D8
		internal override void m000b44(Row p0)
		{
			string p = c0003b5.m000b17(p0.RowFormat);
			base.m000b46(p);
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000CD6F8 File Offset: 0x000CB8F8
		internal override void m000b45(c000366 p0)
		{
			string p = c0003b5.m000b14(p0);
			base.m000b46(p);
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000CD714 File Offset: 0x000CB914
		protected override void DocStylesToCss(StringBuilder sb)
		{
			Document p00001f = base.p000299.p00001f;
			StyleCollection styles = p00001f.Styles;
			c00028a c00028a = new c00028a();
			c0001fe c0001fe = new c0001fe();
			styles.p000349.m0006ef(c00028a, true);
			styles.p000348.m0006ef(c0001fe, true);
			Style style = styles.m000c6d(StyleIdentifier.Normal, true);
			style.m000c62(c00028a);
			style.m000876(c0001fe);
			c0001fe c0001fe2 = new c0001fe();
			c0003b6.m001351(c0003b6.f001eed, c0001fe, c0001fe2);
			c00028a p = null;
			c00028a p2 = null;
			if (c00028a.p000006 > 0)
			{
				p = new c00028a();
				p2 = new c00028a();
				c0003b6.m001351(c0003b6.f001eec, c00028a, p2);
				c0003b6.m001350(c0003b6.f001eeb, c00028a, p);
			}
			bool flag = this.m00134f(sb, "body", c00028a, c0001fe, true);
			this.m00134f(sb, c0003b6.m001353(styles), p, null, !flag);
			string text = c0003b6.m001354(p00001f);
			if (c0001c3.m00064e(text))
			{
				this.m00134f(sb, text, p2, null, !flag);
			}
			ArrayList arrayList = c0003b6.m001352(styles);
			foreach (object obj in arrayList)
			{
				Style style2 = (Style)obj;
				if (c00028a.p000006 != 0)
				{
					c00028a.ClearAttrs();
				}
				if (c0001fe.p000006 != 0)
				{
					c0001fe.ClearAttrs();
				}
				if (style2.IsHeading)
				{
					c0001fe2.m0006ef(c0001fe);
				}
				style2.m000c62(c00028a);
				style2.m000876(c0001fe);
				this.m00134f(sb, this.m001355(style2), c00028a, c0001fe, false);
			}
			base.DocStylesToCss(sb);
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000CD8B4 File Offset: 0x000CBAB4
		private bool m00134f(StringBuilder p0, string p1, c00028a p2, c0001fe p3, bool p4)
		{
			bool flag = p2 != null && p2.p000006 > 0 && (p2.p000006 != 1 || p2.m00006c(0) != 1000);
			bool flag2 = p3 != null && p3.p000006 > 0;
			bool flag3 = flag || flag2;
			if (flag3)
			{
				c0002a7 c0002a = new c0002a7();
				if (flag)
				{
					bool p5 = p2.p0002f2 != 0 && c0003bf.m000ae8(new ListFormat(p2, base.p000299.p00001f.Lists).ListLevel, base.p00029b.p000337);
					c0003b7.m000b1d(p2, c0002a, p4, 0.0, false, p5, base.p00029b.HtmlExportAllowNegativeLeftIndent);
				}
				if (flag2)
				{
					c0003b7.m000b1e(p3, c0002a, enum0001bd.f000930, p4, false, true);
				}
				string text = c0002a.m0008a9(base.p00029c);
				flag3 = c0001c3.m00064e(text);
				if (flag3)
				{
					p0.AppendFormat("{0}{1} {{ {2} }}", this.f001486, p1, text);
					this.f001486 = this.f001487;
				}
			}
			return flag3;
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000CD9BC File Offset: 0x000CBBBC
		private static void m001350(int[] p0, c000212 p1, c000212 p2)
		{
			foreach (int p3 in p0)
			{
				int num = p1.m00006d(p3);
				if (num >= 0)
				{
					p2.m000063(p3, p1.m00006b(num));
					p1.m000070(num);
				}
			}
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x000CDA00 File Offset: 0x000CBC00
		private static void m001351(int[] p0, c000212 p1, c000212 p2)
		{
			foreach (int p3 in p0)
			{
				int num = p1.m00006d(p3);
				if (num >= 0)
				{
					p2.m000063(p3, p1.m00006b(num));
				}
			}
		}

		// Token: 0x0600259E RID: 9630 RVA: 0x000CDA3C File Offset: 0x000CBC3C
		private static ArrayList m001352(StyleCollection p0)
		{
			int count = p0.Count;
			Hashtable hashtable = new Hashtable(count);
			ArrayList arrayList = new ArrayList(count);
			int[] array = new int[5];
			foreach (object obj in p0)
			{
				Style style = (Style)obj;
				int p0002ee = style.p0002ee;
				if (!hashtable.ContainsKey(p0002ee))
				{
					hashtable.Add(p0002ee, null);
					int num = -1;
					switch (style.Type)
					{
					case StyleType.Paragraph:
						if (style.IsHeading)
						{
							num = 0;
						}
						else if (style.StyleIdentifier != StyleIdentifier.Normal)
						{
							num = 1;
						}
						break;
					case StyleType.Character:
						num = 2;
						break;
					case StyleType.Table:
						num = 4;
						break;
					case StyleType.List:
						num = 3;
						break;
					}
					if (num >= 0)
					{
						int num2 = array[num];
						if (num == 0)
						{
							while (num2 > 0 && p0002ee < ((Style)arrayList[num2 - 1]).p0002ee)
							{
								num2--;
							}
						}
						arrayList.Insert(num2, style);
						for (int i = num; i < 5; i++)
						{
							array[i]++;
						}
					}
				}
			}
			return arrayList;
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000CDB8C File Offset: 0x000CBD8C
		private static string m001353(StyleCollection p0)
		{
			c00028d c00028d = new c00028d();
			foreach (object obj in p0)
			{
				Style style = (Style)obj;
				c00028d[c0003c0.m001364(style.p0002ee)] = null;
			}
			StringBuilder stringBuilder = new StringBuilder(c00028d.Count * 5);
			string format = "{0}";
			foreach (object obj2 in c00028d.Keys)
			{
				string arg = (string)obj2;
				stringBuilder.AppendFormat(format, arg);
				format = ", {0}";
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060025A0 RID: 9632 RVA: 0x000CDC6C File Offset: 0x000CBE6C
		private static string m001354(Document p0)
		{
			ListCollection lists = p0.Lists;
			bool flag = lists != null && lists.Count != 0;
			bool flag2 = p0.SelectSingleNode("//Table") != null;
			string result = string.Empty;
			if (flag)
			{
				if (flag2)
				{
					result = "li, table";
				}
				else
				{
					result = "li";
				}
			}
			else if (flag2)
			{
				result = "table";
			}
			return result;
		}

		// Token: 0x060025A1 RID: 9633 RVA: 0x000CDCCC File Offset: 0x000CBECC
		private string m001355(Style p0)
		{
			int p0002ee = p0.p0002ee;
			StyleType type = p0.Type;
			string text = c0003b6.m001356(type);
			string text2 = null;
			if (type == StyleType.Paragraph)
			{
				string text3 = c0003c0.m001364(p0002ee);
				if (p0002ee == 0 || text3 != "p")
				{
					text2 = text3;
				}
			}
			if (text2 == null)
			{
				text2 = text + this.f0018c9.m000a47(p0002ee);
			}
			string[] array = this.f0018c9.m000a48(p0002ee);
			if (array != null)
			{
				foreach (string arg in array)
				{
					text2 = string.Format("{0}, {1}{2}", text2, text, arg);
				}
			}
			return text2;
		}

		// Token: 0x060025A2 RID: 9634 RVA: 0x000CDD68 File Offset: 0x000CBF68
		private static string m001356(StyleType p0)
		{
			switch (p0)
			{
			case StyleType.Paragraph:
				return ".";
			case StyleType.Character:
				return "span.";
			default:
				return ".";
			}
		}

		// Token: 0x04001F6E RID: 8046
		private readonly c000368 f0018c9;

		// Token: 0x04001F6F RID: 8047
		private static readonly int[] f001eeb = new int[]
		{
			1150,
			1160,
			1200,
			1220
		};

		// Token: 0x04001F70 RID: 8048
		private static readonly int[] f001eec = new int[]
		{
			1200,
			1220
		};

		// Token: 0x04001F71 RID: 8049
		private static readonly int[] f001eed = new int[]
		{
			190,
			60
		};
	}
}
