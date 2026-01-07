using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200011C RID: 284
	public class thuoc_old_baocaothuochethan_theongay : ReportClass
	{
		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0001CAE4 File Offset: 0x0001ACE4
		// (set) Token: 0x060010F9 RID: 4345 RVA: 0x0001CAFB File Offset: 0x0001ACFB
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaothuochethan_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0001CB00 File Offset: 0x0001AD00
		// (set) Token: 0x060010FB RID: 4347 RVA: 0x0001CB13 File Offset: 0x0001AD13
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

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0001CB18 File Offset: 0x0001AD18
		// (set) Token: 0x060010FD RID: 4349 RVA: 0x0001CB2F File Offset: 0x0001AD2F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaothuochethan_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B7E RID: 2942
		// (get) Token: 0x060010FE RID: 4350 RVA: 0x0001CB34 File Offset: 0x0001AD34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B7F RID: 2943
		// (get) Token: 0x060010FF RID: 4351 RVA: 0x0001CB58 File Offset: 0x0001AD58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B80 RID: 2944
		// (get) Token: 0x06001100 RID: 4352 RVA: 0x0001CB7C File Offset: 0x0001AD7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B81 RID: 2945
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0001CBA0 File Offset: 0x0001ADA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B82 RID: 2946
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0001CBC4 File Offset: 0x0001ADC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B83 RID: 2947
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0001CBE8 File Offset: 0x0001ADE8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B84 RID: 2948
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0001CC0C File Offset: 0x0001AE0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B85 RID: 2949
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0001CC30 File Offset: 0x0001AE30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B86 RID: 2950
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0001CC54 File Offset: 0x0001AE54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B87 RID: 2951
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0001CC78 File Offset: 0x0001AE78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B88 RID: 2952
		// (get) Token: 0x06001108 RID: 4360 RVA: 0x0001CC9C File Offset: 0x0001AE9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B89 RID: 2953
		// (get) Token: 0x06001109 RID: 4361 RVA: 0x0001CCC0 File Offset: 0x0001AEC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x0001CCE4 File Offset: 0x0001AEE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x0600110B RID: 4363 RVA: 0x0001CD08 File Offset: 0x0001AF08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x0001CD2C File Offset: 0x0001AF2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
