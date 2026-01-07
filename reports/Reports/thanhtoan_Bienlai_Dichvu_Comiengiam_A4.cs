using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DC RID: 220
	public class thanhtoan_Bienlai_Dichvu_Comiengiam_A4 : ReportClass
	{
		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x06000D20 RID: 3360 RVA: 0x00016A84 File Offset: 0x00014C84
		// (set) Token: 0x06000D21 RID: 3361 RVA: 0x00016A9B File Offset: 0x00014C9B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_Dichvu_Comiengiam_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x06000D22 RID: 3362 RVA: 0x00016AA0 File Offset: 0x00014CA0
		// (set) Token: 0x06000D23 RID: 3363 RVA: 0x00016AB3 File Offset: 0x00014CB3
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

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x06000D24 RID: 3364 RVA: 0x00016AB8 File Offset: 0x00014CB8
		// (set) Token: 0x06000D25 RID: 3365 RVA: 0x00016ACF File Offset: 0x00014CCF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_Dichvu_Comiengiam_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x06000D26 RID: 3366 RVA: 0x00016AD4 File Offset: 0x00014CD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x06000D27 RID: 3367 RVA: 0x00016AF8 File Offset: 0x00014CF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x06000D28 RID: 3368 RVA: 0x00016B1C File Offset: 0x00014D1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x06000D29 RID: 3369 RVA: 0x00016B40 File Offset: 0x00014D40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x06000D2A RID: 3370 RVA: 0x00016B64 File Offset: 0x00014D64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x06000D2B RID: 3371 RVA: 0x00016B88 File Offset: 0x00014D88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x06000D2C RID: 3372 RVA: 0x00016BAC File Offset: 0x00014DAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x06000D2D RID: 3373 RVA: 0x00016BD0 File Offset: 0x00014DD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06000D2E RID: 3374 RVA: 0x00016BF4 File Offset: 0x00014DF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06000D2F RID: 3375 RVA: 0x00016C18 File Offset: 0x00014E18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06000D30 RID: 3376 RVA: 0x00016C3C File Offset: 0x00014E3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06000D31 RID: 3377 RVA: 0x00016C60 File Offset: 0x00014E60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06000D32 RID: 3378 RVA: 0x00016C84 File Offset: 0x00014E84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06000D33 RID: 3379 RVA: 0x00016CA8 File Offset: 0x00014EA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x06000D34 RID: 3380 RVA: 0x00016CCC File Offset: 0x00014ECC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x06000D35 RID: 3381 RVA: 0x00016CF0 File Offset: 0x00014EF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x06000D36 RID: 3382 RVA: 0x00016D14 File Offset: 0x00014F14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06000D37 RID: 3383 RVA: 0x00016D38 File Offset: 0x00014F38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06000D38 RID: 3384 RVA: 0x00016D5C File Offset: 0x00014F5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tongmiengiam_chitiet
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06000D39 RID: 3385 RVA: 0x00016D80 File Offset: 0x00014F80
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06000D3A RID: 3386 RVA: 0x00016DA4 File Offset: 0x00014FA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tongtien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06000D3B RID: 3387 RVA: 0x00016DC8 File Offset: 0x00014FC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}
	}
}
