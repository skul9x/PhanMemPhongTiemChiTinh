using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000044 RID: 68
	public class thuoc_phieutranhacungcap : ReportClass
	{
		// Token: 0x17000300 RID: 768
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x00008F50 File Offset: 0x00007150
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00008F67 File Offset: 0x00007167
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieutranhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00008F6C File Offset: 0x0000716C
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00008F7F File Offset: 0x0000717F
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

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00008F84 File Offset: 0x00007184
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x00008F9B File Offset: 0x0000719B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieutranhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00008FA0 File Offset: 0x000071A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x06000452 RID: 1106 RVA: 0x00008FC4 File Offset: 0x000071C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x00008FE8 File Offset: 0x000071E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x0000900C File Offset: 0x0000720C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x06000455 RID: 1109 RVA: 0x00009030 File Offset: 0x00007230
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00009054 File Offset: 0x00007254
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x06000457 RID: 1111 RVA: 0x00009078 File Offset: 0x00007278
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x0000909C File Offset: 0x0000729C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x06000459 RID: 1113 RVA: 0x000090C0 File Offset: 0x000072C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700030C RID: 780
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x000090E4 File Offset: 0x000072E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00009108 File Offset: 0x00007308
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x0000912C File Offset: 0x0000732C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x00009150 File Offset: 0x00007350
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00009174 File Offset: 0x00007374
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
