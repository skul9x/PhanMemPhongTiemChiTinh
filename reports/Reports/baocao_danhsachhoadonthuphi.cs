using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200000A RID: 10
	public class baocao_danhsachhoadonthuphi : ReportClass
	{
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000082 RID: 130 RVA: 0x00002D1C File Offset: 0x00000F1C
		// (set) Token: 0x06000083 RID: 131 RVA: 0x00002D33 File Offset: 0x00000F33
		public override string ResourceName
		{
			get
			{
				return "baocao_danhsachhoadonthuphi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x06000084 RID: 132 RVA: 0x00002D38 File Offset: 0x00000F38
		// (set) Token: 0x06000085 RID: 133 RVA: 0x00002D4B File Offset: 0x00000F4B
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

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x06000086 RID: 134 RVA: 0x00002D50 File Offset: 0x00000F50
		// (set) Token: 0x06000087 RID: 135 RVA: 0x00002D67 File Offset: 0x00000F67
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_danhsachhoadonthuphi.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000088 RID: 136 RVA: 0x00002D6C File Offset: 0x00000F6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000089 RID: 137 RVA: 0x00002D90 File Offset: 0x00000F90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x0600008A RID: 138 RVA: 0x00002DB4 File Offset: 0x00000FB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600008B RID: 139 RVA: 0x00002DD8 File Offset: 0x00000FD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600008C RID: 140 RVA: 0x00002DFC File Offset: 0x00000FFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600008D RID: 141 RVA: 0x00002E20 File Offset: 0x00001020
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002E44 File Offset: 0x00001044
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x0600008F RID: 143 RVA: 0x00002E68 File Offset: 0x00001068
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002E8C File Offset: 0x0000108C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x06000091 RID: 145 RVA: 0x00002EB0 File Offset: 0x000010B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000066 RID: 102
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002ED4 File Offset: 0x000010D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000093 RID: 147 RVA: 0x00002EF8 File Offset: 0x000010F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002F1C File Offset: 0x0000111C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x06000095 RID: 149 RVA: 0x00002F40 File Offset: 0x00001140
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x06000096 RID: 150 RVA: 0x00002F64 File Offset: 0x00001164
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x06000097 RID: 151 RVA: 0x00002F88 File Offset: 0x00001188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x06000098 RID: 152 RVA: 0x00002FAC File Offset: 0x000011AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000099 RID: 153 RVA: 0x00002FD0 File Offset: 0x000011D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600009A RID: 154 RVA: 0x00002FF4 File Offset: 0x000011F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x0600009B RID: 155 RVA: 0x00003018 File Offset: 0x00001218
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Hienthinhom
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
