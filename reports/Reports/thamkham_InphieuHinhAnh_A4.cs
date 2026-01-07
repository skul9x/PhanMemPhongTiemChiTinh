using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002E RID: 46
	public class thamkham_InphieuHinhAnh_A4 : ReportClass
	{
		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060002DD RID: 733 RVA: 0x00006A48 File Offset: 0x00004C48
		// (set) Token: 0x060002DE RID: 734 RVA: 0x00006A5F File Offset: 0x00004C5F
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuHinhAnh_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060002DF RID: 735 RVA: 0x00006A64 File Offset: 0x00004C64
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x00006A77 File Offset: 0x00004C77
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

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00006A7C File Offset: 0x00004C7C
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x00006A93 File Offset: 0x00004C93
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuHinhAnh_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00006A98 File Offset: 0x00004C98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00006ABC File Offset: 0x00004CBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00006AE0 File Offset: 0x00004CE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00006B04 File Offset: 0x00004D04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00006B28 File Offset: 0x00004D28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x00006B4C File Offset: 0x00004D4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00006B70 File Offset: 0x00004D70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x060002EA RID: 746 RVA: 0x00006B94 File Offset: 0x00004D94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00006BB8 File Offset: 0x00004DB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00006BDC File Offset: 0x00004DDC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x060002ED RID: 749 RVA: 0x00006C00 File Offset: 0x00004E00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x060002EE RID: 750 RVA: 0x00006C24 File Offset: 0x00004E24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700020F RID: 527
		// (get) Token: 0x060002EF RID: 751 RVA: 0x00006C48 File Offset: 0x00004E48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_coHA
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x00006C6C File Offset: 0x00004E6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x00006C90 File Offset: 0x00004E90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x00006CB4 File Offset: 0x00004EB4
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
