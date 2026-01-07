using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FE RID: 254
	public class thanhtoan_Phieuhoantien_A5 : ReportClass
	{
		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06000F37 RID: 3895 RVA: 0x00019F70 File Offset: 0x00018170
		// (set) Token: 0x06000F38 RID: 3896 RVA: 0x00019F87 File Offset: 0x00018187
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Phieuhoantien_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A51 RID: 2641
		// (get) Token: 0x06000F39 RID: 3897 RVA: 0x00019F8C File Offset: 0x0001818C
		// (set) Token: 0x06000F3A RID: 3898 RVA: 0x00019F9F File Offset: 0x0001819F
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

		// Token: 0x17000A52 RID: 2642
		// (get) Token: 0x06000F3B RID: 3899 RVA: 0x00019FA4 File Offset: 0x000181A4
		// (set) Token: 0x06000F3C RID: 3900 RVA: 0x00019FBB File Offset: 0x000181BB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Phieuhoantien_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06000F3D RID: 3901 RVA: 0x00019FC0 File Offset: 0x000181C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x00019FE4 File Offset: 0x000181E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06000F3F RID: 3903 RVA: 0x0001A008 File Offset: 0x00018208
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0001A02C File Offset: 0x0001822C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06000F41 RID: 3905 RVA: 0x0001A050 File Offset: 0x00018250
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A58 RID: 2648
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x0001A074 File Offset: 0x00018274
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A59 RID: 2649
		// (get) Token: 0x06000F43 RID: 3907 RVA: 0x0001A098 File Offset: 0x00018298
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A5A RID: 2650
		// (get) Token: 0x06000F44 RID: 3908 RVA: 0x0001A0BC File Offset: 0x000182BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A5B RID: 2651
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0001A0E0 File Offset: 0x000182E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A5C RID: 2652
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x0001A104 File Offset: 0x00018304
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A5D RID: 2653
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0001A128 File Offset: 0x00018328
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
