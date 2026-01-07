using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000070 RID: 112
	public class BCTongHopKhoLeKhongNhom : ReportClass
	{
		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x060006FB RID: 1787 RVA: 0x0000D430 File Offset: 0x0000B630
		// (set) Token: 0x060006FC RID: 1788 RVA: 0x0000D447 File Offset: 0x0000B647
		public override string ResourceName
		{
			get
			{
				return "BCTongHopKhoLeKhongNhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060006FD RID: 1789 RVA: 0x0000D44C File Offset: 0x0000B64C
		// (set) Token: 0x060006FE RID: 1790 RVA: 0x0000D45F File Offset: 0x0000B65F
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

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x0000D464 File Offset: 0x0000B664
		// (set) Token: 0x06000700 RID: 1792 RVA: 0x0000D47B File Offset: 0x0000B67B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BCTongHopKhoLeKhongNhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x0000D480 File Offset: 0x0000B680
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0000D4A4 File Offset: 0x0000B6A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x0000D4C8 File Offset: 0x0000B6C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0000D4EC File Offset: 0x0000B6EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x0000D510 File Offset: 0x0000B710
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0000D534 File Offset: 0x0000B734
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_KhoaPhong
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x0000D558 File Offset: 0x0000B758
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x0000D57C File Offset: 0x0000B77C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x0000D5A0 File Offset: 0x0000B7A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x0000D5C4 File Offset: 0x0000B7C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x0000D5E8 File Offset: 0x0000B7E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0000D60C File Offset: 0x0000B80C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x0000D630 File Offset: 0x0000B830
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0000D654 File Offset: 0x0000B854
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
