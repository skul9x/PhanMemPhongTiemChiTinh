using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000086 RID: 134
	public class BHYT_79A_TH : ReportClass
	{
		// Token: 0x170005C9 RID: 1481
		// (get) Token: 0x06000858 RID: 2136 RVA: 0x0000F6D4 File Offset: 0x0000D8D4
		// (set) Token: 0x06000859 RID: 2137 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		public override string ResourceName
		{
			get
			{
				return "BHYT_79A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005CA RID: 1482
		// (get) Token: 0x0600085A RID: 2138 RVA: 0x0000F6F0 File Offset: 0x0000D8F0
		// (set) Token: 0x0600085B RID: 2139 RVA: 0x0000F703 File Offset: 0x0000D903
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

		// Token: 0x170005CB RID: 1483
		// (get) Token: 0x0600085C RID: 2140 RVA: 0x0000F708 File Offset: 0x0000D908
		// (set) Token: 0x0600085D RID: 2141 RVA: 0x0000F71F File Offset: 0x0000D91F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_79A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x0600085E RID: 2142 RVA: 0x0000F724 File Offset: 0x0000D924
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x0600085F RID: 2143 RVA: 0x0000F748 File Offset: 0x0000D948
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06000860 RID: 2144 RVA: 0x0000F76C File Offset: 0x0000D96C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170005CF RID: 1487
		// (get) Token: 0x06000861 RID: 2145 RVA: 0x0000F790 File Offset: 0x0000D990
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x06000862 RID: 2146 RVA: 0x0000F7B4 File Offset: 0x0000D9B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x0000F7D8 File Offset: 0x0000D9D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x06000864 RID: 2148 RVA: 0x0000F7FC File Offset: 0x0000D9FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x06000865 RID: 2149 RVA: 0x0000F820 File Offset: 0x0000DA20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170005D4 RID: 1492
		// (get) Token: 0x06000866 RID: 2150 RVA: 0x0000F844 File Offset: 0x0000DA44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170005D5 RID: 1493
		// (get) Token: 0x06000867 RID: 2151 RVA: 0x0000F868 File Offset: 0x0000DA68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TITLE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170005D6 RID: 1494
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x0000F88C File Offset: 0x0000DA8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170005D7 RID: 1495
		// (get) Token: 0x06000869 RID: 2153 RVA: 0x0000F8B0 File Offset: 0x0000DAB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170005D8 RID: 1496
		// (get) Token: 0x0600086A RID: 2154 RVA: 0x0000F8D4 File Offset: 0x0000DAD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170005D9 RID: 1497
		// (get) Token: 0x0600086B RID: 2155 RVA: 0x0000F8F8 File Offset: 0x0000DAF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170005DA RID: 1498
		// (get) Token: 0x0600086C RID: 2156 RVA: 0x0000F91C File Offset: 0x0000DB1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170005DB RID: 1499
		// (get) Token: 0x0600086D RID: 2157 RVA: 0x0000F940 File Offset: 0x0000DB40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170005DC RID: 1500
		// (get) Token: 0x0600086E RID: 2158 RVA: 0x0000F964 File Offset: 0x0000DB64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170005DD RID: 1501
		// (get) Token: 0x0600086F RID: 2159 RVA: 0x0000F988 File Offset: 0x0000DB88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170005DE RID: 1502
		// (get) Token: 0x06000870 RID: 2160 RVA: 0x0000F9AC File Offset: 0x0000DBAC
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
