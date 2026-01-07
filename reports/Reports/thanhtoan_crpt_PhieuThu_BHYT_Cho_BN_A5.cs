using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000E4 RID: 228
	public class thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5 : ReportClass
	{
		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x06000DA9 RID: 3497 RVA: 0x00017888 File Offset: 0x00015A88
		// (set) Token: 0x06000DAA RID: 3498 RVA: 0x0001789F File Offset: 0x00015A9F
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x06000DAB RID: 3499 RVA: 0x000178A4 File Offset: 0x00015AA4
		// (set) Token: 0x06000DAC RID: 3500 RVA: 0x000178B7 File Offset: 0x00015AB7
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

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x06000DAD RID: 3501 RVA: 0x000178BC File Offset: 0x00015ABC
		// (set) Token: 0x06000DAE RID: 3502 RVA: 0x000178D3 File Offset: 0x00015AD3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_crpt_PhieuThu_BHYT_Cho_BN_A5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x06000DAF RID: 3503 RVA: 0x000178D8 File Offset: 0x00015AD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06000DB0 RID: 3504 RVA: 0x000178FC File Offset: 0x00015AFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06000DB1 RID: 3505 RVA: 0x00017920 File Offset: 0x00015B20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06000DB2 RID: 3506 RVA: 0x00017944 File Offset: 0x00015B44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06000DB3 RID: 3507 RVA: 0x00017968 File Offset: 0x00015B68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0001798C File Offset: 0x00015B8C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x06000DB5 RID: 3509 RVA: 0x000179B0 File Offset: 0x00015BB0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x06000DB6 RID: 3510 RVA: 0x000179D4 File Offset: 0x00015BD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06000DB7 RID: 3511 RVA: 0x000179F8 File Offset: 0x00015BF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06000DB8 RID: 3512 RVA: 0x00017A1C File Offset: 0x00015C1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000951 RID: 2385
		// (get) Token: 0x06000DB9 RID: 3513 RVA: 0x00017A40 File Offset: 0x00015C40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000952 RID: 2386
		// (get) Token: 0x06000DBA RID: 3514 RVA: 0x00017A64 File Offset: 0x00015C64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000953 RID: 2387
		// (get) Token: 0x06000DBB RID: 3515 RVA: 0x00017A88 File Offset: 0x00015C88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000954 RID: 2388
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x00017AAC File Offset: 0x00015CAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000955 RID: 2389
		// (get) Token: 0x06000DBD RID: 3517 RVA: 0x00017AD0 File Offset: 0x00015CD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
