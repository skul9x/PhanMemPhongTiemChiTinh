using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x0200009C RID: 156
	public class thamkham_benh_an_noitru_sub : ReportClass
	{
		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06000999 RID: 2457 RVA: 0x00011588 File Offset: 0x0000F788
		// (set) Token: 0x0600099A RID: 2458 RVA: 0x0001159F File Offset: 0x0000F79F
		public override string ResourceName
		{
			get
			{
				return "thamkham_benh_an_noitru_sub.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x0600099B RID: 2459 RVA: 0x000115A4 File Offset: 0x0000F7A4
		// (set) Token: 0x0600099C RID: 2460 RVA: 0x000115B7 File Offset: 0x0000F7B7
		public override bool NewGenerator
		{
			get
			{
				return true;
			}
			set
			{
			}
		}

		// Token: 0x1700069E RID: 1694
		// (get) Token: 0x0600099D RID: 2461 RVA: 0x000115BC File Offset: 0x0000F7BC
		// (set) Token: 0x0600099E RID: 2462 RVA: 0x000115D3 File Offset: 0x0000F7D3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_benh_an_noitru_sub.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700069F RID: 1695
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x000115D8 File Offset: 0x0000F7D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006A0 RID: 1696
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x000115FC File Offset: 0x0000F7FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00011620 File Offset: 0x0000F820
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00011644 File Offset: 0x0000F844
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006A3 RID: 1699
		// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00011668 File Offset: 0x0000F868
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}
	}
}
