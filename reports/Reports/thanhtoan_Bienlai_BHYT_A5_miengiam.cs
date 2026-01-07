using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000032 RID: 50
	public class thanhtoan_Bienlai_BHYT_A5_miengiam : ReportClass
	{
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000322 RID: 802 RVA: 0x0000715C File Offset: 0x0000535C
		// (set) Token: 0x06000323 RID: 803 RVA: 0x00007173 File Offset: 0x00005373
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Bienlai_BHYT_A5_miengiam.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000324 RID: 804 RVA: 0x00007178 File Offset: 0x00005378
		// (set) Token: 0x06000325 RID: 805 RVA: 0x0000718B File Offset: 0x0000538B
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

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000326 RID: 806 RVA: 0x00007190 File Offset: 0x00005390
		// (set) Token: 0x06000327 RID: 807 RVA: 0x000071A7 File Offset: 0x000053A7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Bienlai_BHYT_A5_miengiam.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000328 RID: 808 RVA: 0x000071AC File Offset: 0x000053AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000329 RID: 809 RVA: 0x000071D0 File Offset: 0x000053D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x0600032A RID: 810 RVA: 0x000071F4 File Offset: 0x000053F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600032B RID: 811 RVA: 0x00007218 File Offset: 0x00005418
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600032C RID: 812 RVA: 0x0000723C File Offset: 0x0000543C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600032D RID: 813 RVA: 0x00007260 File Offset: 0x00005460
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x0600032E RID: 814 RVA: 0x00007284 File Offset: 0x00005484
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600032F RID: 815 RVA: 0x000072A8 File Offset: 0x000054A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x06000330 RID: 816 RVA: 0x000072CC File Offset: 0x000054CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x1700023D RID: 573
		// (get) Token: 0x06000331 RID: 817 RVA: 0x000072F0 File Offset: 0x000054F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00007314 File Offset: 0x00005514
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x06000333 RID: 819 RVA: 0x00007338 File Offset: 0x00005538
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000735C File Offset: 0x0000555C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000241 RID: 577
		// (get) Token: 0x06000335 RID: 821 RVA: 0x00007380 File Offset: 0x00005580
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x06000336 RID: 822 RVA: 0x000073A4 File Offset: 0x000055A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x06000337 RID: 823 RVA: 0x000073C8 File Offset: 0x000055C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000073EC File Offset: 0x000055EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x06000339 RID: 825 RVA: 0x00007410 File Offset: 0x00005610
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x0600033A RID: 826 RVA: 0x00007434 File Offset: 0x00005634
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x0600033B RID: 827 RVA: 0x00007458 File Offset: 0x00005658
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x0600033C RID: 828 RVA: 0x0000747C File Offset: 0x0000567C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_tongtien_bn
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
