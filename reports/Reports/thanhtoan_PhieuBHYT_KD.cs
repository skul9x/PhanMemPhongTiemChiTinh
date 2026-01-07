using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000EA RID: 234
	public class thanhtoan_PhieuBHYT_KD : ReportClass
	{
		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06000E04 RID: 3588 RVA: 0x00018164 File Offset: 0x00016364
		// (set) Token: 0x06000E05 RID: 3589 RVA: 0x0001817B File Offset: 0x0001637B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuBHYT_KD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06000E06 RID: 3590 RVA: 0x00018180 File Offset: 0x00016380
		// (set) Token: 0x06000E07 RID: 3591 RVA: 0x00018193 File Offset: 0x00016393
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

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06000E08 RID: 3592 RVA: 0x00018198 File Offset: 0x00016398
		// (set) Token: 0x06000E09 RID: 3593 RVA: 0x000181AF File Offset: 0x000163AF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuBHYT_KD.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x06000E0A RID: 3594 RVA: 0x000181B4 File Offset: 0x000163B4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x06000E0B RID: 3595 RVA: 0x000181D8 File Offset: 0x000163D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x06000E0C RID: 3596 RVA: 0x000181FC File Offset: 0x000163FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x06000E0D RID: 3597 RVA: 0x00018220 File Offset: 0x00016420
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x06000E0E RID: 3598 RVA: 0x00018244 File Offset: 0x00016444
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x06000E0F RID: 3599 RVA: 0x00018268 File Offset: 0x00016468
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x06000E10 RID: 3600 RVA: 0x0001828C File Offset: 0x0001648C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x06000E11 RID: 3601 RVA: 0x000182B0 File Offset: 0x000164B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x06000E12 RID: 3602 RVA: 0x000182D4 File Offset: 0x000164D4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x06000E13 RID: 3603 RVA: 0x000182F8 File Offset: 0x000164F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06000E14 RID: 3604 RVA: 0x0001831C File Offset: 0x0001651C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06000E15 RID: 3605 RVA: 0x00018340 File Offset: 0x00016540
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06000E16 RID: 3606 RVA: 0x00018364 File Offset: 0x00016564
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_Thanhtien
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06000E17 RID: 3607 RVA: 0x00018388 File Offset: 0x00016588
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BH
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06000E18 RID: 3608 RVA: 0x000183AC File Offset: 0x000165AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06000E19 RID: 3609 RVA: 0x000183D0 File Offset: 0x000165D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter_ThanhTien_Khac
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06000E1A RID: 3610 RVA: 0x000183F4 File Offset: 0x000165F4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06000E1B RID: 3611 RVA: 0x00018418 File Offset: 0x00016618
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
