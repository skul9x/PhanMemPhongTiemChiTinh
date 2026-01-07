using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000038 RID: 56
	public class thuoc_noitru_phieutonghopthuocgaynghiennoitru : ReportClass
	{
		// Token: 0x17000272 RID: 626
		// (get) Token: 0x06000381 RID: 897 RVA: 0x00007AC8 File Offset: 0x00005CC8
		// (set) Token: 0x06000382 RID: 898 RVA: 0x00007ADF File Offset: 0x00005CDF
		public override string ResourceName
		{
			get
			{
				return "thuoc_noitru_phieutonghopthuocgaynghiennoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000383 RID: 899 RVA: 0x00007AE4 File Offset: 0x00005CE4
		// (set) Token: 0x06000384 RID: 900 RVA: 0x00007AF7 File Offset: 0x00005CF7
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

		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000385 RID: 901 RVA: 0x00007AFC File Offset: 0x00005CFC
		// (set) Token: 0x06000386 RID: 902 RVA: 0x00007B13 File Offset: 0x00005D13
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_noitru_phieutonghopthuocgaynghiennoitru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000387 RID: 903 RVA: 0x00007B18 File Offset: 0x00005D18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00007B3C File Offset: 0x00005D3C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000389 RID: 905 RVA: 0x00007B60 File Offset: 0x00005D60
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00007B84 File Offset: 0x00005D84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x0600038B RID: 907 RVA: 0x00007BA8 File Offset: 0x00005DA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00007BCC File Offset: 0x00005DCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x0600038D RID: 909 RVA: 0x00007BF0 File Offset: 0x00005DF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x0600038E RID: 910 RVA: 0x00007C14 File Offset: 0x00005E14
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x0600038F RID: 911 RVA: 0x00007C38 File Offset: 0x00005E38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000390 RID: 912 RVA: 0x00007C5C File Offset: 0x00005E5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000391 RID: 913 RVA: 0x00007C80 File Offset: 0x00005E80
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LOAI_LINH
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000392 RID: 914 RVA: 0x00007CA4 File Offset: 0x00005EA4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NgayLinhThuoc
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000393 RID: 915 RVA: 0x00007CC8 File Offset: 0x00005EC8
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
