using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000006 RID: 6
	public class baocao_thutienkham_tonghop : ReportClass
	{
		// Token: 0x1700002E RID: 46
		// (get) Token: 0x06000043 RID: 67 RVA: 0x000026E0 File Offset: 0x000008E0
		// (set) Token: 0x06000044 RID: 68 RVA: 0x000026F7 File Offset: 0x000008F7
		public override string ResourceName
		{
			get
			{
				return "baocao_thutienkham_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x06000045 RID: 69 RVA: 0x000026FC File Offset: 0x000008FC
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000270F File Offset: 0x0000090F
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

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002714 File Offset: 0x00000914
		// (set) Token: 0x06000048 RID: 72 RVA: 0x0000272B File Offset: 0x0000092B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_thutienkham_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002730 File Offset: 0x00000930
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002754 File Offset: 0x00000954
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002778 File Offset: 0x00000978
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000279C File Offset: 0x0000099C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000027C0 File Offset: 0x000009C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000027E4 File Offset: 0x000009E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002808 File Offset: 0x00000A08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x06000050 RID: 80 RVA: 0x0000282C File Offset: 0x00000A2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00002850 File Offset: 0x00000A50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002874 File Offset: 0x00000A74
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002898 File Offset: 0x00000A98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000054 RID: 84 RVA: 0x000028BC File Offset: 0x00000ABC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700003D RID: 61
		// (get) Token: 0x06000055 RID: 85 RVA: 0x000028E0 File Offset: 0x00000AE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002904 File Offset: 0x00000B04
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
