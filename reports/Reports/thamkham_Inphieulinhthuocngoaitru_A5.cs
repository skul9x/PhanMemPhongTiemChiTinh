using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B4 RID: 180
	public class thamkham_Inphieulinhthuocngoaitru_A5 : ReportClass
	{
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x06000AF0 RID: 2800 RVA: 0x00013604 File Offset: 0x00011804
		// (set) Token: 0x06000AF1 RID: 2801 RVA: 0x0001361B File Offset: 0x0001181B
		public override string ResourceName
		{
			get
			{
				return "thamkham_Inphieulinhthuocngoaitru_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x06000AF2 RID: 2802 RVA: 0x00013620 File Offset: 0x00011820
		// (set) Token: 0x06000AF3 RID: 2803 RVA: 0x00013633 File Offset: 0x00011833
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

		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x06000AF4 RID: 2804 RVA: 0x00013638 File Offset: 0x00011838
		// (set) Token: 0x06000AF5 RID: 2805 RVA: 0x0001364F File Offset: 0x0001184F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_Inphieulinhthuocngoaitru_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06000AF6 RID: 2806 RVA: 0x00013654 File Offset: 0x00011854
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00013678 File Offset: 0x00011878
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000780 RID: 1920
		// (get) Token: 0x06000AF8 RID: 2808 RVA: 0x0001369C File Offset: 0x0001189C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000781 RID: 1921
		// (get) Token: 0x06000AF9 RID: 2809 RVA: 0x000136C0 File Offset: 0x000118C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000782 RID: 1922
		// (get) Token: 0x06000AFA RID: 2810 RVA: 0x000136E4 File Offset: 0x000118E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000783 RID: 1923
		// (get) Token: 0x06000AFB RID: 2811 RVA: 0x00013708 File Offset: 0x00011908
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000784 RID: 1924
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x0001372C File Offset: 0x0001192C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000785 RID: 1925
		// (get) Token: 0x06000AFD RID: 2813 RVA: 0x00013750 File Offset: 0x00011950
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NGAY_KEDON
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
