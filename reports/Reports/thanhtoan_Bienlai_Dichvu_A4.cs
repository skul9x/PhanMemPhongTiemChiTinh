using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D8 RID: 216
	public class thanhtoan_Bienlai_Dichvu_A4 : ReportClass
	{
		// Token: 0x170008B3 RID: 2227
		// (get) Token: 0x06000CDC RID: 3292 RVA: 0x00016394 File Offset: 0x00014594
		// (set) Token: 0x06000CDD RID: 3293 RVA: 0x000163AB File Offset: 0x000145AB
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_Dichvu_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008B4 RID: 2228
		// (get) Token: 0x06000CDE RID: 3294 RVA: 0x000163B0 File Offset: 0x000145B0
		// (set) Token: 0x06000CDF RID: 3295 RVA: 0x000163C3 File Offset: 0x000145C3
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

		// Token: 0x170008B5 RID: 2229
		// (get) Token: 0x06000CE0 RID: 3296 RVA: 0x000163C8 File Offset: 0x000145C8
		// (set) Token: 0x06000CE1 RID: 3297 RVA: 0x000163DF File Offset: 0x000145DF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_Dichvu_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170008B6 RID: 2230
		// (get) Token: 0x06000CE2 RID: 3298 RVA: 0x000163E4 File Offset: 0x000145E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170008B7 RID: 2231
		// (get) Token: 0x06000CE3 RID: 3299 RVA: 0x00016408 File Offset: 0x00014608
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170008B8 RID: 2232
		// (get) Token: 0x06000CE4 RID: 3300 RVA: 0x0001642C File Offset: 0x0001462C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170008B9 RID: 2233
		// (get) Token: 0x06000CE5 RID: 3301 RVA: 0x00016450 File Offset: 0x00014650
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170008BA RID: 2234
		// (get) Token: 0x06000CE6 RID: 3302 RVA: 0x00016474 File Offset: 0x00014674
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170008BB RID: 2235
		// (get) Token: 0x06000CE7 RID: 3303 RVA: 0x00016498 File Offset: 0x00014698
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170008BC RID: 2236
		// (get) Token: 0x06000CE8 RID: 3304 RVA: 0x000164BC File Offset: 0x000146BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170008BD RID: 2237
		// (get) Token: 0x06000CE9 RID: 3305 RVA: 0x000164E0 File Offset: 0x000146E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170008BE RID: 2238
		// (get) Token: 0x06000CEA RID: 3306 RVA: 0x00016504 File Offset: 0x00014704
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170008BF RID: 2239
		// (get) Token: 0x06000CEB RID: 3307 RVA: 0x00016528 File Offset: 0x00014728
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170008C0 RID: 2240
		// (get) Token: 0x06000CEC RID: 3308 RVA: 0x0001654C File Offset: 0x0001474C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170008C1 RID: 2241
		// (get) Token: 0x06000CED RID: 3309 RVA: 0x00016570 File Offset: 0x00014770
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170008C2 RID: 2242
		// (get) Token: 0x06000CEE RID: 3310 RVA: 0x00016594 File Offset: 0x00014794
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170008C3 RID: 2243
		// (get) Token: 0x06000CEF RID: 3311 RVA: 0x000165B8 File Offset: 0x000147B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170008C4 RID: 2244
		// (get) Token: 0x06000CF0 RID: 3312 RVA: 0x000165DC File Offset: 0x000147DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170008C5 RID: 2245
		// (get) Token: 0x06000CF1 RID: 3313 RVA: 0x00016600 File Offset: 0x00014800
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x00016624 File Offset: 0x00014824
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x06000CF3 RID: 3315 RVA: 0x00016648 File Offset: 0x00014848
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
