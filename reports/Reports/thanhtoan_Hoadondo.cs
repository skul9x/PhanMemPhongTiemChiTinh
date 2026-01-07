using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E6 RID: 230
	public class thanhtoan_Hoadondo : ReportClass
	{
		// Token: 0x17000959 RID: 2393
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x00017B94 File Offset: 0x00015D94
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x00017BAB File Offset: 0x00015DAB
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Hoadondo.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700095A RID: 2394
		// (get) Token: 0x06000DCA RID: 3530 RVA: 0x00017BB0 File Offset: 0x00015DB0
		// (set) Token: 0x06000DCB RID: 3531 RVA: 0x00017BC3 File Offset: 0x00015DC3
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

		// Token: 0x1700095B RID: 2395
		// (get) Token: 0x06000DCC RID: 3532 RVA: 0x00017BC8 File Offset: 0x00015DC8
		// (set) Token: 0x06000DCD RID: 3533 RVA: 0x00017BDF File Offset: 0x00015DDF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Hoadondo.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700095C RID: 2396
		// (get) Token: 0x06000DCE RID: 3534 RVA: 0x00017BE4 File Offset: 0x00015DE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700095D RID: 2397
		// (get) Token: 0x06000DCF RID: 3535 RVA: 0x00017C08 File Offset: 0x00015E08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700095E RID: 2398
		// (get) Token: 0x06000DD0 RID: 3536 RVA: 0x00017C2C File Offset: 0x00015E2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700095F RID: 2399
		// (get) Token: 0x06000DD1 RID: 3537 RVA: 0x00017C50 File Offset: 0x00015E50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000960 RID: 2400
		// (get) Token: 0x06000DD2 RID: 3538 RVA: 0x00017C74 File Offset: 0x00015E74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000961 RID: 2401
		// (get) Token: 0x06000DD3 RID: 3539 RVA: 0x00017C98 File Offset: 0x00015E98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NGUOIIN
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000962 RID: 2402
		// (get) Token: 0x06000DD4 RID: 3540 RVA: 0x00017CBC File Offset: 0x00015EBC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000963 RID: 2403
		// (get) Token: 0x06000DD5 RID: 3541 RVA: 0x00017CE0 File Offset: 0x00015EE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000964 RID: 2404
		// (get) Token: 0x06000DD6 RID: 3542 RVA: 0x00017D04 File Offset: 0x00015F04
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x06000DD7 RID: 3543 RVA: 0x00017D28 File Offset: 0x00015F28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x06000DD8 RID: 3544 RVA: 0x00017D4C File Offset: 0x00015F4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
