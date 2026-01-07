using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000036 RID: 54
	public class thuoc_baocaotrathuocnhacungcap : ReportClass
	{
		// Token: 0x1700025B RID: 603
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00007774 File Offset: 0x00005974
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000778B File Offset: 0x0000598B
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocaotrathuocnhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700025C RID: 604
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00007790 File Offset: 0x00005990
		// (set) Token: 0x06000363 RID: 867 RVA: 0x000077A3 File Offset: 0x000059A3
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

		// Token: 0x1700025D RID: 605
		// (get) Token: 0x06000364 RID: 868 RVA: 0x000077A8 File Offset: 0x000059A8
		// (set) Token: 0x06000365 RID: 869 RVA: 0x000077BF File Offset: 0x000059BF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocaotrathuocnhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700025E RID: 606
		// (get) Token: 0x06000366 RID: 870 RVA: 0x000077C4 File Offset: 0x000059C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000367 RID: 871 RVA: 0x000077E8 File Offset: 0x000059E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000780C File Offset: 0x00005A0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000369 RID: 873 RVA: 0x00007830 File Offset: 0x00005A30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00007854 File Offset: 0x00005A54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000263 RID: 611
		// (get) Token: 0x0600036B RID: 875 RVA: 0x00007878 File Offset: 0x00005A78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000264 RID: 612
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000789C File Offset: 0x00005A9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000265 RID: 613
		// (get) Token: 0x0600036D RID: 877 RVA: 0x000078C0 File Offset: 0x00005AC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000266 RID: 614
		// (get) Token: 0x0600036E RID: 878 RVA: 0x000078E4 File Offset: 0x00005AE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000267 RID: 615
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00007908 File Offset: 0x00005B08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000268 RID: 616
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000792C File Offset: 0x00005B2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000269 RID: 617
		// (get) Token: 0x06000371 RID: 881 RVA: 0x00007950 File Offset: 0x00005B50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00007974 File Offset: 0x00005B74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x06000373 RID: 883 RVA: 0x00007998 File Offset: 0x00005B98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x06000374 RID: 884 RVA: 0x000079BC File Offset: 0x00005BBC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x06000375 RID: 885 RVA: 0x000079E0 File Offset: 0x00005BE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000376 RID: 886 RVA: 0x00007A04 File Offset: 0x00005C04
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
