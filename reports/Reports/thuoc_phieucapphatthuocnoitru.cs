using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013E RID: 318
	public class thuoc_phieucapphatthuocnoitru : ReportClass
	{
		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x0600131D RID: 4893 RVA: 0x000201C8 File Offset: 0x0001E3C8
		// (set) Token: 0x0600131E RID: 4894 RVA: 0x000201DF File Offset: 0x0001E3DF
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieucapphatthuocnoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CF7 RID: 3319
		// (get) Token: 0x0600131F RID: 4895 RVA: 0x000201E4 File Offset: 0x0001E3E4
		// (set) Token: 0x06001320 RID: 4896 RVA: 0x000201F7 File Offset: 0x0001E3F7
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

		// Token: 0x17000CF8 RID: 3320
		// (get) Token: 0x06001321 RID: 4897 RVA: 0x000201FC File Offset: 0x0001E3FC
		// (set) Token: 0x06001322 RID: 4898 RVA: 0x00020213 File Offset: 0x0001E413
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieucapphatthuocnoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CF9 RID: 3321
		// (get) Token: 0x06001323 RID: 4899 RVA: 0x00020218 File Offset: 0x0001E418
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000CFA RID: 3322
		// (get) Token: 0x06001324 RID: 4900 RVA: 0x0002023C File Offset: 0x0001E43C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000CFB RID: 3323
		// (get) Token: 0x06001325 RID: 4901 RVA: 0x00020260 File Offset: 0x0001E460
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CFC RID: 3324
		// (get) Token: 0x06001326 RID: 4902 RVA: 0x00020284 File Offset: 0x0001E484
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CFD RID: 3325
		// (get) Token: 0x06001327 RID: 4903 RVA: 0x000202A8 File Offset: 0x0001E4A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CFE RID: 3326
		// (get) Token: 0x06001328 RID: 4904 RVA: 0x000202CC File Offset: 0x0001E4CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000CFF RID: 3327
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x000202F0 File Offset: 0x0001E4F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000D00 RID: 3328
		// (get) Token: 0x0600132A RID: 4906 RVA: 0x00020314 File Offset: 0x0001E514
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D01 RID: 3329
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x00020338 File Offset: 0x0001E538
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D02 RID: 3330
		// (get) Token: 0x0600132C RID: 4908 RVA: 0x0002035C File Offset: 0x0001E55C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D03 RID: 3331
		// (get) Token: 0x0600132D RID: 4909 RVA: 0x00020380 File Offset: 0x0001E580
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tieude
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D04 RID: 3332
		// (get) Token: 0x0600132E RID: 4910 RVA: 0x000203A4 File Offset: 0x0001E5A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D05 RID: 3333
		// (get) Token: 0x0600132F RID: 4911 RVA: 0x000203C8 File Offset: 0x0001E5C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x06001330 RID: 4912 RVA: 0x000203EC File Offset: 0x0001E5EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
