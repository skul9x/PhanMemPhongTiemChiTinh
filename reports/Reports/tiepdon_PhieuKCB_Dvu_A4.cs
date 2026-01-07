using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000160 RID: 352
	public class tiepdon_PhieuKCB_Dvu_A4 : ReportClass
	{
		// Token: 0x17000E18 RID: 3608
		// (get) Token: 0x060014E9 RID: 5353 RVA: 0x00022C28 File Offset: 0x00020E28
		// (set) Token: 0x060014EA RID: 5354 RVA: 0x00022C3F File Offset: 0x00020E3F
		public override string ResourceName
		{
			get
			{
				return "tiepdon_PhieuKCB_Dvu_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E19 RID: 3609
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00022C44 File Offset: 0x00020E44
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x00022C57 File Offset: 0x00020E57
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

		// Token: 0x17000E1A RID: 3610
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00022C5C File Offset: 0x00020E5C
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x00022C73 File Offset: 0x00020E73
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.tiepdon_PhieuKCB_Dvu_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E1B RID: 3611
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00022C78 File Offset: 0x00020E78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000E1C RID: 3612
		// (get) Token: 0x060014F0 RID: 5360 RVA: 0x00022C9C File Offset: 0x00020E9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000E1D RID: 3613
		// (get) Token: 0x060014F1 RID: 5361 RVA: 0x00022CC0 File Offset: 0x00020EC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000E1E RID: 3614
		// (get) Token: 0x060014F2 RID: 5362 RVA: 0x00022CE4 File Offset: 0x00020EE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x060014F3 RID: 5363 RVA: 0x00022D08 File Offset: 0x00020F08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x060014F4 RID: 5364 RVA: 0x00022D2C File Offset: 0x00020F2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000E21 RID: 3617
		// (get) Token: 0x060014F5 RID: 5365 RVA: 0x00022D50 File Offset: 0x00020F50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000E22 RID: 3618
		// (get) Token: 0x060014F6 RID: 5366 RVA: 0x00022D74 File Offset: 0x00020F74
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000E23 RID: 3619
		// (get) Token: 0x060014F7 RID: 5367 RVA: 0x00022D98 File Offset: 0x00020F98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x060014F8 RID: 5368 RVA: 0x00022DBC File Offset: 0x00020FBC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x060014F9 RID: 5369 RVA: 0x00022DE0 File Offset: 0x00020FE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000E26 RID: 3622
		// (get) Token: 0x060014FA RID: 5370 RVA: 0x00022E04 File Offset: 0x00021004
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
