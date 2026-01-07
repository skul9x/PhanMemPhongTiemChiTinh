using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000010 RID: 16
	public class baocao_tiepdonbenhnhan_tonghop : ReportClass
	{
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00003814 File Offset: 0x00001A14
		// (set) Token: 0x060000ED RID: 237 RVA: 0x0000382B File Offset: 0x00001A2B
		public override string ResourceName
		{
			get
			{
				return "baocao_tiepdonbenhnhan_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00003830 File Offset: 0x00001A30
		// (set) Token: 0x060000EF RID: 239 RVA: 0x00003843 File Offset: 0x00001A43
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

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060000F0 RID: 240 RVA: 0x00003848 File Offset: 0x00001A48
		// (set) Token: 0x060000F1 RID: 241 RVA: 0x0000385F File Offset: 0x00001A5F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_tiepdonbenhnhan_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x00003864 File Offset: 0x00001A64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060000F3 RID: 243 RVA: 0x00003888 File Offset: 0x00001A88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000038AC File Offset: 0x00001AAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060000F5 RID: 245 RVA: 0x000038D0 File Offset: 0x00001AD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060000F6 RID: 246 RVA: 0x000038F4 File Offset: 0x00001AF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060000F7 RID: 247 RVA: 0x00003918 File Offset: 0x00001B18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060000F8 RID: 248 RVA: 0x0000393C File Offset: 0x00001B3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060000F9 RID: 249 RVA: 0x00003960 File Offset: 0x00001B60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060000FA RID: 250 RVA: 0x00003984 File Offset: 0x00001B84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060000FB RID: 251 RVA: 0x000039A8 File Offset: 0x00001BA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060000FC RID: 252 RVA: 0x000039CC File Offset: 0x00001BCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060000FD RID: 253 RVA: 0x000039F0 File Offset: 0x00001BF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00003A14 File Offset: 0x00001C14
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_UserName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060000FF RID: 255 RVA: 0x00003A38 File Offset: 0x00001C38
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000100 RID: 256 RVA: 0x00003A5C File Offset: 0x00001C5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000101 RID: 257 RVA: 0x00003A80 File Offset: 0x00001C80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000102 RID: 258 RVA: 0x00003AA4 File Offset: 0x00001CA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000103 RID: 259 RVA: 0x00003AC8 File Offset: 0x00001CC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00003AEC File Offset: 0x00001CEC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}
	}
}
