using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012A RID: 298
	public class thuoc_baocao_chitiet_thuoccapphat_benhnhan : ReportClass
	{
		// Token: 0x17000C12 RID: 3090
		// (get) Token: 0x060011D5 RID: 4565 RVA: 0x0001E0C8 File Offset: 0x0001C2C8
		// (set) Token: 0x060011D6 RID: 4566 RVA: 0x0001E0DF File Offset: 0x0001C2DF
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_chitiet_thuoccapphat_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C13 RID: 3091
		// (get) Token: 0x060011D7 RID: 4567 RVA: 0x0001E0E4 File Offset: 0x0001C2E4
		// (set) Token: 0x060011D8 RID: 4568 RVA: 0x0001E0F7 File Offset: 0x0001C2F7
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

		// Token: 0x17000C14 RID: 3092
		// (get) Token: 0x060011D9 RID: 4569 RVA: 0x0001E0FC File Offset: 0x0001C2FC
		// (set) Token: 0x060011DA RID: 4570 RVA: 0x0001E113 File Offset: 0x0001C313
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_chitiet_thuoccapphat_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C15 RID: 3093
		// (get) Token: 0x060011DB RID: 4571 RVA: 0x0001E118 File Offset: 0x0001C318
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C16 RID: 3094
		// (get) Token: 0x060011DC RID: 4572 RVA: 0x0001E13C File Offset: 0x0001C33C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C17 RID: 3095
		// (get) Token: 0x060011DD RID: 4573 RVA: 0x0001E160 File Offset: 0x0001C360
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C18 RID: 3096
		// (get) Token: 0x060011DE RID: 4574 RVA: 0x0001E184 File Offset: 0x0001C384
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C19 RID: 3097
		// (get) Token: 0x060011DF RID: 4575 RVA: 0x0001E1A8 File Offset: 0x0001C3A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C1A RID: 3098
		// (get) Token: 0x060011E0 RID: 4576 RVA: 0x0001E1CC File Offset: 0x0001C3CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C1B RID: 3099
		// (get) Token: 0x060011E1 RID: 4577 RVA: 0x0001E1F0 File Offset: 0x0001C3F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C1C RID: 3100
		// (get) Token: 0x060011E2 RID: 4578 RVA: 0x0001E214 File Offset: 0x0001C414
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C1D RID: 3101
		// (get) Token: 0x060011E3 RID: 4579 RVA: 0x0001E238 File Offset: 0x0001C438
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C1E RID: 3102
		// (get) Token: 0x060011E4 RID: 4580 RVA: 0x0001E25C File Offset: 0x0001C45C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x060011E5 RID: 4581 RVA: 0x0001E280 File Offset: 0x0001C480
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C20 RID: 3104
		// (get) Token: 0x060011E6 RID: 4582 RVA: 0x0001E2A4 File Offset: 0x0001C4A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C21 RID: 3105
		// (get) Token: 0x060011E7 RID: 4583 RVA: 0x0001E2C8 File Offset: 0x0001C4C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000C22 RID: 3106
		// (get) Token: 0x060011E8 RID: 4584 RVA: 0x0001E2EC File Offset: 0x0001C4EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Deparment_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000C23 RID: 3107
		// (get) Token: 0x060011E9 RID: 4585 RVA: 0x0001E310 File Offset: 0x0001C510
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
