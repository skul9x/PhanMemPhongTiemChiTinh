using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003A RID: 58
	public class thuoc_noitru_phieutonghopthuocnoitru : ReportClass
	{
		// Token: 0x17000285 RID: 645
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00007D8C File Offset: 0x00005F8C
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00007DA3 File Offset: 0x00005FA3
		public override string ResourceName
		{
			get
			{
				return "thuoc_noitru_phieutonghopthuocnoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00007DA8 File Offset: 0x00005FA8
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00007DBB File Offset: 0x00005FBB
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

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00007DC0 File Offset: 0x00005FC0
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00007DD7 File Offset: 0x00005FD7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_noitru_phieutonghopthuocnoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00007DDC File Offset: 0x00005FDC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x060003A5 RID: 933 RVA: 0x00007E00 File Offset: 0x00006000
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00007E24 File Offset: 0x00006024
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x060003A7 RID: 935 RVA: 0x00007E48 File Offset: 0x00006048
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00007E6C File Offset: 0x0000606C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x00007E90 File Offset: 0x00006090
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00007EB4 File Offset: 0x000060B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x060003AB RID: 939 RVA: 0x00007ED8 File Offset: 0x000060D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00007EFC File Offset: 0x000060FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00007F20 File Offset: 0x00006120
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00007F44 File Offset: 0x00006144
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LOAI_LINH
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x060003AF RID: 943 RVA: 0x00007F68 File Offset: 0x00006168
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NgayLinhThuoc
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00007F8C File Offset: 0x0000618C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
