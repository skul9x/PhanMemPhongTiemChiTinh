using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008E RID: 142
	public class crpt_PHIEUNHAPKHO_TAMPHUC : ReportClass
	{
		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x060008ED RID: 2285 RVA: 0x00010688 File Offset: 0x0000E888
		// (set) Token: 0x060008EE RID: 2286 RVA: 0x0001069F File Offset: 0x0000E89F
		public override string ResourceName
		{
			get
			{
				return "crpt_PHIEUNHAPKHO_TAMPHUC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x060008EF RID: 2287 RVA: 0x000106A4 File Offset: 0x0000E8A4
		// (set) Token: 0x060008F0 RID: 2288 RVA: 0x000106B7 File Offset: 0x0000E8B7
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

		// Token: 0x17000638 RID: 1592
		// (get) Token: 0x060008F1 RID: 2289 RVA: 0x000106BC File Offset: 0x0000E8BC
		// (set) Token: 0x060008F2 RID: 2290 RVA: 0x000106D3 File Offset: 0x0000E8D3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.crpt_PHIEUNHAPKHO_TAMPHUC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000639 RID: 1593
		// (get) Token: 0x060008F3 RID: 2291 RVA: 0x000106D8 File Offset: 0x0000E8D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700063A RID: 1594
		// (get) Token: 0x060008F4 RID: 2292 RVA: 0x000106FC File Offset: 0x0000E8FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700063B RID: 1595
		// (get) Token: 0x060008F5 RID: 2293 RVA: 0x00010720 File Offset: 0x0000E920
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700063C RID: 1596
		// (get) Token: 0x060008F6 RID: 2294 RVA: 0x00010744 File Offset: 0x0000E944
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700063D RID: 1597
		// (get) Token: 0x060008F7 RID: 2295 RVA: 0x00010768 File Offset: 0x0000E968
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700063E RID: 1598
		// (get) Token: 0x060008F8 RID: 2296 RVA: 0x0001078C File Offset: 0x0000E98C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700063F RID: 1599
		// (get) Token: 0x060008F9 RID: 2297 RVA: 0x000107B0 File Offset: 0x0000E9B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000640 RID: 1600
		// (get) Token: 0x060008FA RID: 2298 RVA: 0x000107D4 File Offset: 0x0000E9D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000641 RID: 1601
		// (get) Token: 0x060008FB RID: 2299 RVA: 0x000107F8 File Offset: 0x0000E9F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000642 RID: 1602
		// (get) Token: 0x060008FC RID: 2300 RVA: 0x0001081C File Offset: 0x0000EA1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000643 RID: 1603
		// (get) Token: 0x060008FD RID: 2301 RVA: 0x00010840 File Offset: 0x0000EA40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
