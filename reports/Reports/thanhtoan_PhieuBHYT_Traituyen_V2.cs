using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000F2 RID: 242
	public class thanhtoan_PhieuBHYT_Traituyen_V2 : ReportClass
	{
		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00018EB4 File Offset: 0x000170B4
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x00018ECB File Offset: 0x000170CB
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_Traituyen_V2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00018ED0 File Offset: 0x000170D0
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x00018EE3 File Offset: 0x000170E3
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

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00018EE8 File Offset: 0x000170E8
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00018EFF File Offset: 0x000170FF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_Traituyen_V2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x06000E8E RID: 3726 RVA: 0x00018F04 File Offset: 0x00017104
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x06000E8F RID: 3727 RVA: 0x00018F28 File Offset: 0x00017128
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06000E90 RID: 3728 RVA: 0x00018F4C File Offset: 0x0001714C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06000E91 RID: 3729 RVA: 0x00018F70 File Offset: 0x00017170
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06000E92 RID: 3730 RVA: 0x00018F94 File Offset: 0x00017194
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06000E93 RID: 3731 RVA: 0x00018FB8 File Offset: 0x000171B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06000E94 RID: 3732 RVA: 0x00018FDC File Offset: 0x000171DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06000E95 RID: 3733 RVA: 0x00019000 File Offset: 0x00017200
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06000E96 RID: 3734 RVA: 0x00019024 File Offset: 0x00017224
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06000E97 RID: 3735 RVA: 0x00019048 File Offset: 0x00017248
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTPCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06000E98 RID: 3736 RVA: 0x0001906C File Offset: 0x0001726C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06000E99 RID: 3737 RVA: 0x00019090 File Offset: 0x00017290
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06000E9A RID: 3738 RVA: 0x000190B4 File Offset: 0x000172B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06000E9B RID: 3739 RVA: 0x000190D8 File Offset: 0x000172D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
