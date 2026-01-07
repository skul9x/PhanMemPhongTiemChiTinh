using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000096 RID: 150
	public class thamkham_benh_an_ngoaitru : ReportClass
	{
		// Token: 0x1700067A RID: 1658
		// (get) Token: 0x06000959 RID: 2393 RVA: 0x00011078 File Offset: 0x0000F278
		// (set) Token: 0x0600095A RID: 2394 RVA: 0x0001108F File Offset: 0x0000F28F
		public override string ResourceName
		{
			get
			{
				return "thamkham_benh_an_ngoaitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700067B RID: 1659
		// (get) Token: 0x0600095B RID: 2395 RVA: 0x00011094 File Offset: 0x0000F294
		// (set) Token: 0x0600095C RID: 2396 RVA: 0x000110A7 File Offset: 0x0000F2A7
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

		// Token: 0x1700067C RID: 1660
		// (get) Token: 0x0600095D RID: 2397 RVA: 0x000110AC File Offset: 0x0000F2AC
		// (set) Token: 0x0600095E RID: 2398 RVA: 0x000110C3 File Offset: 0x0000F2C3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_benh_an_ngoaitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700067D RID: 1661
		// (get) Token: 0x0600095F RID: 2399 RVA: 0x000110C8 File Offset: 0x0000F2C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700067E RID: 1662
		// (get) Token: 0x06000960 RID: 2400 RVA: 0x000110EC File Offset: 0x0000F2EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700067F RID: 1663
		// (get) Token: 0x06000961 RID: 2401 RVA: 0x00011110 File Offset: 0x0000F310
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06000962 RID: 2402 RVA: 0x00011134 File Offset: 0x0000F334
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06000963 RID: 2403 RVA: 0x00011158 File Offset: 0x0000F358
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000682 RID: 1666
		// (get) Token: 0x06000964 RID: 2404 RVA: 0x0001117C File Offset: 0x0000F37C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}
	}
}
