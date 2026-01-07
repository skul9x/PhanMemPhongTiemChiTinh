using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000020 RID: 32
	public class quaythuoc_InDonthuocA4 : ReportClass
	{
		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060001F4 RID: 500 RVA: 0x000052B4 File Offset: 0x000034B4
		// (set) Token: 0x060001F5 RID: 501 RVA: 0x000052CB File Offset: 0x000034CB
		public override string ResourceName
		{
			get
			{
				return "quaythuoc_InDonthuocA4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x000052D0 File Offset: 0x000034D0
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x000052E3 File Offset: 0x000034E3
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

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x000052E8 File Offset: 0x000034E8
		// (set) Token: 0x060001F9 RID: 505 RVA: 0x000052FF File Offset: 0x000034FF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.quaythuoc_InDonthuocA4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00005304 File Offset: 0x00003504
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00005328 File Offset: 0x00003528
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060001FC RID: 508 RVA: 0x0000534C File Offset: 0x0000354C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00005370 File Offset: 0x00003570
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x060001FE RID: 510 RVA: 0x00005394 File Offset: 0x00003594
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x060001FF RID: 511 RVA: 0x000053B8 File Offset: 0x000035B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000200 RID: 512 RVA: 0x000053DC File Offset: 0x000035DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000201 RID: 513 RVA: 0x00005400 File Offset: 0x00003600
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00005424 File Offset: 0x00003624
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00005448 File Offset: 0x00003648
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000546C File Offset: 0x0000366C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00005490 File Offset: 0x00003690
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000206 RID: 518 RVA: 0x000054B4 File Offset: 0x000036B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000207 RID: 519 RVA: 0x000054D8 File Offset: 0x000036D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000208 RID: 520 RVA: 0x000054FC File Offset: 0x000036FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000209 RID: 521 RVA: 0x00005520 File Offset: 0x00003720
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
