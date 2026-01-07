using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000144 RID: 324
	public class thuoc_phieunhaptrakho : ReportClass
	{
		// Token: 0x17000D32 RID: 3378
		// (get) Token: 0x06001377 RID: 4983 RVA: 0x00020A80 File Offset: 0x0001EC80
		// (set) Token: 0x06001378 RID: 4984 RVA: 0x00020A97 File Offset: 0x0001EC97
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieunhaptrakho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D33 RID: 3379
		// (get) Token: 0x06001379 RID: 4985 RVA: 0x00020A9C File Offset: 0x0001EC9C
		// (set) Token: 0x0600137A RID: 4986 RVA: 0x00020AAF File Offset: 0x0001ECAF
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

		// Token: 0x17000D34 RID: 3380
		// (get) Token: 0x0600137B RID: 4987 RVA: 0x00020AB4 File Offset: 0x0001ECB4
		// (set) Token: 0x0600137C RID: 4988 RVA: 0x00020ACB File Offset: 0x0001ECCB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieunhaptrakho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000D35 RID: 3381
		// (get) Token: 0x0600137D RID: 4989 RVA: 0x00020AD0 File Offset: 0x0001ECD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000D36 RID: 3382
		// (get) Token: 0x0600137E RID: 4990 RVA: 0x00020AF4 File Offset: 0x0001ECF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000D37 RID: 3383
		// (get) Token: 0x0600137F RID: 4991 RVA: 0x00020B18 File Offset: 0x0001ED18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000D38 RID: 3384
		// (get) Token: 0x06001380 RID: 4992 RVA: 0x00020B3C File Offset: 0x0001ED3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000D39 RID: 3385
		// (get) Token: 0x06001381 RID: 4993 RVA: 0x00020B60 File Offset: 0x0001ED60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000D3A RID: 3386
		// (get) Token: 0x06001382 RID: 4994 RVA: 0x00020B84 File Offset: 0x0001ED84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_KhoaPhong
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000D3B RID: 3387
		// (get) Token: 0x06001383 RID: 4995 RVA: 0x00020BA8 File Offset: 0x0001EDA8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000D3C RID: 3388
		// (get) Token: 0x06001384 RID: 4996 RVA: 0x00020BCC File Offset: 0x0001EDCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000D3D RID: 3389
		// (get) Token: 0x06001385 RID: 4997 RVA: 0x00020BF0 File Offset: 0x0001EDF0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000D3E RID: 3390
		// (get) Token: 0x06001386 RID: 4998 RVA: 0x00020C14 File Offset: 0x0001EE14
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000D3F RID: 3391
		// (get) Token: 0x06001387 RID: 4999 RVA: 0x00020C38 File Offset: 0x0001EE38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000D40 RID: 3392
		// (get) Token: 0x06001388 RID: 5000 RVA: 0x00020C5C File Offset: 0x0001EE5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
