using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200015E RID: 350
	public class tiepdon_PhieuKCB_BHYT_A5 : ReportClass
	{
		// Token: 0x17000E06 RID: 3590
		// (get) Token: 0x060014CD RID: 5325 RVA: 0x00022988 File Offset: 0x00020B88
		// (set) Token: 0x060014CE RID: 5326 RVA: 0x0002299F File Offset: 0x00020B9F
		public override string ResourceName
		{
			get
			{
				return "tiepdon_PhieuKCB_BHYT_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x060014CF RID: 5327 RVA: 0x000229A4 File Offset: 0x00020BA4
		// (set) Token: 0x060014D0 RID: 5328 RVA: 0x000229B7 File Offset: 0x00020BB7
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

		// Token: 0x17000E08 RID: 3592
		// (get) Token: 0x060014D1 RID: 5329 RVA: 0x000229BC File Offset: 0x00020BBC
		// (set) Token: 0x060014D2 RID: 5330 RVA: 0x000229D3 File Offset: 0x00020BD3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.tiepdon_PhieuKCB_BHYT_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E09 RID: 3593
		// (get) Token: 0x060014D3 RID: 5331 RVA: 0x000229D8 File Offset: 0x00020BD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000E0A RID: 3594
		// (get) Token: 0x060014D4 RID: 5332 RVA: 0x000229FC File Offset: 0x00020BFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000E0B RID: 3595
		// (get) Token: 0x060014D5 RID: 5333 RVA: 0x00022A20 File Offset: 0x00020C20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000E0C RID: 3596
		// (get) Token: 0x060014D6 RID: 5334 RVA: 0x00022A44 File Offset: 0x00020C44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000E0D RID: 3597
		// (get) Token: 0x060014D7 RID: 5335 RVA: 0x00022A68 File Offset: 0x00020C68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000E0E RID: 3598
		// (get) Token: 0x060014D8 RID: 5336 RVA: 0x00022A8C File Offset: 0x00020C8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000E0F RID: 3599
		// (get) Token: 0x060014D9 RID: 5337 RVA: 0x00022AB0 File Offset: 0x00020CB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000E10 RID: 3600
		// (get) Token: 0x060014DA RID: 5338 RVA: 0x00022AD4 File Offset: 0x00020CD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000E11 RID: 3601
		// (get) Token: 0x060014DB RID: 5339 RVA: 0x00022AF8 File Offset: 0x00020CF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000E12 RID: 3602
		// (get) Token: 0x060014DC RID: 5340 RVA: 0x00022B1C File Offset: 0x00020D1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000E13 RID: 3603
		// (get) Token: 0x060014DD RID: 5341 RVA: 0x00022B40 File Offset: 0x00020D40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000E14 RID: 3604
		// (get) Token: 0x060014DE RID: 5342 RVA: 0x00022B64 File Offset: 0x00020D64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
