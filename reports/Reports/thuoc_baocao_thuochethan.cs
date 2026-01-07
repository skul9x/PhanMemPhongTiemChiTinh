using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000134 RID: 308
	public class thuoc_baocao_thuochethan : ReportClass
	{
		// Token: 0x17000C9A RID: 3226
		// (get) Token: 0x0600128F RID: 4751 RVA: 0x0001F460 File Offset: 0x0001D660
		// (set) Token: 0x06001290 RID: 4752 RVA: 0x0001F477 File Offset: 0x0001D677
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_thuochethan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C9B RID: 3227
		// (get) Token: 0x06001291 RID: 4753 RVA: 0x0001F47C File Offset: 0x0001D67C
		// (set) Token: 0x06001292 RID: 4754 RVA: 0x0001F48F File Offset: 0x0001D68F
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

		// Token: 0x17000C9C RID: 3228
		// (get) Token: 0x06001293 RID: 4755 RVA: 0x0001F494 File Offset: 0x0001D694
		// (set) Token: 0x06001294 RID: 4756 RVA: 0x0001F4AB File Offset: 0x0001D6AB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_thuochethan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C9D RID: 3229
		// (get) Token: 0x06001295 RID: 4757 RVA: 0x0001F4B0 File Offset: 0x0001D6B0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C9E RID: 3230
		// (get) Token: 0x06001296 RID: 4758 RVA: 0x0001F4D4 File Offset: 0x0001D6D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C9F RID: 3231
		// (get) Token: 0x06001297 RID: 4759 RVA: 0x0001F4F8 File Offset: 0x0001D6F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x06001298 RID: 4760 RVA: 0x0001F51C File Offset: 0x0001D71C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x06001299 RID: 4761 RVA: 0x0001F540 File Offset: 0x0001D740
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x0600129A RID: 4762 RVA: 0x0001F564 File Offset: 0x0001D764
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x0600129B RID: 4763 RVA: 0x0001F588 File Offset: 0x0001D788
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000CA4 RID: 3236
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x0001F5AC File Offset: 0x0001D7AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_KhoaPhong
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000CA5 RID: 3237
		// (get) Token: 0x0600129D RID: 4765 RVA: 0x0001F5D0 File Offset: 0x0001D7D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000CA6 RID: 3238
		// (get) Token: 0x0600129E RID: 4766 RVA: 0x0001F5F4 File Offset: 0x0001D7F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000CA7 RID: 3239
		// (get) Token: 0x0600129F RID: 4767 RVA: 0x0001F618 File Offset: 0x0001D818
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000CA8 RID: 3240
		// (get) Token: 0x060012A0 RID: 4768 RVA: 0x0001F63C File Offset: 0x0001D83C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000CA9 RID: 3241
		// (get) Token: 0x060012A1 RID: 4769 RVA: 0x0001F660 File Offset: 0x0001D860
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060012A2 RID: 4770 RVA: 0x0001F684 File Offset: 0x0001D884
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060012A3 RID: 4771 RVA: 0x0001F6A8 File Offset: 0x0001D8A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
