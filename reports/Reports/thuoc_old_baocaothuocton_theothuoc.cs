using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000122 RID: 290
	public class thuoc_old_baocaothuocton_theothuoc : ReportClass
	{
		// Token: 0x17000BBD RID: 3005
		// (get) Token: 0x06001158 RID: 4440 RVA: 0x0001D474 File Offset: 0x0001B674
		// (set) Token: 0x06001159 RID: 4441 RVA: 0x0001D48B File Offset: 0x0001B68B
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaothuocton_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BBE RID: 3006
		// (get) Token: 0x0600115A RID: 4442 RVA: 0x0001D490 File Offset: 0x0001B690
		// (set) Token: 0x0600115B RID: 4443 RVA: 0x0001D4A3 File Offset: 0x0001B6A3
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

		// Token: 0x17000BBF RID: 3007
		// (get) Token: 0x0600115C RID: 4444 RVA: 0x0001D4A8 File Offset: 0x0001B6A8
		// (set) Token: 0x0600115D RID: 4445 RVA: 0x0001D4BF File Offset: 0x0001B6BF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaothuocton_theothuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000BC0 RID: 3008
		// (get) Token: 0x0600115E RID: 4446 RVA: 0x0001D4C4 File Offset: 0x0001B6C4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000BC1 RID: 3009
		// (get) Token: 0x0600115F RID: 4447 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000BC2 RID: 3010
		// (get) Token: 0x06001160 RID: 4448 RVA: 0x0001D50C File Offset: 0x0001B70C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x06001161 RID: 4449 RVA: 0x0001D530 File Offset: 0x0001B730
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06001162 RID: 4450 RVA: 0x0001D554 File Offset: 0x0001B754
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06001163 RID: 4451 RVA: 0x0001D578 File Offset: 0x0001B778
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06001164 RID: 4452 RVA: 0x0001D59C File Offset: 0x0001B79C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06001165 RID: 4453 RVA: 0x0001D5C0 File Offset: 0x0001B7C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06001166 RID: 4454 RVA: 0x0001D5E4 File Offset: 0x0001B7E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06001167 RID: 4455 RVA: 0x0001D608 File Offset: 0x0001B808
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x0001D62C File Offset: 0x0001B82C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06001169 RID: 4457 RVA: 0x0001D650 File Offset: 0x0001B850
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x0001D674 File Offset: 0x0001B874
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x0600116B RID: 4459 RVA: 0x0001D698 File Offset: 0x0001B898
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x0600116C RID: 4460 RVA: 0x0001D6BC File Offset: 0x0001B8BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x0600116D RID: 4461 RVA: 0x0001D6E0 File Offset: 0x0001B8E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DayOfWarning
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
