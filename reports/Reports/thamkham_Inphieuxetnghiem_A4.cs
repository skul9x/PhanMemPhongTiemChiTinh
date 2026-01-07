using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BA RID: 186
	public class thamkham_Inphieuxetnghiem_A4 : ReportClass
	{
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06000B3C RID: 2876 RVA: 0x00013CC4 File Offset: 0x00011EC4
		// (set) Token: 0x06000B3D RID: 2877 RVA: 0x00013CDB File Offset: 0x00011EDB
		public override string ResourceName
		{
			get
			{
				return "thamkham_Inphieuxetnghiem_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06000B3E RID: 2878 RVA: 0x00013CE0 File Offset: 0x00011EE0
		// (set) Token: 0x06000B3F RID: 2879 RVA: 0x00013CF3 File Offset: 0x00011EF3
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

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06000B40 RID: 2880 RVA: 0x00013CF8 File Offset: 0x00011EF8
		// (set) Token: 0x06000B41 RID: 2881 RVA: 0x00013D0F File Offset: 0x00011F0F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_Inphieuxetnghiem_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00013D14 File Offset: 0x00011F14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00013D38 File Offset: 0x00011F38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06000B44 RID: 2884 RVA: 0x00013D5C File Offset: 0x00011F5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00013D80 File Offset: 0x00011F80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06000B46 RID: 2886 RVA: 0x00013DA4 File Offset: 0x00011FA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x00013DC8 File Offset: 0x00011FC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06000B48 RID: 2888 RVA: 0x00013DEC File Offset: 0x00011FEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x00013E10 File Offset: 0x00012010
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x06000B4A RID: 2890 RVA: 0x00013E34 File Offset: 0x00012034
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x00013E58 File Offset: 0x00012058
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
