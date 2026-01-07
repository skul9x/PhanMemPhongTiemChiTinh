using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000148 RID: 328
	public class thuoc_phieuxuatkho : ReportClass
	{
		// Token: 0x17000D59 RID: 3417
		// (get) Token: 0x060013B2 RID: 5042 RVA: 0x0002102C File Offset: 0x0001F22C
		// (set) Token: 0x060013B3 RID: 5043 RVA: 0x00021043 File Offset: 0x0001F243
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieuxuatkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D5A RID: 3418
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00021048 File Offset: 0x0001F248
		// (set) Token: 0x060013B5 RID: 5045 RVA: 0x0002105B File Offset: 0x0001F25B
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

		// Token: 0x17000D5B RID: 3419
		// (get) Token: 0x060013B6 RID: 5046 RVA: 0x00021060 File Offset: 0x0001F260
		// (set) Token: 0x060013B7 RID: 5047 RVA: 0x00021077 File Offset: 0x0001F277
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieuxuatkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D5C RID: 3420
		// (get) Token: 0x060013B8 RID: 5048 RVA: 0x0002107C File Offset: 0x0001F27C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D5D RID: 3421
		// (get) Token: 0x060013B9 RID: 5049 RVA: 0x000210A0 File Offset: 0x0001F2A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D5E RID: 3422
		// (get) Token: 0x060013BA RID: 5050 RVA: 0x000210C4 File Offset: 0x0001F2C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D5F RID: 3423
		// (get) Token: 0x060013BB RID: 5051 RVA: 0x000210E8 File Offset: 0x0001F2E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D60 RID: 3424
		// (get) Token: 0x060013BC RID: 5052 RVA: 0x0002110C File Offset: 0x0001F30C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D61 RID: 3425
		// (get) Token: 0x060013BD RID: 5053 RVA: 0x00021130 File Offset: 0x0001F330
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D62 RID: 3426
		// (get) Token: 0x060013BE RID: 5054 RVA: 0x00021154 File Offset: 0x0001F354
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D63 RID: 3427
		// (get) Token: 0x060013BF RID: 5055 RVA: 0x00021178 File Offset: 0x0001F378
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D64 RID: 3428
		// (get) Token: 0x060013C0 RID: 5056 RVA: 0x0002119C File Offset: 0x0001F39C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D65 RID: 3429
		// (get) Token: 0x060013C1 RID: 5057 RVA: 0x000211C0 File Offset: 0x0001F3C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x060013C2 RID: 5058 RVA: 0x000211E4 File Offset: 0x0001F3E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x060013C3 RID: 5059 RVA: 0x00021208 File Offset: 0x0001F408
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
