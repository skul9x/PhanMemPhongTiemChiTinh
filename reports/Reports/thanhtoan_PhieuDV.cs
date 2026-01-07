using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000FA RID: 250
	public class thanhtoan_PhieuDV : ReportClass
	{
		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06000EFE RID: 3838 RVA: 0x00019A0C File Offset: 0x00017C0C
		// (set) Token: 0x06000EFF RID: 3839 RVA: 0x00019A23 File Offset: 0x00017C23
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuDV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06000F00 RID: 3840 RVA: 0x00019A28 File Offset: 0x00017C28
		// (set) Token: 0x06000F01 RID: 3841 RVA: 0x00019A3B File Offset: 0x00017C3B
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

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06000F02 RID: 3842 RVA: 0x00019A40 File Offset: 0x00017C40
		// (set) Token: 0x06000F03 RID: 3843 RVA: 0x00019A57 File Offset: 0x00017C57
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuDV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06000F04 RID: 3844 RVA: 0x00019A5C File Offset: 0x00017C5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06000F05 RID: 3845 RVA: 0x00019A80 File Offset: 0x00017C80
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A30 RID: 2608
		// (get) Token: 0x06000F06 RID: 3846 RVA: 0x00019AA4 File Offset: 0x00017CA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A31 RID: 2609
		// (get) Token: 0x06000F07 RID: 3847 RVA: 0x00019AC8 File Offset: 0x00017CC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A32 RID: 2610
		// (get) Token: 0x06000F08 RID: 3848 RVA: 0x00019AEC File Offset: 0x00017CEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A33 RID: 2611
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00019B10 File Offset: 0x00017D10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06000F0A RID: 3850 RVA: 0x00019B34 File Offset: 0x00017D34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06000F0B RID: 3851 RVA: 0x00019B58 File Offset: 0x00017D58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06000F0C RID: 3852 RVA: 0x00019B7C File Offset: 0x00017D7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x00019BA0 File Offset: 0x00017DA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x00019BC4 File Offset: 0x00017DC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x00019BE8 File Offset: 0x00017DE8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x00019C0C File Offset: 0x00017E0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x00019C30 File Offset: 0x00017E30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}
	}
}
