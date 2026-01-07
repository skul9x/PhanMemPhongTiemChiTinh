using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AA RID: 170
	public class thamkham_InphieuchidinhCLS_RIENG_A5 : ReportClass
	{
		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06000A5C RID: 2652 RVA: 0x000127C4 File Offset: 0x000109C4
		// (set) Token: 0x06000A5D RID: 2653 RVA: 0x000127DB File Offset: 0x000109DB
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuchidinhCLS_RIENG_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06000A5E RID: 2654 RVA: 0x000127E0 File Offset: 0x000109E0
		// (set) Token: 0x06000A5F RID: 2655 RVA: 0x000127F3 File Offset: 0x000109F3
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

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06000A60 RID: 2656 RVA: 0x000127F8 File Offset: 0x000109F8
		// (set) Token: 0x06000A61 RID: 2657 RVA: 0x0001280F File Offset: 0x00010A0F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuchidinhCLS_RIENG_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06000A62 RID: 2658 RVA: 0x00012814 File Offset: 0x00010A14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06000A63 RID: 2659 RVA: 0x00012838 File Offset: 0x00010A38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x0001285C File Offset: 0x00010A5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06000A65 RID: 2661 RVA: 0x00012880 File Offset: 0x00010A80
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000720 RID: 1824
		// (get) Token: 0x06000A66 RID: 2662 RVA: 0x000128A4 File Offset: 0x00010AA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000721 RID: 1825
		// (get) Token: 0x06000A67 RID: 2663 RVA: 0x000128C8 File Offset: 0x00010AC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000722 RID: 1826
		// (get) Token: 0x06000A68 RID: 2664 RVA: 0x000128EC File Offset: 0x00010AEC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000723 RID: 1827
		// (get) Token: 0x06000A69 RID: 2665 RVA: 0x00012910 File Offset: 0x00010B10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000724 RID: 1828
		// (get) Token: 0x06000A6A RID: 2666 RVA: 0x00012934 File Offset: 0x00010B34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000725 RID: 1829
		// (get) Token: 0x06000A6B RID: 2667 RVA: 0x00012958 File Offset: 0x00010B58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000726 RID: 1830
		// (get) Token: 0x06000A6C RID: 2668 RVA: 0x0001297C File Offset: 0x00010B7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000727 RID: 1831
		// (get) Token: 0x06000A6D RID: 2669 RVA: 0x000129A0 File Offset: 0x00010BA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000728 RID: 1832
		// (get) Token: 0x06000A6E RID: 2670 RVA: 0x000129C4 File Offset: 0x00010BC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000729 RID: 1833
		// (get) Token: 0x06000A6F RID: 2671 RVA: 0x000129E8 File Offset: 0x00010BE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700072A RID: 1834
		// (get) Token: 0x06000A70 RID: 2672 RVA: 0x00012A0C File Offset: 0x00010C0C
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
