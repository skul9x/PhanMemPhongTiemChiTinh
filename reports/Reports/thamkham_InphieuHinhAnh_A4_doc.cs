using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000028 RID: 40
	public class thamkham_InphieuHinhAnh_A4_doc : ReportClass
	{
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600027F RID: 639 RVA: 0x00006100 File Offset: 0x00004300
		// (set) Token: 0x06000280 RID: 640 RVA: 0x00006117 File Offset: 0x00004317
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuHinhAnh_A4_doc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000611C File Offset: 0x0000431C
		// (set) Token: 0x06000282 RID: 642 RVA: 0x0000612F File Offset: 0x0000432F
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

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000283 RID: 643 RVA: 0x00006134 File Offset: 0x00004334
		// (set) Token: 0x06000284 RID: 644 RVA: 0x0000614B File Offset: 0x0000434B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuHinhAnh_A4_doc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00006150 File Offset: 0x00004350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000286 RID: 646 RVA: 0x00006174 File Offset: 0x00004374
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000287 RID: 647 RVA: 0x00006198 File Offset: 0x00004398
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x06000288 RID: 648 RVA: 0x000061BC File Offset: 0x000043BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section DetailSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x06000289 RID: 649 RVA: 0x000061E0 File Offset: 0x000043E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section DetailSection3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600028A RID: 650 RVA: 0x00006204 File Offset: 0x00004404
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00006228 File Offset: 0x00004428
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x0600028C RID: 652 RVA: 0x0000624C File Offset: 0x0000444C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x0600028D RID: 653 RVA: 0x00006270 File Offset: 0x00004470
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x0600028E RID: 654 RVA: 0x00006294 File Offset: 0x00004494
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600028F RID: 655 RVA: 0x000062B8 File Offset: 0x000044B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x06000290 RID: 656 RVA: 0x000062DC File Offset: 0x000044DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000291 RID: 657 RVA: 0x00006300 File Offset: 0x00004500
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_coHA
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x06000292 RID: 658 RVA: 0x00006324 File Offset: 0x00004524
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x06000293 RID: 659 RVA: 0x00006348 File Offset: 0x00004548
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x06000294 RID: 660 RVA: 0x0000636C File Offset: 0x0000456C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ketqua
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
