using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000152 RID: 338
	public class thuoc_Tonghoptonthuoctheongay : ReportClass
	{
		// Token: 0x17000DAC RID: 3500
		// (get) Token: 0x06001437 RID: 5175 RVA: 0x00021C50 File Offset: 0x0001FE50
		// (set) Token: 0x06001438 RID: 5176 RVA: 0x00021C67 File Offset: 0x0001FE67
		public override string ResourceName
		{
			get
			{
				return "thuoc_Tonghoptonthuoctheongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DAD RID: 3501
		// (get) Token: 0x06001439 RID: 5177 RVA: 0x00021C6C File Offset: 0x0001FE6C
		// (set) Token: 0x0600143A RID: 5178 RVA: 0x00021C7F File Offset: 0x0001FE7F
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

		// Token: 0x17000DAE RID: 3502
		// (get) Token: 0x0600143B RID: 5179 RVA: 0x00021C84 File Offset: 0x0001FE84
		// (set) Token: 0x0600143C RID: 5180 RVA: 0x00021C9B File Offset: 0x0001FE9B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_Tonghoptonthuoctheongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DAF RID: 3503
		// (get) Token: 0x0600143D RID: 5181 RVA: 0x00021CA0 File Offset: 0x0001FEA0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DB0 RID: 3504
		// (get) Token: 0x0600143E RID: 5182 RVA: 0x00021CC4 File Offset: 0x0001FEC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DB1 RID: 3505
		// (get) Token: 0x0600143F RID: 5183 RVA: 0x00021CE8 File Offset: 0x0001FEE8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DB2 RID: 3506
		// (get) Token: 0x06001440 RID: 5184 RVA: 0x00021D0C File Offset: 0x0001FF0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DB3 RID: 3507
		// (get) Token: 0x06001441 RID: 5185 RVA: 0x00021D30 File Offset: 0x0001FF30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000DB4 RID: 3508
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x00021D54 File Offset: 0x0001FF54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000DB5 RID: 3509
		// (get) Token: 0x06001443 RID: 5187 RVA: 0x00021D78 File Offset: 0x0001FF78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000DB6 RID: 3510
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x00021D9C File Offset: 0x0001FF9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000DB7 RID: 3511
		// (get) Token: 0x06001445 RID: 5189 RVA: 0x00021DC0 File Offset: 0x0001FFC0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000DB8 RID: 3512
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x00021DE4 File Offset: 0x0001FFE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06001447 RID: 5191 RVA: 0x00021E08 File Offset: 0x00020008
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000DBA RID: 3514
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x00021E2C File Offset: 0x0002002C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}
	}
}
