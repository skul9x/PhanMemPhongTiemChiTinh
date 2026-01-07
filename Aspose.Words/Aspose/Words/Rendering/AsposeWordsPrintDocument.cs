using System;
using System.Drawing.Printing;

namespace Aspose.Words.Rendering
{
	// Token: 0x02000640 RID: 1600
	public class AsposeWordsPrintDocument : PrintDocument
	{
		// Token: 0x06003D94 RID: 15764 RVA: 0x00143670 File Offset: 0x00141870
		public AsposeWordsPrintDocument(Document document)
		{
			if (document == null)
			{
				throw new ArgumentNullException("document");
			}
			this.f0000cf = document;
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x00143690 File Offset: 0x00141890
		protected override void OnBeginPrint(PrintEventArgs e)
		{
			base.OnBeginPrint(e);
			switch (base.PrinterSettings.PrintRange)
			{
			case PrintRange.AllPages:
				this.f001601 = 1;
				this.f001602 = this.f0000cf.PageCount;
				return;
			case PrintRange.SomePages:
				this.f001601 = base.PrinterSettings.FromPage;
				this.f001602 = base.PrinterSettings.ToPage;
				return;
			}
			throw new InvalidOperationException("Unsupported print range.");
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x0014370C File Offset: 0x0014190C
		protected override void OnQueryPageSettings(QueryPageSettingsEventArgs e)
		{
			base.OnQueryPageSettings(e);
			PageInfo pageInfo = this.f0000cf.GetPageInfo(this.f001601 - 1);
			e.PageSettings.PaperSize = pageInfo.GetDotNetPaperSize(base.PrinterSettings);
			e.PageSettings.PaperSource = pageInfo.GetDotNetPaperSource(base.PrinterSettings);
			e.PageSettings.Landscape = pageInfo.Landscape;
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x00143774 File Offset: 0x00141974
		protected override void OnPrintPage(PrintPageEventArgs e)
		{
			base.OnPrintPage(e);
			float hardMarginX = e.PageSettings.HardMarginX;
			float hardMarginY = e.PageSettings.HardMarginY;
			this.f0000cf.RenderToScale(this.f001601 - 1, e.Graphics, -hardMarginX, -hardMarginY, 1f);
			this.f001601++;
			e.HasMorePages = (this.f001601 <= this.f001602);
		}

		// Token: 0x04002C47 RID: 11335
		private readonly Document f0000cf;

		// Token: 0x04002C48 RID: 11336
		private int f001601;

		// Token: 0x04002C49 RID: 11337
		private int f001602;
	}
}
