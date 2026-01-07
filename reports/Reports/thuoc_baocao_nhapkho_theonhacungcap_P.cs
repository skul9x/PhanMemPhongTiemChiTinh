using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000042 RID: 66
	public class thuoc_baocao_nhapkho_theonhacungcap_P : ReportClass
	{
		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600041E RID: 1054 RVA: 0x00008A4C File Offset: 0x00006C4C
		// (set) Token: 0x0600041F RID: 1055 RVA: 0x00008A63 File Offset: 0x00006C63
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapkho_theonhacungcap_P.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000420 RID: 1056 RVA: 0x00008A68 File Offset: 0x00006C68
		// (set) Token: 0x06000421 RID: 1057 RVA: 0x00008A7B File Offset: 0x00006C7B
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

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000422 RID: 1058 RVA: 0x00008A80 File Offset: 0x00006C80
		// (set) Token: 0x06000423 RID: 1059 RVA: 0x00008A97 File Offset: 0x00006C97
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapkho_theonhacungcap_P.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06000424 RID: 1060 RVA: 0x00008A9C File Offset: 0x00006C9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06000425 RID: 1061 RVA: 0x00008AC0 File Offset: 0x00006CC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06000426 RID: 1062 RVA: 0x00008AE4 File Offset: 0x00006CE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06000427 RID: 1063 RVA: 0x00008B08 File Offset: 0x00006D08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06000428 RID: 1064 RVA: 0x00008B2C File Offset: 0x00006D2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x00008B50 File Offset: 0x00006D50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600042A RID: 1066 RVA: 0x00008B74 File Offset: 0x00006D74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x00008B98 File Offset: 0x00006D98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600042C RID: 1068 RVA: 0x00008BBC File Offset: 0x00006DBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x00008BE0 File Offset: 0x00006DE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x0600042E RID: 1070 RVA: 0x00008C04 File Offset: 0x00006E04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x00008C28 File Offset: 0x00006E28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x06000430 RID: 1072 RVA: 0x00008C4C File Offset: 0x00006E4C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x00008C70 File Offset: 0x00006E70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000432 RID: 1074 RVA: 0x00008C94 File Offset: 0x00006E94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ColName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x00008CB8 File Offset: 0x00006EB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoaTCKT
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x00008CDC File Offset: 0x00006EDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TongSoTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x00008D00 File Offset: 0x00006F00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiBanGiao
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x00008D24 File Offset: 0x00006F24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiNhanBanGiao
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00008D48 File Offset: 0x00006F48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x06000438 RID: 1080 RVA: 0x00008D6C File Offset: 0x00006F6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00008D90 File Offset: 0x00006F90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x0600043A RID: 1082 RVA: 0x00008DB4 File Offset: 0x00006FB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x00008DD8 File Offset: 0x00006FD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x0600043C RID: 1084 RVA: 0x00008DFC File Offset: 0x00006FFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x0600043D RID: 1085 RVA: 0x00008E20 File Offset: 0x00007020
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x00008E44 File Offset: 0x00007044
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[17];
			}
		}

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x0600043F RID: 1087 RVA: 0x00008E68 File Offset: 0x00007068
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[18];
			}
		}

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00008E8C File Offset: 0x0000708C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[19];
			}
		}
	}
}
