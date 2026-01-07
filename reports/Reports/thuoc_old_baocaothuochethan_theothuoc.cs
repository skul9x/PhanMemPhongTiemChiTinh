using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011E RID: 286
	public class thuoc_old_baocaothuochethan_theothuoc : ReportClass
	{
		// Token: 0x17000B90 RID: 2960
		// (get) Token: 0x06001117 RID: 4375 RVA: 0x0001CDF0 File Offset: 0x0001AFF0
		// (set) Token: 0x06001118 RID: 4376 RVA: 0x0001CE07 File Offset: 0x0001B007
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaothuochethan_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B91 RID: 2961
		// (get) Token: 0x06001119 RID: 4377 RVA: 0x0001CE0C File Offset: 0x0001B00C
		// (set) Token: 0x0600111A RID: 4378 RVA: 0x0001CE1F File Offset: 0x0001B01F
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

		// Token: 0x17000B92 RID: 2962
		// (get) Token: 0x0600111B RID: 4379 RVA: 0x0001CE24 File Offset: 0x0001B024
		// (set) Token: 0x0600111C RID: 4380 RVA: 0x0001CE3B File Offset: 0x0001B03B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaothuochethan_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B93 RID: 2963
		// (get) Token: 0x0600111D RID: 4381 RVA: 0x0001CE40 File Offset: 0x0001B040
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B94 RID: 2964
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x0001CE64 File Offset: 0x0001B064
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0001CE88 File Offset: 0x0001B088
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0001CEAC File Offset: 0x0001B0AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001121 RID: 4385 RVA: 0x0001CED0 File Offset: 0x0001B0D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x0001CEF4 File Offset: 0x0001B0F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B99 RID: 2969
		// (get) Token: 0x06001123 RID: 4387 RVA: 0x0001CF18 File Offset: 0x0001B118
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B9A RID: 2970
		// (get) Token: 0x06001124 RID: 4388 RVA: 0x0001CF3C File Offset: 0x0001B13C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B9B RID: 2971
		// (get) Token: 0x06001125 RID: 4389 RVA: 0x0001CF60 File Offset: 0x0001B160
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B9C RID: 2972
		// (get) Token: 0x06001126 RID: 4390 RVA: 0x0001CF84 File Offset: 0x0001B184
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B9D RID: 2973
		// (get) Token: 0x06001127 RID: 4391 RVA: 0x0001CFA8 File Offset: 0x0001B1A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B9E RID: 2974
		// (get) Token: 0x06001128 RID: 4392 RVA: 0x0001CFCC File Offset: 0x0001B1CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001129 RID: 4393 RVA: 0x0001CFF0 File Offset: 0x0001B1F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000BA0 RID: 2976
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x0001D014 File Offset: 0x0001B214
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000BA1 RID: 2977
		// (get) Token: 0x0600112B RID: 4395 RVA: 0x0001D038 File Offset: 0x0001B238
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
