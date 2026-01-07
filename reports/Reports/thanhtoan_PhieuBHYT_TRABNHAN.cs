using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000EC RID: 236
	public class thanhtoan_PhieuBHYT_TRABNHAN : ReportClass
	{
		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x000184DC File Offset: 0x000166DC
		// (set) Token: 0x06000E27 RID: 3623 RVA: 0x000184F3 File Offset: 0x000166F3
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_TRABNHAN.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06000E28 RID: 3624 RVA: 0x000184F8 File Offset: 0x000166F8
		// (set) Token: 0x06000E29 RID: 3625 RVA: 0x0001850B File Offset: 0x0001670B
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

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x06000E2A RID: 3626 RVA: 0x00018510 File Offset: 0x00016710
		// (set) Token: 0x06000E2B RID: 3627 RVA: 0x00018527 File Offset: 0x00016727
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_TRABNHAN.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x06000E2C RID: 3628 RVA: 0x0001852C File Offset: 0x0001672C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x06000E2D RID: 3629 RVA: 0x00018550 File Offset: 0x00016750
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06000E2E RID: 3630 RVA: 0x00018574 File Offset: 0x00016774
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06000E2F RID: 3631 RVA: 0x00018598 File Offset: 0x00016798
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x000185BC File Offset: 0x000167BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06000E31 RID: 3633 RVA: 0x000185E0 File Offset: 0x000167E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x00018604 File Offset: 0x00016804
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06000E33 RID: 3635 RVA: 0x00018628 File Offset: 0x00016828
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06000E34 RID: 3636 RVA: 0x0001864C File Offset: 0x0001684C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06000E35 RID: 3637 RVA: 0x00018670 File Offset: 0x00016870
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06000E36 RID: 3638 RVA: 0x00018694 File Offset: 0x00016894
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06000E37 RID: 3639 RVA: 0x000186B8 File Offset: 0x000168B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06000E38 RID: 3640 RVA: 0x000186DC File Offset: 0x000168DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170009A9 RID: 2473
		// (get) Token: 0x06000E39 RID: 3641 RVA: 0x00018700 File Offset: 0x00016900
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170009AA RID: 2474
		// (get) Token: 0x06000E3A RID: 3642 RVA: 0x00018724 File Offset: 0x00016924
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tong_IsPayment
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
