using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013A RID: 314
	public class thuoc_noitru_phieudenghicapphatthuoc : ReportClass
	{
		// Token: 0x17000CD3 RID: 3283
		// (get) Token: 0x060012E6 RID: 4838 RVA: 0x0001FCAC File Offset: 0x0001DEAC
		// (set) Token: 0x060012E7 RID: 4839 RVA: 0x0001FCC3 File Offset: 0x0001DEC3
		public override string ResourceName
		{
			get
			{
				return "thuoc_noitru_phieudenghicapphatthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CD4 RID: 3284
		// (get) Token: 0x060012E8 RID: 4840 RVA: 0x0001FCC8 File Offset: 0x0001DEC8
		// (set) Token: 0x060012E9 RID: 4841 RVA: 0x0001FCDB File Offset: 0x0001DEDB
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

		// Token: 0x17000CD5 RID: 3285
		// (get) Token: 0x060012EA RID: 4842 RVA: 0x0001FCE0 File Offset: 0x0001DEE0
		// (set) Token: 0x060012EB RID: 4843 RVA: 0x0001FCF7 File Offset: 0x0001DEF7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_noitru_phieudenghicapphatthuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CD6 RID: 3286
		// (get) Token: 0x060012EC RID: 4844 RVA: 0x0001FCFC File Offset: 0x0001DEFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000CD7 RID: 3287
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0001FD20 File Offset: 0x0001DF20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000CD8 RID: 3288
		// (get) Token: 0x060012EE RID: 4846 RVA: 0x0001FD44 File Offset: 0x0001DF44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CD9 RID: 3289
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0001FD68 File Offset: 0x0001DF68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CDA RID: 3290
		// (get) Token: 0x060012F0 RID: 4848 RVA: 0x0001FD8C File Offset: 0x0001DF8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CDB RID: 3291
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0001FDB0 File Offset: 0x0001DFB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000CDC RID: 3292
		// (get) Token: 0x060012F2 RID: 4850 RVA: 0x0001FDD4 File Offset: 0x0001DFD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000CDD RID: 3293
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0001FDF8 File Offset: 0x0001DFF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
