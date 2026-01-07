using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000102 RID: 258
	public class thanhtoan_PhieuThu : ReportClass
	{
		// Token: 0x17000A73 RID: 2675
		// (get) Token: 0x06000F6E RID: 3950 RVA: 0x0001A48C File Offset: 0x0001868C
		// (set) Token: 0x06000F6F RID: 3951 RVA: 0x0001A4A3 File Offset: 0x000186A3
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuThu.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A74 RID: 2676
		// (get) Token: 0x06000F70 RID: 3952 RVA: 0x0001A4A8 File Offset: 0x000186A8
		// (set) Token: 0x06000F71 RID: 3953 RVA: 0x0001A4BB File Offset: 0x000186BB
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

		// Token: 0x17000A75 RID: 2677
		// (get) Token: 0x06000F72 RID: 3954 RVA: 0x0001A4C0 File Offset: 0x000186C0
		// (set) Token: 0x06000F73 RID: 3955 RVA: 0x0001A4D7 File Offset: 0x000186D7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuThu.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A76 RID: 2678
		// (get) Token: 0x06000F74 RID: 3956 RVA: 0x0001A4DC File Offset: 0x000186DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A77 RID: 2679
		// (get) Token: 0x06000F75 RID: 3957 RVA: 0x0001A500 File Offset: 0x00018700
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A78 RID: 2680
		// (get) Token: 0x06000F76 RID: 3958 RVA: 0x0001A524 File Offset: 0x00018724
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A79 RID: 2681
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x0001A548 File Offset: 0x00018748
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A7A RID: 2682
		// (get) Token: 0x06000F78 RID: 3960 RVA: 0x0001A56C File Offset: 0x0001876C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0001A590 File Offset: 0x00018790
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06000F7A RID: 3962 RVA: 0x0001A5B4 File Offset: 0x000187B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x0001A5D8 File Offset: 0x000187D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x06000F7C RID: 3964 RVA: 0x0001A5FC File Offset: 0x000187FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacterMoney
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x0001A620 File Offset: 0x00018820
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x06000F7E RID: 3966 RVA: 0x0001A644 File Offset: 0x00018844
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
