using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000136 RID: 310
	public class thuoc_danhmucthuoc : ReportClass
	{
		// Token: 0x17000CAF RID: 3247
		// (get) Token: 0x060012AE RID: 4782 RVA: 0x0001F76C File Offset: 0x0001D96C
		// (set) Token: 0x060012AF RID: 4783 RVA: 0x0001F783 File Offset: 0x0001D983
		public override string ResourceName
		{
			get
			{
				return "thuoc_danhmucthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CB0 RID: 3248
		// (get) Token: 0x060012B0 RID: 4784 RVA: 0x0001F788 File Offset: 0x0001D988
		// (set) Token: 0x060012B1 RID: 4785 RVA: 0x0001F79B File Offset: 0x0001D99B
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

		// Token: 0x17000CB1 RID: 3249
		// (get) Token: 0x060012B2 RID: 4786 RVA: 0x0001F7A0 File Offset: 0x0001D9A0
		// (set) Token: 0x060012B3 RID: 4787 RVA: 0x0001F7B7 File Offset: 0x0001D9B7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_danhmucthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CB2 RID: 3250
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x0001F7BC File Offset: 0x0001D9BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000CB3 RID: 3251
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x0001F7E0 File Offset: 0x0001D9E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000CB4 RID: 3252
		// (get) Token: 0x060012B6 RID: 4790 RVA: 0x0001F804 File Offset: 0x0001DA04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CB5 RID: 3253
		// (get) Token: 0x060012B7 RID: 4791 RVA: 0x0001F828 File Offset: 0x0001DA28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0001F84C File Offset: 0x0001DA4C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x060012B9 RID: 4793 RVA: 0x0001F870 File Offset: 0x0001DA70
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000CB8 RID: 3256
		// (get) Token: 0x060012BA RID: 4794 RVA: 0x0001F894 File Offset: 0x0001DA94
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000CB9 RID: 3257
		// (get) Token: 0x060012BB RID: 4795 RVA: 0x0001F8B8 File Offset: 0x0001DAB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000CBA RID: 3258
		// (get) Token: 0x060012BC RID: 4796 RVA: 0x0001F8DC File Offset: 0x0001DADC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000CBB RID: 3259
		// (get) Token: 0x060012BD RID: 4797 RVA: 0x0001F900 File Offset: 0x0001DB00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000CBC RID: 3260
		// (get) Token: 0x060012BE RID: 4798 RVA: 0x0001F924 File Offset: 0x0001DB24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Nhomthuoc
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000CBD RID: 3261
		// (get) Token: 0x060012BF RID: 4799 RVA: 0x0001F948 File Offset: 0x0001DB48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}
	}
}
