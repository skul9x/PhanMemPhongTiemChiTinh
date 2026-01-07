using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D4 RID: 212
	public class thanhtoan_Bienlai_BHYT_A5 : ReportClass
	{
		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x06000C9D RID: 3229 RVA: 0x00015D58 File Offset: 0x00013F58
		// (set) Token: 0x06000C9E RID: 3230 RVA: 0x00015D6F File Offset: 0x00013F6F
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x06000C9F RID: 3231 RVA: 0x00015D74 File Offset: 0x00013F74
		// (set) Token: 0x06000CA0 RID: 3232 RVA: 0x00015D87 File Offset: 0x00013F87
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

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x00015D8C File Offset: 0x00013F8C
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x00015DA3 File Offset: 0x00013FA3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x00015DA8 File Offset: 0x00013FA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06000CA4 RID: 3236 RVA: 0x00015DCC File Offset: 0x00013FCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00015DF0 File Offset: 0x00013FF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06000CA6 RID: 3238 RVA: 0x00015E14 File Offset: 0x00014014
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00015E38 File Offset: 0x00014038
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06000CA8 RID: 3240 RVA: 0x00015E5C File Offset: 0x0001405C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00015E80 File Offset: 0x00014080
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x06000CAA RID: 3242 RVA: 0x00015EA4 File Offset: 0x000140A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00015EC8 File Offset: 0x000140C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06000CAC RID: 3244 RVA: 0x00015EEC File Offset: 0x000140EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00015F10 File Offset: 0x00014110
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06000CAE RID: 3246 RVA: 0x00015F34 File Offset: 0x00014134
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00015F58 File Offset: 0x00014158
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
