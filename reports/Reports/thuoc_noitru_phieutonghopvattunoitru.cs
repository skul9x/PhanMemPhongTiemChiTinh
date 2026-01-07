using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200003C RID: 60
	public class thuoc_noitru_phieutonghopvattunoitru : ReportClass
	{
		// Token: 0x17000298 RID: 664
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00008050 File Offset: 0x00006250
		// (set) Token: 0x060003BC RID: 956 RVA: 0x00008067 File Offset: 0x00006267
		public override string ResourceName
		{
			get
			{
				return "thuoc_noitru_phieutonghopvattunoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000299 RID: 665
		// (get) Token: 0x060003BD RID: 957 RVA: 0x0000806C File Offset: 0x0000626C
		// (set) Token: 0x060003BE RID: 958 RVA: 0x0000807F File Offset: 0x0000627F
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

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x060003BF RID: 959 RVA: 0x00008084 File Offset: 0x00006284
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x0000809B File Offset: 0x0000629B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_noitru_phieutonghopvattunoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x000080A0 File Offset: 0x000062A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x000080C4 File Offset: 0x000062C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000080E8 File Offset: 0x000062E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0000810C File Offset: 0x0000630C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x00008130 File Offset: 0x00006330
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x00008154 File Offset: 0x00006354
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x00008178 File Offset: 0x00006378
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170002A2 RID: 674
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000819C File Offset: 0x0000639C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170002A3 RID: 675
		// (get) Token: 0x060003C9 RID: 969 RVA: 0x000081C0 File Offset: 0x000063C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000081E4 File Offset: 0x000063E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00008208 File Offset: 0x00006408
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LOAI_LINH
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000822C File Offset: 0x0000642C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NgayLinhThuoc
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00008250 File Offset: 0x00006450
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
