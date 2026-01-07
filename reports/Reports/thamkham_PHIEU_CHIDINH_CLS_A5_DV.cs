using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C8 RID: 200
	public class thamkham_PHIEU_CHIDINH_CLS_A5_DV : ReportClass
	{
		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x06000BF4 RID: 3060 RVA: 0x00014D74 File Offset: 0x00012F74
		// (set) Token: 0x06000BF5 RID: 3061 RVA: 0x00014D8B File Offset: 0x00012F8B
		public override string ResourceName
		{
			get
			{
				return "thamkham_PHIEU_CHIDINH_CLS_A5_DV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x06000BF6 RID: 3062 RVA: 0x00014D90 File Offset: 0x00012F90
		// (set) Token: 0x06000BF7 RID: 3063 RVA: 0x00014DA3 File Offset: 0x00012FA3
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

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06000BF8 RID: 3064 RVA: 0x00014DA8 File Offset: 0x00012FA8
		// (set) Token: 0x06000BF9 RID: 3065 RVA: 0x00014DBF File Offset: 0x00012FBF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_PHIEU_CHIDINH_CLS_A5_DV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06000BFA RID: 3066 RVA: 0x00014DC4 File Offset: 0x00012FC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06000BFB RID: 3067 RVA: 0x00014DE8 File Offset: 0x00012FE8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06000BFC RID: 3068 RVA: 0x00014E0C File Offset: 0x0001300C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x06000BFD RID: 3069 RVA: 0x00014E30 File Offset: 0x00013030
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x06000BFE RID: 3070 RVA: 0x00014E54 File Offset: 0x00013054
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x06000BFF RID: 3071 RVA: 0x00014E78 File Offset: 0x00013078
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06000C00 RID: 3072 RVA: 0x00014E9C File Offset: 0x0001309C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06000C01 RID: 3073 RVA: 0x00014EC0 File Offset: 0x000130C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06000C02 RID: 3074 RVA: 0x00014EE4 File Offset: 0x000130E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06000C03 RID: 3075 RVA: 0x00014F08 File Offset: 0x00013108
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06000C04 RID: 3076 RVA: 0x00014F2C File Offset: 0x0001312C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06000C05 RID: 3077 RVA: 0x00014F50 File Offset: 0x00013150
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x06000C06 RID: 3078 RVA: 0x00014F74 File Offset: 0x00013174
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x06000C07 RID: 3079 RVA: 0x00014F98 File Offset: 0x00013198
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
