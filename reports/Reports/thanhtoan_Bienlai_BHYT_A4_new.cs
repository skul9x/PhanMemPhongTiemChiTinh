using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D2 RID: 210
	public class thanhtoan_Bienlai_BHYT_A4_new : ReportClass
	{
		// Token: 0x17000870 RID: 2160
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x000159E0 File Offset: 0x00013BE0
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x000159F7 File Offset: 0x00013BF7
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A4_new.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000871 RID: 2161
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x000159FC File Offset: 0x00013BFC
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00015A0F File Offset: 0x00013C0F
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

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00015A14 File Offset: 0x00013C14
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00015A2B File Offset: 0x00013C2B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A4_new.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00015A30 File Offset: 0x00013C30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06000C82 RID: 3202 RVA: 0x00015A54 File Offset: 0x00013C54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00015A78 File Offset: 0x00013C78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06000C84 RID: 3204 RVA: 0x00015A9C File Offset: 0x00013C9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00015AC0 File Offset: 0x00013CC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00015AE4 File Offset: 0x00013CE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00015B08 File Offset: 0x00013D08
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x06000C88 RID: 3208 RVA: 0x00015B2C File Offset: 0x00013D2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00015B50 File Offset: 0x00013D50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x06000C8A RID: 3210 RVA: 0x00015B74 File Offset: 0x00013D74
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00015B98 File Offset: 0x00013D98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06000C8C RID: 3212 RVA: 0x00015BBC File Offset: 0x00013DBC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00015BE0 File Offset: 0x00013DE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06000C8E RID: 3214 RVA: 0x00015C04 File Offset: 0x00013E04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06000C8F RID: 3215 RVA: 0x00015C28 File Offset: 0x00013E28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00015C4C File Offset: 0x00013E4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06000C91 RID: 3217 RVA: 0x00015C70 File Offset: 0x00013E70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00015C94 File Offset: 0x00013E94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
