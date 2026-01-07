using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000094 RID: 148
	public class qhe_PhieuinGiaCLStheodoituong : ReportClass
	{
		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x0600093E RID: 2366 RVA: 0x00010DFC File Offset: 0x0000EFFC
		// (set) Token: 0x0600093F RID: 2367 RVA: 0x00010E13 File Offset: 0x0000F013
		public override string ResourceName
		{
			get
			{
				return "qhe_PhieuinGiaCLStheodoituong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06000940 RID: 2368 RVA: 0x00010E18 File Offset: 0x0000F018
		// (set) Token: 0x06000941 RID: 2369 RVA: 0x00010E2B File Offset: 0x0000F02B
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

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06000942 RID: 2370 RVA: 0x00010E30 File Offset: 0x0000F030
		// (set) Token: 0x06000943 RID: 2371 RVA: 0x00010E47 File Offset: 0x0000F047
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.qhe_PhieuinGiaCLStheodoituong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x00010E4C File Offset: 0x0000F04C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x00010E70 File Offset: 0x0000F070
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x00010E94 File Offset: 0x0000F094
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x00010EB8 File Offset: 0x0000F0B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x00010EDC File Offset: 0x0000F0DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x00010F00 File Offset: 0x0000F100
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x00010F24 File Offset: 0x0000F124
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x0600094B RID: 2379 RVA: 0x00010F48 File Offset: 0x0000F148
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x0600094C RID: 2380 RVA: 0x00010F6C File Offset: 0x0000F16C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x0600094D RID: 2381 RVA: 0x00010F90 File Offset: 0x0000F190
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x0600094E RID: 2382 RVA: 0x00010FB4 File Offset: 0x0000F1B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sDateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}
	}
}
