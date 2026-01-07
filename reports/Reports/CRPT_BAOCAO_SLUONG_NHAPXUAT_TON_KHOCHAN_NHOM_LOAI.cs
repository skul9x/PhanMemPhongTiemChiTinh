using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200008A RID: 138
	public class CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI : ReportClass
	{
		// Token: 0x170005FA RID: 1530
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x0000FDE8 File Offset: 0x0000DFE8
		// (set) Token: 0x0600089E RID: 2206 RVA: 0x0000FDFF File Offset: 0x0000DFFF
		public override string ResourceName
		{
			get
			{
				return "CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x0600089F RID: 2207 RVA: 0x0000FE04 File Offset: 0x0000E004
		// (set) Token: 0x060008A0 RID: 2208 RVA: 0x0000FE17 File Offset: 0x0000E017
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

		// Token: 0x170005FC RID: 1532
		// (get) Token: 0x060008A1 RID: 2209 RVA: 0x0000FE1C File Offset: 0x0000E01C
		// (set) Token: 0x060008A2 RID: 2210 RVA: 0x0000FE33 File Offset: 0x0000E033
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.CRPT_BAOCAO_SLUONG_NHAPXUAT_TON_KHOCHAN_NHOM_LOAI.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005FD RID: 1533
		// (get) Token: 0x060008A3 RID: 2211 RVA: 0x0000FE38 File Offset: 0x0000E038
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170005FE RID: 1534
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x0000FE5C File Offset: 0x0000E05C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170005FF RID: 1535
		// (get) Token: 0x060008A5 RID: 2213 RVA: 0x0000FE80 File Offset: 0x0000E080
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000600 RID: 1536
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x0000FEA4 File Offset: 0x0000E0A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000601 RID: 1537
		// (get) Token: 0x060008A7 RID: 2215 RVA: 0x0000FEC8 File Offset: 0x0000E0C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000602 RID: 1538
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x0000FEEC File Offset: 0x0000E0EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000603 RID: 1539
		// (get) Token: 0x060008A9 RID: 2217 RVA: 0x0000FF10 File Offset: 0x0000E110
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x0000FF34 File Offset: 0x0000E134
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x060008AB RID: 2219 RVA: 0x0000FF58 File Offset: 0x0000E158
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x0000FF7C File Offset: 0x0000E17C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000607 RID: 1543
		// (get) Token: 0x060008AD RID: 2221 RVA: 0x0000FFA0 File Offset: 0x0000E1A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000608 RID: 1544
		// (get) Token: 0x060008AE RID: 2222 RVA: 0x0000FFC4 File Offset: 0x0000E1C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x060008AF RID: 2223 RVA: 0x0000FFE8 File Offset: 0x0000E1E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x060008B0 RID: 2224 RVA: 0x0001000C File Offset: 0x0000E20C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700060B RID: 1547
		// (get) Token: 0x060008B1 RID: 2225 RVA: 0x00010030 File Offset: 0x0000E230
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700060C RID: 1548
		// (get) Token: 0x060008B2 RID: 2226 RVA: 0x00010054 File Offset: 0x0000E254
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700060D RID: 1549
		// (get) Token: 0x060008B3 RID: 2227 RVA: 0x00010078 File Offset: 0x0000E278
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700060E RID: 1550
		// (get) Token: 0x060008B4 RID: 2228 RVA: 0x0001009C File Offset: 0x0000E29C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x1700060F RID: 1551
		// (get) Token: 0x060008B5 RID: 2229 RVA: 0x000100C0 File Offset: 0x0000E2C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000610 RID: 1552
		// (get) Token: 0x060008B6 RID: 2230 RVA: 0x000100E4 File Offset: 0x0000E2E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x060008B7 RID: 2231 RVA: 0x00010108 File Offset: 0x0000E308
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000612 RID: 1554
		// (get) Token: 0x060008B8 RID: 2232 RVA: 0x0001012C File Offset: 0x0000E32C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000613 RID: 1555
		// (get) Token: 0x060008B9 RID: 2233 RVA: 0x00010150 File Offset: 0x0000E350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x060008BA RID: 2234 RVA: 0x00010174 File Offset: 0x0000E374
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
