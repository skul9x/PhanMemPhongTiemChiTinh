using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000108 RID: 264
	public class thanhtoan_RedInvoice : ReportClass
	{
		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06000FC3 RID: 4035 RVA: 0x0001AC90 File Offset: 0x00018E90
		// (set) Token: 0x06000FC4 RID: 4036 RVA: 0x0001ACA7 File Offset: 0x00018EA7
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_RedInvoice.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06000FC5 RID: 4037 RVA: 0x0001ACAC File Offset: 0x00018EAC
		// (set) Token: 0x06000FC6 RID: 4038 RVA: 0x0001ACBF File Offset: 0x00018EBF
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

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06000FC7 RID: 4039 RVA: 0x0001ACC4 File Offset: 0x00018EC4
		// (set) Token: 0x06000FC8 RID: 4040 RVA: 0x0001ACDB File Offset: 0x00018EDB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_RedInvoice.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06000FC9 RID: 4041 RVA: 0x0001ACE0 File Offset: 0x00018EE0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x0001AD04 File Offset: 0x00018F04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06000FCB RID: 4043 RVA: 0x0001AD28 File Offset: 0x00018F28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x0001AD4C File Offset: 0x00018F4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06000FCD RID: 4045 RVA: 0x0001AD70 File Offset: 0x00018F70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x0001AD94 File Offset: 0x00018F94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NGUOIIN
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}
	}
}
