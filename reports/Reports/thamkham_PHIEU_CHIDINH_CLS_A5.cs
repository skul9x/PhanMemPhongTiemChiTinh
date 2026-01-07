using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000C6 RID: 198
	public class thamkham_PHIEU_CHIDINH_CLS_A5 : ReportClass
	{
		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x00014A8C File Offset: 0x00012C8C
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x00014AA3 File Offset: 0x00012CA3
		public override string ResourceName
		{
			get
			{
				return "thamkham_PHIEU_CHIDINH_CLS_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x00014AA8 File Offset: 0x00012CA8
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x00014ABB File Offset: 0x00012CBB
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

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x00014AC0 File Offset: 0x00012CC0
		// (set) Token: 0x06000BDB RID: 3035 RVA: 0x00014AD7 File Offset: 0x00012CD7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_PHIEU_CHIDINH_CLS_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x00014ADC File Offset: 0x00012CDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06000BDD RID: 3037 RVA: 0x00014B00 File Offset: 0x00012D00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x00014B24 File Offset: 0x00012D24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700080D RID: 2061
		// (get) Token: 0x06000BDF RID: 3039 RVA: 0x00014B48 File Offset: 0x00012D48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x00014B6C File Offset: 0x00012D6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x06000BE1 RID: 3041 RVA: 0x00014B90 File Offset: 0x00012D90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x06000BE2 RID: 3042 RVA: 0x00014BB4 File Offset: 0x00012DB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x00014BD8 File Offset: 0x00012DD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x00014BFC File Offset: 0x00012DFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x06000BE5 RID: 3045 RVA: 0x00014C20 File Offset: 0x00012E20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06000BE6 RID: 3046 RVA: 0x00014C44 File Offset: 0x00012E44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06000BE7 RID: 3047 RVA: 0x00014C68 File Offset: 0x00012E68
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06000BE8 RID: 3048 RVA: 0x00014C8C File Offset: 0x00012E8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x00014CB0 File Offset: 0x00012EB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
