using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x020000B0 RID: 176
	public class thamkham_InphieuDiennao_A4 : ReportClass
	{
		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000AB7 RID: 2743 RVA: 0x000130A0 File Offset: 0x000112A0
		// (set) Token: 0x06000AB8 RID: 2744 RVA: 0x000130B7 File Offset: 0x000112B7
		public override string ResourceName
		{
			get
			{
				return "thamkham_InphieuDiennao_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000AB9 RID: 2745 RVA: 0x000130BC File Offset: 0x000112BC
		// (set) Token: 0x06000ABA RID: 2746 RVA: 0x000130CF File Offset: 0x000112CF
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

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000ABB RID: 2747 RVA: 0x000130D4 File Offset: 0x000112D4
		// (set) Token: 0x06000ABC RID: 2748 RVA: 0x000130EB File Offset: 0x000112EB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thamkham_InphieuDiennao_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000ABD RID: 2749 RVA: 0x000130F0 File Offset: 0x000112F0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000ABE RID: 2750 RVA: 0x00013114 File Offset: 0x00011314
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000ABF RID: 2751 RVA: 0x00013138 File Offset: 0x00011338
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000AC0 RID: 2752 RVA: 0x0001315C File Offset: 0x0001135C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000AC1 RID: 2753 RVA: 0x00013180 File Offset: 0x00011380
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000AC2 RID: 2754 RVA: 0x000131A4 File Offset: 0x000113A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000AC3 RID: 2755 RVA: 0x000131C8 File Offset: 0x000113C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000AC4 RID: 2756 RVA: 0x000131EC File Offset: 0x000113EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_HovaTen
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000AC5 RID: 2757 RVA: 0x00013210 File Offset: 0x00011410
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DoiTuong
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000AC6 RID: 2758 RVA: 0x00013234 File Offset: 0x00011434
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tuoi
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000AC7 RID: 2759 RVA: 0x00013258 File Offset: 0x00011458
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_GioiTinh
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x06000AC8 RID: 2760 RVA: 0x0001327C File Offset: 0x0001147C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ChuanDoan
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x06000AC9 RID: 2761 RVA: 0x000132A0 File Offset: 0x000114A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_QuanHam
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x06000ACA RID: 2762 RVA: 0x000132C4 File Offset: 0x000114C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ChucVu
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x06000ACB RID: 2763 RVA: 0x000132E8 File Offset: 0x000114E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x06000ACC RID: 2764 RVA: 0x0001330C File Offset: 0x0001150C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x06000ACD RID: 2765 RVA: 0x00013330 File Offset: 0x00011530
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
