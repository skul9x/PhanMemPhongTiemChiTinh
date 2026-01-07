using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000120 RID: 288
	public class thuoc_bienban_kiemkethuoc : ReportClass
	{
		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x06001136 RID: 4406 RVA: 0x0001D0FC File Offset: 0x0001B2FC
		// (set) Token: 0x06001137 RID: 4407 RVA: 0x0001D113 File Offset: 0x0001B313
		public override string ResourceName
		{
			get
			{
				return "thuoc_bienban_kiemkethuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06001138 RID: 4408 RVA: 0x0001D118 File Offset: 0x0001B318
		// (set) Token: 0x06001139 RID: 4409 RVA: 0x0001D12B File Offset: 0x0001B32B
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

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x0600113A RID: 4410 RVA: 0x0001D130 File Offset: 0x0001B330
		// (set) Token: 0x0600113B RID: 4411 RVA: 0x0001D147 File Offset: 0x0001B347
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_bienban_kiemkethuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x0600113C RID: 4412 RVA: 0x0001D14C File Offset: 0x0001B34C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x0600113D RID: 4413 RVA: 0x0001D170 File Offset: 0x0001B370
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x0600113E RID: 4414 RVA: 0x0001D194 File Offset: 0x0001B394
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x0600113F RID: 4415 RVA: 0x0001D1B8 File Offset: 0x0001B3B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001141 RID: 4417 RVA: 0x0001D200 File Offset: 0x0001B400
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x0001D224 File Offset: 0x0001B424
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001143 RID: 4419 RVA: 0x0001D248 File Offset: 0x0001B448
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x0001D26C File Offset: 0x0001B46C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001145 RID: 4421 RVA: 0x0001D290 File Offset: 0x0001B490
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x0001D2B4 File Offset: 0x0001B4B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001147 RID: 4423 RVA: 0x0001D2D8 File Offset: 0x0001B4D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000BB4 RID: 2996
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x0001D2FC File Offset: 0x0001B4FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000BB5 RID: 2997
		// (get) Token: 0x06001149 RID: 4425 RVA: 0x0001D320 File Offset: 0x0001B520
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DayOfWarning
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000BB6 RID: 2998
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0001D344 File Offset: 0x0001B544
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000BB7 RID: 2999
		// (get) Token: 0x0600114B RID: 4427 RVA: 0x0001D368 File Offset: 0x0001B568
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000BB8 RID: 3000
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0001D38C File Offset: 0x0001B58C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ngay_in
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000BB9 RID: 3001
		// (get) Token: 0x0600114D RID: 4429 RVA: 0x0001D3B0 File Offset: 0x0001B5B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}
	}
}
