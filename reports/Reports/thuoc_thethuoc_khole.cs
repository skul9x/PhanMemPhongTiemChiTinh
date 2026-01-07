using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200005C RID: 92
	public class thuoc_thethuoc_khole : ReportClass
	{
		// Token: 0x170003F1 RID: 1009
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x0000B254 File Offset: 0x00009454
		// (set) Token: 0x060005B5 RID: 1461 RVA: 0x0000B26B File Offset: 0x0000946B
		public override string ResourceName
		{
			get
			{
				return "thuoc_thethuoc_khole.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003F2 RID: 1010
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x0000B270 File Offset: 0x00009470
		// (set) Token: 0x060005B7 RID: 1463 RVA: 0x0000B283 File Offset: 0x00009483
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

		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x0000B288 File Offset: 0x00009488
		// (set) Token: 0x060005B9 RID: 1465 RVA: 0x0000B29F File Offset: 0x0000949F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_thethuoc_khole.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0000B2A4 File Offset: 0x000094A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x0000B2C8 File Offset: 0x000094C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x0000B2EC File Offset: 0x000094EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170003F7 RID: 1015
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0000B310 File Offset: 0x00009510
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170003F8 RID: 1016
		// (get) Token: 0x060005BE RID: 1470 RVA: 0x0000B334 File Offset: 0x00009534
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170003F9 RID: 1017
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x0000B358 File Offset: 0x00009558
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170003FA RID: 1018
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x0000B37C File Offset: 0x0000957C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x060005C1 RID: 1473 RVA: 0x0000B3A0 File Offset: 0x000095A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x0000B3C4 File Offset: 0x000095C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x060005C3 RID: 1475 RVA: 0x0000B3E8 File Offset: 0x000095E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170003FE RID: 1022
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x0000B40C File Offset: 0x0000960C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060005C5 RID: 1477 RVA: 0x0000B430 File Offset: 0x00009630
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000400 RID: 1024
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x0000B454 File Offset: 0x00009654
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000401 RID: 1025
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x0000B478 File Offset: 0x00009678
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000402 RID: 1026
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x0000B49C File Offset: 0x0000969C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000403 RID: 1027
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x0000B4C0 File Offset: 0x000096C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000404 RID: 1028
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x0000B4E4 File Offset: 0x000096E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000405 RID: 1029
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x0000B508 File Offset: 0x00009708
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x060005CC RID: 1484 RVA: 0x0000B52C File Offset: 0x0000972C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x060005CD RID: 1485 RVA: 0x0000B550 File Offset: 0x00009750
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x060005CE RID: 1486 RVA: 0x0000B574 File Offset: 0x00009774
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x060005CF RID: 1487 RVA: 0x0000B598 File Offset: 0x00009798
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}
	}
}
