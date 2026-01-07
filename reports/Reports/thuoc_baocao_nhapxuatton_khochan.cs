using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000132 RID: 306
	public class thuoc_baocao_nhapxuatton_khochan : ReportClass
	{
		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06001268 RID: 4712 RVA: 0x0001F034 File Offset: 0x0001D234
		// (set) Token: 0x06001269 RID: 4713 RVA: 0x0001F04B File Offset: 0x0001D24B
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapxuatton_khochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x0600126A RID: 4714 RVA: 0x0001F050 File Offset: 0x0001D250
		// (set) Token: 0x0600126B RID: 4715 RVA: 0x0001F063 File Offset: 0x0001D263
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

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x0600126C RID: 4716 RVA: 0x0001F068 File Offset: 0x0001D268
		// (set) Token: 0x0600126D RID: 4717 RVA: 0x0001F07F File Offset: 0x0001D27F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapxuatton_khochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C80 RID: 3200
		// (get) Token: 0x0600126E RID: 4718 RVA: 0x0001F084 File Offset: 0x0001D284
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C81 RID: 3201
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0001F0A8 File Offset: 0x0001D2A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C82 RID: 3202
		// (get) Token: 0x06001270 RID: 4720 RVA: 0x0001F0CC File Offset: 0x0001D2CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C83 RID: 3203
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0001F0F0 File Offset: 0x0001D2F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C84 RID: 3204
		// (get) Token: 0x06001272 RID: 4722 RVA: 0x0001F114 File Offset: 0x0001D314
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0001F138 File Offset: 0x0001D338
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x06001274 RID: 4724 RVA: 0x0001F15C File Offset: 0x0001D35C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0001F180 File Offset: 0x0001D380
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06001276 RID: 4726 RVA: 0x0001F1A4 File Offset: 0x0001D3A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x0001F1C8 File Offset: 0x0001D3C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x06001278 RID: 4728 RVA: 0x0001F1EC File Offset: 0x0001D3EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x0001F210 File Offset: 0x0001D410
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x0600127A RID: 4730 RVA: 0x0001F234 File Offset: 0x0001D434
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0001F258 File Offset: 0x0001D458
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000C8E RID: 3214
		// (get) Token: 0x0600127C RID: 4732 RVA: 0x0001F27C File Offset: 0x0001D47C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000C8F RID: 3215
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x0001F2A0 File Offset: 0x0001D4A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000C90 RID: 3216
		// (get) Token: 0x0600127E RID: 4734 RVA: 0x0001F2C4 File Offset: 0x0001D4C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000C91 RID: 3217
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x0001F2E8 File Offset: 0x0001D4E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000C92 RID: 3218
		// (get) Token: 0x06001280 RID: 4736 RVA: 0x0001F30C File Offset: 0x0001D50C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000C93 RID: 3219
		// (get) Token: 0x06001281 RID: 4737 RVA: 0x0001F330 File Offset: 0x0001D530
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000C94 RID: 3220
		// (get) Token: 0x06001282 RID: 4738 RVA: 0x0001F354 File Offset: 0x0001D554
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000C95 RID: 3221
		// (get) Token: 0x06001283 RID: 4739 RVA: 0x0001F378 File Offset: 0x0001D578
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x17000C96 RID: 3222
		// (get) Token: 0x06001284 RID: 4740 RVA: 0x0001F39C File Offset: 0x0001D59C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[17];
			}
		}
	}
}
