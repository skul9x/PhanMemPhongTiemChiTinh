using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000C RID: 12
	public class baocao_thuvienphi_tonghop : ReportClass
	{
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060000A6 RID: 166 RVA: 0x000030DC File Offset: 0x000012DC
		// (set) Token: 0x060000A7 RID: 167 RVA: 0x000030F3 File Offset: 0x000012F3
		public override string ResourceName
		{
			get
			{
				return "baocao_thuvienphi_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060000A8 RID: 168 RVA: 0x000030F8 File Offset: 0x000012F8
		// (set) Token: 0x060000A9 RID: 169 RVA: 0x0000310B File Offset: 0x0000130B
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

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060000AA RID: 170 RVA: 0x00003110 File Offset: 0x00001310
		// (set) Token: 0x060000AB RID: 171 RVA: 0x00003127 File Offset: 0x00001327
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_thuvienphi_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x060000AC RID: 172 RVA: 0x0000312C File Offset: 0x0000132C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x060000AD RID: 173 RVA: 0x00003150 File Offset: 0x00001350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x060000AE RID: 174 RVA: 0x00003174 File Offset: 0x00001374
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00003198 File Offset: 0x00001398
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060000B0 RID: 176 RVA: 0x000031BC File Offset: 0x000013BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060000B1 RID: 177 RVA: 0x000031E0 File Offset: 0x000013E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060000B2 RID: 178 RVA: 0x00003204 File Offset: 0x00001404
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060000B3 RID: 179 RVA: 0x00003228 File Offset: 0x00001428
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060000B4 RID: 180 RVA: 0x0000324C File Offset: 0x0000144C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00003270 File Offset: 0x00001470
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DATE
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00003294 File Offset: 0x00001494
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x000032B8 File Offset: 0x000014B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060000B8 RID: 184 RVA: 0x000032DC File Offset: 0x000014DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x00003300 File Offset: 0x00001500
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060000BA RID: 186 RVA: 0x00003324 File Offset: 0x00001524
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00003348 File Offset: 0x00001548
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060000BC RID: 188 RVA: 0x0000336C File Offset: 0x0000156C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060000BD RID: 189 RVA: 0x00003390 File Offset: 0x00001590
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
