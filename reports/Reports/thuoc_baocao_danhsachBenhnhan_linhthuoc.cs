using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012C RID: 300
	public class thuoc_baocao_danhsachBenhnhan_linhthuoc : ReportClass
	{
		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x060011F4 RID: 4596 RVA: 0x0001E3D4 File Offset: 0x0001C5D4
		// (set) Token: 0x060011F5 RID: 4597 RVA: 0x0001E3EB File Offset: 0x0001C5EB
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_danhsachBenhnhan_linhthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x0001E3F0 File Offset: 0x0001C5F0
		// (set) Token: 0x060011F7 RID: 4599 RVA: 0x0001E403 File Offset: 0x0001C603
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

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x060011F8 RID: 4600 RVA: 0x0001E408 File Offset: 0x0001C608
		// (set) Token: 0x060011F9 RID: 4601 RVA: 0x0001E41F File Offset: 0x0001C61F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_danhsachBenhnhan_linhthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x060011FA RID: 4602 RVA: 0x0001E424 File Offset: 0x0001C624
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C2B RID: 3115
		// (get) Token: 0x060011FB RID: 4603 RVA: 0x0001E448 File Offset: 0x0001C648
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C2C RID: 3116
		// (get) Token: 0x060011FC RID: 4604 RVA: 0x0001E46C File Offset: 0x0001C66C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C2D RID: 3117
		// (get) Token: 0x060011FD RID: 4605 RVA: 0x0001E490 File Offset: 0x0001C690
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x060011FE RID: 4606 RVA: 0x0001E4B4 File Offset: 0x0001C6B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x060011FF RID: 4607 RVA: 0x0001E4D8 File Offset: 0x0001C6D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06001200 RID: 4608 RVA: 0x0001E4FC File Offset: 0x0001C6FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C31 RID: 3121
		// (get) Token: 0x06001201 RID: 4609 RVA: 0x0001E520 File Offset: 0x0001C720
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C32 RID: 3122
		// (get) Token: 0x06001202 RID: 4610 RVA: 0x0001E544 File Offset: 0x0001C744
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C33 RID: 3123
		// (get) Token: 0x06001203 RID: 4611 RVA: 0x0001E568 File Offset: 0x0001C768
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C34 RID: 3124
		// (get) Token: 0x06001204 RID: 4612 RVA: 0x0001E58C File Offset: 0x0001C78C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C35 RID: 3125
		// (get) Token: 0x06001205 RID: 4613 RVA: 0x0001E5B0 File Offset: 0x0001C7B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C36 RID: 3126
		// (get) Token: 0x06001206 RID: 4614 RVA: 0x0001E5D4 File Offset: 0x0001C7D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000C37 RID: 3127
		// (get) Token: 0x06001207 RID: 4615 RVA: 0x0001E5F8 File Offset: 0x0001C7F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Deparment_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000C38 RID: 3128
		// (get) Token: 0x06001208 RID: 4616 RVA: 0x0001E61C File Offset: 0x0001C81C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
