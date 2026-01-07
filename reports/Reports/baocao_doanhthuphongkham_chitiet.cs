using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000014 RID: 20
	public class baocao_doanhthuphongkham_chitiet : ReportClass
	{
		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00003F94 File Offset: 0x00002194
		// (set) Token: 0x06000135 RID: 309 RVA: 0x00003FAB File Offset: 0x000021AB
		public override string ResourceName
		{
			get
			{
				return "baocao_doanhthuphongkham_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x06000136 RID: 310 RVA: 0x00003FB0 File Offset: 0x000021B0
		// (set) Token: 0x06000137 RID: 311 RVA: 0x00003FC3 File Offset: 0x000021C3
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

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x06000138 RID: 312 RVA: 0x00003FC8 File Offset: 0x000021C8
		// (set) Token: 0x06000139 RID: 313 RVA: 0x00003FDF File Offset: 0x000021DF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_doanhthuphongkham_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x0600013A RID: 314 RVA: 0x00003FE4 File Offset: 0x000021E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x0600013B RID: 315 RVA: 0x00004008 File Offset: 0x00002208
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170000DE RID: 222
		// (get) Token: 0x0600013C RID: 316 RVA: 0x0000402C File Offset: 0x0000222C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x0600013D RID: 317 RVA: 0x00004050 File Offset: 0x00002250
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x0600013E RID: 318 RVA: 0x00004074 File Offset: 0x00002274
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x0600013F RID: 319 RVA: 0x00004098 File Offset: 0x00002298
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000140 RID: 320 RVA: 0x000040BC File Offset: 0x000022BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000141 RID: 321 RVA: 0x000040E0 File Offset: 0x000022E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000142 RID: 322 RVA: 0x00004104 File Offset: 0x00002304
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000143 RID: 323 RVA: 0x00004128 File Offset: 0x00002328
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000144 RID: 324 RVA: 0x0000414C File Offset: 0x0000234C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000145 RID: 325 RVA: 0x00004170 File Offset: 0x00002370
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000146 RID: 326 RVA: 0x00004194 File Offset: 0x00002394
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x06000147 RID: 327 RVA: 0x000041B8 File Offset: 0x000023B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000148 RID: 328 RVA: 0x000041DC File Offset: 0x000023DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000149 RID: 329 RVA: 0x00004200 File Offset: 0x00002400
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x0600014A RID: 330 RVA: 0x00004224 File Offset: 0x00002424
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
