using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000062 RID: 98
	public class thuoc_baocao_nhapxuatton_khochan_theonhom : ReportClass
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x0000BE90 File Offset: 0x0000A090
		// (set) Token: 0x06000628 RID: 1576 RVA: 0x0000BEA7 File Offset: 0x0000A0A7
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapxuatton_khochan_theonhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x0000BEAC File Offset: 0x0000A0AC
		// (set) Token: 0x0600062A RID: 1578 RVA: 0x0000BEBF File Offset: 0x0000A0BF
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

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x0600062B RID: 1579 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
		// (set) Token: 0x0600062C RID: 1580 RVA: 0x0000BEDB File Offset: 0x0000A0DB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapxuatton_khochan_theonhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600062D RID: 1581 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600062E RID: 1582 RVA: 0x0000BF04 File Offset: 0x0000A104
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600062F RID: 1583 RVA: 0x0000BF28 File Offset: 0x0000A128
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x0000BF4C File Offset: 0x0000A14C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x0000BF70 File Offset: 0x0000A170
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000632 RID: 1586 RVA: 0x0000BF94 File Offset: 0x0000A194
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000633 RID: 1587 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x0000C000 File Offset: 0x0000A200
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x0000C024 File Offset: 0x0000A224
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000637 RID: 1591 RVA: 0x0000C048 File Offset: 0x0000A248
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06000638 RID: 1592 RVA: 0x0000C06C File Offset: 0x0000A26C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0000C090 File Offset: 0x0000A290
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0000C0D8 File Offset: 0x0000A2D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x0000C0FC File Offset: 0x0000A2FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600063D RID: 1597 RVA: 0x0000C120 File Offset: 0x0000A320
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600063E RID: 1598 RVA: 0x0000C144 File Offset: 0x0000A344
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x0600063F RID: 1599 RVA: 0x0000C168 File Offset: 0x0000A368
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06000640 RID: 1600 RVA: 0x0000C18C File Offset: 0x0000A38C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0000C1B0 File Offset: 0x0000A3B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0000C1F8 File Offset: 0x0000A3F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06000644 RID: 1604 RVA: 0x0000C21C File Offset: 0x0000A41C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06000645 RID: 1605 RVA: 0x0000C240 File Offset: 0x0000A440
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
