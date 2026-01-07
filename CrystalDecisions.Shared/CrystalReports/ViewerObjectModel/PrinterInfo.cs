using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001CE RID: 462
	public class PrinterInfo
	{
		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x0002191C File Offset: 0x0002091C
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x00021934 File Offset: 0x00020934
		public string PrinterName
		{
			get
			{
				return this.m_PrinterName;
			}
			set
			{
				this.m_PrinterName = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00021940 File Offset: 0x00020940
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x00021958 File Offset: 0x00020958
		public string DriverName
		{
			get
			{
				return this.m_DriverName;
			}
			set
			{
				this.m_DriverName = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00021964 File Offset: 0x00020964
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x0002197C File Offset: 0x0002097C
		public string PortName
		{
			get
			{
				return this.m_PortName;
			}
			set
			{
				this.m_PortName = value;
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00021988 File Offset: 0x00020988
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x000219A0 File Offset: 0x000209A0
		public PaperSize PaperSize
		{
			get
			{
				return this.m_PaperSize;
			}
			set
			{
				this.m_PaperSize = value;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x000219AC File Offset: 0x000209AC
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x000219C4 File Offset: 0x000209C4
		public short PaperLength
		{
			get
			{
				return this.m_PaperLength;
			}
			set
			{
				this.m_PaperLength = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x000219D0 File Offset: 0x000209D0
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x000219E8 File Offset: 0x000209E8
		public short PaperWidth
		{
			get
			{
				return this.m_PaperWidth;
			}
			set
			{
				this.m_PaperWidth = value;
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x000219F4 File Offset: 0x000209F4
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x00021A0C File Offset: 0x00020A0C
		public PaperOrientation Orientation
		{
			get
			{
				return this.m_Orientation;
			}
			set
			{
				this.m_Orientation = value;
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00021A18 File Offset: 0x00020A18
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x00021A30 File Offset: 0x00020A30
		public bool UseDefaultPrinter
		{
			get
			{
				return this.m_UseDefaultPrinter;
			}
			set
			{
				this.m_UseDefaultPrinter = value;
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00021A3C File Offset: 0x00020A3C
		// (set) Token: 0x060009EA RID: 2538 RVA: 0x00021A54 File Offset: 0x00020A54
		public bool UseDefaultPrinterSettings
		{
			get
			{
				return this.m_UseDefaultPrinterSettings;
			}
			set
			{
				this.m_UseDefaultPrinterSettings = value;
			}
		}

		// Token: 0x040010C2 RID: 4290
		private string m_PrinterName = null;

		// Token: 0x040010C3 RID: 4291
		private string m_DriverName = null;

		// Token: 0x040010C4 RID: 4292
		private string m_PortName = null;

		// Token: 0x040010C5 RID: 4293
		private PaperSize m_PaperSize = PaperSize.DefaultPaperSize;

		// Token: 0x040010C6 RID: 4294
		private short m_PaperLength = 0;

		// Token: 0x040010C7 RID: 4295
		private short m_PaperWidth = 0;

		// Token: 0x040010C8 RID: 4296
		private PaperOrientation m_Orientation = PaperOrientation.DefaultPaperOrientation;

		// Token: 0x040010C9 RID: 4297
		private bool m_UseDefaultPrinter = true;

		// Token: 0x040010CA RID: 4298
		private bool m_UseDefaultPrinterSettings = true;
	}
}
