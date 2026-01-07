using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000074 RID: 116
	public class BHYT_05A_TH : ReportClass
	{
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0000DAFC File Offset: 0x0000BCFC
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x0000DB13 File Offset: 0x0000BD13
		public override string ResourceName
		{
			get
			{
				return "BHYT_05A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x0000DB18 File Offset: 0x0000BD18
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x0000DB2B File Offset: 0x0000BD2B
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

		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0000DB30 File Offset: 0x0000BD30
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0000DB47 File Offset: 0x0000BD47
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_05A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0000DB4C File Offset: 0x0000BD4C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0000DB70 File Offset: 0x0000BD70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0000DB94 File Offset: 0x0000BD94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0000DBB8 File Offset: 0x0000BDB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x0000DBDC File Offset: 0x0000BDDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0000DC00 File Offset: 0x0000BE00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TIEUDE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000512 RID: 1298
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0000DC24 File Offset: 0x0000BE24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000513 RID: 1299
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0000DC48 File Offset: 0x0000BE48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000514 RID: 1300
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0000DC6C File Offset: 0x0000BE6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NgayIn
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000515 RID: 1301
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0000DC90 File Offset: 0x0000BE90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000516 RID: 1302
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0000DCB4 File Offset: 0x0000BEB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000517 RID: 1303
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0000DCD8 File Offset: 0x0000BED8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000518 RID: 1304
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x0000DCFC File Offset: 0x0000BEFC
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
