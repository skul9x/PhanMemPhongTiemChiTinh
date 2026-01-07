using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005A RID: 90
	public class thuoc_phieunhapkho_mau1 : ReportClass
	{
		// Token: 0x170003DF RID: 991
		// (get) Token: 0x06000598 RID: 1432 RVA: 0x0000AFB4 File Offset: 0x000091B4
		// (set) Token: 0x06000599 RID: 1433 RVA: 0x0000AFCB File Offset: 0x000091CB
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieunhapkho_mau1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x0600059A RID: 1434 RVA: 0x0000AFD0 File Offset: 0x000091D0
		// (set) Token: 0x0600059B RID: 1435 RVA: 0x0000AFE3 File Offset: 0x000091E3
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

		// Token: 0x170003E1 RID: 993
		// (get) Token: 0x0600059C RID: 1436 RVA: 0x0000AFE8 File Offset: 0x000091E8
		// (set) Token: 0x0600059D RID: 1437 RVA: 0x0000AFFF File Offset: 0x000091FF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieunhapkho_mau1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003E2 RID: 994
		// (get) Token: 0x0600059E RID: 1438 RVA: 0x0000B004 File Offset: 0x00009204
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170003E3 RID: 995
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0000B028 File Offset: 0x00009228
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170003E4 RID: 996
		// (get) Token: 0x060005A0 RID: 1440 RVA: 0x0000B04C File Offset: 0x0000924C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170003E5 RID: 997
		// (get) Token: 0x060005A1 RID: 1441 RVA: 0x0000B070 File Offset: 0x00009270
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170003E6 RID: 998
		// (get) Token: 0x060005A2 RID: 1442 RVA: 0x0000B094 File Offset: 0x00009294
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170003E7 RID: 999
		// (get) Token: 0x060005A3 RID: 1443 RVA: 0x0000B0B8 File Offset: 0x000092B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170003E8 RID: 1000
		// (get) Token: 0x060005A4 RID: 1444 RVA: 0x0000B0DC File Offset: 0x000092DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170003E9 RID: 1001
		// (get) Token: 0x060005A5 RID: 1445 RVA: 0x0000B100 File Offset: 0x00009300
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170003EA RID: 1002
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0000B124 File Offset: 0x00009324
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x0000B148 File Offset: 0x00009348
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170003EC RID: 1004
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0000B16C File Offset: 0x0000936C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170003ED RID: 1005
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x0000B190 File Offset: 0x00009390
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
