using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000158 RID: 344
	public class thuoc_YHHQInDSGiaTheoDoiTuong : ReportClass
	{
		// Token: 0x17000DD4 RID: 3540
		// (get) Token: 0x0600147D RID: 5245 RVA: 0x00022238 File Offset: 0x00020438
		// (set) Token: 0x0600147E RID: 5246 RVA: 0x0002224F File Offset: 0x0002044F
		public override string ResourceName
		{
			get
			{
				return "thuoc_YHHQInDSGiaTheoDoiTuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DD5 RID: 3541
		// (get) Token: 0x0600147F RID: 5247 RVA: 0x00022254 File Offset: 0x00020454
		// (set) Token: 0x06001480 RID: 5248 RVA: 0x00022267 File Offset: 0x00020467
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

		// Token: 0x17000DD6 RID: 3542
		// (get) Token: 0x06001481 RID: 5249 RVA: 0x0002226C File Offset: 0x0002046C
		// (set) Token: 0x06001482 RID: 5250 RVA: 0x00022283 File Offset: 0x00020483
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_YHHQInDSGiaTheoDoiTuong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DD7 RID: 3543
		// (get) Token: 0x06001483 RID: 5251 RVA: 0x00022288 File Offset: 0x00020488
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DD8 RID: 3544
		// (get) Token: 0x06001484 RID: 5252 RVA: 0x000222AC File Offset: 0x000204AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DD9 RID: 3545
		// (get) Token: 0x06001485 RID: 5253 RVA: 0x000222D0 File Offset: 0x000204D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DDA RID: 3546
		// (get) Token: 0x06001486 RID: 5254 RVA: 0x000222F4 File Offset: 0x000204F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DDB RID: 3547
		// (get) Token: 0x06001487 RID: 5255 RVA: 0x00022318 File Offset: 0x00020518
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000DDC RID: 3548
		// (get) Token: 0x06001488 RID: 5256 RVA: 0x0002233C File Offset: 0x0002053C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000DDD RID: 3549
		// (get) Token: 0x06001489 RID: 5257 RVA: 0x00022360 File Offset: 0x00020560
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000DDE RID: 3550
		// (get) Token: 0x0600148A RID: 5258 RVA: 0x00022384 File Offset: 0x00020584
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000DDF RID: 3551
		// (get) Token: 0x0600148B RID: 5259 RVA: 0x000223A8 File Offset: 0x000205A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000DE0 RID: 3552
		// (get) Token: 0x0600148C RID: 5260 RVA: 0x000223CC File Offset: 0x000205CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000DE1 RID: 3553
		// (get) Token: 0x0600148D RID: 5261 RVA: 0x000223F0 File Offset: 0x000205F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sDateTime
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}
	}
}
