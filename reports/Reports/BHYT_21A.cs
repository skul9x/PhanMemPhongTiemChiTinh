using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007C RID: 124
	public class BHYT_21A : ReportClass
	{
		// Token: 0x17000555 RID: 1365
		// (get) Token: 0x060007B2 RID: 1970 RVA: 0x0000E60C File Offset: 0x0000C80C
		// (set) Token: 0x060007B3 RID: 1971 RVA: 0x0000E623 File Offset: 0x0000C823
		public override string ResourceName
		{
			get
			{
				return "BHYT_21A.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000556 RID: 1366
		// (get) Token: 0x060007B4 RID: 1972 RVA: 0x0000E628 File Offset: 0x0000C828
		// (set) Token: 0x060007B5 RID: 1973 RVA: 0x0000E63B File Offset: 0x0000C83B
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

		// Token: 0x17000557 RID: 1367
		// (get) Token: 0x060007B6 RID: 1974 RVA: 0x0000E640 File Offset: 0x0000C840
		// (set) Token: 0x060007B7 RID: 1975 RVA: 0x0000E657 File Offset: 0x0000C857
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_21A.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000558 RID: 1368
		// (get) Token: 0x060007B8 RID: 1976 RVA: 0x0000E65C File Offset: 0x0000C85C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x060007B9 RID: 1977 RVA: 0x0000E680 File Offset: 0x0000C880
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x060007BA RID: 1978 RVA: 0x0000E6A4 File Offset: 0x0000C8A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x060007BB RID: 1979 RVA: 0x0000E6C8 File Offset: 0x0000C8C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700055C RID: 1372
		// (get) Token: 0x060007BC RID: 1980 RVA: 0x0000E6EC File Offset: 0x0000C8EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700055D RID: 1373
		// (get) Token: 0x060007BD RID: 1981 RVA: 0x0000E710 File Offset: 0x0000C910
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x0000E734 File Offset: 0x0000C934
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x060007BF RID: 1983 RVA: 0x0000E758 File Offset: 0x0000C958
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x060007C0 RID: 1984 RVA: 0x0000E77C File Offset: 0x0000C97C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x060007C1 RID: 1985 RVA: 0x0000E7A0 File Offset: 0x0000C9A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060007C2 RID: 1986 RVA: 0x0000E7C4 File Offset: 0x0000C9C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x060007C3 RID: 1987 RVA: 0x0000E7E8 File Offset: 0x0000C9E8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x060007C4 RID: 1988 RVA: 0x0000E80C File Offset: 0x0000CA0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x060007C5 RID: 1989 RVA: 0x0000E830 File Offset: 0x0000CA30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
