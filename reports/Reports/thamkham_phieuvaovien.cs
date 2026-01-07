using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;

namespace reports.Reports
{
	// Token: 0x020000C2 RID: 194
	public class thamkham_phieuvaovien : ReportClass
	{
		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06000BA3 RID: 2979 RVA: 0x00014600 File Offset: 0x00012800
		// (set) Token: 0x06000BA4 RID: 2980 RVA: 0x00014617 File Offset: 0x00012817
		public override string ResourceName
		{
			get
			{
				return "thamkham_phieuvaovien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007E9 RID: 2025
		// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x0001461C File Offset: 0x0001281C
		// (set) Token: 0x06000BA6 RID: 2982 RVA: 0x0001462F File Offset: 0x0001282F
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

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00014634 File Offset: 0x00012834
		// (set) Token: 0x06000BA8 RID: 2984 RVA: 0x0001464B File Offset: 0x0001284B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_phieuvaovien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00014650 File Offset: 0x00012850
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00014674 File Offset: 0x00012874
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00014698 File Offset: 0x00012898
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x000146BC File Offset: 0x000128BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x06000BAD RID: 2989 RVA: 0x000146E0 File Offset: 0x000128E0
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
