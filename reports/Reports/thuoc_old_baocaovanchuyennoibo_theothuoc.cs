using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000128 RID: 296
	public class thuoc_old_baocaovanchuyennoibo_theothuoc : ReportClass
	{
		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x0001DDBC File Offset: 0x0001BFBC
		// (set) Token: 0x060011B7 RID: 4535 RVA: 0x0001DDD3 File Offset: 0x0001BFD3
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaovanchuyennoibo_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x0001DDD8 File Offset: 0x0001BFD8
		// (set) Token: 0x060011B9 RID: 4537 RVA: 0x0001DDEB File Offset: 0x0001BFEB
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

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x060011BA RID: 4538 RVA: 0x0001DDF0 File Offset: 0x0001BFF0
		// (set) Token: 0x060011BB RID: 4539 RVA: 0x0001DE07 File Offset: 0x0001C007
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaovanchuyennoibo_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x060011BC RID: 4540 RVA: 0x0001DE0C File Offset: 0x0001C00C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x060011BD RID: 4541 RVA: 0x0001DE30 File Offset: 0x0001C030
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x060011BE RID: 4542 RVA: 0x0001DE54 File Offset: 0x0001C054
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x060011BF RID: 4543 RVA: 0x0001DE78 File Offset: 0x0001C078
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C04 RID: 3076
		// (get) Token: 0x060011C0 RID: 4544 RVA: 0x0001DE9C File Offset: 0x0001C09C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C05 RID: 3077
		// (get) Token: 0x060011C1 RID: 4545 RVA: 0x0001DEC0 File Offset: 0x0001C0C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000C06 RID: 3078
		// (get) Token: 0x060011C2 RID: 4546 RVA: 0x0001DEE4 File Offset: 0x0001C0E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000C07 RID: 3079
		// (get) Token: 0x060011C3 RID: 4547 RVA: 0x0001DF08 File Offset: 0x0001C108
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C08 RID: 3080
		// (get) Token: 0x060011C4 RID: 4548 RVA: 0x0001DF2C File Offset: 0x0001C12C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C09 RID: 3081
		// (get) Token: 0x060011C5 RID: 4549 RVA: 0x0001DF50 File Offset: 0x0001C150
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C0A RID: 3082
		// (get) Token: 0x060011C6 RID: 4550 RVA: 0x0001DF74 File Offset: 0x0001C174
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C0B RID: 3083
		// (get) Token: 0x060011C7 RID: 4551 RVA: 0x0001DF98 File Offset: 0x0001C198
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C0C RID: 3084
		// (get) Token: 0x060011C8 RID: 4552 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C0D RID: 3085
		// (get) Token: 0x060011C9 RID: 4553 RVA: 0x0001DFE0 File Offset: 0x0001C1E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C0E RID: 3086
		// (get) Token: 0x060011CA RID: 4554 RVA: 0x0001E004 File Offset: 0x0001C204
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
