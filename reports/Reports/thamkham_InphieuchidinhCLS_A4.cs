using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000A4 RID: 164
	public class thamkham_InphieuchidinhCLS_A4 : ReportClass
	{
		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00011F30 File Offset: 0x00010130
		// (set) Token: 0x06000A04 RID: 2564 RVA: 0x00011F47 File Offset: 0x00010147
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuchidinhCLS_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06000A05 RID: 2565 RVA: 0x00011F4C File Offset: 0x0001014C
		// (set) Token: 0x06000A06 RID: 2566 RVA: 0x00011F5F File Offset: 0x0001015F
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

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06000A07 RID: 2567 RVA: 0x00011F64 File Offset: 0x00010164
		// (set) Token: 0x06000A08 RID: 2568 RVA: 0x00011F7B File Offset: 0x0001017B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuchidinhCLS_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06000A09 RID: 2569 RVA: 0x00011F80 File Offset: 0x00010180
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06000A0A RID: 2570 RVA: 0x00011FA4 File Offset: 0x000101A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06000A0B RID: 2571 RVA: 0x00011FC8 File Offset: 0x000101C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06000A0C RID: 2572 RVA: 0x00011FEC File Offset: 0x000101EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06000A0D RID: 2573 RVA: 0x00012010 File Offset: 0x00010210
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x06000A0E RID: 2574 RVA: 0x00012034 File Offset: 0x00010234
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x06000A0F RID: 2575 RVA: 0x00012058 File Offset: 0x00010258
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x06000A10 RID: 2576 RVA: 0x0001207C File Offset: 0x0001027C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170006E9 RID: 1769
		// (get) Token: 0x06000A11 RID: 2577 RVA: 0x000120A0 File Offset: 0x000102A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170006EA RID: 1770
		// (get) Token: 0x06000A12 RID: 2578 RVA: 0x000120C4 File Offset: 0x000102C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170006EB RID: 1771
		// (get) Token: 0x06000A13 RID: 2579 RVA: 0x000120E8 File Offset: 0x000102E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0001210C File Offset: 0x0001030C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06000A15 RID: 2581 RVA: 0x00012130 File Offset: 0x00010330
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}
	}
}
