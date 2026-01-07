using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008C RID: 140
	public class CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI1 : ReportClass
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x060008C5 RID: 2245 RVA: 0x00010238 File Offset: 0x0000E438
		// (set) Token: 0x060008C6 RID: 2246 RVA: 0x0001024F File Offset: 0x0000E44F
		public override string ResourceName
		{
			get
			{
				return "CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000619 RID: 1561
		// (get) Token: 0x060008C7 RID: 2247 RVA: 0x00010254 File Offset: 0x0000E454
		// (set) Token: 0x060008C8 RID: 2248 RVA: 0x00010267 File Offset: 0x0000E467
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

		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x060008C9 RID: 2249 RVA: 0x0001026C File Offset: 0x0000E46C
		// (set) Token: 0x060008CA RID: 2250 RVA: 0x00010283 File Offset: 0x0000E483
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700061B RID: 1563
		// (get) Token: 0x060008CB RID: 2251 RVA: 0x00010288 File Offset: 0x0000E488
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700061C RID: 1564
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x000102AC File Offset: 0x0000E4AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700061D RID: 1565
		// (get) Token: 0x060008CD RID: 2253 RVA: 0x000102D0 File Offset: 0x0000E4D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700061E RID: 1566
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x000102F4 File Offset: 0x0000E4F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x060008CF RID: 2255 RVA: 0x00010318 File Offset: 0x0000E518
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000620 RID: 1568
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x0001033C File Offset: 0x0000E53C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000621 RID: 1569
		// (get) Token: 0x060008D1 RID: 2257 RVA: 0x00010360 File Offset: 0x0000E560
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000622 RID: 1570
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x00010384 File Offset: 0x0000E584
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000623 RID: 1571
		// (get) Token: 0x060008D3 RID: 2259 RVA: 0x000103A8 File Offset: 0x0000E5A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000624 RID: 1572
		// (get) Token: 0x060008D4 RID: 2260 RVA: 0x000103CC File Offset: 0x0000E5CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000625 RID: 1573
		// (get) Token: 0x060008D5 RID: 2261 RVA: 0x000103F0 File Offset: 0x0000E5F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000626 RID: 1574
		// (get) Token: 0x060008D6 RID: 2262 RVA: 0x00010414 File Offset: 0x0000E614
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000627 RID: 1575
		// (get) Token: 0x060008D7 RID: 2263 RVA: 0x00010438 File Offset: 0x0000E638
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000628 RID: 1576
		// (get) Token: 0x060008D8 RID: 2264 RVA: 0x0001045C File Offset: 0x0000E65C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000629 RID: 1577
		// (get) Token: 0x060008D9 RID: 2265 RVA: 0x00010480 File Offset: 0x0000E680
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700062A RID: 1578
		// (get) Token: 0x060008DA RID: 2266 RVA: 0x000104A4 File Offset: 0x0000E6A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700062B RID: 1579
		// (get) Token: 0x060008DB RID: 2267 RVA: 0x000104C8 File Offset: 0x0000E6C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700062C RID: 1580
		// (get) Token: 0x060008DC RID: 2268 RVA: 0x000104EC File Offset: 0x0000E6EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x060008DD RID: 2269 RVA: 0x00010510 File Offset: 0x0000E710
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x060008DE RID: 2270 RVA: 0x00010534 File Offset: 0x0000E734
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x1700062F RID: 1583
		// (get) Token: 0x060008DF RID: 2271 RVA: 0x00010558 File Offset: 0x0000E758
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000630 RID: 1584
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x0001057C File Offset: 0x0000E77C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000631 RID: 1585
		// (get) Token: 0x060008E1 RID: 2273 RVA: 0x000105A0 File Offset: 0x0000E7A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000632 RID: 1586
		// (get) Token: 0x060008E2 RID: 2274 RVA: 0x000105C4 File Offset: 0x0000E7C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}
	}
}
