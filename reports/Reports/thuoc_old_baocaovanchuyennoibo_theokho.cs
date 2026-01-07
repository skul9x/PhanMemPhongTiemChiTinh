using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000124 RID: 292
	public class thuoc_old_baocaovanchuyennoibo_theokho : ReportClass
	{
		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x06001178 RID: 4472 RVA: 0x0001D7A4 File Offset: 0x0001B9A4
		// (set) Token: 0x06001179 RID: 4473 RVA: 0x0001D7BB File Offset: 0x0001B9BB
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaovanchuyennoibo_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x0001D7C0 File Offset: 0x0001B9C0
		// (set) Token: 0x0600117B RID: 4475 RVA: 0x0001D7D3 File Offset: 0x0001B9D3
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

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x0001D7D8 File Offset: 0x0001B9D8
		// (set) Token: 0x0600117D RID: 4477 RVA: 0x0001D7EF File Offset: 0x0001B9EF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaovanchuyennoibo_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x0001D7F4 File Offset: 0x0001B9F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x0001D818 File Offset: 0x0001BA18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x0001D83C File Offset: 0x0001BA3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x0001D860 File Offset: 0x0001BA60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x0001D884 File Offset: 0x0001BA84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x0001D8A8 File Offset: 0x0001BAA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x0001D8CC File Offset: 0x0001BACC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x0001D8F0 File Offset: 0x0001BAF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x0001D914 File Offset: 0x0001BB14
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x0001D938 File Offset: 0x0001BB38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x0001D95C File Offset: 0x0001BB5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000BE1 RID: 3041
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x0001D980 File Offset: 0x0001BB80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000BE2 RID: 3042
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x0001D9A4 File Offset: 0x0001BBA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000BE3 RID: 3043
		// (get) Token: 0x0600118B RID: 4491 RVA: 0x0001D9C8 File Offset: 0x0001BBC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000BE4 RID: 3044
		// (get) Token: 0x0600118C RID: 4492 RVA: 0x0001D9EC File Offset: 0x0001BBEC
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
