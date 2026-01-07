using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F8 RID: 248
	public class thanhtoan_PhieuChi : ReportClass
	{
		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06000EE2 RID: 3810 RVA: 0x0001976C File Offset: 0x0001796C
		// (set) Token: 0x06000EE3 RID: 3811 RVA: 0x00019783 File Offset: 0x00017983
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuChi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x06000EE4 RID: 3812 RVA: 0x00019788 File Offset: 0x00017988
		// (set) Token: 0x06000EE5 RID: 3813 RVA: 0x0001979B File Offset: 0x0001799B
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

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x06000EE6 RID: 3814 RVA: 0x000197A0 File Offset: 0x000179A0
		// (set) Token: 0x06000EE7 RID: 3815 RVA: 0x000197B7 File Offset: 0x000179B7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuChi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x06000EE8 RID: 3816 RVA: 0x000197BC File Offset: 0x000179BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06000EE9 RID: 3817 RVA: 0x000197E0 File Offset: 0x000179E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06000EEA RID: 3818 RVA: 0x00019804 File Offset: 0x00017A04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A1F RID: 2591
		// (get) Token: 0x06000EEB RID: 3819 RVA: 0x00019828 File Offset: 0x00017A28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A20 RID: 2592
		// (get) Token: 0x06000EEC RID: 3820 RVA: 0x0001984C File Offset: 0x00017A4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A21 RID: 2593
		// (get) Token: 0x06000EED RID: 3821 RVA: 0x00019870 File Offset: 0x00017A70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A22 RID: 2594
		// (get) Token: 0x06000EEE RID: 3822 RVA: 0x00019894 File Offset: 0x00017A94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A23 RID: 2595
		// (get) Token: 0x06000EEF RID: 3823 RVA: 0x000198B8 File Offset: 0x00017AB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A24 RID: 2596
		// (get) Token: 0x06000EF0 RID: 3824 RVA: 0x000198DC File Offset: 0x00017ADC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacterMoney
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06000EF1 RID: 3825 RVA: 0x00019900 File Offset: 0x00017B00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06000EF2 RID: 3826 RVA: 0x00019924 File Offset: 0x00017B24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06000EF3 RID: 3827 RVA: 0x00019948 File Offset: 0x00017B48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sNguoiBenh
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
