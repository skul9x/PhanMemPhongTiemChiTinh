using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200014C RID: 332
	public class thuoc_Tinhhinhcapphatthuoctheongay : ReportClass
	{
		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x060013E8 RID: 5096 RVA: 0x00021524 File Offset: 0x0001F724
		// (set) Token: 0x060013E9 RID: 5097 RVA: 0x0002153B File Offset: 0x0001F73B
		public override string ResourceName
		{
			get
			{
				return "thuoc_Tinhhinhcapphatthuoctheongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x060013EA RID: 5098 RVA: 0x00021540 File Offset: 0x0001F740
		// (set) Token: 0x060013EB RID: 5099 RVA: 0x00021553 File Offset: 0x0001F753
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

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x00021558 File Offset: 0x0001F758
		// (set) Token: 0x060013ED RID: 5101 RVA: 0x0002156F File Offset: 0x0001F76F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_Tinhhinhcapphatthuoctheongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x060013EE RID: 5102 RVA: 0x00021574 File Offset: 0x0001F774
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D7F RID: 3455
		// (get) Token: 0x060013EF RID: 5103 RVA: 0x00021598 File Offset: 0x0001F798
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D80 RID: 3456
		// (get) Token: 0x060013F0 RID: 5104 RVA: 0x000215BC File Offset: 0x0001F7BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D81 RID: 3457
		// (get) Token: 0x060013F1 RID: 5105 RVA: 0x000215E0 File Offset: 0x0001F7E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D82 RID: 3458
		// (get) Token: 0x060013F2 RID: 5106 RVA: 0x00021604 File Offset: 0x0001F804
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D83 RID: 3459
		// (get) Token: 0x060013F3 RID: 5107 RVA: 0x00021628 File Offset: 0x0001F828
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x060013F4 RID: 5108 RVA: 0x0002164C File Offset: 0x0001F84C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x060013F5 RID: 5109 RVA: 0x00021670 File Offset: 0x0001F870
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x060013F6 RID: 5110 RVA: 0x00021694 File Offset: 0x0001F894
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}
	}
}
