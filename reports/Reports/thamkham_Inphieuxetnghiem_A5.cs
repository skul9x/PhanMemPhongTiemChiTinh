using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000BC RID: 188
	public class thamkham_Inphieuxetnghiem_A5 : ReportClass
	{
		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00013F1C File Offset: 0x0001211C
		// (set) Token: 0x06000B57 RID: 2903 RVA: 0x00013F33 File Offset: 0x00012133
		public override string ResourceName
		{
			get
			{
				return "thamkham_Inphieuxetnghiem_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00013F38 File Offset: 0x00012138
		// (set) Token: 0x06000B59 RID: 2905 RVA: 0x00013F4B File Offset: 0x0001214B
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

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06000B5A RID: 2906 RVA: 0x00013F50 File Offset: 0x00012150
		// (set) Token: 0x06000B5B RID: 2907 RVA: 0x00013F67 File Offset: 0x00012167
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_Inphieuxetnghiem_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06000B5C RID: 2908 RVA: 0x00013F6C File Offset: 0x0001216C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00013F90 File Offset: 0x00012190
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06000B5E RID: 2910 RVA: 0x00013FB4 File Offset: 0x000121B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x00013FD8 File Offset: 0x000121D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x06000B60 RID: 2912 RVA: 0x00013FFC File Offset: 0x000121FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00014020 File Offset: 0x00012220
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06000B62 RID: 2914 RVA: 0x00014044 File Offset: 0x00012244
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00014068 File Offset: 0x00012268
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007C4 RID: 1988
		// (get) Token: 0x06000B64 RID: 2916 RVA: 0x0001408C File Offset: 0x0001228C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007C5 RID: 1989
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x000140B0 File Offset: 0x000122B0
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
