using System;
using System.Collections;
using System.IO;
using System.Text;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.Tables;

namespace Aspose.Words.NS061
{
	// Token: 0x020004C0 RID: 1216
	internal class c000537 : DocumentVisitor, i0001a0, i000218
	{
		// Token: 0x06002BEE RID: 11246 RVA: 0x000FCAF4 File Offset: 0x000FACF4
		internal c000537()
		{
		}

		// Token: 0x06002BEF RID: 11247 RVA: 0x000FCB08 File Offset: 0x000FAD08
		void i000218.m0006fa(c000216 p0)
		{
			this.m0001af(p0.f000ade);
			for (Node node = this.f0000cf.FirstChild; node != null; node = node.NextSibling)
			{
				this.m000daf((Section)node);
			}
			StreamWriter streamWriter = new StreamWriter(p0.f000a71, p0.f000ade.SaveOptions.TxtExportEncoding);
			streamWriter.Write(this.f00012d.ToString());
			streamWriter.Flush();
		}

		// Token: 0x06002BF0 RID: 11248 RVA: 0x000FCB78 File Offset: 0x000FAD78
		private void m000daf(Section p0)
		{
			if (this.f001944.TxtExportHeadersFooters)
			{
				this.m0008b5(p0, HeaderFooterType.HeaderPrimary);
			}
			if (p0.Body != null)
			{
				this.m000de6(p0.Body);
			}
			if (this.f001944.TxtExportHeadersFooters)
			{
				this.m0008b5(p0, HeaderFooterType.FooterPrimary);
			}
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x000FCBB8 File Offset: 0x000FADB8
		private void m0008b5(Section p0, HeaderFooterType p1)
		{
			HeaderFooter headerFooter = p0.HeadersFooters[p1];
			if (headerFooter != null)
			{
				this.m000de6(headerFooter);
			}
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000FCBDC File Offset: 0x000FADDC
		private void m000de6(Story p0)
		{
			p0.Accept(this);
		}

		// Token: 0x06002BF3 RID: 11251 RVA: 0x000FCBE8 File Offset: 0x000FADE8
		string i0001a0.m0005ab(Node p0)
		{
			this.m0001af(p0.Document);
			p0.Accept(this);
			return this.f00012d.ToString();
		}

		// Token: 0x06002BF4 RID: 11252 RVA: 0x000FCC0C File Offset: 0x000FAE0C
		private void m0001af(DocumentBase p0)
		{
			this.f0000cf = p0;
			this.f00012d = new StringBuilder();
			Document document = this.f0000cf as Document;
			if (document != null)
			{
				this.f001944 = document.SaveOptions;
				c00007f.m000146(document);
				return;
			}
			this.f001944 = new SaveOptions();
		}

		// Token: 0x06002BF5 RID: 11253 RVA: 0x000FCC58 File Offset: 0x000FAE58
		public override VisitorAction VisitRun(Run run)
		{
			this.m000ddf(run.Text);
			return VisitorAction.Continue;
		}

		// Token: 0x06002BF6 RID: 11254 RVA: 0x000FCC68 File Offset: 0x000FAE68
		public override VisitorAction VisitFieldStart(FieldStart fieldStart)
		{
			base.m000bf7();
			return VisitorAction.Continue;
		}

		// Token: 0x06002BF7 RID: 11255 RVA: 0x000FCC74 File Offset: 0x000FAE74
		public override VisitorAction VisitFieldSeparator(FieldSeparator fieldSeparator)
		{
			base.m000bf8();
			return VisitorAction.Continue;
		}

		// Token: 0x06002BF8 RID: 11256 RVA: 0x000FCC80 File Offset: 0x000FAE80
		public override VisitorAction VisitFieldEnd(FieldEnd fieldEnd)
		{
			if (!fieldEnd.HasSeparator)
			{
				base.m000bf8();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002BF9 RID: 11257 RVA: 0x000FCC94 File Offset: 0x000FAE94
		public override VisitorAction VisitParagraphEnd(Paragraph paragraph)
		{
			this.m000ddf(this.f001944.TxtExportParagraphBreak);
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFA RID: 11258 RVA: 0x000FCCA8 File Offset: 0x000FAEA8
		public override VisitorAction VisitTableStart(Table table)
		{
			this.f001945.Push(new c000536(this.p0003bb));
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFB RID: 11259 RVA: 0x000FCCC4 File Offset: 0x000FAEC4
		public override VisitorAction VisitTableEnd(Table table)
		{
			if (this.f001944.TxtExportTableLayout && this.f001945.Count == 1)
			{
				for (int i = 0; i < this.p0003bb.p0003b5.p000006; i++)
				{
					StringBuilder stringBuilder = this.p0003bb.p0003b5.get_p000013(i);
					this.f00012d.Append(stringBuilder.ToString());
					this.f00012d.Append(Environment.NewLine);
				}
			}
			this.f001945.Pop();
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000FCD4C File Offset: 0x000FAF4C
		public override VisitorAction VisitRowStart(Row row)
		{
			if (this.f001944.TxtExportTableLayout)
			{
				this.p0003bb.m0001cf(row);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x000FCD68 File Offset: 0x000FAF68
		public override VisitorAction VisitRowEnd(Row row)
		{
			if (this.f001944.TxtExportTableLayout)
			{
				this.p0003bb.m0001d0();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFE RID: 11262 RVA: 0x000FCD84 File Offset: 0x000FAF84
		public override VisitorAction VisitCellStart(Cell cell)
		{
			if (this.f001944.TxtExportTableLayout)
			{
				this.p0003bb.m0003c2(cell);
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002BFF RID: 11263 RVA: 0x000FCDA0 File Offset: 0x000FAFA0
		public override VisitorAction VisitCellEnd(Cell cell)
		{
			if (this.f001944.TxtExportTableLayout)
			{
				this.p0003bb.m0003c3();
			}
			return VisitorAction.Continue;
		}

		// Token: 0x06002C00 RID: 11264 RVA: 0x000FCDBC File Offset: 0x000FAFBC
		private void m000ddf(string p0)
		{
			if (!base.p0002da)
			{
				if (this.f001944.TxtExportTableLayout && this.p00028b)
				{
					this.p0003bb.m000ddf(p0);
					return;
				}
				this.f00012d.Append(p0);
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000FCDF8 File Offset: 0x000FAFF8
		private bool p00028b
		{
			get
			{
				return this.f001945.Count > 0;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06002C02 RID: 11266 RVA: 0x000FCE08 File Offset: 0x000FB008
		private c000536 p0003bb
		{
			get
			{
				if (this.f001945.Count <= 0)
				{
					return null;
				}
				return (c000536)this.f001945.Peek();
			}
		}

		// Token: 0x040023C8 RID: 9160
		private DocumentBase f0000cf;

		// Token: 0x040023C9 RID: 9161
		private SaveOptions f001944;

		// Token: 0x040023CA RID: 9162
		private StringBuilder f00012d;

		// Token: 0x040023CB RID: 9163
		private readonly Stack f001945 = new Stack();
	}
}
