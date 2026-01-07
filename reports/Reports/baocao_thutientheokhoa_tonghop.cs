using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000004 RID: 4
	public class baocao_thutientheokhoa_tonghop : ReportClass
	{
		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000023 RID: 35 RVA: 0x000023B0 File Offset: 0x000005B0
		// (set) Token: 0x06000024 RID: 36 RVA: 0x000023C7 File Offset: 0x000005C7
		public override string ResourceName
		{
			get
			{
				return "baocao_thutientheokhoa_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000025 RID: 37 RVA: 0x000023CC File Offset: 0x000005CC
		// (set) Token: 0x06000026 RID: 38 RVA: 0x000023DF File Offset: 0x000005DF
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

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000027 RID: 39 RVA: 0x000023E4 File Offset: 0x000005E4
		// (set) Token: 0x06000028 RID: 40 RVA: 0x000023FB File Offset: 0x000005FB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_thutientheokhoa_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000029 RID: 41 RVA: 0x00002400 File Offset: 0x00000600
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002424 File Offset: 0x00000624
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002448 File Offset: 0x00000648
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000246C File Offset: 0x0000066C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002490 File Offset: 0x00000690
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600002E RID: 46 RVA: 0x000024B4 File Offset: 0x000006B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600002F RID: 47 RVA: 0x000024D8 File Offset: 0x000006D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000030 RID: 48 RVA: 0x000024FC File Offset: 0x000006FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002520 File Offset: 0x00000720
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000032 RID: 50 RVA: 0x00002544 File Offset: 0x00000744
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002568 File Offset: 0x00000768
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000034 RID: 52 RVA: 0x0000258C File Offset: 0x0000078C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000025B0 File Offset: 0x000007B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000036 RID: 54 RVA: 0x000025D4 File Offset: 0x000007D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TONGTIEN_CHU
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000025F8 File Offset: 0x000007F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000038 RID: 56 RVA: 0x0000261C File Offset: 0x0000081C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
