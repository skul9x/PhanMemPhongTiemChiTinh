using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F0 RID: 240
	public class thanhtoan_PhieuBHYT_Traituyen : ReportClass
	{
		// Token: 0x170009C7 RID: 2503
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x00018B84 File Offset: 0x00016D84
		// (set) Token: 0x06000E69 RID: 3689 RVA: 0x00018B9B File Offset: 0x00016D9B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_Traituyen.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009C8 RID: 2504
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x00018BA0 File Offset: 0x00016DA0
		// (set) Token: 0x06000E6B RID: 3691 RVA: 0x00018BB3 File Offset: 0x00016DB3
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

		// Token: 0x170009C9 RID: 2505
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x00018BB8 File Offset: 0x00016DB8
		// (set) Token: 0x06000E6D RID: 3693 RVA: 0x00018BCF File Offset: 0x00016DCF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_Traituyen.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009CA RID: 2506
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x00018BD4 File Offset: 0x00016DD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170009CB RID: 2507
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00018BF8 File Offset: 0x00016DF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170009CC RID: 2508
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x00018C1C File Offset: 0x00016E1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170009CD RID: 2509
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x00018C40 File Offset: 0x00016E40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170009CE RID: 2510
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x00018C64 File Offset: 0x00016E64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170009CF RID: 2511
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x00018C88 File Offset: 0x00016E88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170009D0 RID: 2512
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x00018CAC File Offset: 0x00016EAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170009D1 RID: 2513
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00018CD0 File Offset: 0x00016ED0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x170009D2 RID: 2514
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x00018CF4 File Offset: 0x00016EF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00018D18 File Offset: 0x00016F18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x00018D3C File Offset: 0x00016F3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00018D60 File Offset: 0x00016F60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x06000E7A RID: 3706 RVA: 0x00018D84 File Offset: 0x00016F84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00018DA8 File Offset: 0x00016FA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x06000E7C RID: 3708 RVA: 0x00018DCC File Offset: 0x00016FCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00018DF0 File Offset: 0x00016FF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
