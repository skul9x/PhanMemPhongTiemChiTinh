using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A6 RID: 166
	public class thamkham_InphieuchidinhCLS_A5 : ReportClass
	{
		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06000A20 RID: 2592 RVA: 0x000121F4 File Offset: 0x000103F4
		// (set) Token: 0x06000A21 RID: 2593 RVA: 0x0001220B File Offset: 0x0001040B
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuchidinhCLS_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06000A22 RID: 2594 RVA: 0x00012210 File Offset: 0x00010410
		// (set) Token: 0x06000A23 RID: 2595 RVA: 0x00012223 File Offset: 0x00010423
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

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06000A24 RID: 2596 RVA: 0x00012228 File Offset: 0x00010428
		// (set) Token: 0x06000A25 RID: 2597 RVA: 0x0001223F File Offset: 0x0001043F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuchidinhCLS_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06000A26 RID: 2598 RVA: 0x00012244 File Offset: 0x00010444
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06000A27 RID: 2599 RVA: 0x00012268 File Offset: 0x00010468
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06000A28 RID: 2600 RVA: 0x0001228C File Offset: 0x0001048C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06000A29 RID: 2601 RVA: 0x000122B0 File Offset: 0x000104B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06000A2A RID: 2602 RVA: 0x000122D4 File Offset: 0x000104D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06000A2B RID: 2603 RVA: 0x000122F8 File Offset: 0x000104F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06000A2C RID: 2604 RVA: 0x0001231C File Offset: 0x0001051C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06000A2D RID: 2605 RVA: 0x00012340 File Offset: 0x00010540
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06000A2E RID: 2606 RVA: 0x00012364 File Offset: 0x00010564
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06000A2F RID: 2607 RVA: 0x00012388 File Offset: 0x00010588
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06000A30 RID: 2608 RVA: 0x000123AC File Offset: 0x000105AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06000A31 RID: 2609 RVA: 0x000123D0 File Offset: 0x000105D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06000A32 RID: 2610 RVA: 0x000123F4 File Offset: 0x000105F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
