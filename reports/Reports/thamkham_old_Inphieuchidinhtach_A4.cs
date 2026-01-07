using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000AC RID: 172
	public class thamkham_old_Inphieuchidinhtach_A4 : ReportClass
	{
		// Token: 0x1700072E RID: 1838
		// (get) Token: 0x06000A7B RID: 2683 RVA: 0x00012AD0 File Offset: 0x00010CD0
		// (set) Token: 0x06000A7C RID: 2684 RVA: 0x00012AE7 File Offset: 0x00010CE7
		public override string ResourceName
		{
			get
			{
				return "thamkham_old_Inphieuchidinhtach_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700072F RID: 1839
		// (get) Token: 0x06000A7D RID: 2685 RVA: 0x00012AEC File Offset: 0x00010CEC
		// (set) Token: 0x06000A7E RID: 2686 RVA: 0x00012AFF File Offset: 0x00010CFF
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

		// Token: 0x17000730 RID: 1840
		// (get) Token: 0x06000A7F RID: 2687 RVA: 0x00012B04 File Offset: 0x00010D04
		// (set) Token: 0x06000A80 RID: 2688 RVA: 0x00012B1B File Offset: 0x00010D1B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_old_Inphieuchidinhtach_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000731 RID: 1841
		// (get) Token: 0x06000A81 RID: 2689 RVA: 0x00012B20 File Offset: 0x00010D20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000732 RID: 1842
		// (get) Token: 0x06000A82 RID: 2690 RVA: 0x00012B44 File Offset: 0x00010D44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000733 RID: 1843
		// (get) Token: 0x06000A83 RID: 2691 RVA: 0x00012B68 File Offset: 0x00010D68
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000734 RID: 1844
		// (get) Token: 0x06000A84 RID: 2692 RVA: 0x00012B8C File Offset: 0x00010D8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000735 RID: 1845
		// (get) Token: 0x06000A85 RID: 2693 RVA: 0x00012BB0 File Offset: 0x00010DB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000736 RID: 1846
		// (get) Token: 0x06000A86 RID: 2694 RVA: 0x00012BD4 File Offset: 0x00010DD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000737 RID: 1847
		// (get) Token: 0x06000A87 RID: 2695 RVA: 0x00012BF8 File Offset: 0x00010DF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06000A88 RID: 2696 RVA: 0x00012C1C File Offset: 0x00010E1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06000A89 RID: 2697 RVA: 0x00012C40 File Offset: 0x00010E40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06000A8A RID: 2698 RVA: 0x00012C64 File Offset: 0x00010E64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06000A8B RID: 2699 RVA: 0x00012C88 File Offset: 0x00010E88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x06000A8C RID: 2700 RVA: 0x00012CAC File Offset: 0x00010EAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x06000A8D RID: 2701 RVA: 0x00012CD0 File Offset: 0x00010ED0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06000A8E RID: 2702 RVA: 0x00012CF4 File Offset: 0x00010EF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
