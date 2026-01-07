using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A2 RID: 162
	public class thamkham_InDonthuocA5 : ReportClass
	{
		// Token: 0x170006C8 RID: 1736
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00011C00 File Offset: 0x0000FE00
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x00011C17 File Offset: 0x0000FE17
		public override string ResourceName
		{
			get
			{
				return "thamkham_InDonthuocA5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006C9 RID: 1737
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00011C1C File Offset: 0x0000FE1C
		// (set) Token: 0x060009E6 RID: 2534 RVA: 0x00011C2F File Offset: 0x0000FE2F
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

		// Token: 0x170006CA RID: 1738
		// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00011C34 File Offset: 0x0000FE34
		// (set) Token: 0x060009E8 RID: 2536 RVA: 0x00011C4B File Offset: 0x0000FE4B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InDonthuocA5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006CB RID: 1739
		// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00011C50 File Offset: 0x0000FE50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006CC RID: 1740
		// (get) Token: 0x060009EA RID: 2538 RVA: 0x00011C74 File Offset: 0x0000FE74
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006CD RID: 1741
		// (get) Token: 0x060009EB RID: 2539 RVA: 0x00011C98 File Offset: 0x0000FE98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x060009EC RID: 2540 RVA: 0x00011CBC File Offset: 0x0000FEBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x060009ED RID: 2541 RVA: 0x00011CE0 File Offset: 0x0000FEE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x060009EE RID: 2542 RVA: 0x00011D04 File Offset: 0x0000FF04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x060009EF RID: 2543 RVA: 0x00011D28 File Offset: 0x0000FF28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x060009F0 RID: 2544 RVA: 0x00011D4C File Offset: 0x0000FF4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00011D70 File Offset: 0x0000FF70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x060009F2 RID: 2546 RVA: 0x00011D94 File Offset: 0x0000FF94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x060009F3 RID: 2547 RVA: 0x00011DB8 File Offset: 0x0000FFB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x060009F4 RID: 2548 RVA: 0x00011DDC File Offset: 0x0000FFDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00011E00 File Offset: 0x00010000
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060009F6 RID: 2550 RVA: 0x00011E24 File Offset: 0x00010024
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060009F7 RID: 2551 RVA: 0x00011E48 File Offset: 0x00010048
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00011E6C File Offset: 0x0001006C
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
