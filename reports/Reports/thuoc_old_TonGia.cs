using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x02000154 RID: 340
	public class thuoc_old_TonGia : ReportClass
	{
		// Token: 0x17000DBE RID: 3518
		// (get) Token: 0x06001453 RID: 5203 RVA: 0x00021EF0 File Offset: 0x000200F0
		// (set) Token: 0x06001454 RID: 5204 RVA: 0x00021F07 File Offset: 0x00020107
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_TonGia.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x00021F0C File Offset: 0x0002010C
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00021F1F File Offset: 0x0002011F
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

		// Token: 0x17000DC0 RID: 3520
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00021F24 File Offset: 0x00020124
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x00021F3B File Offset: 0x0002013B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_TonGia.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DC1 RID: 3521
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x00021F40 File Offset: 0x00020140
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DC2 RID: 3522
		// (get) Token: 0x0600145A RID: 5210 RVA: 0x00021F64 File Offset: 0x00020164
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DC3 RID: 3523
		// (get) Token: 0x0600145B RID: 5211 RVA: 0x00021F88 File Offset: 0x00020188
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DC4 RID: 3524
		// (get) Token: 0x0600145C RID: 5212 RVA: 0x00021FAC File Offset: 0x000201AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DC5 RID: 3525
		// (get) Token: 0x0600145D RID: 5213 RVA: 0x00021FD0 File Offset: 0x000201D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}
	}
}
