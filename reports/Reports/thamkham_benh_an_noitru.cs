using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x0200009A RID: 154
	public class thamkham_benh_an_noitru : ReportClass
	{
		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06000984 RID: 2436 RVA: 0x000113E4 File Offset: 0x0000F5E4
		// (set) Token: 0x06000985 RID: 2437 RVA: 0x000113FB File Offset: 0x0000F5FB
		public override string ResourceName
		{
			get
			{
				return "thamkham_benh_an_noitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06000986 RID: 2438 RVA: 0x00011400 File Offset: 0x0000F600
		// (set) Token: 0x06000987 RID: 2439 RVA: 0x00011413 File Offset: 0x0000F613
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

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06000988 RID: 2440 RVA: 0x00011418 File Offset: 0x0000F618
		// (set) Token: 0x06000989 RID: 2441 RVA: 0x0001142F File Offset: 0x0000F62F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_benh_an_noitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x0600098A RID: 2442 RVA: 0x00011434 File Offset: 0x0000F634
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x0600098B RID: 2443 RVA: 0x00011458 File Offset: 0x0000F658
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000696 RID: 1686
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0001147C File Offset: 0x0000F67C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000697 RID: 1687
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x000114A0 File Offset: 0x0000F6A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000698 RID: 1688
		// (get) Token: 0x0600098E RID: 2446 RVA: 0x000114C4 File Offset: 0x0000F6C4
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
