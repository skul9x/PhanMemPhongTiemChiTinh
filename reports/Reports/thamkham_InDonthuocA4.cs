using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A0 RID: 160
	public class thamkham_InDonthuocA4 : ReportClass
	{
		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x060009C3 RID: 2499 RVA: 0x000118D0 File Offset: 0x0000FAD0
		// (set) Token: 0x060009C4 RID: 2500 RVA: 0x000118E7 File Offset: 0x0000FAE7
		public override string ResourceName
		{
			get
			{
				return "thamkham_InDonthuocA4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x000118EC File Offset: 0x0000FAEC
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x000118FF File Offset: 0x0000FAFF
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

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00011904 File Offset: 0x0000FB04
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x0001191B File Offset: 0x0000FB1B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InDonthuocA4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00011920 File Offset: 0x0000FB20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x060009CA RID: 2506 RVA: 0x00011944 File Offset: 0x0000FB44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00011968 File Offset: 0x0000FB68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x060009CC RID: 2508 RVA: 0x0001198C File Offset: 0x0000FB8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x000119B0 File Offset: 0x0000FBB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x060009CE RID: 2510 RVA: 0x000119D4 File Offset: 0x0000FBD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x000119F8 File Offset: 0x0000FBF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x060009D0 RID: 2512 RVA: 0x00011A1C File Offset: 0x0000FC1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170006BD RID: 1725
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00011A40 File Offset: 0x0000FC40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170006BE RID: 1726
		// (get) Token: 0x060009D2 RID: 2514 RVA: 0x00011A64 File Offset: 0x0000FC64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170006BF RID: 1727
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00011A88 File Offset: 0x0000FC88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170006C0 RID: 1728
		// (get) Token: 0x060009D4 RID: 2516 RVA: 0x00011AAC File Offset: 0x0000FCAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170006C1 RID: 1729
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00011AD0 File Offset: 0x0000FCD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170006C2 RID: 1730
		// (get) Token: 0x060009D6 RID: 2518 RVA: 0x00011AF4 File Offset: 0x0000FCF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00011B18 File Offset: 0x0000FD18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x060009D8 RID: 2520 RVA: 0x00011B3C File Offset: 0x0000FD3C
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
