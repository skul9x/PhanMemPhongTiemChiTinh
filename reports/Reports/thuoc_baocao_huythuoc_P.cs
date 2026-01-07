using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004C RID: 76
	public class thuoc_baocao_huythuoc_P : ReportClass
	{
		// Token: 0x1700034F RID: 847
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x00009ACC File Offset: 0x00007CCC
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x00009AE3 File Offset: 0x00007CE3
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_huythuoc_P.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00009AE8 File Offset: 0x00007CE8
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x00009AFB File Offset: 0x00007CFB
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

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x00009B00 File Offset: 0x00007D00
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00009B17 File Offset: 0x00007D17
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_huythuoc_P.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x00009B1C File Offset: 0x00007D1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x060004C9 RID: 1225 RVA: 0x00009B40 File Offset: 0x00007D40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00009B64 File Offset: 0x00007D64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x060004CB RID: 1227 RVA: 0x00009B88 File Offset: 0x00007D88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00009BAC File Offset: 0x00007DAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x060004CD RID: 1229 RVA: 0x00009BD0 File Offset: 0x00007DD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00009BF4 File Offset: 0x00007DF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x060004CF RID: 1231 RVA: 0x00009C18 File Offset: 0x00007E18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x060004D0 RID: 1232 RVA: 0x00009C3C File Offset: 0x00007E3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x00009C60 File Offset: 0x00007E60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00009C84 File Offset: 0x00007E84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x00009CA8 File Offset: 0x00007EA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x060004D4 RID: 1236 RVA: 0x00009CCC File Offset: 0x00007ECC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x00009CF0 File Offset: 0x00007EF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x060004D6 RID: 1238 RVA: 0x00009D14 File Offset: 0x00007F14
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
