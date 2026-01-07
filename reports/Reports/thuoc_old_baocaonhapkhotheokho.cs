using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000112 RID: 274
	public class thuoc_old_baocaonhapkhotheokho : ReportClass
	{
		// Token: 0x17000B14 RID: 2836
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x0001BBF0 File Offset: 0x00019DF0
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x0001BC07 File Offset: 0x00019E07
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaonhapkhotheokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B15 RID: 2837
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x0001BC0C File Offset: 0x00019E0C
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x0001BC1F File Offset: 0x00019E1F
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

		// Token: 0x17000B16 RID: 2838
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0001BC24 File Offset: 0x00019E24
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x0001BC3B File Offset: 0x00019E3B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaonhapkhotheokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x0001BC40 File Offset: 0x00019E40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06001066 RID: 4198 RVA: 0x0001BC64 File Offset: 0x00019E64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x0001BC88 File Offset: 0x00019E88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x06001068 RID: 4200 RVA: 0x0001BCAC File Offset: 0x00019EAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x06001069 RID: 4201 RVA: 0x0001BCD0 File Offset: 0x00019ED0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x0600106A RID: 4202 RVA: 0x0001BCF4 File Offset: 0x00019EF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x0600106B RID: 4203 RVA: 0x0001BD18 File Offset: 0x00019F18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x0600106C RID: 4204 RVA: 0x0001BD3C File Offset: 0x00019F3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x0600106D RID: 4205 RVA: 0x0001BD60 File Offset: 0x00019F60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x0600106E RID: 4206 RVA: 0x0001BD84 File Offset: 0x00019F84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x0600106F RID: 4207 RVA: 0x0001BDA8 File Offset: 0x00019FA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x06001070 RID: 4208 RVA: 0x0001BDCC File Offset: 0x00019FCC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x06001071 RID: 4209 RVA: 0x0001BDF0 File Offset: 0x00019FF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x0001BE14 File Offset: 0x0001A014
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x06001073 RID: 4211 RVA: 0x0001BE38 File Offset: 0x0001A038
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
