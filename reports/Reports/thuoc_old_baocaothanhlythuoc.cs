using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000118 RID: 280
	public class thuoc_old_baocaothanhlythuoc : ReportClass
	{
		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0001C538 File Offset: 0x0001A738
		// (set) Token: 0x060010BE RID: 4286 RVA: 0x0001C54F File Offset: 0x0001A74F
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaothanhlythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0001C554 File Offset: 0x0001A754
		// (set) Token: 0x060010C0 RID: 4288 RVA: 0x0001C567 File Offset: 0x0001A767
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

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x060010C1 RID: 4289 RVA: 0x0001C56C File Offset: 0x0001A76C
		// (set) Token: 0x060010C2 RID: 4290 RVA: 0x0001C583 File Offset: 0x0001A783
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaothanhlythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0001C588 File Offset: 0x0001A788
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x060010C4 RID: 4292 RVA: 0x0001C5AC File Offset: 0x0001A7AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x060010C5 RID: 4293 RVA: 0x0001C5D0 File Offset: 0x0001A7D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x060010C6 RID: 4294 RVA: 0x0001C5F4 File Offset: 0x0001A7F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x060010C7 RID: 4295 RVA: 0x0001C618 File Offset: 0x0001A818
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x060010C8 RID: 4296 RVA: 0x0001C63C File Offset: 0x0001A83C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x0001C660 File Offset: 0x0001A860
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x060010CA RID: 4298 RVA: 0x0001C684 File Offset: 0x0001A884
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x0001C6A8 File Offset: 0x0001A8A8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x060010CC RID: 4300 RVA: 0x0001C6CC File Offset: 0x0001A8CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x0001C6F0 File Offset: 0x0001A8F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x060010CE RID: 4302 RVA: 0x0001C714 File Offset: 0x0001A914
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
