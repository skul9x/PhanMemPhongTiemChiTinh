using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001E RID: 30
	public class thamkham_InphieuXQUANG_A4 : ReportClass
	{
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x00004F84 File Offset: 0x00003184
		// (set) Token: 0x060001D5 RID: 469 RVA: 0x00004F9B File Offset: 0x0000319B
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuXQUANG_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x00004FA0 File Offset: 0x000031A0
		// (set) Token: 0x060001D7 RID: 471 RVA: 0x00004FB3 File Offset: 0x000031B3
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

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x00004FB8 File Offset: 0x000031B8
		// (set) Token: 0x060001D9 RID: 473 RVA: 0x00004FCF File Offset: 0x000031CF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuXQUANG_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060001DA RID: 474 RVA: 0x00004FD4 File Offset: 0x000031D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x060001DB RID: 475 RVA: 0x00004FF8 File Offset: 0x000031F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section PageHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000501C File Offset: 0x0000321C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00005040 File Offset: 0x00003240
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060001DE RID: 478 RVA: 0x00005064 File Offset: 0x00003264
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060001DF RID: 479 RVA: 0x00005088 File Offset: 0x00003288
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000050AC File Offset: 0x000032AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000050D0 File Offset: 0x000032D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000050F4 File Offset: 0x000032F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x00005118 File Offset: 0x00003318
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x0000513C File Offset: 0x0000333C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x00005160 File Offset: 0x00003360
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x00005184 File Offset: 0x00003384
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CothongtinBN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000051A8 File Offset: 0x000033A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x000051CC File Offset: 0x000033CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x000051F0 File Offset: 0x000033F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ketqua
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
