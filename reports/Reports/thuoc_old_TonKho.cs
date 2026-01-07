using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x02000156 RID: 342
	public class thuoc_old_TonKho : ReportClass
	{
		// Token: 0x17000DC9 RID: 3529
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x00022094 File Offset: 0x00020294
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x000220AB File Offset: 0x000202AB
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_TonKho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DCA RID: 3530
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x000220B0 File Offset: 0x000202B0
		// (set) Token: 0x0600146B RID: 5227 RVA: 0x000220C3 File Offset: 0x000202C3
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

		// Token: 0x17000DCB RID: 3531
		// (get) Token: 0x0600146C RID: 5228 RVA: 0x000220C8 File Offset: 0x000202C8
		// (set) Token: 0x0600146D RID: 5229 RVA: 0x000220DF File Offset: 0x000202DF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_TonKho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000DCC RID: 3532
		// (get) Token: 0x0600146E RID: 5230 RVA: 0x000220E4 File Offset: 0x000202E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000DCD RID: 3533
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00022108 File Offset: 0x00020308
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000DCE RID: 3534
		// (get) Token: 0x06001470 RID: 5232 RVA: 0x0002212C File Offset: 0x0002032C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000DCF RID: 3535
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00022150 File Offset: 0x00020350
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000DD0 RID: 3536
		// (get) Token: 0x06001472 RID: 5234 RVA: 0x00022174 File Offset: 0x00020374
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}
	}
}
