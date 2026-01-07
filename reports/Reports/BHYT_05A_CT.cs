using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000072 RID: 114
	public class BHYT_05A_CT : ReportClass
	{
		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x0000D718 File Offset: 0x0000B918
		// (set) Token: 0x0600071A RID: 1818 RVA: 0x0000D72F File Offset: 0x0000B92F
		public override string ResourceName
		{
			get
			{
				return "BHYT_05A_CT.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004EF RID: 1263
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0000D734 File Offset: 0x0000B934
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x0000D747 File Offset: 0x0000B947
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

		// Token: 0x170004F0 RID: 1264
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0000D74C File Offset: 0x0000B94C
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0000D763 File Offset: 0x0000B963
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_05A_CT.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170004F1 RID: 1265
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0000D768 File Offset: 0x0000B968
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0000D78C File Offset: 0x0000B98C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0000D7B0 File Offset: 0x0000B9B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0000D7D4 File Offset: 0x0000B9D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000723 RID: 1827 RVA: 0x0000D7F8 File Offset: 0x0000B9F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x0000D81C File Offset: 0x0000BA1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000725 RID: 1829 RVA: 0x0000D840 File Offset: 0x0000BA40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0000D864 File Offset: 0x0000BA64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170004F9 RID: 1273
		// (get) Token: 0x06000727 RID: 1831 RVA: 0x0000D888 File Offset: 0x0000BA88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection3
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170004FA RID: 1274
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x0000D8AC File Offset: 0x0000BAAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[9];
			}
		}

		// Token: 0x170004FB RID: 1275
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0000D8D0 File Offset: 0x0000BAD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[10];
			}
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x0000D8F4 File Offset: 0x0000BAF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[11];
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600072B RID: 1835 RVA: 0x0000D918 File Offset: 0x0000BB18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[12];
			}
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0000D93C File Offset: 0x0000BB3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TIEUDE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170004FF RID: 1279
		// (get) Token: 0x0600072D RID: 1837 RVA: 0x0000D960 File Offset: 0x0000BB60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DATETIME
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0000D984 File Offset: 0x0000BB84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTONGTIEN
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0000D9A8 File Offset: 0x0000BBA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NGAYIN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0000D9CC File Offset: 0x0000BBCC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000503 RID: 1283
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0000D9F0 File Offset: 0x0000BBF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000504 RID: 1284
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0000DA14 File Offset: 0x0000BC14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0000DA38 File Offset: 0x0000BC38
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
