using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004E RID: 78
	public class thuoc_baocao_huythuoc : ReportClass
	{
		// Token: 0x17000364 RID: 868
		// (get) Token: 0x060004E1 RID: 1249 RVA: 0x00009DD8 File Offset: 0x00007FD8
		// (set) Token: 0x060004E2 RID: 1250 RVA: 0x00009DEF File Offset: 0x00007FEF
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_huythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00009DF4 File Offset: 0x00007FF4
		// (set) Token: 0x060004E4 RID: 1252 RVA: 0x00009E07 File Offset: 0x00008007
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

		// Token: 0x17000366 RID: 870
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x00009E0C File Offset: 0x0000800C
		// (set) Token: 0x060004E6 RID: 1254 RVA: 0x00009E23 File Offset: 0x00008023
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_huythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000367 RID: 871
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x00009E28 File Offset: 0x00008028
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000368 RID: 872
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00009E4C File Offset: 0x0000804C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000369 RID: 873
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x00009E70 File Offset: 0x00008070
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700036A RID: 874
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x00009E94 File Offset: 0x00008094
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700036B RID: 875
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00009EB8 File Offset: 0x000080B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700036C RID: 876
		// (get) Token: 0x060004EC RID: 1260 RVA: 0x00009EDC File Offset: 0x000080DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700036D RID: 877
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00009F00 File Offset: 0x00008100
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00009F24 File Offset: 0x00008124
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x00009F48 File Offset: 0x00008148
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000370 RID: 880
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x00009F6C File Offset: 0x0000816C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000371 RID: 881
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00009F90 File Offset: 0x00008190
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000372 RID: 882
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x00009FB4 File Offset: 0x000081B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000373 RID: 883
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00009FD8 File Offset: 0x000081D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
