using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200002C RID: 44
	public class thamkham_InphieuHinhAnh_Vertical_A4 : ReportClass
	{
		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000673C File Offset: 0x0000493C
		// (set) Token: 0x060002BF RID: 703 RVA: 0x00006753 File Offset: 0x00004953
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuHinhAnh_Vertical_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060002C0 RID: 704 RVA: 0x00006758 File Offset: 0x00004958
		// (set) Token: 0x060002C1 RID: 705 RVA: 0x0000676B File Offset: 0x0000496B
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

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x00006770 File Offset: 0x00004970
		// (set) Token: 0x060002C3 RID: 707 RVA: 0x00006787 File Offset: 0x00004987
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuHinhAnh_Vertical_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x0000678C File Offset: 0x0000498C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060002C5 RID: 709 RVA: 0x000067B0 File Offset: 0x000049B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x000067D4 File Offset: 0x000049D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060002C7 RID: 711 RVA: 0x000067F8 File Offset: 0x000049F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section DetailSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000681C File Offset: 0x00004A1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060002C9 RID: 713 RVA: 0x00006840 File Offset: 0x00004A40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060002CA RID: 714 RVA: 0x00006864 File Offset: 0x00004A64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060002CB RID: 715 RVA: 0x00006888 File Offset: 0x00004A88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060002CC RID: 716 RVA: 0x000068AC File Offset: 0x00004AAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060002CD RID: 717 RVA: 0x000068D0 File Offset: 0x00004AD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060002CE RID: 718 RVA: 0x000068F4 File Offset: 0x00004AF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060002CF RID: 719 RVA: 0x00006918 File Offset: 0x00004B18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060002D0 RID: 720 RVA: 0x0000693C File Offset: 0x00004B3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_coHA
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060002D1 RID: 721 RVA: 0x00006960 File Offset: 0x00004B60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060002D2 RID: 722 RVA: 0x00006984 File Offset: 0x00004B84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
