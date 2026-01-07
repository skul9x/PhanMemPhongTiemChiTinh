using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000140 RID: 320
	public class thuoc_phieucapphat_thuockhoa_PHIEUCAPPHATTHUOCKHOA : ReportClass
	{
		// Token: 0x17000D0A RID: 3338
		// (get) Token: 0x0600133B RID: 4923 RVA: 0x000204B0 File Offset: 0x0001E6B0
		// (set) Token: 0x0600133C RID: 4924 RVA: 0x000204C7 File Offset: 0x0001E6C7
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieucapphat_thuockhoa_PHIEUCAPPHATTHUOCKHOA.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x0600133D RID: 4925 RVA: 0x000204CC File Offset: 0x0001E6CC
		// (set) Token: 0x0600133E RID: 4926 RVA: 0x000204DF File Offset: 0x0001E6DF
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

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x0600133F RID: 4927 RVA: 0x000204E4 File Offset: 0x0001E6E4
		// (set) Token: 0x06001340 RID: 4928 RVA: 0x000204FB File Offset: 0x0001E6FB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieucapphat_thuockhoa_PHIEUCAPPHATTHUOCKHOA.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06001341 RID: 4929 RVA: 0x00020500 File Offset: 0x0001E700
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x06001342 RID: 4930 RVA: 0x00020524 File Offset: 0x0001E724
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D0F RID: 3343
		// (get) Token: 0x06001343 RID: 4931 RVA: 0x00020548 File Offset: 0x0001E748
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x06001344 RID: 4932 RVA: 0x0002056C File Offset: 0x0001E76C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D11 RID: 3345
		// (get) Token: 0x06001345 RID: 4933 RVA: 0x00020590 File Offset: 0x0001E790
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D12 RID: 3346
		// (get) Token: 0x06001346 RID: 4934 RVA: 0x000205B4 File Offset: 0x0001E7B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000D13 RID: 3347
		// (get) Token: 0x06001347 RID: 4935 RVA: 0x000205D8 File Offset: 0x0001E7D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000D14 RID: 3348
		// (get) Token: 0x06001348 RID: 4936 RVA: 0x000205FC File Offset: 0x0001E7FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D15 RID: 3349
		// (get) Token: 0x06001349 RID: 4937 RVA: 0x00020620 File Offset: 0x0001E820
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D16 RID: 3350
		// (get) Token: 0x0600134A RID: 4938 RVA: 0x00020644 File Offset: 0x0001E844
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D17 RID: 3351
		// (get) Token: 0x0600134B RID: 4939 RVA: 0x00020668 File Offset: 0x0001E868
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tieude
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D18 RID: 3352
		// (get) Token: 0x0600134C RID: 4940 RVA: 0x0002068C File Offset: 0x0001E88C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x0600134D RID: 4941 RVA: 0x000206B0 File Offset: 0x0001E8B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D1A RID: 3354
		// (get) Token: 0x0600134E RID: 4942 RVA: 0x000206D4 File Offset: 0x0001E8D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
