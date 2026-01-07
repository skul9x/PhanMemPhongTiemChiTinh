using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007A RID: 122
	public class BHYT_20A : ReportClass
	{
		// Token: 0x17000543 RID: 1347
		// (get) Token: 0x06000796 RID: 1942 RVA: 0x0000E36C File Offset: 0x0000C56C
		// (set) Token: 0x06000797 RID: 1943 RVA: 0x0000E383 File Offset: 0x0000C583
		public override string ResourceName
		{
			get
			{
				return "BHYT_20A.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000544 RID: 1348
		// (get) Token: 0x06000798 RID: 1944 RVA: 0x0000E388 File Offset: 0x0000C588
		// (set) Token: 0x06000799 RID: 1945 RVA: 0x0000E39B File Offset: 0x0000C59B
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

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0000E3A0 File Offset: 0x0000C5A0
		// (set) Token: 0x0600079B RID: 1947 RVA: 0x0000E3B7 File Offset: 0x0000C5B7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_20A.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0000E3BC File Offset: 0x0000C5BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0000E3E0 File Offset: 0x0000C5E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000548 RID: 1352
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0000E404 File Offset: 0x0000C604
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000549 RID: 1353
		// (get) Token: 0x0600079F RID: 1951 RVA: 0x0000E428 File Offset: 0x0000C628
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700054A RID: 1354
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0000E44C File Offset: 0x0000C64C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700054B RID: 1355
		// (get) Token: 0x060007A1 RID: 1953 RVA: 0x0000E470 File Offset: 0x0000C670
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700054C RID: 1356
		// (get) Token: 0x060007A2 RID: 1954 RVA: 0x0000E494 File Offset: 0x0000C694
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700054D RID: 1357
		// (get) Token: 0x060007A3 RID: 1955 RVA: 0x0000E4B8 File Offset: 0x0000C6B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700054E RID: 1358
		// (get) Token: 0x060007A4 RID: 1956 RVA: 0x0000E4DC File Offset: 0x0000C6DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700054F RID: 1359
		// (get) Token: 0x060007A5 RID: 1957 RVA: 0x0000E500 File Offset: 0x0000C700
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000550 RID: 1360
		// (get) Token: 0x060007A6 RID: 1958 RVA: 0x0000E524 File Offset: 0x0000C724
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000551 RID: 1361
		// (get) Token: 0x060007A7 RID: 1959 RVA: 0x0000E548 File Offset: 0x0000C748
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
