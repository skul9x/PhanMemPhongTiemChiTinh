using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000012 RID: 18
	public class baocao_tiepdonbenhnhan_chitiet : ReportClass
	{
		// Token: 0x170000BE RID: 190
		// (get) Token: 0x0600010F RID: 271 RVA: 0x00003BB0 File Offset: 0x00001DB0
		// (set) Token: 0x06000110 RID: 272 RVA: 0x00003BC7 File Offset: 0x00001DC7
		public override string ResourceName
		{
			get
			{
				return "baocao_tiepdonbenhnhan_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000111 RID: 273 RVA: 0x00003BCC File Offset: 0x00001DCC
		// (set) Token: 0x06000112 RID: 274 RVA: 0x00003BDF File Offset: 0x00001DDF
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

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000113 RID: 275 RVA: 0x00003BE4 File Offset: 0x00001DE4
		// (set) Token: 0x06000114 RID: 276 RVA: 0x00003BFB File Offset: 0x00001DFB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_tiepdonbenhnhan_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000115 RID: 277 RVA: 0x00003C00 File Offset: 0x00001E00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000116 RID: 278 RVA: 0x00003C24 File Offset: 0x00001E24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00003C48 File Offset: 0x00001E48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00003C6C File Offset: 0x00001E6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x06000119 RID: 281 RVA: 0x00003C90 File Offset: 0x00001E90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00003CB4 File Offset: 0x00001EB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600011B RID: 283 RVA: 0x00003CD8 File Offset: 0x00001ED8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00003CFC File Offset: 0x00001EFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00003D20 File Offset: 0x00001F20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600011E RID: 286 RVA: 0x00003D44 File Offset: 0x00001F44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170000CB RID: 203
		// (get) Token: 0x0600011F RID: 287 RVA: 0x00003D68 File Offset: 0x00001F68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170000CC RID: 204
		// (get) Token: 0x06000120 RID: 288 RVA: 0x00003D8C File Offset: 0x00001F8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x06000121 RID: 289 RVA: 0x00003DB0 File Offset: 0x00001FB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000122 RID: 290 RVA: 0x00003DD4 File Offset: 0x00001FD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170000CF RID: 207
		// (get) Token: 0x06000123 RID: 291 RVA: 0x00003DF8 File Offset: 0x00001FF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ChacracterMoney
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170000D0 RID: 208
		// (get) Token: 0x06000124 RID: 292 RVA: 0x00003E1C File Offset: 0x0000201C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170000D1 RID: 209
		// (get) Token: 0x06000125 RID: 293 RVA: 0x00003E40 File Offset: 0x00002040
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170000D2 RID: 210
		// (get) Token: 0x06000126 RID: 294 RVA: 0x00003E64 File Offset: 0x00002064
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000127 RID: 295 RVA: 0x00003E88 File Offset: 0x00002088
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000128 RID: 296 RVA: 0x00003EAC File Offset: 0x000020AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x06000129 RID: 297 RVA: 0x00003ED0 File Offset: 0x000020D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}
	}
}
