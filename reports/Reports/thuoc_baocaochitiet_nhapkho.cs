using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010E RID: 270
	public class thuoc_baocaochitiet_nhapkho : ReportClass
	{
		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x0600101F RID: 4127 RVA: 0x0001B590 File Offset: 0x00019790
		// (set) Token: 0x06001020 RID: 4128 RVA: 0x0001B5A7 File Offset: 0x000197A7
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocaochitiet_nhapkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001021 RID: 4129 RVA: 0x0001B5AC File Offset: 0x000197AC
		// (set) Token: 0x06001022 RID: 4130 RVA: 0x0001B5BF File Offset: 0x000197BF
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

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x0001B5C4 File Offset: 0x000197C4
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x0001B5DB File Offset: 0x000197DB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocaochitiet_nhapkho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001025 RID: 4133 RVA: 0x0001B5E0 File Offset: 0x000197E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0001B604 File Offset: 0x00019804
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x0001B628 File Offset: 0x00019828
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x0001B64C File Offset: 0x0001984C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001029 RID: 4137 RVA: 0x0001B670 File Offset: 0x00019870
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x0001B694 File Offset: 0x00019894
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x0600102B RID: 4139 RVA: 0x0001B6B8 File Offset: 0x000198B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x0001B6DC File Offset: 0x000198DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x0600102D RID: 4141 RVA: 0x0001B700 File Offset: 0x00019900
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x0001B724 File Offset: 0x00019924
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x0600102F RID: 4143 RVA: 0x0001B748 File Offset: 0x00019948
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x0001B76C File Offset: 0x0001996C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001031 RID: 4145 RVA: 0x0001B790 File Offset: 0x00019990
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
