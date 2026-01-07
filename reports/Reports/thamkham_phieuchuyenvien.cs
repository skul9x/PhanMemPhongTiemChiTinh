using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001C RID: 28
	public class thamkham_phieuchuyenvien : ReportClass
	{
		// Token: 0x17000134 RID: 308
		// (get) Token: 0x060001B7 RID: 439 RVA: 0x00004CC0 File Offset: 0x00002EC0
		// (set) Token: 0x060001B8 RID: 440 RVA: 0x00004CD7 File Offset: 0x00002ED7
		public override string ResourceName
		{
			get
			{
				return "thamkham_phieuchuyenvien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x060001B9 RID: 441 RVA: 0x00004CDC File Offset: 0x00002EDC
		// (set) Token: 0x060001BA RID: 442 RVA: 0x00004CEF File Offset: 0x00002EEF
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

		// Token: 0x17000136 RID: 310
		// (get) Token: 0x060001BB RID: 443 RVA: 0x00004CF4 File Offset: 0x00002EF4
		// (set) Token: 0x060001BC RID: 444 RVA: 0x00004D0B File Offset: 0x00002F0B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_phieuchuyenvien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060001BD RID: 445 RVA: 0x00004D10 File Offset: 0x00002F10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060001BE RID: 446 RVA: 0x00004D34 File Offset: 0x00002F34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060001BF RID: 447 RVA: 0x00004D58 File Offset: 0x00002F58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060001C0 RID: 448 RVA: 0x00004D7C File Offset: 0x00002F7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x00004DA0 File Offset: 0x00002FA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x00004DC4 File Offset: 0x00002FC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00004DE8 File Offset: 0x00002FE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x00004E0C File Offset: 0x0000300C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x00004E30 File Offset: 0x00003030
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060001C6 RID: 454 RVA: 0x00004E54 File Offset: 0x00003054
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060001C7 RID: 455 RVA: 0x00004E78 File Offset: 0x00003078
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060001C8 RID: 456 RVA: 0x00004E9C File Offset: 0x0000309C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060001C9 RID: 457 RVA: 0x00004EC0 File Offset: 0x000030C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
