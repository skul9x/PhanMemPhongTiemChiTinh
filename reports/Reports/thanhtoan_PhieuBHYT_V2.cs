using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F4 RID: 244
	public class thanhtoan_PhieuBHYT_V2 : ReportClass
	{
		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06000EA6 RID: 3750 RVA: 0x0001919C File Offset: 0x0001739C
		// (set) Token: 0x06000EA7 RID: 3751 RVA: 0x000191B3 File Offset: 0x000173B3
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_V2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06000EA8 RID: 3752 RVA: 0x000191B8 File Offset: 0x000173B8
		// (set) Token: 0x06000EA9 RID: 3753 RVA: 0x000191CB File Offset: 0x000173CB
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

		// Token: 0x170009F3 RID: 2547
		// (get) Token: 0x06000EAA RID: 3754 RVA: 0x000191D0 File Offset: 0x000173D0
		// (set) Token: 0x06000EAB RID: 3755 RVA: 0x000191E7 File Offset: 0x000173E7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_V2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009F4 RID: 2548
		// (get) Token: 0x06000EAC RID: 3756 RVA: 0x000191EC File Offset: 0x000173EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06000EAD RID: 3757 RVA: 0x00019210 File Offset: 0x00017410
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06000EAE RID: 3758 RVA: 0x00019234 File Offset: 0x00017434
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170009F7 RID: 2551
		// (get) Token: 0x06000EAF RID: 3759 RVA: 0x00019258 File Offset: 0x00017458
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170009F8 RID: 2552
		// (get) Token: 0x06000EB0 RID: 3760 RVA: 0x0001927C File Offset: 0x0001747C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170009F9 RID: 2553
		// (get) Token: 0x06000EB1 RID: 3761 RVA: 0x000192A0 File Offset: 0x000174A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x06000EB2 RID: 3762 RVA: 0x000192C4 File Offset: 0x000174C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170009FB RID: 2555
		// (get) Token: 0x06000EB3 RID: 3763 RVA: 0x000192E8 File Offset: 0x000174E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x06000EB4 RID: 3764 RVA: 0x0001930C File Offset: 0x0001750C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x06000EB5 RID: 3765 RVA: 0x00019330 File Offset: 0x00017530
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06000EB6 RID: 3766 RVA: 0x00019354 File Offset: 0x00017554
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_Thanhtien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170009FF RID: 2559
		// (get) Token: 0x06000EB7 RID: 3767 RVA: 0x00019378 File Offset: 0x00017578
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BH
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A00 RID: 2560
		// (get) Token: 0x06000EB8 RID: 3768 RVA: 0x0001939C File Offset: 0x0001759C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000A01 RID: 2561
		// (get) Token: 0x06000EB9 RID: 3769 RVA: 0x000193C0 File Offset: 0x000175C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_Khac
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
