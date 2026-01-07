using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000040 RID: 64
	public class thuoc_phieutrakholevekhochan : ReportClass
	{
		// Token: 0x170002C8 RID: 712
		// (get) Token: 0x060003FF RID: 1023 RVA: 0x00008740 File Offset: 0x00006940
		// (set) Token: 0x06000400 RID: 1024 RVA: 0x00008757 File Offset: 0x00006957
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieutrakholevekhochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002C9 RID: 713
		// (get) Token: 0x06000401 RID: 1025 RVA: 0x0000875C File Offset: 0x0000695C
		// (set) Token: 0x06000402 RID: 1026 RVA: 0x0000876F File Offset: 0x0000696F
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

		// Token: 0x170002CA RID: 714
		// (get) Token: 0x06000403 RID: 1027 RVA: 0x00008774 File Offset: 0x00006974
		// (set) Token: 0x06000404 RID: 1028 RVA: 0x0000878B File Offset: 0x0000698B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieutrakholevekhochan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170002CB RID: 715
		// (get) Token: 0x06000405 RID: 1029 RVA: 0x00008790 File Offset: 0x00006990
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170002CC RID: 716
		// (get) Token: 0x06000406 RID: 1030 RVA: 0x000087B4 File Offset: 0x000069B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170002CD RID: 717
		// (get) Token: 0x06000407 RID: 1031 RVA: 0x000087D8 File Offset: 0x000069D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170002CE RID: 718
		// (get) Token: 0x06000408 RID: 1032 RVA: 0x000087FC File Offset: 0x000069FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170002CF RID: 719
		// (get) Token: 0x06000409 RID: 1033 RVA: 0x00008820 File Offset: 0x00006A20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170002D0 RID: 720
		// (get) Token: 0x0600040A RID: 1034 RVA: 0x00008844 File Offset: 0x00006A44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170002D1 RID: 721
		// (get) Token: 0x0600040B RID: 1035 RVA: 0x00008868 File Offset: 0x00006A68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170002D2 RID: 722
		// (get) Token: 0x0600040C RID: 1036 RVA: 0x0000888C File Offset: 0x00006A8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x0600040D RID: 1037 RVA: 0x000088B0 File Offset: 0x00006AB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x0600040E RID: 1038 RVA: 0x000088D4 File Offset: 0x00006AD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600040F RID: 1039 RVA: 0x000088F8 File Offset: 0x00006AF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000891C File Offset: 0x00006B1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000411 RID: 1041 RVA: 0x00008940 File Offset: 0x00006B40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000412 RID: 1042 RVA: 0x00008964 File Offset: 0x00006B64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000413 RID: 1043 RVA: 0x00008988 File Offset: 0x00006B88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
