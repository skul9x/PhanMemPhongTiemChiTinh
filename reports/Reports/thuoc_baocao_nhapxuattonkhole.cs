using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000064 RID: 100
	public class thuoc_baocao_nhapxuattonkhole : ReportClass
	{
		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06000650 RID: 1616 RVA: 0x0000C304 File Offset: 0x0000A504
		// (set) Token: 0x06000651 RID: 1617 RVA: 0x0000C31B File Offset: 0x0000A51B
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapxuattonkhole.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0000C320 File Offset: 0x0000A520
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x0000C333 File Offset: 0x0000A533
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

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x0000C338 File Offset: 0x0000A538
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x0000C34F File Offset: 0x0000A54F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapxuattonkhole.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x0000C354 File Offset: 0x0000A554
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06000657 RID: 1623 RVA: 0x0000C378 File Offset: 0x0000A578
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06000658 RID: 1624 RVA: 0x0000C39C File Offset: 0x0000A59C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06000659 RID: 1625 RVA: 0x0000C3C0 File Offset: 0x0000A5C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600065A RID: 1626 RVA: 0x0000C3E4 File Offset: 0x0000A5E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x0600065B RID: 1627 RVA: 0x0000C408 File Offset: 0x0000A608
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000C42C File Offset: 0x0000A62C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x0000C450 File Offset: 0x0000A650
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0000C474 File Offset: 0x0000A674
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x0600065F RID: 1631 RVA: 0x0000C498 File Offset: 0x0000A698
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000C4BC File Offset: 0x0000A6BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06000661 RID: 1633 RVA: 0x0000C4E0 File Offset: 0x0000A6E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0000C504 File Offset: 0x0000A704
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06000663 RID: 1635 RVA: 0x0000C528 File Offset: 0x0000A728
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000C54C File Offset: 0x0000A74C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06000665 RID: 1637 RVA: 0x0000C570 File Offset: 0x0000A770
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000478 RID: 1144
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0000C594 File Offset: 0x0000A794
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000479 RID: 1145
		// (get) Token: 0x06000667 RID: 1639 RVA: 0x0000C5B8 File Offset: 0x0000A7B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x1700047A RID: 1146
		// (get) Token: 0x06000668 RID: 1640 RVA: 0x0000C5DC File Offset: 0x0000A7DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06000669 RID: 1641 RVA: 0x0000C600 File Offset: 0x0000A800
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x0600066A RID: 1642 RVA: 0x0000C624 File Offset: 0x0000A824
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x0600066B RID: 1643 RVA: 0x0000C648 File Offset: 0x0000A848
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
