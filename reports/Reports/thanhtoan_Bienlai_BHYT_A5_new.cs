using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D6 RID: 214
	public class thanhtoan_Bienlai_BHYT_A5_new : ReportClass
	{
		// Token: 0x1700089B RID: 2203
		// (get) Token: 0x06000CBA RID: 3258 RVA: 0x0001601C File Offset: 0x0001421C
		// (set) Token: 0x06000CBB RID: 3259 RVA: 0x00016033 File Offset: 0x00014233
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A5_new.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x06000CBC RID: 3260 RVA: 0x00016038 File Offset: 0x00014238
		// (set) Token: 0x06000CBD RID: 3261 RVA: 0x0001604B File Offset: 0x0001424B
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

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x06000CBE RID: 3262 RVA: 0x00016050 File Offset: 0x00014250
		// (set) Token: 0x06000CBF RID: 3263 RVA: 0x00016067 File Offset: 0x00014267
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A5_new.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700089E RID: 2206
		// (get) Token: 0x06000CC0 RID: 3264 RVA: 0x0001606C File Offset: 0x0001426C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700089F RID: 2207
		// (get) Token: 0x06000CC1 RID: 3265 RVA: 0x00016090 File Offset: 0x00014290
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170008A0 RID: 2208
		// (get) Token: 0x06000CC2 RID: 3266 RVA: 0x000160B4 File Offset: 0x000142B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170008A1 RID: 2209
		// (get) Token: 0x06000CC3 RID: 3267 RVA: 0x000160D8 File Offset: 0x000142D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170008A2 RID: 2210
		// (get) Token: 0x06000CC4 RID: 3268 RVA: 0x000160FC File Offset: 0x000142FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170008A3 RID: 2211
		// (get) Token: 0x06000CC5 RID: 3269 RVA: 0x00016120 File Offset: 0x00014320
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170008A4 RID: 2212
		// (get) Token: 0x06000CC6 RID: 3270 RVA: 0x00016144 File Offset: 0x00014344
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170008A5 RID: 2213
		// (get) Token: 0x06000CC7 RID: 3271 RVA: 0x00016168 File Offset: 0x00014368
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170008A6 RID: 2214
		// (get) Token: 0x06000CC8 RID: 3272 RVA: 0x0001618C File Offset: 0x0001438C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170008A7 RID: 2215
		// (get) Token: 0x06000CC9 RID: 3273 RVA: 0x000161B0 File Offset: 0x000143B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170008A8 RID: 2216
		// (get) Token: 0x06000CCA RID: 3274 RVA: 0x000161D4 File Offset: 0x000143D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170008A9 RID: 2217
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x000161F8 File Offset: 0x000143F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170008AA RID: 2218
		// (get) Token: 0x06000CCC RID: 3276 RVA: 0x0001621C File Offset: 0x0001441C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170008AB RID: 2219
		// (get) Token: 0x06000CCD RID: 3277 RVA: 0x00016240 File Offset: 0x00014440
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170008AC RID: 2220
		// (get) Token: 0x06000CCE RID: 3278 RVA: 0x00016264 File Offset: 0x00014464
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170008AD RID: 2221
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x00016288 File Offset: 0x00014488
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170008AE RID: 2222
		// (get) Token: 0x06000CD0 RID: 3280 RVA: 0x000162AC File Offset: 0x000144AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170008AF RID: 2223
		// (get) Token: 0x06000CD1 RID: 3281 RVA: 0x000162D0 File Offset: 0x000144D0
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
