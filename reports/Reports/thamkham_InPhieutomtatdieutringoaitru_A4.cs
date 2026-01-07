using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B6 RID: 182
	public class thamkham_InPhieutomtatdieutringoaitru_A4 : ReportClass
	{
		// Token: 0x17000789 RID: 1929
		// (get) Token: 0x06000B08 RID: 2824 RVA: 0x00013814 File Offset: 0x00011A14
		// (set) Token: 0x06000B09 RID: 2825 RVA: 0x0001382B File Offset: 0x00011A2B
		public override string ResourceName
		{
			get
			{
				return "thamkham_InPhieutomtatdieutringoaitru_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700078A RID: 1930
		// (get) Token: 0x06000B0A RID: 2826 RVA: 0x00013830 File Offset: 0x00011A30
		// (set) Token: 0x06000B0B RID: 2827 RVA: 0x00013843 File Offset: 0x00011A43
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

		// Token: 0x1700078B RID: 1931
		// (get) Token: 0x06000B0C RID: 2828 RVA: 0x00013848 File Offset: 0x00011A48
		// (set) Token: 0x06000B0D RID: 2829 RVA: 0x0001385F File Offset: 0x00011A5F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InPhieutomtatdieutringoaitru_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700078C RID: 1932
		// (get) Token: 0x06000B0E RID: 2830 RVA: 0x00013864 File Offset: 0x00011A64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700078D RID: 1933
		// (get) Token: 0x06000B0F RID: 2831 RVA: 0x00013888 File Offset: 0x00011A88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700078E RID: 1934
		// (get) Token: 0x06000B10 RID: 2832 RVA: 0x000138AC File Offset: 0x00011AAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700078F RID: 1935
		// (get) Token: 0x06000B11 RID: 2833 RVA: 0x000138D0 File Offset: 0x00011AD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000790 RID: 1936
		// (get) Token: 0x06000B12 RID: 2834 RVA: 0x000138F4 File Offset: 0x00011AF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section ReportFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000791 RID: 1937
		// (get) Token: 0x06000B13 RID: 2835 RVA: 0x00013918 File Offset: 0x00011B18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000792 RID: 1938
		// (get) Token: 0x06000B14 RID: 2836 RVA: 0x0001393C File Offset: 0x00011B3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000793 RID: 1939
		// (get) Token: 0x06000B15 RID: 2837 RVA: 0x00013960 File Offset: 0x00011B60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000794 RID: 1940
		// (get) Token: 0x06000B16 RID: 2838 RVA: 0x00013984 File Offset: 0x00011B84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NGAY_KEDON
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000795 RID: 1941
		// (get) Token: 0x06000B17 RID: 2839 RVA: 0x000139A8 File Offset: 0x00011BA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}
	}
}
