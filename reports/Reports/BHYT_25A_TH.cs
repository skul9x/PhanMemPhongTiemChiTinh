using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000082 RID: 130
	public class BHYT_25A_TH : ReportClass
	{
		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06000816 RID: 2070 RVA: 0x0000F02C File Offset: 0x0000D22C
		// (set) Token: 0x06000817 RID: 2071 RVA: 0x0000F043 File Offset: 0x0000D243
		public override string ResourceName
		{
			get
			{
				return "BHYT_25A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06000818 RID: 2072 RVA: 0x0000F048 File Offset: 0x0000D248
		// (set) Token: 0x06000819 RID: 2073 RVA: 0x0000F05B File Offset: 0x0000D25B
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

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x0600081A RID: 2074 RVA: 0x0000F060 File Offset: 0x0000D260
		// (set) Token: 0x0600081B RID: 2075 RVA: 0x0000F077 File Offset: 0x0000D277
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_25A_TH.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x0600081C RID: 2076 RVA: 0x0000F07C File Offset: 0x0000D27C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x0600081D RID: 2077 RVA: 0x0000F0A0 File Offset: 0x0000D2A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170005A0 RID: 1440
		// (get) Token: 0x0600081E RID: 2078 RVA: 0x0000F0C4 File Offset: 0x0000D2C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170005A1 RID: 1441
		// (get) Token: 0x0600081F RID: 2079 RVA: 0x0000F0E8 File Offset: 0x0000D2E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170005A2 RID: 1442
		// (get) Token: 0x06000820 RID: 2080 RVA: 0x0000F10C File Offset: 0x0000D30C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170005A3 RID: 1443
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x0000F130 File Offset: 0x0000D330
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170005A4 RID: 1444
		// (get) Token: 0x06000822 RID: 2082 RVA: 0x0000F154 File Offset: 0x0000D354
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170005A5 RID: 1445
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x0000F178 File Offset: 0x0000D378
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TIEUDE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170005A6 RID: 1446
		// (get) Token: 0x06000824 RID: 2084 RVA: 0x0000F19C File Offset: 0x0000D39C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DataTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170005A7 RID: 1447
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x0000F1C0 File Offset: 0x0000D3C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NgayIn
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170005A8 RID: 1448
		// (get) Token: 0x06000826 RID: 2086 RVA: 0x0000F1E4 File Offset: 0x0000D3E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170005A9 RID: 1449
		// (get) Token: 0x06000827 RID: 2087 RVA: 0x0000F208 File Offset: 0x0000D408
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170005AA RID: 1450
		// (get) Token: 0x06000828 RID: 2088 RVA: 0x0000F22C File Offset: 0x0000D42C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170005AB RID: 1451
		// (get) Token: 0x06000829 RID: 2089 RVA: 0x0000F250 File Offset: 0x0000D450
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170005AC RID: 1452
		// (get) Token: 0x0600082A RID: 2090 RVA: 0x0000F274 File Offset: 0x0000D474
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
