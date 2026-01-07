using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C0 RID: 192
	public class thamkham_InphieuXQ_A5 : ReportClass
	{
		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06000B8A RID: 2954 RVA: 0x000143CC File Offset: 0x000125CC
		// (set) Token: 0x06000B8B RID: 2955 RVA: 0x000143E3 File Offset: 0x000125E3
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuXQ_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06000B8C RID: 2956 RVA: 0x000143E8 File Offset: 0x000125E8
		// (set) Token: 0x06000B8D RID: 2957 RVA: 0x000143FB File Offset: 0x000125FB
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

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00014400 File Offset: 0x00012600
		// (set) Token: 0x06000B8F RID: 2959 RVA: 0x00014417 File Offset: 0x00012617
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuXQ_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06000B90 RID: 2960 RVA: 0x0001441C File Offset: 0x0001261C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x06000B91 RID: 2961 RVA: 0x00014440 File Offset: 0x00012640
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00014464 File Offset: 0x00012664
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00014488 File Offset: 0x00012688
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section DetailSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06000B94 RID: 2964 RVA: 0x000144AC File Offset: 0x000126AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06000B95 RID: 2965 RVA: 0x000144D0 File Offset: 0x000126D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06000B96 RID: 2966 RVA: 0x000144F4 File Offset: 0x000126F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00014518 File Offset: 0x00012718
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06000B98 RID: 2968 RVA: 0x0001453C File Offset: 0x0001273C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
