using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000DE RID: 222
	public class thanhtoan_Bienlai_Dichvu_Comiengiam_A5 : ReportClass
	{
		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x06000D46 RID: 3398 RVA: 0x00016E8C File Offset: 0x0001508C
		// (set) Token: 0x06000D47 RID: 3399 RVA: 0x00016EA3 File Offset: 0x000150A3
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_Dichvu_Comiengiam_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00016EA8 File Offset: 0x000150A8
		// (set) Token: 0x06000D49 RID: 3401 RVA: 0x00016EBB File Offset: 0x000150BB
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

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06000D4A RID: 3402 RVA: 0x00016EC0 File Offset: 0x000150C0
		// (set) Token: 0x06000D4B RID: 3403 RVA: 0x00016ED7 File Offset: 0x000150D7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_Dichvu_Comiengiam_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06000D4C RID: 3404 RVA: 0x00016EDC File Offset: 0x000150DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06000D4D RID: 3405 RVA: 0x00016F00 File Offset: 0x00015100
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06000D4E RID: 3406 RVA: 0x00016F24 File Offset: 0x00015124
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06000D4F RID: 3407 RVA: 0x00016F48 File Offset: 0x00015148
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x06000D50 RID: 3408 RVA: 0x00016F6C File Offset: 0x0001516C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x06000D51 RID: 3409 RVA: 0x00016F90 File Offset: 0x00015190
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x06000D52 RID: 3410 RVA: 0x00016FB4 File Offset: 0x000151B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x06000D53 RID: 3411 RVA: 0x00016FD8 File Offset: 0x000151D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x06000D54 RID: 3412 RVA: 0x00016FFC File Offset: 0x000151FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06000D55 RID: 3413 RVA: 0x00017020 File Offset: 0x00015220
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06000D56 RID: 3414 RVA: 0x00017044 File Offset: 0x00015244
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06000D57 RID: 3415 RVA: 0x00017068 File Offset: 0x00015268
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06000D58 RID: 3416 RVA: 0x0001708C File Offset: 0x0001528C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06000D59 RID: 3417 RVA: 0x000170B0 File Offset: 0x000152B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06000D5A RID: 3418 RVA: 0x000170D4 File Offset: 0x000152D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x06000D5B RID: 3419 RVA: 0x000170F8 File Offset: 0x000152F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x06000D5C RID: 3420 RVA: 0x0001711C File Offset: 0x0001531C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06000D5D RID: 3421 RVA: 0x00017140 File Offset: 0x00015340
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x06000D5E RID: 3422 RVA: 0x00017164 File Offset: 0x00015364
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000915 RID: 2325
		// (get) Token: 0x06000D5F RID: 3423 RVA: 0x00017188 File Offset: 0x00015388
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tongtien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x000171AC File Offset: 0x000153AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
