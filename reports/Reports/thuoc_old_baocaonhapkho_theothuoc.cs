using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000116 RID: 278
	public class thuoc_old_baocaonhapkho_theothuoc : ReportClass
	{
		// Token: 0x17000B3E RID: 2878
		// (get) Token: 0x0600109D RID: 4253 RVA: 0x0001C208 File Offset: 0x0001A408
		// (set) Token: 0x0600109E RID: 4254 RVA: 0x0001C21F File Offset: 0x0001A41F
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaonhapkho_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B3F RID: 2879
		// (get) Token: 0x0600109F RID: 4255 RVA: 0x0001C224 File Offset: 0x0001A424
		// (set) Token: 0x060010A0 RID: 4256 RVA: 0x0001C237 File Offset: 0x0001A437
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

		// Token: 0x17000B40 RID: 2880
		// (get) Token: 0x060010A1 RID: 4257 RVA: 0x0001C23C File Offset: 0x0001A43C
		// (set) Token: 0x060010A2 RID: 4258 RVA: 0x0001C253 File Offset: 0x0001A453
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaonhapkho_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x060010A3 RID: 4259 RVA: 0x0001C258 File Offset: 0x0001A458
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x0001C27C File Offset: 0x0001A47C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x060010A5 RID: 4261 RVA: 0x0001C2A0 File Offset: 0x0001A4A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x060010A6 RID: 4262 RVA: 0x0001C2C4 File Offset: 0x0001A4C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x060010A7 RID: 4263 RVA: 0x0001C2E8 File Offset: 0x0001A4E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x060010A8 RID: 4264 RVA: 0x0001C30C File Offset: 0x0001A50C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x060010A9 RID: 4265 RVA: 0x0001C330 File Offset: 0x0001A530
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x060010AA RID: 4266 RVA: 0x0001C354 File Offset: 0x0001A554
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x060010AB RID: 4267 RVA: 0x0001C378 File Offset: 0x0001A578
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x060010AC RID: 4268 RVA: 0x0001C39C File Offset: 0x0001A59C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x060010AD RID: 4269 RVA: 0x0001C3C0 File Offset: 0x0001A5C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x060010AE RID: 4270 RVA: 0x0001C3E4 File Offset: 0x0001A5E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x060010AF RID: 4271 RVA: 0x0001C408 File Offset: 0x0001A608
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x060010B0 RID: 4272 RVA: 0x0001C42C File Offset: 0x0001A62C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x060010B1 RID: 4273 RVA: 0x0001C450 File Offset: 0x0001A650
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x060010B2 RID: 4274 RVA: 0x0001C474 File Offset: 0x0001A674
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
