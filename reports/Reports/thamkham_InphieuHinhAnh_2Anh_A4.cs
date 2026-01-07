using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002A RID: 42
	public class thamkham_InphieuHinhAnh_2Anh_A4 : ReportClass
	{
		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600029F RID: 671 RVA: 0x00006430 File Offset: 0x00004630
		// (set) Token: 0x060002A0 RID: 672 RVA: 0x00006447 File Offset: 0x00004647
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuHinhAnh_2Anh_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000644C File Offset: 0x0000464C
		// (set) Token: 0x060002A2 RID: 674 RVA: 0x0000645F File Offset: 0x0000465F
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

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x060002A3 RID: 675 RVA: 0x00006464 File Offset: 0x00004664
		// (set) Token: 0x060002A4 RID: 676 RVA: 0x0000647B File Offset: 0x0000467B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuHinhAnh_2Anh_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x060002A5 RID: 677 RVA: 0x00006480 File Offset: 0x00004680
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x060002A6 RID: 678 RVA: 0x000064A4 File Offset: 0x000046A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170001DB RID: 475
		// (get) Token: 0x060002A7 RID: 679 RVA: 0x000064C8 File Offset: 0x000046C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170001DC RID: 476
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x000064EC File Offset: 0x000046EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170001DD RID: 477
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00006510 File Offset: 0x00004710
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060002AA RID: 682 RVA: 0x00006534 File Offset: 0x00004734
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060002AB RID: 683 RVA: 0x00006558 File Offset: 0x00004758
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060002AC RID: 684 RVA: 0x0000657C File Offset: 0x0000477C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060002AD RID: 685 RVA: 0x000065A0 File Offset: 0x000047A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060002AE RID: 686 RVA: 0x000065C4 File Offset: 0x000047C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060002AF RID: 687 RVA: 0x000065E8 File Offset: 0x000047E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x060002B0 RID: 688 RVA: 0x0000660C File Offset: 0x0000480C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x060002B1 RID: 689 RVA: 0x00006630 File Offset: 0x00004830
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_coHA
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x060002B2 RID: 690 RVA: 0x00006654 File Offset: 0x00004854
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x060002B3 RID: 691 RVA: 0x00006678 File Offset: 0x00004878
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
