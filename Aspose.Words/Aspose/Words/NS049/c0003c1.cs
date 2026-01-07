using System;
using System.Text;
using System.Xml;
using Aspose.Words.Lists;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS042;
using Aspose.Words.NS044;
using Aspose.Words.NS047;
using Aspose.Words.Tables;

namespace Aspose.Words.NS049
{
	// Token: 0x0200041F RID: 1055
	internal abstract class c0003c1
	{
		// Token: 0x060025F6 RID: 9718 RVA: 0x000D09F0 File Offset: 0x000CEBF0
		internal c0003c1(c0003c0 htmlWriter)
		{
			this.f001462 = htmlWriter;
			this.f001485 = this.p00029b.ExportPrettyFormat;
			this.f000b43 = 0;
		}

		// Token: 0x060025F7 RID: 9719 RVA: 0x000D0A18 File Offset: 0x000CEC18
		internal virtual void m000799()
		{
			string text = null;
			string text2 = null;
			string text3 = null;
			if (this.p00029c)
			{
				XmlTextWriter p = this.p00029a.p000185;
				if (p.Formatting == Formatting.Indented)
				{
					char indentChar = p.IndentChar;
					int indentation = p.Indentation;
					text = new string(indentChar, indentation * 2);
					text2 = new string(indentChar, indentation);
				}
				text3 = "\r\n";
			}
			this.f001486 = text + text2;
			this.f001487 = text3 + this.f001486;
			StringBuilder stringBuilder = new StringBuilder(1024);
			this.DocStylesToCss(stringBuilder);
			string p2 = stringBuilder.ToString();
			if (c0001c3.m00064e(p2))
			{
				bool flag = c0001c3.m00064e(text2);
				bool flag2 = c0001c3.m00064e(text3);
				this.p00029a.m000708("style");
				this.p00029a.m000a3a("type", "text/css");
				if (flag2)
				{
					this.p00029a.m00070b(text3);
				}
				this.p00029a.m00070b(p2);
				if (flag2)
				{
					this.p00029a.m00070b(text3);
				}
				if (flag)
				{
					this.p00029a.m00070b(text);
				}
				this.p00029a.m00070a();
			}
		}

		// Token: 0x060025F8 RID: 9720 RVA: 0x000D0B3C File Offset: 0x000CED3C
		protected virtual void DocStylesToCss(StringBuilder sb)
		{
			if (this.p00029b.HtmlExportPageSetup)
			{
				Document p00001f = this.p000299.p00001f;
				int num = 0;
				for (Section section = p00001f.FirstSection; section != null; section = (Section)section.NextSibling)
				{
					sb.AppendFormat("{0}@page Section{1} {{ ", this.f001486, ++num);
					this.f001486 = this.f001487;
					c0002a7 c0002a = new c0002a7();
					c0003c2.m000b4f(section.PageSetup, c0002a);
					c0002a.m0008a9(sb, this.p00029c);
					sb.AppendFormat(" }}{0}div.Section{1} {{ page:Section{1} }}", this.f001486, num);
				}
			}
		}

		// Token: 0x060025F9 RID: 9721 RVA: 0x000D0BE0 File Offset: 0x000CEDE0
		internal virtual void m000b3e(Section p0)
		{
			if (this.p00029b.HtmlExportPageSetup)
			{
				this.p00029a.m000710("class", string.Format("Section{0}", ++this.f000b43));
			}
		}

		// Token: 0x060025FA RID: 9722
		internal abstract void m000b3f(Paragraph p0, bool p1);

		// Token: 0x060025FB RID: 9723
		internal abstract void m000b40(Font p0, enum0001bd p1, bool p2);

		// Token: 0x060025FC RID: 9724
		internal abstract void m000b41(ListLevel p0, double p1);

		// Token: 0x060025FD RID: 9725
		internal abstract void m000b42(BorderCollection p0);

		// Token: 0x060025FE RID: 9726
		internal abstract void m000b43(Table p0, double p1);

		// Token: 0x060025FF RID: 9727
		internal abstract void m000b44(Row p0);

		// Token: 0x06002600 RID: 9728
		internal abstract void m000b45(c000366 p0);

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x000D0C2C File Offset: 0x000CEE2C
		protected c0003c0 p000299
		{
			get
			{
				return this.f001462;
			}
		}

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x000D0C34 File Offset: 0x000CEE34
		protected c0003bd p00029a
		{
			get
			{
				return this.f001462.p00029a;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002603 RID: 9731 RVA: 0x000D0C44 File Offset: 0x000CEE44
		protected SaveOptions p00029b
		{
			get
			{
				return this.f001462.p00001f.SaveOptions;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x000D0C58 File Offset: 0x000CEE58
		protected bool p00029c
		{
			get
			{
				return this.f001485;
			}
		}

		// Token: 0x06002605 RID: 9733 RVA: 0x000D0C60 File Offset: 0x000CEE60
		protected void m000b46(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				this.p00029a.m000710("style", p0);
			}
		}

		// Token: 0x06002606 RID: 9734 RVA: 0x000D0C7C File Offset: 0x000CEE7C
		protected void m000b47(string p0)
		{
			if (c0001c3.m00064e(p0))
			{
				this.p00029a.m00070b(" style=\"");
				this.p00029a.m00070f(p0);
				this.p00029a.m00070b("\"");
			}
		}

		// Token: 0x04001F88 RID: 8072
		private readonly c0003c0 f001462;

		// Token: 0x04001F89 RID: 8073
		private readonly bool f001485;

		// Token: 0x04001F8A RID: 8074
		private int f000b43;

		// Token: 0x04001F8B RID: 8075
		protected string f001486;

		// Token: 0x04001F8C RID: 8076
		protected string f001487;
	}
}
