using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000126 RID: 294
	public class thuoc_old_baocaovanchuyennoibo_theongay : ReportClass
	{
		// Token: 0x17000BE8 RID: 3048
		// (get) Token: 0x06001197 RID: 4503 RVA: 0x0001DAB0 File Offset: 0x0001BCB0
		// (set) Token: 0x06001198 RID: 4504 RVA: 0x0001DAC7 File Offset: 0x0001BCC7
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaovanchuyennoibo_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BE9 RID: 3049
		// (get) Token: 0x06001199 RID: 4505 RVA: 0x0001DACC File Offset: 0x0001BCCC
		// (set) Token: 0x0600119A RID: 4506 RVA: 0x0001DADF File Offset: 0x0001BCDF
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

		// Token: 0x17000BEA RID: 3050
		// (get) Token: 0x0600119B RID: 4507 RVA: 0x0001DAE4 File Offset: 0x0001BCE4
		// (set) Token: 0x0600119C RID: 4508 RVA: 0x0001DAFB File Offset: 0x0001BCFB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaovanchuyennoibo_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BEB RID: 3051
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0001DB00 File Offset: 0x0001BD00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000BEC RID: 3052
		// (get) Token: 0x0600119E RID: 4510 RVA: 0x0001DB24 File Offset: 0x0001BD24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x0600119F RID: 4511 RVA: 0x0001DB48 File Offset: 0x0001BD48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x060011A0 RID: 4512 RVA: 0x0001DB6C File Offset: 0x0001BD6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x060011A1 RID: 4513 RVA: 0x0001DB90 File Offset: 0x0001BD90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x060011A2 RID: 4514 RVA: 0x0001DBB4 File Offset: 0x0001BDB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x060011A3 RID: 4515 RVA: 0x0001DBD8 File Offset: 0x0001BDD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060011A4 RID: 4516 RVA: 0x0001DBFC File Offset: 0x0001BDFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060011A5 RID: 4517 RVA: 0x0001DC20 File Offset: 0x0001BE20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060011A6 RID: 4518 RVA: 0x0001DC44 File Offset: 0x0001BE44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060011A7 RID: 4519 RVA: 0x0001DC68 File Offset: 0x0001BE68
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060011A8 RID: 4520 RVA: 0x0001DC8C File Offset: 0x0001BE8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000BF7 RID: 3063
		// (get) Token: 0x060011A9 RID: 4521 RVA: 0x0001DCB0 File Offset: 0x0001BEB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000BF8 RID: 3064
		// (get) Token: 0x060011AA RID: 4522 RVA: 0x0001DCD4 File Offset: 0x0001BED4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000BF9 RID: 3065
		// (get) Token: 0x060011AB RID: 4523 RVA: 0x0001DCF8 File Offset: 0x0001BEF8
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
