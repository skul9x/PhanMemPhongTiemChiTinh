using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BE RID: 190
	public class thamkham_InphieuXQ_A4 : ReportClass
	{
		// Token: 0x170007C9 RID: 1993
		// (get) Token: 0x06000B70 RID: 2928 RVA: 0x00014174 File Offset: 0x00012374
		// (set) Token: 0x06000B71 RID: 2929 RVA: 0x0001418B File Offset: 0x0001238B
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuXQ_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x06000B72 RID: 2930 RVA: 0x00014190 File Offset: 0x00012390
		// (set) Token: 0x06000B73 RID: 2931 RVA: 0x000141A3 File Offset: 0x000123A3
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

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06000B74 RID: 2932 RVA: 0x000141A8 File Offset: 0x000123A8
		// (set) Token: 0x06000B75 RID: 2933 RVA: 0x000141BF File Offset: 0x000123BF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuXQ_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06000B76 RID: 2934 RVA: 0x000141C4 File Offset: 0x000123C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06000B77 RID: 2935 RVA: 0x000141E8 File Offset: 0x000123E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06000B78 RID: 2936 RVA: 0x0001420C File Offset: 0x0001240C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06000B79 RID: 2937 RVA: 0x00014230 File Offset: 0x00012430
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06000B7A RID: 2938 RVA: 0x00014254 File Offset: 0x00012454
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06000B7B RID: 2939 RVA: 0x00014278 File Offset: 0x00012478
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0001429C File Offset: 0x0001249C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section PageFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06000B7D RID: 2941 RVA: 0x000142C0 File Offset: 0x000124C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06000B7E RID: 2942 RVA: 0x000142E4 File Offset: 0x000124E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x06000B7F RID: 2943 RVA: 0x00014308 File Offset: 0x00012508
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
