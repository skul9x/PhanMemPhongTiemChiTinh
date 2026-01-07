using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000034 RID: 52
	public class noitru_phieunhapvien : ReportClass
	{
		// Token: 0x1700024C RID: 588
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00007540 File Offset: 0x00005740
		// (set) Token: 0x06000348 RID: 840 RVA: 0x00007557 File Offset: 0x00005757
		public override string ResourceName
		{
			get
			{
				return "noitru_phieunhapvien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x06000349 RID: 841 RVA: 0x0000755C File Offset: 0x0000575C
		// (set) Token: 0x0600034A RID: 842 RVA: 0x0000756F File Offset: 0x0000576F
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

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00007574 File Offset: 0x00005774
		// (set) Token: 0x0600034C RID: 844 RVA: 0x0000758B File Offset: 0x0000578B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.noitru_phieunhapvien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x0600034D RID: 845 RVA: 0x00007590 File Offset: 0x00005790
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x0600034E RID: 846 RVA: 0x000075B4 File Offset: 0x000057B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x0600034F RID: 847 RVA: 0x000075D8 File Offset: 0x000057D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x06000350 RID: 848 RVA: 0x000075FC File Offset: 0x000057FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00007620 File Offset: 0x00005820
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x06000352 RID: 850 RVA: 0x00007644 File Offset: 0x00005844
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x06000353 RID: 851 RVA: 0x00007668 File Offset: 0x00005868
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000256 RID: 598
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000768C File Offset: 0x0000588C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000257 RID: 599
		// (get) Token: 0x06000355 RID: 853 RVA: 0x000076B0 File Offset: 0x000058B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}
	}
}
