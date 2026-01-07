using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000164 RID: 356
	public class tiepdon_PHIEUKHAM_NHIET : ReportClass
	{
		// Token: 0x17000E3C RID: 3644
		// (get) Token: 0x06001521 RID: 5409 RVA: 0x00023168 File Offset: 0x00021368
		// (set) Token: 0x06001522 RID: 5410 RVA: 0x0002317F File Offset: 0x0002137F
		public override string ResourceName
		{
			get
			{
				return "tiepdon_PHIEUKHAM_NHIET.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E3D RID: 3645
		// (get) Token: 0x06001523 RID: 5411 RVA: 0x00023184 File Offset: 0x00021384
		// (set) Token: 0x06001524 RID: 5412 RVA: 0x00023197 File Offset: 0x00021397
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

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x06001525 RID: 5413 RVA: 0x0002319C File Offset: 0x0002139C
		// (set) Token: 0x06001526 RID: 5414 RVA: 0x000231B3 File Offset: 0x000213B3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.tiepdon_PHIEUKHAM_NHIET.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x06001527 RID: 5415 RVA: 0x000231B8 File Offset: 0x000213B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000E40 RID: 3648
		// (get) Token: 0x06001528 RID: 5416 RVA: 0x000231DC File Offset: 0x000213DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000E41 RID: 3649
		// (get) Token: 0x06001529 RID: 5417 RVA: 0x00023200 File Offset: 0x00021400
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x0600152A RID: 5418 RVA: 0x00023224 File Offset: 0x00021424
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x0600152B RID: 5419 RVA: 0x00023248 File Offset: 0x00021448
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x0600152C RID: 5420 RVA: 0x0002326C File Offset: 0x0002146C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_PHONGKHAM
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x0600152D RID: 5421 RVA: 0x00023290 File Offset: 0x00021490
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_STT
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000E46 RID: 3654
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x000232B4 File Offset: 0x000214B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BENHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000E47 RID: 3655
		// (get) Token: 0x0600152F RID: 5423 RVA: 0x000232D8 File Offset: 0x000214D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TENBN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000E48 RID: 3656
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x000232FC File Offset: 0x000214FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_GT_TUOI
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000E49 RID: 3657
		// (get) Token: 0x06001531 RID: 5425 RVA: 0x00023320 File Offset: 0x00021520
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_SOTHE
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
