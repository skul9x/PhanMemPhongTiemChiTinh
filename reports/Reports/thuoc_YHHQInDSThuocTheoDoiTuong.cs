using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015A RID: 346
	public class thuoc_YHHQInDSThuocTheoDoiTuong : ReportClass
	{
		// Token: 0x17000DE5 RID: 3557
		// (get) Token: 0x06001498 RID: 5272 RVA: 0x000224B4 File Offset: 0x000206B4
		// (set) Token: 0x06001499 RID: 5273 RVA: 0x000224CB File Offset: 0x000206CB
		public override string ResourceName
		{
			get
			{
				return "thuoc_YHHQInDSThuocTheoDoiTuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DE6 RID: 3558
		// (get) Token: 0x0600149A RID: 5274 RVA: 0x000224D0 File Offset: 0x000206D0
		// (set) Token: 0x0600149B RID: 5275 RVA: 0x000224E3 File Offset: 0x000206E3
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

		// Token: 0x17000DE7 RID: 3559
		// (get) Token: 0x0600149C RID: 5276 RVA: 0x000224E8 File Offset: 0x000206E8
		// (set) Token: 0x0600149D RID: 5277 RVA: 0x000224FF File Offset: 0x000206FF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_YHHQInDSThuocTheoDoiTuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DE8 RID: 3560
		// (get) Token: 0x0600149E RID: 5278 RVA: 0x00022504 File Offset: 0x00020704
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DE9 RID: 3561
		// (get) Token: 0x0600149F RID: 5279 RVA: 0x00022528 File Offset: 0x00020728
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DEA RID: 3562
		// (get) Token: 0x060014A0 RID: 5280 RVA: 0x0002254C File Offset: 0x0002074C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DEB RID: 3563
		// (get) Token: 0x060014A1 RID: 5281 RVA: 0x00022570 File Offset: 0x00020770
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DEC RID: 3564
		// (get) Token: 0x060014A2 RID: 5282 RVA: 0x00022594 File Offset: 0x00020794
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000DED RID: 3565
		// (get) Token: 0x060014A3 RID: 5283 RVA: 0x000225B8 File Offset: 0x000207B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000DEE RID: 3566
		// (get) Token: 0x060014A4 RID: 5284 RVA: 0x000225DC File Offset: 0x000207DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000DEF RID: 3567
		// (get) Token: 0x060014A5 RID: 5285 RVA: 0x00022600 File Offset: 0x00020800
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000DF0 RID: 3568
		// (get) Token: 0x060014A6 RID: 5286 RVA: 0x00022624 File Offset: 0x00020824
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000DF1 RID: 3569
		// (get) Token: 0x060014A7 RID: 5287 RVA: 0x00022648 File Offset: 0x00020848
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
