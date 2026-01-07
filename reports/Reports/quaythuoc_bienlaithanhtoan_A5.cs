using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000026 RID: 38
	public class quaythuoc_bienlaithanhtoan_A5 : ReportClass
	{
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600025A RID: 602 RVA: 0x00005D1C File Offset: 0x00003F1C
		// (set) Token: 0x0600025B RID: 603 RVA: 0x00005D33 File Offset: 0x00003F33
		public override string ResourceName
		{
			get
			{
				return "quaythuoc_bienlaithanhtoan_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600025C RID: 604 RVA: 0x00005D38 File Offset: 0x00003F38
		// (set) Token: 0x0600025D RID: 605 RVA: 0x00005D4B File Offset: 0x00003F4B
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

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600025E RID: 606 RVA: 0x00005D50 File Offset: 0x00003F50
		// (set) Token: 0x0600025F RID: 607 RVA: 0x00005D67 File Offset: 0x00003F67
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.quaythuoc_bienlaithanhtoan_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000260 RID: 608 RVA: 0x00005D6C File Offset: 0x00003F6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000261 RID: 609 RVA: 0x00005D90 File Offset: 0x00003F90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000262 RID: 610 RVA: 0x00005DB4 File Offset: 0x00003FB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000263 RID: 611 RVA: 0x00005DD8 File Offset: 0x00003FD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000264 RID: 612 RVA: 0x00005DFC File Offset: 0x00003FFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000265 RID: 613 RVA: 0x00005E20 File Offset: 0x00004020
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000266 RID: 614 RVA: 0x00005E44 File Offset: 0x00004044
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000267 RID: 615 RVA: 0x00005E68 File Offset: 0x00004068
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000268 RID: 616 RVA: 0x00005E8C File Offset: 0x0000408C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x06000269 RID: 617 RVA: 0x00005EB0 File Offset: 0x000040B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170001B2 RID: 434
		// (get) Token: 0x0600026A RID: 618 RVA: 0x00005ED4 File Offset: 0x000040D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170001B3 RID: 435
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00005EF8 File Offset: 0x000040F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170001B4 RID: 436
		// (get) Token: 0x0600026C RID: 620 RVA: 0x00005F1C File Offset: 0x0000411C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x0600026D RID: 621 RVA: 0x00005F40 File Offset: 0x00004140
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x0600026E RID: 622 RVA: 0x00005F64 File Offset: 0x00004164
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600026F RID: 623 RVA: 0x00005F88 File Offset: 0x00004188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x06000270 RID: 624 RVA: 0x00005FAC File Offset: 0x000041AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000271 RID: 625 RVA: 0x00005FD0 File Offset: 0x000041D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000272 RID: 626 RVA: 0x00005FF4 File Offset: 0x000041F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000273 RID: 627 RVA: 0x00006018 File Offset: 0x00004218
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tongtien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000274 RID: 628 RVA: 0x0000603C File Offset: 0x0000423C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
