using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000088 RID: 136
	public class BHYT_InPhoi : ReportClass
	{
		// Token: 0x170005E2 RID: 1506
		// (get) Token: 0x0600087B RID: 2171 RVA: 0x0000FA70 File Offset: 0x0000DC70
		// (set) Token: 0x0600087C RID: 2172 RVA: 0x0000FA87 File Offset: 0x0000DC87
		public override string ResourceName
		{
			get
			{
				return "BHYT_InPhoi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x0600087D RID: 2173 RVA: 0x0000FA8C File Offset: 0x0000DC8C
		// (set) Token: 0x0600087E RID: 2174 RVA: 0x0000FA9F File Offset: 0x0000DC9F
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

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600087F RID: 2175 RVA: 0x0000FAA4 File Offset: 0x0000DCA4
		// (set) Token: 0x06000880 RID: 2176 RVA: 0x0000FABB File Offset: 0x0000DCBB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_InPhoi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170005E5 RID: 1509
		// (get) Token: 0x06000881 RID: 2177 RVA: 0x0000FAC0 File Offset: 0x0000DCC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x06000882 RID: 2178 RVA: 0x0000FAE4 File Offset: 0x0000DCE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x06000883 RID: 2179 RVA: 0x0000FB08 File Offset: 0x0000DD08
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170005E8 RID: 1512
		// (get) Token: 0x06000884 RID: 2180 RVA: 0x0000FB2C File Offset: 0x0000DD2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170005E9 RID: 1513
		// (get) Token: 0x06000885 RID: 2181 RVA: 0x0000FB50 File Offset: 0x0000DD50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170005EA RID: 1514
		// (get) Token: 0x06000886 RID: 2182 RVA: 0x0000FB74 File Offset: 0x0000DD74
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170005EB RID: 1515
		// (get) Token: 0x06000887 RID: 2183 RVA: 0x0000FB98 File Offset: 0x0000DD98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x06000888 RID: 2184 RVA: 0x0000FBBC File Offset: 0x0000DDBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x06000889 RID: 2185 RVA: 0x0000FBE0 File Offset: 0x0000DDE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x0600088A RID: 2186 RVA: 0x0000FC04 File Offset: 0x0000DE04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170005EF RID: 1519
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x0000FC28 File Offset: 0x0000DE28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x0600088C RID: 2188 RVA: 0x0000FC4C File Offset: 0x0000DE4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x0600088D RID: 2189 RVA: 0x0000FC70 File Offset: 0x0000DE70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_Thanhtien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x0000FC94 File Offset: 0x0000DE94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BH
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x0000FCB8 File Offset: 0x0000DEB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06000890 RID: 2192 RVA: 0x0000FCDC File Offset: 0x0000DEDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_Khac
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170005F5 RID: 1525
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x0000FD00 File Offset: 0x0000DF00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170005F6 RID: 1526
		// (get) Token: 0x06000892 RID: 2194 RVA: 0x0000FD24 File Offset: 0x0000DF24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
