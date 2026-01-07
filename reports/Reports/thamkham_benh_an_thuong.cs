using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x0200009E RID: 158
	public class thamkham_benh_an_thuong : ReportClass
	{
		// Token: 0x170006A7 RID: 1703
		// (get) Token: 0x060009AE RID: 2478 RVA: 0x0001172C File Offset: 0x0000F92C
		// (set) Token: 0x060009AF RID: 2479 RVA: 0x00011743 File Offset: 0x0000F943
		public override string ResourceName
		{
			get
			{
				return "thamkham_benh_an_thuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00011748 File Offset: 0x0000F948
		// (set) Token: 0x060009B1 RID: 2481 RVA: 0x0001175B File Offset: 0x0000F95B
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

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x060009B2 RID: 2482 RVA: 0x00011760 File Offset: 0x0000F960
		// (set) Token: 0x060009B3 RID: 2483 RVA: 0x00011777 File Offset: 0x0000F977
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_benh_an_thuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006AA RID: 1706
		// (get) Token: 0x060009B4 RID: 2484 RVA: 0x0001177C File Offset: 0x0000F97C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006AB RID: 1707
		// (get) Token: 0x060009B5 RID: 2485 RVA: 0x000117A0 File Offset: 0x0000F9A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060009B6 RID: 2486 RVA: 0x000117C4 File Offset: 0x0000F9C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x060009B7 RID: 2487 RVA: 0x000117E8 File Offset: 0x0000F9E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x060009B8 RID: 2488 RVA: 0x0001180C File Offset: 0x0000FA0C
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
