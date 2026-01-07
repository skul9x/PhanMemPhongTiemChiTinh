using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000D0 RID: 208
	public class thanhtoan_Bienlai_BHYT_A4 : ReportClass
	{
		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x06000C5E RID: 3166 RVA: 0x0001571C File Offset: 0x0001391C
		// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00015733 File Offset: 0x00013933
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00015738 File Offset: 0x00013938
		// (set) Token: 0x06000C61 RID: 3169 RVA: 0x0001574B File Offset: 0x0001394B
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

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00015750 File Offset: 0x00013950
		// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00015767 File Offset: 0x00013967
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x0001576C File Offset: 0x0001396C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00015790 File Offset: 0x00013990
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x000157B4 File Offset: 0x000139B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x06000C67 RID: 3175 RVA: 0x000157D8 File Offset: 0x000139D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x000157FC File Offset: 0x000139FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x06000C69 RID: 3177 RVA: 0x00015820 File Offset: 0x00013A20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000866 RID: 2150
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x00015844 File Offset: 0x00013A44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000867 RID: 2151
		// (get) Token: 0x06000C6B RID: 3179 RVA: 0x00015868 File Offset: 0x00013A68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000868 RID: 2152
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x0001588C File Offset: 0x00013A8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000869 RID: 2153
		// (get) Token: 0x06000C6D RID: 3181 RVA: 0x000158B0 File Offset: 0x00013AB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700086A RID: 2154
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x000158D4 File Offset: 0x00013AD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700086B RID: 2155
		// (get) Token: 0x06000C6F RID: 3183 RVA: 0x000158F8 File Offset: 0x00013AF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700086C RID: 2156
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x0001591C File Offset: 0x00013B1C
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
