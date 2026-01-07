using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B2 RID: 178
	public class thamkham_Inphieulinhthuocngoaitru_A4 : ReportClass
	{
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06000AD8 RID: 2776 RVA: 0x000133F4 File Offset: 0x000115F4
		// (set) Token: 0x06000AD9 RID: 2777 RVA: 0x0001340B File Offset: 0x0001160B
		public override string ResourceName
		{
			get
			{
				return "thamkham_Inphieulinhthuocngoaitru_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06000ADA RID: 2778 RVA: 0x00013410 File Offset: 0x00011610
		// (set) Token: 0x06000ADB RID: 2779 RVA: 0x00013423 File Offset: 0x00011623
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

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06000ADC RID: 2780 RVA: 0x00013428 File Offset: 0x00011628
		// (set) Token: 0x06000ADD RID: 2781 RVA: 0x0001343F File Offset: 0x0001163F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_Inphieulinhthuocngoaitru_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06000ADE RID: 2782 RVA: 0x00013444 File Offset: 0x00011644
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x06000ADF RID: 2783 RVA: 0x00013468 File Offset: 0x00011668
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06000AE0 RID: 2784 RVA: 0x0001348C File Offset: 0x0001168C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06000AE1 RID: 2785 RVA: 0x000134B0 File Offset: 0x000116B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06000AE2 RID: 2786 RVA: 0x000134D4 File Offset: 0x000116D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x000134F8 File Offset: 0x000116F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06000AE4 RID: 2788 RVA: 0x0001351C File Offset: 0x0001171C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06000AE5 RID: 2789 RVA: 0x00013540 File Offset: 0x00011740
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NGAY_KEDON
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
