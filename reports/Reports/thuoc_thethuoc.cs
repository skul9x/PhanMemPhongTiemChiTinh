using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003E RID: 62
	public class thuoc_thethuoc : ReportClass
	{
		// Token: 0x170002AB RID: 683
		// (get) Token: 0x060003D8 RID: 984 RVA: 0x00008314 File Offset: 0x00006514
		// (set) Token: 0x060003D9 RID: 985 RVA: 0x0000832B File Offset: 0x0000652B
		public override string ResourceName
		{
			get
			{
				return "thuoc_thethuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002AC RID: 684
		// (get) Token: 0x060003DA RID: 986 RVA: 0x00008330 File Offset: 0x00006530
		// (set) Token: 0x060003DB RID: 987 RVA: 0x00008343 File Offset: 0x00006543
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

		// Token: 0x170002AD RID: 685
		// (get) Token: 0x060003DC RID: 988 RVA: 0x00008348 File Offset: 0x00006548
		// (set) Token: 0x060003DD RID: 989 RVA: 0x0000835F File Offset: 0x0000655F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_thethuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002AE RID: 686
		// (get) Token: 0x060003DE RID: 990 RVA: 0x00008364 File Offset: 0x00006564
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170002AF RID: 687
		// (get) Token: 0x060003DF RID: 991 RVA: 0x00008388 File Offset: 0x00006588
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x000083AC File Offset: 0x000065AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170002B1 RID: 689
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x000083D0 File Offset: 0x000065D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170002B2 RID: 690
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x000083F4 File Offset: 0x000065F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x00008418 File Offset: 0x00006618
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x0000843C File Offset: 0x0000663C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x00008460 File Offset: 0x00006660
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00008484 File Offset: 0x00006684
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x000084A8 File Offset: 0x000066A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x000084CC File Offset: 0x000066CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TieuDeBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x000084F0 File Offset: 0x000066F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenNhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170002BA RID: 698
		// (get) Token: 0x060003EA RID: 1002 RVA: 0x00008514 File Offset: 0x00006714
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170002BB RID: 699
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x00008538 File Offset: 0x00006738
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170002BC RID: 700
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000855C File Offset: 0x0000675C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170002BD RID: 701
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x00008580 File Offset: 0x00006780
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170002BE RID: 702
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x000085A4 File Offset: 0x000067A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170002BF RID: 703
		// (get) Token: 0x060003EF RID: 1007 RVA: 0x000085C8 File Offset: 0x000067C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x170002C0 RID: 704
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x000085EC File Offset: 0x000067EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x170002C1 RID: 705
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x00008610 File Offset: 0x00006810
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x170002C2 RID: 706
		// (get) Token: 0x060003F2 RID: 1010 RVA: 0x00008634 File Offset: 0x00006834
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x170002C3 RID: 707
		// (get) Token: 0x060003F3 RID: 1011 RVA: 0x00008658 File Offset: 0x00006858
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x170002C4 RID: 708
		// (get) Token: 0x060003F4 RID: 1012 RVA: 0x0000867C File Offset: 0x0000687C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[17];
			}
		}
	}
}
