using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000EE RID: 238
	public class thanhtoan_PhieuBHYT_TRABNHAN_KD : ReportClass
	{
		// Token: 0x170009AE RID: 2478
		// (get) Token: 0x06000E45 RID: 3653 RVA: 0x000187E8 File Offset: 0x000169E8
		// (set) Token: 0x06000E46 RID: 3654 RVA: 0x000187FF File Offset: 0x000169FF
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_TRABNHAN_KD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009AF RID: 2479
		// (get) Token: 0x06000E47 RID: 3655 RVA: 0x00018804 File Offset: 0x00016A04
		// (set) Token: 0x06000E48 RID: 3656 RVA: 0x00018817 File Offset: 0x00016A17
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

		// Token: 0x170009B0 RID: 2480
		// (get) Token: 0x06000E49 RID: 3657 RVA: 0x0001881C File Offset: 0x00016A1C
		// (set) Token: 0x06000E4A RID: 3658 RVA: 0x00018833 File Offset: 0x00016A33
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_TRABNHAN_KD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009B1 RID: 2481
		// (get) Token: 0x06000E4B RID: 3659 RVA: 0x00018838 File Offset: 0x00016A38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170009B2 RID: 2482
		// (get) Token: 0x06000E4C RID: 3660 RVA: 0x0001885C File Offset: 0x00016A5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170009B3 RID: 2483
		// (get) Token: 0x06000E4D RID: 3661 RVA: 0x00018880 File Offset: 0x00016A80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170009B4 RID: 2484
		// (get) Token: 0x06000E4E RID: 3662 RVA: 0x000188A4 File Offset: 0x00016AA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170009B5 RID: 2485
		// (get) Token: 0x06000E4F RID: 3663 RVA: 0x000188C8 File Offset: 0x00016AC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170009B6 RID: 2486
		// (get) Token: 0x06000E50 RID: 3664 RVA: 0x000188EC File Offset: 0x00016AEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170009B7 RID: 2487
		// (get) Token: 0x06000E51 RID: 3665 RVA: 0x00018910 File Offset: 0x00016B10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170009B8 RID: 2488
		// (get) Token: 0x06000E52 RID: 3666 RVA: 0x00018934 File Offset: 0x00016B34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170009B9 RID: 2489
		// (get) Token: 0x06000E53 RID: 3667 RVA: 0x00018958 File Offset: 0x00016B58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170009BA RID: 2490
		// (get) Token: 0x06000E54 RID: 3668 RVA: 0x0001897C File Offset: 0x00016B7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170009BB RID: 2491
		// (get) Token: 0x06000E55 RID: 3669 RVA: 0x000189A0 File Offset: 0x00016BA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170009BC RID: 2492
		// (get) Token: 0x06000E56 RID: 3670 RVA: 0x000189C4 File Offset: 0x00016BC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x06000E57 RID: 3671 RVA: 0x000189E8 File Offset: 0x00016BE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_Thanhtien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170009BE RID: 2494
		// (get) Token: 0x06000E58 RID: 3672 RVA: 0x00018A0C File Offset: 0x00016C0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BH
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170009BF RID: 2495
		// (get) Token: 0x06000E59 RID: 3673 RVA: 0x00018A30 File Offset: 0x00016C30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170009C0 RID: 2496
		// (get) Token: 0x06000E5A RID: 3674 RVA: 0x00018A54 File Offset: 0x00016C54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_Khac
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170009C1 RID: 2497
		// (get) Token: 0x06000E5B RID: 3675 RVA: 0x00018A78 File Offset: 0x00016C78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170009C2 RID: 2498
		// (get) Token: 0x06000E5C RID: 3676 RVA: 0x00018A9C File Offset: 0x00016C9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170009C3 RID: 2499
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00018AC0 File Offset: 0x00016CC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
