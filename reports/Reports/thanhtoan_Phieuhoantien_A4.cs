using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FC RID: 252
	public class thanhtoan_Phieuhoantien_A4 : ReportClass
	{
		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x00019CF4 File Offset: 0x00017EF4
		// (set) Token: 0x06000F1D RID: 3869 RVA: 0x00019D0B File Offset: 0x00017F0B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Phieuhoantien_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06000F1E RID: 3870 RVA: 0x00019D10 File Offset: 0x00017F10
		// (set) Token: 0x06000F1F RID: 3871 RVA: 0x00019D23 File Offset: 0x00017F23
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

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06000F20 RID: 3872 RVA: 0x00019D28 File Offset: 0x00017F28
		// (set) Token: 0x06000F21 RID: 3873 RVA: 0x00019D3F File Offset: 0x00017F3F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Phieuhoantien_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06000F22 RID: 3874 RVA: 0x00019D44 File Offset: 0x00017F44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06000F23 RID: 3875 RVA: 0x00019D68 File Offset: 0x00017F68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A44 RID: 2628
		// (get) Token: 0x06000F24 RID: 3876 RVA: 0x00019D8C File Offset: 0x00017F8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06000F25 RID: 3877 RVA: 0x00019DB0 File Offset: 0x00017FB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A46 RID: 2630
		// (get) Token: 0x06000F26 RID: 3878 RVA: 0x00019DD4 File Offset: 0x00017FD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06000F27 RID: 3879 RVA: 0x00019DF8 File Offset: 0x00017FF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06000F28 RID: 3880 RVA: 0x00019E1C File Offset: 0x0001801C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06000F29 RID: 3881 RVA: 0x00019E40 File Offset: 0x00018040
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x06000F2A RID: 3882 RVA: 0x00019E64 File Offset: 0x00018064
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x06000F2B RID: 3883 RVA: 0x00019E88 File Offset: 0x00018088
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A4C RID: 2636
		// (get) Token: 0x06000F2C RID: 3884 RVA: 0x00019EAC File Offset: 0x000180AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
