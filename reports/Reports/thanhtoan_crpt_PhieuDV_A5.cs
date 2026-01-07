using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E2 RID: 226
	public class thanhtoan_crpt_PhieuDV_A5 : ReportClass
	{
		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x06000D8A RID: 3466 RVA: 0x0001757C File Offset: 0x0001577C
		// (set) Token: 0x06000D8B RID: 3467 RVA: 0x00017593 File Offset: 0x00015793
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_crpt_PhieuDV_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06000D8C RID: 3468 RVA: 0x00017598 File Offset: 0x00015798
		// (set) Token: 0x06000D8D RID: 3469 RVA: 0x000175AB File Offset: 0x000157AB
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

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x06000D8E RID: 3470 RVA: 0x000175B0 File Offset: 0x000157B0
		// (set) Token: 0x06000D8F RID: 3471 RVA: 0x000175C7 File Offset: 0x000157C7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_crpt_PhieuDV_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x000175CC File Offset: 0x000157CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x06000D91 RID: 3473 RVA: 0x000175F0 File Offset: 0x000157F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x06000D92 RID: 3474 RVA: 0x00017614 File Offset: 0x00015814
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x06000D93 RID: 3475 RVA: 0x00017638 File Offset: 0x00015838
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x06000D94 RID: 3476 RVA: 0x0001765C File Offset: 0x0001585C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x06000D95 RID: 3477 RVA: 0x00017680 File Offset: 0x00015880
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x06000D96 RID: 3478 RVA: 0x000176A4 File Offset: 0x000158A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06000D97 RID: 3479 RVA: 0x000176C8 File Offset: 0x000158C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06000D98 RID: 3480 RVA: 0x000176EC File Offset: 0x000158EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06000D99 RID: 3481 RVA: 0x00017710 File Offset: 0x00015910
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06000D9A RID: 3482 RVA: 0x00017734 File Offset: 0x00015934
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06000D9B RID: 3483 RVA: 0x00017758 File Offset: 0x00015958
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06000D9C RID: 3484 RVA: 0x0001777C File Offset: 0x0001597C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06000D9D RID: 3485 RVA: 0x000177A0 File Offset: 0x000159A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06000D9E RID: 3486 RVA: 0x000177C4 File Offset: 0x000159C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
