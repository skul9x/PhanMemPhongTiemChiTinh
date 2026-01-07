using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200006E RID: 110
	public class BCSoLuongNhapXuatTonKhoChan_HD : ReportClass
	{
		// Token: 0x170004C4 RID: 1220
		// (get) Token: 0x060006DB RID: 1755 RVA: 0x0000D100 File Offset: 0x0000B300
		// (set) Token: 0x060006DC RID: 1756 RVA: 0x0000D117 File Offset: 0x0000B317
		public override string ResourceName
		{
			get
			{
				return "BCSoLuongNhapXuatTonKhoChan_HD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004C5 RID: 1221
		// (get) Token: 0x060006DD RID: 1757 RVA: 0x0000D11C File Offset: 0x0000B31C
		// (set) Token: 0x060006DE RID: 1758 RVA: 0x0000D12F File Offset: 0x0000B32F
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

		// Token: 0x170004C6 RID: 1222
		// (get) Token: 0x060006DF RID: 1759 RVA: 0x0000D134 File Offset: 0x0000B334
		// (set) Token: 0x060006E0 RID: 1760 RVA: 0x0000D14B File Offset: 0x0000B34B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BCSoLuongNhapXuatTonKhoChan_HD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004C7 RID: 1223
		// (get) Token: 0x060006E1 RID: 1761 RVA: 0x0000D150 File Offset: 0x0000B350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170004C8 RID: 1224
		// (get) Token: 0x060006E2 RID: 1762 RVA: 0x0000D174 File Offset: 0x0000B374
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x060006E3 RID: 1763 RVA: 0x0000D198 File Offset: 0x0000B398
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x060006E4 RID: 1764 RVA: 0x0000D1BC File Offset: 0x0000B3BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170004CB RID: 1227
		// (get) Token: 0x060006E5 RID: 1765 RVA: 0x0000D1E0 File Offset: 0x0000B3E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x060006E6 RID: 1766 RVA: 0x0000D204 File Offset: 0x0000B404
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x060006E7 RID: 1767 RVA: 0x0000D228 File Offset: 0x0000B428
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x060006E8 RID: 1768 RVA: 0x0000D24C File Offset: 0x0000B44C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_khoaPhong
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x060006E9 RID: 1769 RVA: 0x0000D270 File Offset: 0x0000B470
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0000D294 File Offset: 0x0000B494
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0000D2B8 File Offset: 0x0000B4B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x060006EC RID: 1772 RVA: 0x0000D2DC File Offset: 0x0000B4DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x060006ED RID: 1773 RVA: 0x0000D300 File Offset: 0x0000B500
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x060006EE RID: 1774 RVA: 0x0000D324 File Offset: 0x0000B524
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x060006EF RID: 1775 RVA: 0x0000D348 File Offset: 0x0000B548
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x060006F0 RID: 1776 RVA: 0x0000D36C File Offset: 0x0000B56C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
