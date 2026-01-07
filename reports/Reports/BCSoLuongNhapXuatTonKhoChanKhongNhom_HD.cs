using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200006C RID: 108
	public class BCSoLuongNhapXuatTonKhoChanKhongNhom_HD : ReportClass
	{
		// Token: 0x170004B0 RID: 1200
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x0000CE18 File Offset: 0x0000B018
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x0000CE2F File Offset: 0x0000B02F
		public override string ResourceName
		{
			get
			{
				return "BCSoLuongNhapXuatTonKhoChanKhongNhom_HD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004B1 RID: 1201
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x0000CE34 File Offset: 0x0000B034
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x0000CE47 File Offset: 0x0000B047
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

		// Token: 0x170004B2 RID: 1202
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x0000CE4C File Offset: 0x0000B04C
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x0000CE63 File Offset: 0x0000B063
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BCSoLuongNhapXuatTonKhoChanKhongNhom_HD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004B3 RID: 1203
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x0000CE68 File Offset: 0x0000B068
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170004B4 RID: 1204
		// (get) Token: 0x060006C4 RID: 1732 RVA: 0x0000CE8C File Offset: 0x0000B08C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170004B6 RID: 1206
		// (get) Token: 0x060006C6 RID: 1734 RVA: 0x0000CED4 File Offset: 0x0000B0D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170004B7 RID: 1207
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x0000CEF8 File Offset: 0x0000B0F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170004B8 RID: 1208
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0000CF1C File Offset: 0x0000B11C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_khoaPhong
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170004B9 RID: 1209
		// (get) Token: 0x060006C9 RID: 1737 RVA: 0x0000CF40 File Offset: 0x0000B140
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0000CF64 File Offset: 0x0000B164
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170004BB RID: 1211
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0000CF88 File Offset: 0x0000B188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170004BC RID: 1212
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0000CFAC File Offset: 0x0000B1AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170004BD RID: 1213
		// (get) Token: 0x060006CD RID: 1741 RVA: 0x0000CFD0 File Offset: 0x0000B1D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170004BE RID: 1214
		// (get) Token: 0x060006CE RID: 1742 RVA: 0x0000CFF4 File Offset: 0x0000B1F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170004BF RID: 1215
		// (get) Token: 0x060006CF RID: 1743 RVA: 0x0000D018 File Offset: 0x0000B218
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170004C0 RID: 1216
		// (get) Token: 0x060006D0 RID: 1744 RVA: 0x0000D03C File Offset: 0x0000B23C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
