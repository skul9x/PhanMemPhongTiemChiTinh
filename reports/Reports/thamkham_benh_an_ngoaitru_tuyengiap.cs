using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x02000098 RID: 152
	public class thamkham_benh_an_ngoaitru_tuyengiap : ReportClass
	{
		// Token: 0x17000686 RID: 1670
		// (get) Token: 0x0600096F RID: 2415 RVA: 0x00011240 File Offset: 0x0000F440
		// (set) Token: 0x06000970 RID: 2416 RVA: 0x00011257 File Offset: 0x0000F457
		public override string ResourceName
		{
			get
			{
				return "thamkham_benh_an_ngoaitru_tuyengiap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000687 RID: 1671
		// (get) Token: 0x06000971 RID: 2417 RVA: 0x0001125C File Offset: 0x0000F45C
		// (set) Token: 0x06000972 RID: 2418 RVA: 0x0001126F File Offset: 0x0000F46F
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

		// Token: 0x17000688 RID: 1672
		// (get) Token: 0x06000973 RID: 2419 RVA: 0x00011274 File Offset: 0x0000F474
		// (set) Token: 0x06000974 RID: 2420 RVA: 0x0001128B File Offset: 0x0000F48B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_benh_an_ngoaitru_tuyengiap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000689 RID: 1673
		// (get) Token: 0x06000975 RID: 2421 RVA: 0x00011290 File Offset: 0x0000F490
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700068A RID: 1674
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x000112B4 File Offset: 0x0000F4B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700068B RID: 1675
		// (get) Token: 0x06000977 RID: 2423 RVA: 0x000112D8 File Offset: 0x0000F4D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700068C RID: 1676
		// (get) Token: 0x06000978 RID: 2424 RVA: 0x000112FC File Offset: 0x0000F4FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700068D RID: 1677
		// (get) Token: 0x06000979 RID: 2425 RVA: 0x00011320 File Offset: 0x0000F520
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
