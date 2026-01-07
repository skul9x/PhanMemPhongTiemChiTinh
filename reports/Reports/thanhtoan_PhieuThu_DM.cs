using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000104 RID: 260
	public class thanhtoan_PhieuThu_DM : ReportClass
	{
		// Token: 0x17000A84 RID: 2692
		// (get) Token: 0x06000F89 RID: 3977 RVA: 0x0001A708 File Offset: 0x00018908
		// (set) Token: 0x06000F8A RID: 3978 RVA: 0x0001A71F File Offset: 0x0001891F
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuThu_DM.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A85 RID: 2693
		// (get) Token: 0x06000F8B RID: 3979 RVA: 0x0001A724 File Offset: 0x00018924
		// (set) Token: 0x06000F8C RID: 3980 RVA: 0x0001A737 File Offset: 0x00018937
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

		// Token: 0x17000A86 RID: 2694
		// (get) Token: 0x06000F8D RID: 3981 RVA: 0x0001A73C File Offset: 0x0001893C
		// (set) Token: 0x06000F8E RID: 3982 RVA: 0x0001A753 File Offset: 0x00018953
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuThu_DM.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A87 RID: 2695
		// (get) Token: 0x06000F8F RID: 3983 RVA: 0x0001A758 File Offset: 0x00018958
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A88 RID: 2696
		// (get) Token: 0x06000F90 RID: 3984 RVA: 0x0001A77C File Offset: 0x0001897C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A89 RID: 2697
		// (get) Token: 0x06000F91 RID: 3985 RVA: 0x0001A7A0 File Offset: 0x000189A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A8A RID: 2698
		// (get) Token: 0x06000F92 RID: 3986 RVA: 0x0001A7C4 File Offset: 0x000189C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A8B RID: 2699
		// (get) Token: 0x06000F93 RID: 3987 RVA: 0x0001A7E8 File Offset: 0x000189E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06000F94 RID: 3988 RVA: 0x0001A80C File Offset: 0x00018A0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06000F95 RID: 3989 RVA: 0x0001A830 File Offset: 0x00018A30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A8E RID: 2702
		// (get) Token: 0x06000F96 RID: 3990 RVA: 0x0001A854 File Offset: 0x00018A54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A8F RID: 2703
		// (get) Token: 0x06000F97 RID: 3991 RVA: 0x0001A878 File Offset: 0x00018A78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacterMoney
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A90 RID: 2704
		// (get) Token: 0x06000F98 RID: 3992 RVA: 0x0001A89C File Offset: 0x00018A9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A91 RID: 2705
		// (get) Token: 0x06000F99 RID: 3993 RVA: 0x0001A8C0 File Offset: 0x00018AC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
