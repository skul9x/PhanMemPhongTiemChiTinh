using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000076 RID: 118
	public class BHYT_14A_CU : ReportClass
	{
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x0600075B RID: 1883 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
		// (set) Token: 0x0600075C RID: 1884 RVA: 0x0000DDD7 File Offset: 0x0000BFD7
		public override string ResourceName
		{
			get
			{
				return "BHYT_14A_CU.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x0000DDDC File Offset: 0x0000BFDC
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x0000DDEF File Offset: 0x0000BFEF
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

		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x0600075F RID: 1887 RVA: 0x0000DDF4 File Offset: 0x0000BFF4
		// (set) Token: 0x06000760 RID: 1888 RVA: 0x0000DE0B File Offset: 0x0000C00B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_14A_CU.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x0000DE10 File Offset: 0x0000C010
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x0000DE34 File Offset: 0x0000C034
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000521 RID: 1313
		// (get) Token: 0x06000763 RID: 1891 RVA: 0x0000DE58 File Offset: 0x0000C058
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000522 RID: 1314
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0000DE7C File Offset: 0x0000C07C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000523 RID: 1315
		// (get) Token: 0x06000765 RID: 1893 RVA: 0x0000DEA0 File Offset: 0x0000C0A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06000766 RID: 1894 RVA: 0x0000DEC4 File Offset: 0x0000C0C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06000767 RID: 1895 RVA: 0x0000DEE8 File Offset: 0x0000C0E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06000768 RID: 1896 RVA: 0x0000DF0C File Offset: 0x0000C10C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06000769 RID: 1897 RVA: 0x0000DF30 File Offset: 0x0000C130
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Title
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000528 RID: 1320
		// (get) Token: 0x0600076A RID: 1898 RVA: 0x0000DF54 File Offset: 0x0000C154
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x0600076B RID: 1899 RVA: 0x0000DF78 File Offset: 0x0000C178
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x0600076C RID: 1900 RVA: 0x0000DF9C File Offset: 0x0000C19C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x0600076D RID: 1901 RVA: 0x0000DFC0 File Offset: 0x0000C1C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
