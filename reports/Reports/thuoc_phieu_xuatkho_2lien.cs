using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000068 RID: 104
	public class thuoc_phieu_xuatkho_2lien : ReportClass
	{
		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000696 RID: 1686 RVA: 0x0000CA3C File Offset: 0x0000AC3C
		// (set) Token: 0x06000697 RID: 1687 RVA: 0x0000CA53 File Offset: 0x0000AC53
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieu_xuatkho_2lien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000698 RID: 1688 RVA: 0x0000CA58 File Offset: 0x0000AC58
		// (set) Token: 0x06000699 RID: 1689 RVA: 0x0000CA6B File Offset: 0x0000AC6B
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

		// Token: 0x17000499 RID: 1177
		// (get) Token: 0x0600069A RID: 1690 RVA: 0x0000CA70 File Offset: 0x0000AC70
		// (set) Token: 0x0600069B RID: 1691 RVA: 0x0000CA87 File Offset: 0x0000AC87
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieu_xuatkho_2lien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700049A RID: 1178
		// (get) Token: 0x0600069C RID: 1692 RVA: 0x0000CA8C File Offset: 0x0000AC8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700049B RID: 1179
		// (get) Token: 0x0600069D RID: 1693 RVA: 0x0000CAB0 File Offset: 0x0000ACB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700049C RID: 1180
		// (get) Token: 0x0600069E RID: 1694 RVA: 0x0000CAD4 File Offset: 0x0000ACD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700049D RID: 1181
		// (get) Token: 0x0600069F RID: 1695 RVA: 0x0000CAF8 File Offset: 0x0000ACF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0000CB1C File Offset: 0x0000AD1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700049F RID: 1183
		// (get) Token: 0x060006A1 RID: 1697 RVA: 0x0000CB40 File Offset: 0x0000AD40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170004A0 RID: 1184
		// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0000CB64 File Offset: 0x0000AD64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170004A1 RID: 1185
		// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0000CB88 File Offset: 0x0000AD88
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170004A2 RID: 1186
		// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0000CBAC File Offset: 0x0000ADAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170004A3 RID: 1187
		// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0000CBD0 File Offset: 0x0000ADD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170004A4 RID: 1188
		// (get) Token: 0x060006A6 RID: 1702 RVA: 0x0000CBF4 File Offset: 0x0000ADF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170004A5 RID: 1189
		// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0000CC18 File Offset: 0x0000AE18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170004A6 RID: 1190
		// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0000CC3C File Offset: 0x0000AE3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170004A7 RID: 1191
		// (get) Token: 0x060006A9 RID: 1705 RVA: 0x0000CC60 File Offset: 0x0000AE60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170004A8 RID: 1192
		// (get) Token: 0x060006AA RID: 1706 RVA: 0x0000CC84 File Offset: 0x0000AE84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170004A9 RID: 1193
		// (get) Token: 0x060006AB RID: 1707 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
