using System;
using System.Collections;
using System.Drawing;
using System.Drawing.Printing;
using Aspose.Words.NS012;
using Aspose.Words.NS013;
using Aspose.Words.NS027;

namespace Aspose.Words.Rendering
{
	// Token: 0x02000642 RID: 1602
	public class PageInfo
	{
		// Token: 0x06003DA8 RID: 15784 RVA: 0x0014391C File Offset: 0x00141B1C
		internal PageInfo(c0002d1 page)
		{
			this.f00160a = page.p0000e9;
			this.f00160b = page.p0000b3;
			this.f00160c = page.p000233;
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x00143948 File Offset: 0x00141B48
		static PageInfo()
		{
			PageInfo.f00160d.Add(PaperSize.A3, PaperKind.A3);
			PageInfo.f00160d.Add(PaperSize.A4, PaperKind.A4);
			PageInfo.f00160d.Add(PaperSize.A5, PaperKind.A5);
			PageInfo.f00160d.Add(PaperSize.B4, PaperKind.B4);
			PageInfo.f00160d.Add(PaperSize.B5, PaperKind.B5);
			PageInfo.f00160d.Add(PaperSize.Custom, PaperKind.Custom);
			PageInfo.f00160d.Add(PaperSize.EnvelopeDL, PaperKind.DLEnvelope);
			PageInfo.f00160d.Add(PaperSize.Executive, PaperKind.Executive);
			PageInfo.f00160d.Add(PaperSize.Folio, PaperKind.Folio);
			PageInfo.f00160d.Add(PaperSize.Ledger, PaperKind.Ledger);
			PageInfo.f00160d.Add(PaperSize.Legal, PaperKind.Legal);
			PageInfo.f00160d.Add(PaperSize.Letter, PaperKind.Letter);
			PageInfo.f00160d.Add(PaperSize.Paper10x14, PaperKind.Standard10x14);
			PageInfo.f00160d.Add(PaperSize.Paper11x17, PaperKind.Standard11x17);
			PageInfo.f00160d.Add(PaperSize.Quarto, PaperKind.Quarto);
			PageInfo.f00160d.Add(PaperSize.Statement, PaperKind.Statement);
			PageInfo.f00160d.Add(PaperSize.Tabloid, PaperKind.Tabloid);
			PageInfo.f00160e = new Hashtable();
			PageInfo.f00160e.Add(PaperTray.AutomaticSheetFeed, PaperSourceKind.AutomaticFeed);
			PageInfo.f00160e.Add(PaperTray.EnvelopeFeed, PaperSourceKind.Envelope);
			PageInfo.f00160e.Add(PaperTray.FormSource, PaperSourceKind.FormSource);
			PageInfo.f00160e.Add(PaperTray.LargeCapacityBin, PaperSourceKind.LargeCapacity);
			PageInfo.f00160e.Add(PaperTray.LargeFormatBin, PaperSourceKind.LargeFormat);
			PageInfo.f00160e.Add(PaperTray.LowerBin, PaperSourceKind.Lower);
			PageInfo.f00160e.Add(PaperTray.ManualEnvelopeFeed, PaperSourceKind.ManualFeed);
			PageInfo.f00160e.Add(PaperTray.ManualFeed, PaperSourceKind.Manual);
			PageInfo.f00160e.Add(PaperTray.MiddleBin, PaperSourceKind.Middle);
			PageInfo.f00160e.Add(PaperTray.PaperCassette, PaperSourceKind.Cassette);
			PageInfo.f00160e.Add(PaperTray.SmallFormatBin, PaperSourceKind.SmallFormat);
			PageInfo.f00160e.Add(PaperTray.TractorFeed, PaperSourceKind.TractorFeed);
			PageInfo.f00160e.Add(PaperTray.UpperBin, PaperSourceKind.Upper);
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x00143C18 File Offset: 0x00141E18
		public Size GetSizeInPixels(float scale, float dpi)
		{
			if (scale <= 0f)
			{
				throw new ArgumentOutOfRangeException("scale");
			}
			return new Size(c00026e.m0007f7((double)(this.f00160a * scale), (double)dpi), c00026e.m0007f7((double)(this.f00160b * scale), (double)dpi));
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x00143C54 File Offset: 0x00141E54
		public PaperSize GetDotNetPaperSize(PrinterSettings printerSettings)
		{
			if (printerSettings == null)
			{
				throw new ArgumentNullException("printerSettings");
			}
			PaperKind paperKind = PageInfo.m000c4a(this.PaperSize);
			if (paperKind != PaperKind.Custom)
			{
				foreach (object obj in printerSettings.PaperSizes)
				{
					PaperSize paperSize = (PaperSize)obj;
					if (paperSize.Kind == paperKind)
					{
						return paperSize;
					}
				}
			}
			return new PaperSize("Custom", this.p000331, this.p000332);
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x00143CEC File Offset: 0x00141EEC
		public PaperSource GetDotNetPaperSource(PrinterSettings printerSettings)
		{
			if (printerSettings == null)
			{
				throw new ArgumentNullException("printerSettings");
			}
			if (this.PaperTray != PaperTray.DefaultBin)
			{
				PaperSourceKind paperSourceKind = PageInfo.m000c4b(this.PaperTray);
				foreach (object obj in printerSettings.PaperSources)
				{
					PaperSource paperSource = (PaperSource)obj;
					if (paperSource.Kind == paperSourceKind)
					{
						return paperSource;
					}
				}
			}
			return printerSettings.DefaultPageSettings.PaperSource;
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x00143D80 File Offset: 0x00141F80
		private static PaperKind m000c4a(PaperSize p0)
		{
			object obj = PageInfo.f00160d[p0];
			if (obj == null)
			{
				return PaperKind.Custom;
			}
			return (PaperKind)obj;
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x00143DAC File Offset: 0x00141FAC
		private static PaperSourceKind m000c4b(PaperTray p0)
		{
			object obj = PageInfo.f00160e[p0];
			if (obj == null)
			{
				return PaperSourceKind.Custom;
			}
			return (PaperSourceKind)obj;
		}

		// Token: 0x17000E6E RID: 3694
		// (get) Token: 0x06003DAF RID: 15791 RVA: 0x00143DDC File Offset: 0x00141FDC
		public PaperSize PaperSize
		{
			get
			{
				return c00007f.m000145(c00026e.m00040b((double)this.f00160a), c00026e.m00040b((double)this.f00160b));
			}
		}

		// Token: 0x17000E6F RID: 3695
		// (get) Token: 0x06003DB0 RID: 15792 RVA: 0x00143DFC File Offset: 0x00141FFC
		public float WidthInPoints
		{
			get
			{
				return this.f00160a;
			}
		}

		// Token: 0x17000E70 RID: 3696
		// (get) Token: 0x06003DB1 RID: 15793 RVA: 0x00143E04 File Offset: 0x00142004
		public float HeightInPoints
		{
			get
			{
				return this.f00160b;
			}
		}

		// Token: 0x17000E71 RID: 3697
		// (get) Token: 0x06003DB2 RID: 15794 RVA: 0x00143E0C File Offset: 0x0014200C
		public SizeF SizeInPoints
		{
			get
			{
				return new SizeF(this.f00160a, this.f00160b);
			}
		}

		// Token: 0x17000E72 RID: 3698
		// (get) Token: 0x06003DB3 RID: 15795 RVA: 0x00143E20 File Offset: 0x00142020
		internal int p000331
		{
			get
			{
				return c0001c3.m00065f(c00026e.m0007fc((double)this.f00160a) * 100.0);
			}
		}

		// Token: 0x17000E73 RID: 3699
		// (get) Token: 0x06003DB4 RID: 15796 RVA: 0x00143E40 File Offset: 0x00142040
		internal int p000332
		{
			get
			{
				return c0001c3.m00065f(c00026e.m0007fc((double)this.f00160b) * 100.0);
			}
		}

		// Token: 0x17000E74 RID: 3700
		// (get) Token: 0x06003DB5 RID: 15797 RVA: 0x00143E60 File Offset: 0x00142060
		public PaperTray PaperTray
		{
			get
			{
				return this.f00160c;
			}
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06003DB6 RID: 15798 RVA: 0x00143E68 File Offset: 0x00142068
		public bool Landscape
		{
			get
			{
				return this.f00160a > this.f00160b;
			}
		}

		// Token: 0x04002C51 RID: 11345
		private readonly float f00160a;

		// Token: 0x04002C52 RID: 11346
		private readonly float f00160b;

		// Token: 0x04002C53 RID: 11347
		private readonly PaperTray f00160c;

		// Token: 0x04002C54 RID: 11348
		private static readonly Hashtable f00160d = new Hashtable();

		// Token: 0x04002C55 RID: 11349
		private static readonly Hashtable f00160e;
	}
}
