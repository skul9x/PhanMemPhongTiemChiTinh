using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AE RID: 174
	public class thamkham_Inphieuchidinhtach_A5 : ReportClass
	{
		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x06000A99 RID: 2713 RVA: 0x00012DB8 File Offset: 0x00010FB8
		// (set) Token: 0x06000A9A RID: 2714 RVA: 0x00012DCF File Offset: 0x00010FCF
		public override string ResourceName
		{
			get
			{
				return "thamkham_Inphieuchidinhtach_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000743 RID: 1859
		// (get) Token: 0x06000A9B RID: 2715 RVA: 0x00012DD4 File Offset: 0x00010FD4
		// (set) Token: 0x06000A9C RID: 2716 RVA: 0x00012DE7 File Offset: 0x00010FE7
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

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06000A9D RID: 2717 RVA: 0x00012DEC File Offset: 0x00010FEC
		// (set) Token: 0x06000A9E RID: 2718 RVA: 0x00012E03 File Offset: 0x00011003
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_Inphieuchidinhtach_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06000A9F RID: 2719 RVA: 0x00012E08 File Offset: 0x00011008
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06000AA0 RID: 2720 RVA: 0x00012E2C File Offset: 0x0001102C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06000AA1 RID: 2721 RVA: 0x00012E50 File Offset: 0x00011050
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06000AA2 RID: 2722 RVA: 0x00012E74 File Offset: 0x00011074
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06000AA3 RID: 2723 RVA: 0x00012E98 File Offset: 0x00011098
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06000AA4 RID: 2724 RVA: 0x00012EBC File Offset: 0x000110BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700074B RID: 1867
		// (get) Token: 0x06000AA5 RID: 2725 RVA: 0x00012EE0 File Offset: 0x000110E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700074C RID: 1868
		// (get) Token: 0x06000AA6 RID: 2726 RVA: 0x00012F04 File Offset: 0x00011104
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700074D RID: 1869
		// (get) Token: 0x06000AA7 RID: 2727 RVA: 0x00012F28 File Offset: 0x00011128
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700074E RID: 1870
		// (get) Token: 0x06000AA8 RID: 2728 RVA: 0x00012F4C File Offset: 0x0001114C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700074F RID: 1871
		// (get) Token: 0x06000AA9 RID: 2729 RVA: 0x00012F70 File Offset: 0x00011170
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000750 RID: 1872
		// (get) Token: 0x06000AAA RID: 2730 RVA: 0x00012F94 File Offset: 0x00011194
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06000AAB RID: 2731 RVA: 0x00012FB8 File Offset: 0x000111B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000752 RID: 1874
		// (get) Token: 0x06000AAC RID: 2732 RVA: 0x00012FDC File Offset: 0x000111DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
