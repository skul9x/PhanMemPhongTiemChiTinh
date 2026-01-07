using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A8 RID: 168
	public class thamkham_InphieuchidinhCLS_RIENG_A4 : ReportClass
	{
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06000A3D RID: 2621 RVA: 0x000124B8 File Offset: 0x000106B8
		// (set) Token: 0x06000A3E RID: 2622 RVA: 0x000124CF File Offset: 0x000106CF
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuchidinhCLS_RIENG_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x000124D4 File Offset: 0x000106D4
		// (set) Token: 0x06000A40 RID: 2624 RVA: 0x000124E7 File Offset: 0x000106E7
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

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06000A41 RID: 2625 RVA: 0x000124EC File Offset: 0x000106EC
		// (set) Token: 0x06000A42 RID: 2626 RVA: 0x00012503 File Offset: 0x00010703
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuchidinhCLS_RIENG_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06000A43 RID: 2627 RVA: 0x00012508 File Offset: 0x00010708
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06000A44 RID: 2628 RVA: 0x0001252C File Offset: 0x0001072C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06000A45 RID: 2629 RVA: 0x00012550 File Offset: 0x00010750
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06000A46 RID: 2630 RVA: 0x00012574 File Offset: 0x00010774
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06000A47 RID: 2631 RVA: 0x00012598 File Offset: 0x00010798
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06000A48 RID: 2632 RVA: 0x000125BC File Offset: 0x000107BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x000125E0 File Offset: 0x000107E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06000A4A RID: 2634 RVA: 0x00012604 File Offset: 0x00010804
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06000A4B RID: 2635 RVA: 0x00012628 File Offset: 0x00010828
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06000A4C RID: 2636 RVA: 0x0001264C File Offset: 0x0001084C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06000A4D RID: 2637 RVA: 0x00012670 File Offset: 0x00010870
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06000A4E RID: 2638 RVA: 0x00012694 File Offset: 0x00010894
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06000A4F RID: 2639 RVA: 0x000126B8 File Offset: 0x000108B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x000126DC File Offset: 0x000108DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06000A51 RID: 2641 RVA: 0x00012700 File Offset: 0x00010900
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
