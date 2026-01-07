using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005E RID: 94
	public class thuoc_thethuoc_khochan : ReportClass
	{
		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x060005DA RID: 1498 RVA: 0x0000B65C File Offset: 0x0000985C
		// (set) Token: 0x060005DB RID: 1499 RVA: 0x0000B673 File Offset: 0x00009873
		public override string ResourceName
		{
			get
			{
				return "thuoc_thethuoc_khochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x060005DC RID: 1500 RVA: 0x0000B678 File Offset: 0x00009878
		// (set) Token: 0x060005DD RID: 1501 RVA: 0x0000B68B File Offset: 0x0000988B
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

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x060005DE RID: 1502 RVA: 0x0000B690 File Offset: 0x00009890
		// (set) Token: 0x060005DF RID: 1503 RVA: 0x0000B6A7 File Offset: 0x000098A7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_thethuoc_khochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x060005E0 RID: 1504 RVA: 0x0000B6AC File Offset: 0x000098AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x0000B6D0 File Offset: 0x000098D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060005E2 RID: 1506 RVA: 0x0000B6F4 File Offset: 0x000098F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x0000B718 File Offset: 0x00009918
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060005E4 RID: 1508 RVA: 0x0000B73C File Offset: 0x0000993C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060005E5 RID: 1509 RVA: 0x0000B760 File Offset: 0x00009960
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060005E6 RID: 1510 RVA: 0x0000B784 File Offset: 0x00009984
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0000B7A8 File Offset: 0x000099A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0000B7CC File Offset: 0x000099CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0000B7F0 File Offset: 0x000099F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0000B814 File Offset: 0x00009A14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0000B838 File Offset: 0x00009A38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0000B85C File Offset: 0x00009A5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x0000B880 File Offset: 0x00009A80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x0000B8A4 File Offset: 0x00009AA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060005EF RID: 1519 RVA: 0x0000B8C8 File Offset: 0x00009AC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0000B8EC File Offset: 0x00009AEC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060005F1 RID: 1521 RVA: 0x0000B910 File Offset: 0x00009B10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0000B934 File Offset: 0x00009B34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0000B958 File Offset: 0x00009B58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060005F4 RID: 1524 RVA: 0x0000B97C File Offset: 0x00009B7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0000B9A0 File Offset: 0x00009BA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0000B9C4 File Offset: 0x00009BC4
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
