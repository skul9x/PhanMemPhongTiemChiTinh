using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000150 RID: 336
	public class thuoc_tke_xnhan_thuoc_theongay : ReportClass
	{
		// Token: 0x17000D9B RID: 3483
		// (get) Token: 0x0600141C RID: 5148 RVA: 0x000219D4 File Offset: 0x0001FBD4
		// (set) Token: 0x0600141D RID: 5149 RVA: 0x000219EB File Offset: 0x0001FBEB
		public override string ResourceName
		{
			get
			{
				return "thuoc_tke_xnhan_thuoc_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D9C RID: 3484
		// (get) Token: 0x0600141E RID: 5150 RVA: 0x000219F0 File Offset: 0x0001FBF0
		// (set) Token: 0x0600141F RID: 5151 RVA: 0x00021A03 File Offset: 0x0001FC03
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

		// Token: 0x17000D9D RID: 3485
		// (get) Token: 0x06001420 RID: 5152 RVA: 0x00021A08 File Offset: 0x0001FC08
		// (set) Token: 0x06001421 RID: 5153 RVA: 0x00021A1F File Offset: 0x0001FC1F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_tke_xnhan_thuoc_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D9E RID: 3486
		// (get) Token: 0x06001422 RID: 5154 RVA: 0x00021A24 File Offset: 0x0001FC24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D9F RID: 3487
		// (get) Token: 0x06001423 RID: 5155 RVA: 0x00021A48 File Offset: 0x0001FC48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DA0 RID: 3488
		// (get) Token: 0x06001424 RID: 5156 RVA: 0x00021A6C File Offset: 0x0001FC6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x06001425 RID: 5157 RVA: 0x00021A90 File Offset: 0x0001FC90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x00021AB4 File Offset: 0x0001FCB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x06001427 RID: 5159 RVA: 0x00021AD8 File Offset: 0x0001FCD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00021AFC File Offset: 0x0001FCFC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x06001429 RID: 5161 RVA: 0x00021B20 File Offset: 0x0001FD20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x00021B44 File Offset: 0x0001FD44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000DA7 RID: 3495
		// (get) Token: 0x0600142B RID: 5163 RVA: 0x00021B68 File Offset: 0x0001FD68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_rptBottomContent
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000DA8 RID: 3496
		// (get) Token: 0x0600142C RID: 5164 RVA: 0x00021B8C File Offset: 0x0001FD8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
