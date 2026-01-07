using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000162 RID: 354
	public class tiepdon_PhieuKCB_Dvu_A5 : ReportClass
	{
		// Token: 0x17000E2A RID: 3626
		// (get) Token: 0x06001505 RID: 5381 RVA: 0x00022EC8 File Offset: 0x000210C8
		// (set) Token: 0x06001506 RID: 5382 RVA: 0x00022EDF File Offset: 0x000210DF
		public override string ResourceName
		{
			get
			{
				return "tiepdon_PhieuKCB_Dvu_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E2B RID: 3627
		// (get) Token: 0x06001507 RID: 5383 RVA: 0x00022EE4 File Offset: 0x000210E4
		// (set) Token: 0x06001508 RID: 5384 RVA: 0x00022EF7 File Offset: 0x000210F7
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

		// Token: 0x17000E2C RID: 3628
		// (get) Token: 0x06001509 RID: 5385 RVA: 0x00022EFC File Offset: 0x000210FC
		// (set) Token: 0x0600150A RID: 5386 RVA: 0x00022F13 File Offset: 0x00021113
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.tiepdon_PhieuKCB_Dvu_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E2D RID: 3629
		// (get) Token: 0x0600150B RID: 5387 RVA: 0x00022F18 File Offset: 0x00021118
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000E2E RID: 3630
		// (get) Token: 0x0600150C RID: 5388 RVA: 0x00022F3C File Offset: 0x0002113C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000E2F RID: 3631
		// (get) Token: 0x0600150D RID: 5389 RVA: 0x00022F60 File Offset: 0x00021160
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000E30 RID: 3632
		// (get) Token: 0x0600150E RID: 5390 RVA: 0x00022F84 File Offset: 0x00021184
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000E31 RID: 3633
		// (get) Token: 0x0600150F RID: 5391 RVA: 0x00022FA8 File Offset: 0x000211A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000E32 RID: 3634
		// (get) Token: 0x06001510 RID: 5392 RVA: 0x00022FCC File Offset: 0x000211CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000E33 RID: 3635
		// (get) Token: 0x06001511 RID: 5393 RVA: 0x00022FF0 File Offset: 0x000211F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000E34 RID: 3636
		// (get) Token: 0x06001512 RID: 5394 RVA: 0x00023014 File Offset: 0x00021214
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000E35 RID: 3637
		// (get) Token: 0x06001513 RID: 5395 RVA: 0x00023038 File Offset: 0x00021238
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000E36 RID: 3638
		// (get) Token: 0x06001514 RID: 5396 RVA: 0x0002305C File Offset: 0x0002125C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000E37 RID: 3639
		// (get) Token: 0x06001515 RID: 5397 RVA: 0x00023080 File Offset: 0x00021280
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000E38 RID: 3640
		// (get) Token: 0x06001516 RID: 5398 RVA: 0x000230A4 File Offset: 0x000212A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
