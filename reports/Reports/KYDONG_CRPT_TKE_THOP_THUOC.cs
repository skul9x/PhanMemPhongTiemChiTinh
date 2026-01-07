using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000092 RID: 146
	public class KYDONG_CRPT_TKE_THOP_THUOC : ReportClass
	{
		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x06000924 RID: 2340 RVA: 0x00010BA4 File Offset: 0x0000EDA4
		// (set) Token: 0x06000925 RID: 2341 RVA: 0x00010BBB File Offset: 0x0000EDBB
		public override string ResourceName
		{
			get
			{
				return "KYDONG_CRPT_TKE_THOP_THUOC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00010BC0 File Offset: 0x0000EDC0
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00010BD3 File Offset: 0x0000EDD3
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

		// Token: 0x1700065B RID: 1627
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x00010BD8 File Offset: 0x0000EDD8
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x00010BEF File Offset: 0x0000EDEF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.KYDONG_CRPT_TKE_THOP_THUOC.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x00010BF4 File Offset: 0x0000EDF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00010C18 File Offset: 0x0000EE18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x0600092C RID: 2348 RVA: 0x00010C3C File Offset: 0x0000EE3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00010C60 File Offset: 0x0000EE60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00010C84 File Offset: 0x0000EE84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00010CA8 File Offset: 0x0000EEA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00010CCC File Offset: 0x0000EECC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00010CF0 File Offset: 0x0000EEF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00010D14 File Offset: 0x0000EF14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00010D38 File Offset: 0x0000EF38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}
	}
}
