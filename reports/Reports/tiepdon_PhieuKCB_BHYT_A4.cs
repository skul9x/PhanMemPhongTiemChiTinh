using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015C RID: 348
	public class tiepdon_PhieuKCB_BHYT_A4 : ReportClass
	{
		// Token: 0x17000DF5 RID: 3573
		// (get) Token: 0x060014B2 RID: 5298 RVA: 0x0002270C File Offset: 0x0002090C
		// (set) Token: 0x060014B3 RID: 5299 RVA: 0x00022723 File Offset: 0x00020923
		public override string ResourceName
		{
			get
			{
				return "tiepdon_PhieuKCB_BHYT_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DF6 RID: 3574
		// (get) Token: 0x060014B4 RID: 5300 RVA: 0x00022728 File Offset: 0x00020928
		// (set) Token: 0x060014B5 RID: 5301 RVA: 0x0002273B File Offset: 0x0002093B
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

		// Token: 0x17000DF7 RID: 3575
		// (get) Token: 0x060014B6 RID: 5302 RVA: 0x00022740 File Offset: 0x00020940
		// (set) Token: 0x060014B7 RID: 5303 RVA: 0x00022757 File Offset: 0x00020957
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.tiepdon_PhieuKCB_BHYT_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DF8 RID: 3576
		// (get) Token: 0x060014B8 RID: 5304 RVA: 0x0002275C File Offset: 0x0002095C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DF9 RID: 3577
		// (get) Token: 0x060014B9 RID: 5305 RVA: 0x00022780 File Offset: 0x00020980
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DFA RID: 3578
		// (get) Token: 0x060014BA RID: 5306 RVA: 0x000227A4 File Offset: 0x000209A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DFB RID: 3579
		// (get) Token: 0x060014BB RID: 5307 RVA: 0x000227C8 File Offset: 0x000209C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DFC RID: 3580
		// (get) Token: 0x060014BC RID: 5308 RVA: 0x000227EC File Offset: 0x000209EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000DFD RID: 3581
		// (get) Token: 0x060014BD RID: 5309 RVA: 0x00022810 File Offset: 0x00020A10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000DFE RID: 3582
		// (get) Token: 0x060014BE RID: 5310 RVA: 0x00022834 File Offset: 0x00020A34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000DFF RID: 3583
		// (get) Token: 0x060014BF RID: 5311 RVA: 0x00022858 File Offset: 0x00020A58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000E00 RID: 3584
		// (get) Token: 0x060014C0 RID: 5312 RVA: 0x0002287C File Offset: 0x00020A7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x060014C1 RID: 5313 RVA: 0x000228A0 File Offset: 0x00020AA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000E02 RID: 3586
		// (get) Token: 0x060014C2 RID: 5314 RVA: 0x000228C4 File Offset: 0x00020AC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
