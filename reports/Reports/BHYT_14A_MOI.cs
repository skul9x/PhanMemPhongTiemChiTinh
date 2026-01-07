using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000078 RID: 120
	public class BHYT_14A_MOI : ReportClass
	{
		// Token: 0x1700052F RID: 1327
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x0000E084 File Offset: 0x0000C284
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x0000E09B File Offset: 0x0000C29B
		public override string ResourceName
		{
			get
			{
				return "BHYT_14A_MOI.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000530 RID: 1328
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x0000E0A0 File Offset: 0x0000C2A0
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x0000E0B3 File Offset: 0x0000C2B3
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

		// Token: 0x17000531 RID: 1329
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x0000E0B8 File Offset: 0x0000C2B8
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x0000E0CF File Offset: 0x0000C2CF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_14A_MOI.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000533 RID: 1331
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x0000E0F8 File Offset: 0x0000C2F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000534 RID: 1332
		// (get) Token: 0x06000780 RID: 1920 RVA: 0x0000E11C File Offset: 0x0000C31C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000535 RID: 1333
		// (get) Token: 0x06000781 RID: 1921 RVA: 0x0000E140 File Offset: 0x0000C340
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000536 RID: 1334
		// (get) Token: 0x06000782 RID: 1922 RVA: 0x0000E164 File Offset: 0x0000C364
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000537 RID: 1335
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x0000E188 File Offset: 0x0000C388
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000538 RID: 1336
		// (get) Token: 0x06000784 RID: 1924 RVA: 0x0000E1AC File Offset: 0x0000C3AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000539 RID: 1337
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x0000E1D0 File Offset: 0x0000C3D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700053A RID: 1338
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x0000E1F4 File Offset: 0x0000C3F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Title
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700053B RID: 1339
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0000E218 File Offset: 0x0000C418
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700053C RID: 1340
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x0000E23C File Offset: 0x0000C43C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700053D RID: 1341
		// (get) Token: 0x06000789 RID: 1929 RVA: 0x0000E260 File Offset: 0x0000C460
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Insurance
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700053E RID: 1342
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x0000E284 File Offset: 0x0000C484
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700053F RID: 1343
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0000E2A8 File Offset: 0x0000C4A8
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
