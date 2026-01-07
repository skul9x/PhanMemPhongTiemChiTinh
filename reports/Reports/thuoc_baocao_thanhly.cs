using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000046 RID: 70
	public class thuoc_baocao_thanhly : ReportClass
	{
		// Token: 0x17000314 RID: 788
		// (get) Token: 0x06000469 RID: 1129 RVA: 0x00009238 File Offset: 0x00007438
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x0000924F File Offset: 0x0000744F
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_thanhly.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00009254 File Offset: 0x00007454
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00009267 File Offset: 0x00007467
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

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x0000926C File Offset: 0x0000746C
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00009283 File Offset: 0x00007483
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_thanhly.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00009288 File Offset: 0x00007488
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06000470 RID: 1136 RVA: 0x000092AC File Offset: 0x000074AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x000092D0 File Offset: 0x000074D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06000472 RID: 1138 RVA: 0x000092F4 File Offset: 0x000074F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00009318 File Offset: 0x00007518
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06000474 RID: 1140 RVA: 0x0000933C File Offset: 0x0000753C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x06000475 RID: 1141 RVA: 0x00009360 File Offset: 0x00007560
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x06000476 RID: 1142 RVA: 0x00009384 File Offset: 0x00007584
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x06000477 RID: 1143 RVA: 0x000093A8 File Offset: 0x000075A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x000093CC File Offset: 0x000075CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x000093F0 File Offset: 0x000075F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00009414 File Offset: 0x00007614
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00009438 File Offset: 0x00007638
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x0000945C File Offset: 0x0000765C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600047D RID: 1149 RVA: 0x00009480 File Offset: 0x00007680
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
