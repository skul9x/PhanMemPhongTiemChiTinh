using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000018 RID: 24
	public class baocao_chidinhcls_chitiet : ReportClass
	{
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000463C File Offset: 0x0000283C
		// (set) Token: 0x06000177 RID: 375 RVA: 0x00004653 File Offset: 0x00002853
		public override string ResourceName
		{
			get
			{
				return "baocao_chidinhcls_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x06000178 RID: 376 RVA: 0x00004658 File Offset: 0x00002858
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000466B File Offset: 0x0000286B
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

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00004670 File Offset: 0x00002870
		// (set) Token: 0x0600017B RID: 379 RVA: 0x00004687 File Offset: 0x00002887
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_chidinhcls_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000468C File Offset: 0x0000288C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x0600017D RID: 381 RVA: 0x000046B0 File Offset: 0x000028B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x0600017E RID: 382 RVA: 0x000046D4 File Offset: 0x000028D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x0600017F RID: 383 RVA: 0x000046F8 File Offset: 0x000028F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700010E RID: 270
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000471C File Offset: 0x0000291C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700010F RID: 271
		// (get) Token: 0x06000181 RID: 385 RVA: 0x00004740 File Offset: 0x00002940
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000182 RID: 386 RVA: 0x00004764 File Offset: 0x00002964
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000183 RID: 387 RVA: 0x00004788 File Offset: 0x00002988
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000184 RID: 388 RVA: 0x000047AC File Offset: 0x000029AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000185 RID: 389 RVA: 0x000047D0 File Offset: 0x000029D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000186 RID: 390 RVA: 0x000047F4 File Offset: 0x000029F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00004818 File Offset: 0x00002A18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000483C File Offset: 0x00002A3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000117 RID: 279
		// (get) Token: 0x06000189 RID: 393 RVA: 0x00004860 File Offset: 0x00002A60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000118 RID: 280
		// (get) Token: 0x0600018A RID: 394 RVA: 0x00004884 File Offset: 0x00002A84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000119 RID: 281
		// (get) Token: 0x0600018B RID: 395 RVA: 0x000048A8 File Offset: 0x00002AA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700011A RID: 282
		// (get) Token: 0x0600018C RID: 396 RVA: 0x000048CC File Offset: 0x00002ACC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TONGTIEN_CHU
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
