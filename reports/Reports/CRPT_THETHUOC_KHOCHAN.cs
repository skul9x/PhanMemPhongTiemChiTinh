using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000060 RID: 96
	public class CRPT_THETHUOC_KHOCHAN : ReportClass
	{
		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0000BA88 File Offset: 0x00009C88
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0000BA9F File Offset: 0x00009C9F
		public override string ResourceName
		{
			get
			{
				return "CRPT_THETHUOC_KHOCHAN.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0000BAA4 File Offset: 0x00009CA4
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0000BAB7 File Offset: 0x00009CB7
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0000BABC File Offset: 0x00009CBC
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0000BAD3 File Offset: 0x00009CD3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.CRPT_THETHUOC_KHOCHAN.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06000607 RID: 1543 RVA: 0x0000BAD8 File Offset: 0x00009CD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06000608 RID: 1544 RVA: 0x0000BAFC File Offset: 0x00009CFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06000609 RID: 1545 RVA: 0x0000BB20 File Offset: 0x00009D20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x0000BB44 File Offset: 0x00009D44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x0600060B RID: 1547 RVA: 0x0000BB68 File Offset: 0x00009D68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x0000BB8C File Offset: 0x00009D8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x0600060D RID: 1549 RVA: 0x0000BBB0 File Offset: 0x00009DB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x0000BBD4 File Offset: 0x00009DD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x0600060F RID: 1551 RVA: 0x0000BBF8 File Offset: 0x00009DF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000436 RID: 1078
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0000BC1C File Offset: 0x00009E1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000437 RID: 1079
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0000BC40 File Offset: 0x00009E40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000438 RID: 1080
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0000BC64 File Offset: 0x00009E64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0000BC88 File Offset: 0x00009E88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0000BCAC File Offset: 0x00009EAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0000BCD0 File Offset: 0x00009ED0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0000BCF4 File Offset: 0x00009EF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x1700043D RID: 1085
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0000BD18 File Offset: 0x00009F18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x1700043E RID: 1086
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0000BD3C File Offset: 0x00009F3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x1700043F RID: 1087
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0000BD60 File Offset: 0x00009F60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000440 RID: 1088
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0000BD84 File Offset: 0x00009F84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000441 RID: 1089
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0000BDA8 File Offset: 0x00009FA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000442 RID: 1090
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0000BDCC File Offset: 0x00009FCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}
	}
}
