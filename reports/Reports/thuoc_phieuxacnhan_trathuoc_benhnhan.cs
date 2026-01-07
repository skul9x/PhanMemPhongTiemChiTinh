using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000146 RID: 326
	public class thuoc_phieuxacnhan_trathuoc_benhnhan : ReportClass
	{
		// Token: 0x17000D44 RID: 3396
		// (get) Token: 0x06001393 RID: 5011 RVA: 0x00020D20 File Offset: 0x0001EF20
		// (set) Token: 0x06001394 RID: 5012 RVA: 0x00020D37 File Offset: 0x0001EF37
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieuxacnhan_trathuoc_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D45 RID: 3397
		// (get) Token: 0x06001395 RID: 5013 RVA: 0x00020D3C File Offset: 0x0001EF3C
		// (set) Token: 0x06001396 RID: 5014 RVA: 0x00020D4F File Offset: 0x0001EF4F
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

		// Token: 0x17000D46 RID: 3398
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x00020D54 File Offset: 0x0001EF54
		// (set) Token: 0x06001398 RID: 5016 RVA: 0x00020D6B File Offset: 0x0001EF6B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieuxacnhan_trathuoc_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D47 RID: 3399
		// (get) Token: 0x06001399 RID: 5017 RVA: 0x00020D70 File Offset: 0x0001EF70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x0600139A RID: 5018 RVA: 0x00020D94 File Offset: 0x0001EF94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D49 RID: 3401
		// (get) Token: 0x0600139B RID: 5019 RVA: 0x00020DB8 File Offset: 0x0001EFB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D4A RID: 3402
		// (get) Token: 0x0600139C RID: 5020 RVA: 0x00020DDC File Offset: 0x0001EFDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x0600139D RID: 5021 RVA: 0x00020E00 File Offset: 0x0001F000
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D4C RID: 3404
		// (get) Token: 0x0600139E RID: 5022 RVA: 0x00020E24 File Offset: 0x0001F024
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D4D RID: 3405
		// (get) Token: 0x0600139F RID: 5023 RVA: 0x00020E48 File Offset: 0x0001F048
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D4E RID: 3406
		// (get) Token: 0x060013A0 RID: 5024 RVA: 0x00020E6C File Offset: 0x0001F06C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D4F RID: 3407
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00020E90 File Offset: 0x0001F090
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D50 RID: 3408
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x00020EB4 File Offset: 0x0001F0B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D51 RID: 3409
		// (get) Token: 0x060013A3 RID: 5027 RVA: 0x00020ED8 File Offset: 0x0001F0D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D52 RID: 3410
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x00020EFC File Offset: 0x0001F0FC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ID_DONTHUOC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000D53 RID: 3411
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x00020F20 File Offset: 0x0001F120
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x00020F44 File Offset: 0x0001F144
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000D55 RID: 3413
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x00020F68 File Offset: 0x0001F168
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ID_PHIEUCAPPHAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
