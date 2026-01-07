using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000022 RID: 34
	public class quaythuoc_InDonthuocA5 : ReportClass
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000214 RID: 532 RVA: 0x000055E4 File Offset: 0x000037E4
		// (set) Token: 0x06000215 RID: 533 RVA: 0x000055FB File Offset: 0x000037FB
		public override string ResourceName
		{
			get
			{
				return "quaythuoc_InDonthuocA5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000216 RID: 534 RVA: 0x00005600 File Offset: 0x00003800
		// (set) Token: 0x06000217 RID: 535 RVA: 0x00005613 File Offset: 0x00003813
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

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000218 RID: 536 RVA: 0x00005618 File Offset: 0x00003818
		// (set) Token: 0x06000219 RID: 537 RVA: 0x0000562F File Offset: 0x0000382F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.quaythuoc_InDonthuocA5.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600021A RID: 538 RVA: 0x00005634 File Offset: 0x00003834
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600021B RID: 539 RVA: 0x00005658 File Offset: 0x00003858
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000567C File Offset: 0x0000387C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x0600021D RID: 541 RVA: 0x000056A0 File Offset: 0x000038A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000056C4 File Offset: 0x000038C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600021F RID: 543 RVA: 0x000056E8 File Offset: 0x000038E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000220 RID: 544 RVA: 0x0000570C File Offset: 0x0000390C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00005730 File Offset: 0x00003930
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00005754 File Offset: 0x00003954
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00005778 File Offset: 0x00003978
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000224 RID: 548 RVA: 0x0000579C File Offset: 0x0000399C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000225 RID: 549 RVA: 0x000057C0 File Offset: 0x000039C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000226 RID: 550 RVA: 0x000057E4 File Offset: 0x000039E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000227 RID: 551 RVA: 0x00005808 File Offset: 0x00003A08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000228 RID: 552 RVA: 0x0000582C File Offset: 0x00003A2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000229 RID: 553 RVA: 0x00005850 File Offset: 0x00003A50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
