using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000CA RID: 202
	public class thamkham_PHIEU_CHIDINH_CLS_DV : ReportClass
	{
		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06000C12 RID: 3090 RVA: 0x0001505C File Offset: 0x0001325C
		// (set) Token: 0x06000C13 RID: 3091 RVA: 0x00015073 File Offset: 0x00013273
		public override string ResourceName
		{
			get
			{
				return "thamkham_PHIEU_CHIDINH_CLS_DV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06000C14 RID: 3092 RVA: 0x00015078 File Offset: 0x00013278
		// (set) Token: 0x06000C15 RID: 3093 RVA: 0x0001508B File Offset: 0x0001328B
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

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06000C16 RID: 3094 RVA: 0x00015090 File Offset: 0x00013290
		// (set) Token: 0x06000C17 RID: 3095 RVA: 0x000150A7 File Offset: 0x000132A7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_PHIEU_CHIDINH_CLS_DV.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06000C18 RID: 3096 RVA: 0x000150AC File Offset: 0x000132AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06000C19 RID: 3097 RVA: 0x000150D0 File Offset: 0x000132D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x06000C1A RID: 3098 RVA: 0x000150F4 File Offset: 0x000132F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06000C1B RID: 3099 RVA: 0x00015118 File Offset: 0x00013318
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06000C1C RID: 3100 RVA: 0x0001513C File Offset: 0x0001333C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x06000C1D RID: 3101 RVA: 0x00015160 File Offset: 0x00013360
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06000C1E RID: 3102 RVA: 0x00015184 File Offset: 0x00013384
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06000C1F RID: 3103 RVA: 0x000151A8 File Offset: 0x000133A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06000C20 RID: 3104 RVA: 0x000151CC File Offset: 0x000133CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06000C21 RID: 3105 RVA: 0x000151F0 File Offset: 0x000133F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06000C22 RID: 3106 RVA: 0x00015214 File Offset: 0x00013414
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700083D RID: 2109
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00015238 File Offset: 0x00013438
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700083E RID: 2110
		// (get) Token: 0x06000C24 RID: 3108 RVA: 0x0001525C File Offset: 0x0001345C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700083F RID: 2111
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00015280 File Offset: 0x00013480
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
