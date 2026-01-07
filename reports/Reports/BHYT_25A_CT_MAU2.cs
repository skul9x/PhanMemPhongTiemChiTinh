using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000080 RID: 128
	public class BHYT_25A_CT_MAU2 : ReportClass
	{
		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060007F2 RID: 2034 RVA: 0x0000EC6C File Offset: 0x0000CE6C
		// (set) Token: 0x060007F3 RID: 2035 RVA: 0x0000EC83 File Offset: 0x0000CE83
		public override string ResourceName
		{
			get
			{
				return "BHYT_25A_CT_MAU2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000582 RID: 1410
		// (get) Token: 0x060007F4 RID: 2036 RVA: 0x0000EC88 File Offset: 0x0000CE88
		// (set) Token: 0x060007F5 RID: 2037 RVA: 0x0000EC9B File Offset: 0x0000CE9B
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

		// Token: 0x17000583 RID: 1411
		// (get) Token: 0x060007F6 RID: 2038 RVA: 0x0000ECA0 File Offset: 0x0000CEA0
		// (set) Token: 0x060007F7 RID: 2039 RVA: 0x0000ECB7 File Offset: 0x0000CEB7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_25A_CT_MAU2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000584 RID: 1412
		// (get) Token: 0x060007F8 RID: 2040 RVA: 0x0000ECBC File Offset: 0x0000CEBC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060007F9 RID: 2041 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060007FA RID: 2042 RVA: 0x0000ED04 File Offset: 0x0000CF04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060007FB RID: 2043 RVA: 0x0000ED28 File Offset: 0x0000CF28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x060007FC RID: 2044 RVA: 0x0000ED4C File Offset: 0x0000CF4C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x060007FD RID: 2045 RVA: 0x0000ED70 File Offset: 0x0000CF70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700058A RID: 1418
		// (get) Token: 0x060007FE RID: 2046 RVA: 0x0000ED94 File Offset: 0x0000CF94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection3
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x060007FF RID: 2047 RVA: 0x0000EDB8 File Offset: 0x0000CFB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x06000800 RID: 2048 RVA: 0x0000EDDC File Offset: 0x0000CFDC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06000801 RID: 2049 RVA: 0x0000EE00 File Offset: 0x0000D000
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[9];
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06000802 RID: 2050 RVA: 0x0000EE24 File Offset: 0x0000D024
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[10];
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06000803 RID: 2051 RVA: 0x0000EE48 File Offset: 0x0000D048
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TITLE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06000804 RID: 2052 RVA: 0x0000EE6C File Offset: 0x0000D06C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000591 RID: 1425
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0000EE90 File Offset: 0x0000D090
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000592 RID: 1426
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0000EEB4 File Offset: 0x0000D0B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000593 RID: 1427
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x0000EED8 File Offset: 0x0000D0D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000594 RID: 1428
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x0000EEFC File Offset: 0x0000D0FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000595 RID: 1429
		// (get) Token: 0x06000809 RID: 2057 RVA: 0x0000EF20 File Offset: 0x0000D120
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x0600080A RID: 2058 RVA: 0x0000EF44 File Offset: 0x0000D144
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600080B RID: 2059 RVA: 0x0000EF68 File Offset: 0x0000D168
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
