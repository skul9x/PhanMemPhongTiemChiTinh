using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000E RID: 14
	public class baocao_thuvienphi_chitiet : ReportClass
	{
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x060000C8 RID: 200 RVA: 0x00003454 File Offset: 0x00001654
		// (set) Token: 0x060000C9 RID: 201 RVA: 0x0000346B File Offset: 0x0000166B
		public override string ResourceName
		{
			get
			{
				return "baocao_thuvienphi_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060000CA RID: 202 RVA: 0x00003470 File Offset: 0x00001670
		// (set) Token: 0x060000CB RID: 203 RVA: 0x00003483 File Offset: 0x00001683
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

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060000CC RID: 204 RVA: 0x00003488 File Offset: 0x00001688
		// (set) Token: 0x060000CD RID: 205 RVA: 0x0000349F File Offset: 0x0000169F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_thuvienphi_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x060000CE RID: 206 RVA: 0x000034A4 File Offset: 0x000016A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060000CF RID: 207 RVA: 0x000034C8 File Offset: 0x000016C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000034EC File Offset: 0x000016EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x00003510 File Offset: 0x00001710
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060000D2 RID: 210 RVA: 0x00003534 File Offset: 0x00001734
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x00003558 File Offset: 0x00001758
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x0000357C File Offset: 0x0000177C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x000035A0 File Offset: 0x000017A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x000035C4 File Offset: 0x000017C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x000035E8 File Offset: 0x000017E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000360C File Offset: 0x0000180C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00003630 File Offset: 0x00001830
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DATE
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060000DA RID: 218 RVA: 0x00003654 File Offset: 0x00001854
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060000DB RID: 219 RVA: 0x00003678 File Offset: 0x00001878
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060000DC RID: 220 RVA: 0x0000369C File Offset: 0x0000189C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060000DD RID: 221 RVA: 0x000036C0 File Offset: 0x000018C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060000DE RID: 222 RVA: 0x000036E4 File Offset: 0x000018E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060000DF RID: 223 RVA: 0x00003708 File Offset: 0x00001908
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060000E0 RID: 224 RVA: 0x0000372C File Offset: 0x0000192C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x00003750 File Offset: 0x00001950
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
