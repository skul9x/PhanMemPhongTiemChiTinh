using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000008 RID: 8
	public class baocao_thutienkham_chitiet : ReportClass
	{
		// Token: 0x17000042 RID: 66
		// (get) Token: 0x06000061 RID: 97 RVA: 0x000029C8 File Offset: 0x00000BC8
		// (set) Token: 0x06000062 RID: 98 RVA: 0x000029DF File Offset: 0x00000BDF
		public override string ResourceName
		{
			get
			{
				return "baocao_thutienkham_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x06000063 RID: 99 RVA: 0x000029E4 File Offset: 0x00000BE4
		// (set) Token: 0x06000064 RID: 100 RVA: 0x000029F7 File Offset: 0x00000BF7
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

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x06000065 RID: 101 RVA: 0x000029FC File Offset: 0x00000BFC
		// (set) Token: 0x06000066 RID: 102 RVA: 0x00002A13 File Offset: 0x00000C13
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_thutienkham_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000067 RID: 103 RVA: 0x00002A18 File Offset: 0x00000C18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000068 RID: 104 RVA: 0x00002A3C File Offset: 0x00000C3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000069 RID: 105 RVA: 0x00002A60 File Offset: 0x00000C60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600006A RID: 106 RVA: 0x00002A84 File Offset: 0x00000C84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600006B RID: 107 RVA: 0x00002AA8 File Offset: 0x00000CA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600006C RID: 108 RVA: 0x00002ACC File Offset: 0x00000CCC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x0600006D RID: 109 RVA: 0x00002AF0 File Offset: 0x00000CF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x0600006E RID: 110 RVA: 0x00002B14 File Offset: 0x00000D14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00002B38 File Offset: 0x00000D38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00002B5C File Offset: 0x00000D5C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000071 RID: 113 RVA: 0x00002B80 File Offset: 0x00000D80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000072 RID: 114 RVA: 0x00002BA4 File Offset: 0x00000DA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00002BC8 File Offset: 0x00000DC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00002BEC File Offset: 0x00000DEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00002C10 File Offset: 0x00000E10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000076 RID: 118 RVA: 0x00002C34 File Offset: 0x00000E34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000077 RID: 119 RVA: 0x00002C58 File Offset: 0x00000E58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
