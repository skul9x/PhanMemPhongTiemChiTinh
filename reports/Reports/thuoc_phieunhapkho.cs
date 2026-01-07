using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000142 RID: 322
	public class thuoc_phieunhapkho : ReportClass
	{
		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x00020798 File Offset: 0x0001E998
		// (set) Token: 0x0600135A RID: 4954 RVA: 0x000207AF File Offset: 0x0001E9AF
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieunhapkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x0600135B RID: 4955 RVA: 0x000207B4 File Offset: 0x0001E9B4
		// (set) Token: 0x0600135C RID: 4956 RVA: 0x000207C7 File Offset: 0x0001E9C7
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

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x0600135D RID: 4957 RVA: 0x000207CC File Offset: 0x0001E9CC
		// (set) Token: 0x0600135E RID: 4958 RVA: 0x000207E3 File Offset: 0x0001E9E3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieunhapkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x0600135F RID: 4959 RVA: 0x000207E8 File Offset: 0x0001E9E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06001360 RID: 4960 RVA: 0x0002080C File Offset: 0x0001EA0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06001361 RID: 4961 RVA: 0x00020830 File Offset: 0x0001EA30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06001362 RID: 4962 RVA: 0x00020854 File Offset: 0x0001EA54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x00020878 File Offset: 0x0001EA78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x0002089C File Offset: 0x0001EA9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06001365 RID: 4965 RVA: 0x000208C0 File Offset: 0x0001EAC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06001366 RID: 4966 RVA: 0x000208E4 File Offset: 0x0001EAE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06001367 RID: 4967 RVA: 0x00020908 File Offset: 0x0001EB08
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D2A RID: 3370
		// (get) Token: 0x06001368 RID: 4968 RVA: 0x0002092C File Offset: 0x0001EB2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D2B RID: 3371
		// (get) Token: 0x06001369 RID: 4969 RVA: 0x00020950 File Offset: 0x0001EB50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D2C RID: 3372
		// (get) Token: 0x0600136A RID: 4970 RVA: 0x00020974 File Offset: 0x0001EB74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D2D RID: 3373
		// (get) Token: 0x0600136B RID: 4971 RVA: 0x00020998 File Offset: 0x0001EB98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D2E RID: 3374
		// (get) Token: 0x0600136C RID: 4972 RVA: 0x000209BC File Offset: 0x0001EBBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
