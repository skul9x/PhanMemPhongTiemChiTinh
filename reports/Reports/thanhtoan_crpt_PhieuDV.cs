using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E0 RID: 224
	public class thanhtoan_crpt_PhieuDV : ReportClass
	{
		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x06000D6B RID: 3435 RVA: 0x00017270 File Offset: 0x00015470
		// (set) Token: 0x06000D6C RID: 3436 RVA: 0x00017287 File Offset: 0x00015487
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_crpt_PhieuDV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x06000D6D RID: 3437 RVA: 0x0001728C File Offset: 0x0001548C
		// (set) Token: 0x06000D6E RID: 3438 RVA: 0x0001729F File Offset: 0x0001549F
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

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x06000D6F RID: 3439 RVA: 0x000172A4 File Offset: 0x000154A4
		// (set) Token: 0x06000D70 RID: 3440 RVA: 0x000172BB File Offset: 0x000154BB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_crpt_PhieuDV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x06000D71 RID: 3441 RVA: 0x000172C0 File Offset: 0x000154C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x06000D72 RID: 3442 RVA: 0x000172E4 File Offset: 0x000154E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x06000D73 RID: 3443 RVA: 0x00017308 File Offset: 0x00015508
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x06000D74 RID: 3444 RVA: 0x0001732C File Offset: 0x0001552C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x06000D75 RID: 3445 RVA: 0x00017350 File Offset: 0x00015550
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x06000D76 RID: 3446 RVA: 0x00017374 File Offset: 0x00015574
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x06000D77 RID: 3447 RVA: 0x00017398 File Offset: 0x00015598
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x06000D78 RID: 3448 RVA: 0x000173BC File Offset: 0x000155BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x06000D79 RID: 3449 RVA: 0x000173E0 File Offset: 0x000155E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x00017404 File Offset: 0x00015604
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06000D7B RID: 3451 RVA: 0x00017428 File Offset: 0x00015628
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x06000D7C RID: 3452 RVA: 0x0001744C File Offset: 0x0001564C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x06000D7D RID: 3453 RVA: 0x00017470 File Offset: 0x00015670
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x06000D7E RID: 3454 RVA: 0x00017494 File Offset: 0x00015694
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x06000D7F RID: 3455 RVA: 0x000174B8 File Offset: 0x000156B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
