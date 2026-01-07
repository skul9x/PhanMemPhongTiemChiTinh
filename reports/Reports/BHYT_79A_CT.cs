using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000084 RID: 132
	public class BHYT_79A_CT : ReportClass
	{
		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x0000F338 File Offset: 0x0000D538
		// (set) Token: 0x06000836 RID: 2102 RVA: 0x0000F34F File Offset: 0x0000D54F
		public override string ResourceName
		{
			get
			{
				return "BHYT_79A_CT.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x0000F354 File Offset: 0x0000D554
		// (set) Token: 0x06000838 RID: 2104 RVA: 0x0000F367 File Offset: 0x0000D567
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

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x0000F36C File Offset: 0x0000D56C
		// (set) Token: 0x0600083A RID: 2106 RVA: 0x0000F383 File Offset: 0x0000D583
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_79A_CT.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600083B RID: 2107 RVA: 0x0000F388 File Offset: 0x0000D588
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0000F3AC File Offset: 0x0000D5AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x0600083D RID: 2109 RVA: 0x0000F3D0 File Offset: 0x0000D5D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0000F3F4 File Offset: 0x0000D5F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x0600083F RID: 2111 RVA: 0x0000F418 File Offset: 0x0000D618
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x0000F43C File Offset: 0x0000D63C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0000F460 File Offset: 0x0000D660
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06000842 RID: 2114 RVA: 0x0000F484 File Offset: 0x0000D684
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x0000F4A8 File Offset: 0x0000D6A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x0000F4CC File Offset: 0x0000D6CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TITLE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06000845 RID: 2117 RVA: 0x0000F4F0 File Offset: 0x0000D6F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x0000F514 File Offset: 0x0000D714
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06000847 RID: 2119 RVA: 0x0000F538 File Offset: 0x0000D738
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06000848 RID: 2120 RVA: 0x0000F55C File Offset: 0x0000D75C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x06000849 RID: 2121 RVA: 0x0000F580 File Offset: 0x0000D780
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x0600084A RID: 2122 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x0600084B RID: 2123 RVA: 0x0000F5C8 File Offset: 0x0000D7C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170005C4 RID: 1476
		// (get) Token: 0x0600084C RID: 2124 RVA: 0x0000F5EC File Offset: 0x0000D7EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170005C5 RID: 1477
		// (get) Token: 0x0600084D RID: 2125 RVA: 0x0000F610 File Offset: 0x0000D810
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
