using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F6 RID: 246
	public class thanhtoan_PhieuBHYT_V2_HP : ReportClass
	{
		// Token: 0x17000A05 RID: 2565
		// (get) Token: 0x06000EC4 RID: 3780 RVA: 0x00019484 File Offset: 0x00017684
		// (set) Token: 0x06000EC5 RID: 3781 RVA: 0x0001949B File Offset: 0x0001769B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_V2_HP.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A06 RID: 2566
		// (get) Token: 0x06000EC6 RID: 3782 RVA: 0x000194A0 File Offset: 0x000176A0
		// (set) Token: 0x06000EC7 RID: 3783 RVA: 0x000194B3 File Offset: 0x000176B3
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

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06000EC8 RID: 3784 RVA: 0x000194B8 File Offset: 0x000176B8
		// (set) Token: 0x06000EC9 RID: 3785 RVA: 0x000194CF File Offset: 0x000176CF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_V2_HP.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06000ECA RID: 3786 RVA: 0x000194D4 File Offset: 0x000176D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06000ECB RID: 3787 RVA: 0x000194F8 File Offset: 0x000176F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x06000ECC RID: 3788 RVA: 0x0001951C File Offset: 0x0001771C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06000ECD RID: 3789 RVA: 0x00019540 File Offset: 0x00017740
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06000ECE RID: 3790 RVA: 0x00019564 File Offset: 0x00017764
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06000ECF RID: 3791 RVA: 0x00019588 File Offset: 0x00017788
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06000ED0 RID: 3792 RVA: 0x000195AC File Offset: 0x000177AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06000ED1 RID: 3793 RVA: 0x000195D0 File Offset: 0x000177D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06000ED2 RID: 3794 RVA: 0x000195F4 File Offset: 0x000177F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06000ED3 RID: 3795 RVA: 0x00019618 File Offset: 0x00017818
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x06000ED4 RID: 3796 RVA: 0x0001963C File Offset: 0x0001783C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_Thanhtien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x06000ED5 RID: 3797 RVA: 0x00019660 File Offset: 0x00017860
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BH
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x06000ED6 RID: 3798 RVA: 0x00019684 File Offset: 0x00017884
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06000ED7 RID: 3799 RVA: 0x000196A8 File Offset: 0x000178A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_Khac
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
