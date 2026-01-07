using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000030 RID: 48
	public class thanhtoan_Bienlai_BHYT_A4_miengiam : ReportClass
	{
		// Token: 0x17000216 RID: 534
		// (get) Token: 0x060002FD RID: 765 RVA: 0x00006D78 File Offset: 0x00004F78
		// (set) Token: 0x060002FE RID: 766 RVA: 0x00006D8F File Offset: 0x00004F8F
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A4_miengiam.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00006D94 File Offset: 0x00004F94
		// (set) Token: 0x06000300 RID: 768 RVA: 0x00006DA7 File Offset: 0x00004FA7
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

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00006DAC File Offset: 0x00004FAC
		// (set) Token: 0x06000302 RID: 770 RVA: 0x00006DC3 File Offset: 0x00004FC3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A4_miengiam.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00006DC8 File Offset: 0x00004FC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00006DEC File Offset: 0x00004FEC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x06000305 RID: 773 RVA: 0x00006E10 File Offset: 0x00005010
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00006E34 File Offset: 0x00005034
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00006E58 File Offset: 0x00005058
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000308 RID: 776 RVA: 0x00006E7C File Offset: 0x0000507C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00006EA0 File Offset: 0x000050A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00006EC4 File Offset: 0x000050C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000221 RID: 545
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00006EE8 File Offset: 0x000050E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000222 RID: 546
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00006F0C File Offset: 0x0000510C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000223 RID: 547
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00006F30 File Offset: 0x00005130
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000224 RID: 548
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00006F54 File Offset: 0x00005154
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000225 RID: 549
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00006F78 File Offset: 0x00005178
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00006F9C File Offset: 0x0000519C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00006FC0 File Offset: 0x000051C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00006FE4 File Offset: 0x000051E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00007008 File Offset: 0x00005208
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000702C File Offset: 0x0000522C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00007050 File Offset: 0x00005250
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_tongtien_bn
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00007074 File Offset: 0x00005274
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00007098 File Offset: 0x00005298
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
