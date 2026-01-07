using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DA RID: 218
	public class thanhtoan_Bienlai_Dichvu_A5 : ReportClass
	{
		// Token: 0x170008CB RID: 2251
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0001670C File Offset: 0x0001490C
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00016723 File Offset: 0x00014923
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_Dichvu_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008CC RID: 2252
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x00016728 File Offset: 0x00014928
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x0001673B File Offset: 0x0001493B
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

		// Token: 0x170008CD RID: 2253
		// (get) Token: 0x06000D02 RID: 3330 RVA: 0x00016740 File Offset: 0x00014940
		// (set) Token: 0x06000D03 RID: 3331 RVA: 0x00016757 File Offset: 0x00014957
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_Dichvu_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008CE RID: 2254
		// (get) Token: 0x06000D04 RID: 3332 RVA: 0x0001675C File Offset: 0x0001495C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170008CF RID: 2255
		// (get) Token: 0x06000D05 RID: 3333 RVA: 0x00016780 File Offset: 0x00014980
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170008D0 RID: 2256
		// (get) Token: 0x06000D06 RID: 3334 RVA: 0x000167A4 File Offset: 0x000149A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170008D1 RID: 2257
		// (get) Token: 0x06000D07 RID: 3335 RVA: 0x000167C8 File Offset: 0x000149C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06000D08 RID: 3336 RVA: 0x000167EC File Offset: 0x000149EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06000D09 RID: 3337 RVA: 0x00016810 File Offset: 0x00014A10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x06000D0A RID: 3338 RVA: 0x00016834 File Offset: 0x00014A34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06000D0B RID: 3339 RVA: 0x00016858 File Offset: 0x00014A58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170008D6 RID: 2262
		// (get) Token: 0x06000D0C RID: 3340 RVA: 0x0001687C File Offset: 0x00014A7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170008D7 RID: 2263
		// (get) Token: 0x06000D0D RID: 3341 RVA: 0x000168A0 File Offset: 0x00014AA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170008D8 RID: 2264
		// (get) Token: 0x06000D0E RID: 3342 RVA: 0x000168C4 File Offset: 0x00014AC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x06000D0F RID: 3343 RVA: 0x000168E8 File Offset: 0x00014AE8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0001690C File Offset: 0x00014B0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06000D11 RID: 3345 RVA: 0x00016930 File Offset: 0x00014B30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06000D12 RID: 3346 RVA: 0x00016954 File Offset: 0x00014B54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x06000D13 RID: 3347 RVA: 0x00016978 File Offset: 0x00014B78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0001699C File Offset: 0x00014B9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x06000D15 RID: 3349 RVA: 0x000169C0 File Offset: 0x00014BC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
