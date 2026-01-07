using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014E RID: 334
	public class thuoc_tke_thop_thuocTKE_THOP_THUOC : ReportClass
	{
		// Token: 0x17000D8A RID: 3466
		// (get) Token: 0x06001401 RID: 5121 RVA: 0x00021758 File Offset: 0x0001F958
		// (set) Token: 0x06001402 RID: 5122 RVA: 0x0002176F File Offset: 0x0001F96F
		public override string ResourceName
		{
			get
			{
				return "thuoc_tke_thop_thuocTKE_THOP_THUOC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D8B RID: 3467
		// (get) Token: 0x06001403 RID: 5123 RVA: 0x00021774 File Offset: 0x0001F974
		// (set) Token: 0x06001404 RID: 5124 RVA: 0x00021787 File Offset: 0x0001F987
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

		// Token: 0x17000D8C RID: 3468
		// (get) Token: 0x06001405 RID: 5125 RVA: 0x0002178C File Offset: 0x0001F98C
		// (set) Token: 0x06001406 RID: 5126 RVA: 0x000217A3 File Offset: 0x0001F9A3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_tke_thop_thuocTKE_THOP_THUOC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D8D RID: 3469
		// (get) Token: 0x06001407 RID: 5127 RVA: 0x000217A8 File Offset: 0x0001F9A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D8E RID: 3470
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x000217CC File Offset: 0x0001F9CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D8F RID: 3471
		// (get) Token: 0x06001409 RID: 5129 RVA: 0x000217F0 File Offset: 0x0001F9F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D90 RID: 3472
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x00021814 File Offset: 0x0001FA14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D91 RID: 3473
		// (get) Token: 0x0600140B RID: 5131 RVA: 0x00021838 File Offset: 0x0001FA38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D92 RID: 3474
		// (get) Token: 0x0600140C RID: 5132 RVA: 0x0002185C File Offset: 0x0001FA5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D93 RID: 3475
		// (get) Token: 0x0600140D RID: 5133 RVA: 0x00021880 File Offset: 0x0001FA80
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D94 RID: 3476
		// (get) Token: 0x0600140E RID: 5134 RVA: 0x000218A4 File Offset: 0x0001FAA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x0600140F RID: 5135 RVA: 0x000218C8 File Offset: 0x0001FAC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x06001410 RID: 5136 RVA: 0x000218EC File Offset: 0x0001FAEC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x06001411 RID: 5137 RVA: 0x00021910 File Offset: 0x0001FB10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
