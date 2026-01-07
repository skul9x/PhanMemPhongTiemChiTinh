using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011A RID: 282
	public class thuoc_old_baocaothuochethan_theokho : ReportClass
	{
		// Token: 0x17000B66 RID: 2918
		// (get) Token: 0x060010D9 RID: 4313 RVA: 0x0001C7D8 File Offset: 0x0001A9D8
		// (set) Token: 0x060010DA RID: 4314 RVA: 0x0001C7EF File Offset: 0x0001A9EF
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaothuochethan_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B67 RID: 2919
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x0001C7F4 File Offset: 0x0001A9F4
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x0001C807 File Offset: 0x0001AA07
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

		// Token: 0x17000B68 RID: 2920
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x0001C80C File Offset: 0x0001AA0C
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x0001C823 File Offset: 0x0001AA23
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaothuochethan_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x0001C828 File Offset: 0x0001AA28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x060010E0 RID: 4320 RVA: 0x0001C84C File Offset: 0x0001AA4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x060010E1 RID: 4321 RVA: 0x0001C870 File Offset: 0x0001AA70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x060010E2 RID: 4322 RVA: 0x0001C894 File Offset: 0x0001AA94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x060010E3 RID: 4323 RVA: 0x0001C8B8 File Offset: 0x0001AAB8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x060010E4 RID: 4324 RVA: 0x0001C8DC File Offset: 0x0001AADC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x060010E5 RID: 4325 RVA: 0x0001C900 File Offset: 0x0001AB00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x060010E6 RID: 4326 RVA: 0x0001C924 File Offset: 0x0001AB24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x060010E7 RID: 4327 RVA: 0x0001C948 File Offset: 0x0001AB48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x060010E8 RID: 4328 RVA: 0x0001C96C File Offset: 0x0001AB6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B73 RID: 2931
		// (get) Token: 0x060010E9 RID: 4329 RVA: 0x0001C990 File Offset: 0x0001AB90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B74 RID: 2932
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0001C9B4 File Offset: 0x0001ABB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B75 RID: 2933
		// (get) Token: 0x060010EB RID: 4331 RVA: 0x0001C9D8 File Offset: 0x0001ABD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B76 RID: 2934
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0001C9FC File Offset: 0x0001ABFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0001CA20 File Offset: 0x0001AC20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
