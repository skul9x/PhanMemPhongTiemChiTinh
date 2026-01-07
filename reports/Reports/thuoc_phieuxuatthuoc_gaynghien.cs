using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014A RID: 330
	public class thuoc_phieuxuatthuoc_gaynghien : ReportClass
	{
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x060013CE RID: 5070 RVA: 0x000212CC File Offset: 0x0001F4CC
		// (set) Token: 0x060013CF RID: 5071 RVA: 0x000212E3 File Offset: 0x0001F4E3
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieuxuatthuoc_gaynghien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x060013D0 RID: 5072 RVA: 0x000212E8 File Offset: 0x0001F4E8
		// (set) Token: 0x060013D1 RID: 5073 RVA: 0x000212FB File Offset: 0x0001F4FB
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

		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x060013D2 RID: 5074 RVA: 0x00021300 File Offset: 0x0001F500
		// (set) Token: 0x060013D3 RID: 5075 RVA: 0x00021317 File Offset: 0x0001F517
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieuxuatthuoc_gaynghien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D6E RID: 3438
		// (get) Token: 0x060013D4 RID: 5076 RVA: 0x0002131C File Offset: 0x0001F51C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D6F RID: 3439
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x00021340 File Offset: 0x0001F540
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D70 RID: 3440
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00021364 File Offset: 0x0001F564
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D71 RID: 3441
		// (get) Token: 0x060013D7 RID: 5079 RVA: 0x00021388 File Offset: 0x0001F588
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D72 RID: 3442
		// (get) Token: 0x060013D8 RID: 5080 RVA: 0x000213AC File Offset: 0x0001F5AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D73 RID: 3443
		// (get) Token: 0x060013D9 RID: 5081 RVA: 0x000213D0 File Offset: 0x0001F5D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D74 RID: 3444
		// (get) Token: 0x060013DA RID: 5082 RVA: 0x000213F4 File Offset: 0x0001F5F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x060013DB RID: 5083 RVA: 0x00021418 File Offset: 0x0001F618
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x060013DC RID: 5084 RVA: 0x0002143C File Offset: 0x0001F63C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x060013DD RID: 5085 RVA: 0x00021460 File Offset: 0x0001F660
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}
	}
}
