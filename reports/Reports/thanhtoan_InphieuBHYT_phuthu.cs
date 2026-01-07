using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E8 RID: 232
	public class thanhtoan_InphieuBHYT_phuthu : ReportClass
	{
		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x06000DE3 RID: 3555 RVA: 0x00017E10 File Offset: 0x00016010
		// (set) Token: 0x06000DE4 RID: 3556 RVA: 0x00017E27 File Offset: 0x00016027
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_InphieuBHYT_phuthu.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x00017E2C File Offset: 0x0001602C
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x00017E3F File Offset: 0x0001603F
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

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x06000DE7 RID: 3559 RVA: 0x00017E44 File Offset: 0x00016044
		// (set) Token: 0x06000DE8 RID: 3560 RVA: 0x00017E5B File Offset: 0x0001605B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_InphieuBHYT_phuthu.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x06000DE9 RID: 3561 RVA: 0x00017E60 File Offset: 0x00016060
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x06000DEA RID: 3562 RVA: 0x00017E84 File Offset: 0x00016084
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x06000DEB RID: 3563 RVA: 0x00017EA8 File Offset: 0x000160A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x06000DEC RID: 3564 RVA: 0x00017ECC File Offset: 0x000160CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x06000DED RID: 3565 RVA: 0x00017EF0 File Offset: 0x000160F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x06000DEE RID: 3566 RVA: 0x00017F14 File Offset: 0x00016114
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x06000DEF RID: 3567 RVA: 0x00017F38 File Offset: 0x00016138
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x00017F5C File Offset: 0x0001615C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacPatientLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06000DF1 RID: 3569 RVA: 0x00017F80 File Offset: 0x00016180
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06000DF2 RID: 3570 RVA: 0x00017FA4 File Offset: 0x000161A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacDiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x06000DF3 RID: 3571 RVA: 0x00017FC8 File Offset: 0x000161C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacSurcharge
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x06000DF4 RID: 3572 RVA: 0x00017FEC File Offset: 0x000161EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacterCT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x06000DF5 RID: 3573 RVA: 0x00018010 File Offset: 0x00016210
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06000DF6 RID: 3574 RVA: 0x00018034 File Offset: 0x00016234
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CreatedBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06000DF7 RID: 3575 RVA: 0x00018058 File Offset: 0x00016258
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_AccountName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06000DF8 RID: 3576 RVA: 0x0001807C File Offset: 0x0001627C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_HospitalBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06000DF9 RID: 3577 RVA: 0x000180A0 File Offset: 0x000162A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_InsuranceBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
