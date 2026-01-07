using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B8 RID: 184
	public class thamkham_InPhieutomtatdieutringoaitru_A5 : ReportClass
	{
		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06000B22 RID: 2850 RVA: 0x00013A6C File Offset: 0x00011C6C
		// (set) Token: 0x06000B23 RID: 2851 RVA: 0x00013A83 File Offset: 0x00011C83
		public override string ResourceName
		{
			get
			{
				return "thamkham_InPhieutomtatdieutringoaitru_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00013A88 File Offset: 0x00011C88
		// (set) Token: 0x06000B25 RID: 2853 RVA: 0x00013A9B File Offset: 0x00011C9B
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

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06000B26 RID: 2854 RVA: 0x00013AA0 File Offset: 0x00011CA0
		// (set) Token: 0x06000B27 RID: 2855 RVA: 0x00013AB7 File Offset: 0x00011CB7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InPhieutomtatdieutringoaitru_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06000B28 RID: 2856 RVA: 0x00013ABC File Offset: 0x00011CBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x06000B29 RID: 2857 RVA: 0x00013AE0 File Offset: 0x00011CE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x06000B2A RID: 2858 RVA: 0x00013B04 File Offset: 0x00011D04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x06000B2B RID: 2859 RVA: 0x00013B28 File Offset: 0x00011D28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x06000B2C RID: 2860 RVA: 0x00013B4C File Offset: 0x00011D4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section ReportFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06000B2D RID: 2861 RVA: 0x00013B70 File Offset: 0x00011D70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06000B2E RID: 2862 RVA: 0x00013B94 File Offset: 0x00011D94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06000B2F RID: 2863 RVA: 0x00013BB8 File Offset: 0x00011DB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x06000B30 RID: 2864 RVA: 0x00013BDC File Offset: 0x00011DDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NGAY_KEDON
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06000B31 RID: 2865 RVA: 0x00013C00 File Offset: 0x00011E00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}
	}
}
