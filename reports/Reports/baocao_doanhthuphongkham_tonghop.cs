using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000016 RID: 22
	public class baocao_doanhthuphongkham_tonghop : ReportClass
	{
		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000042E8 File Offset: 0x000024E8
		// (set) Token: 0x06000156 RID: 342 RVA: 0x000042FF File Offset: 0x000024FF
		public override string ResourceName
		{
			get
			{
				return "baocao_doanhthuphongkham_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000157 RID: 343 RVA: 0x00004304 File Offset: 0x00002504
		// (set) Token: 0x06000158 RID: 344 RVA: 0x00004317 File Offset: 0x00002517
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

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x06000159 RID: 345 RVA: 0x0000431C File Offset: 0x0000251C
		// (set) Token: 0x0600015A RID: 346 RVA: 0x00004333 File Offset: 0x00002533
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_doanhthuphongkham_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600015B RID: 347 RVA: 0x00004338 File Offset: 0x00002538
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600015C RID: 348 RVA: 0x0000435C File Offset: 0x0000255C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600015D RID: 349 RVA: 0x00004380 File Offset: 0x00002580
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600015E RID: 350 RVA: 0x000043A4 File Offset: 0x000025A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170000F7 RID: 247
		// (get) Token: 0x0600015F RID: 351 RVA: 0x000043C8 File Offset: 0x000025C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170000F8 RID: 248
		// (get) Token: 0x06000160 RID: 352 RVA: 0x000043EC File Offset: 0x000025EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00004410 File Offset: 0x00002610
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00004434 File Offset: 0x00002634
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170000FB RID: 251
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00004458 File Offset: 0x00002658
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000164 RID: 356 RVA: 0x0000447C File Offset: 0x0000267C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000165 RID: 357 RVA: 0x000044A0 File Offset: 0x000026A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000166 RID: 358 RVA: 0x000044C4 File Offset: 0x000026C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000167 RID: 359 RVA: 0x000044E8 File Offset: 0x000026E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000168 RID: 360 RVA: 0x0000450C File Offset: 0x0000270C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00004530 File Offset: 0x00002730
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00004554 File Offset: 0x00002754
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00004578 File Offset: 0x00002778
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneybyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
