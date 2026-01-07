using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C4 RID: 196
	public class thamkham_PHIEU_CHIDINH_CLS : ReportClass
	{
		// Token: 0x170007F3 RID: 2035
		// (get) Token: 0x06000BB8 RID: 3000 RVA: 0x000147A4 File Offset: 0x000129A4
		// (set) Token: 0x06000BB9 RID: 3001 RVA: 0x000147BB File Offset: 0x000129BB
		public override string ResourceName
		{
			get
			{
				return "thamkham_PHIEU_CHIDINH_CLS.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007F4 RID: 2036
		// (get) Token: 0x06000BBA RID: 3002 RVA: 0x000147C0 File Offset: 0x000129C0
		// (set) Token: 0x06000BBB RID: 3003 RVA: 0x000147D3 File Offset: 0x000129D3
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

		// Token: 0x170007F5 RID: 2037
		// (get) Token: 0x06000BBC RID: 3004 RVA: 0x000147D8 File Offset: 0x000129D8
		// (set) Token: 0x06000BBD RID: 3005 RVA: 0x000147EF File Offset: 0x000129EF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_PHIEU_CHIDINH_CLS.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007F6 RID: 2038
		// (get) Token: 0x06000BBE RID: 3006 RVA: 0x000147F4 File Offset: 0x000129F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007F7 RID: 2039
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00014818 File Offset: 0x00012A18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007F8 RID: 2040
		// (get) Token: 0x06000BC0 RID: 3008 RVA: 0x0001483C File Offset: 0x00012A3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007F9 RID: 2041
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00014860 File Offset: 0x00012A60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x06000BC2 RID: 3010 RVA: 0x00014884 File Offset: 0x00012A84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x000148A8 File Offset: 0x00012AA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x06000BC4 RID: 3012 RVA: 0x000148CC File Offset: 0x00012ACC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x000148F0 File Offset: 0x00012AF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06000BC6 RID: 3014 RVA: 0x00014914 File Offset: 0x00012B14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06000BC7 RID: 3015 RVA: 0x00014938 File Offset: 0x00012B38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x0001495C File Offset: 0x00012B5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x06000BC9 RID: 3017 RVA: 0x00014980 File Offset: 0x00012B80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x000149A4 File Offset: 0x00012BA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06000BCB RID: 3019 RVA: 0x000149C8 File Offset: 0x00012BC8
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
