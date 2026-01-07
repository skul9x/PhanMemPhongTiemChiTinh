using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000106 RID: 262
	public class thanhtoan_PHIEUTHU_DONGCHITRA : ReportClass
	{
		// Token: 0x17000A95 RID: 2709
		// (get) Token: 0x06000FA4 RID: 4004 RVA: 0x0001A984 File Offset: 0x00018B84
		// (set) Token: 0x06000FA5 RID: 4005 RVA: 0x0001A99B File Offset: 0x00018B9B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PHIEUTHU_DONGCHITRA.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A96 RID: 2710
		// (get) Token: 0x06000FA6 RID: 4006 RVA: 0x0001A9A0 File Offset: 0x00018BA0
		// (set) Token: 0x06000FA7 RID: 4007 RVA: 0x0001A9B3 File Offset: 0x00018BB3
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

		// Token: 0x17000A97 RID: 2711
		// (get) Token: 0x06000FA8 RID: 4008 RVA: 0x0001A9B8 File Offset: 0x00018BB8
		// (set) Token: 0x06000FA9 RID: 4009 RVA: 0x0001A9CF File Offset: 0x00018BCF
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PHIEUTHU_DONGCHITRA.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A98 RID: 2712
		// (get) Token: 0x06000FAA RID: 4010 RVA: 0x0001A9D4 File Offset: 0x00018BD4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A99 RID: 2713
		// (get) Token: 0x06000FAB RID: 4011 RVA: 0x0001A9F8 File Offset: 0x00018BF8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A9A RID: 2714
		// (get) Token: 0x06000FAC RID: 4012 RVA: 0x0001AA1C File Offset: 0x00018C1C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A9B RID: 2715
		// (get) Token: 0x06000FAD RID: 4013 RVA: 0x0001AA40 File Offset: 0x00018C40
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A9C RID: 2716
		// (get) Token: 0x06000FAE RID: 4014 RVA: 0x0001AA64 File Offset: 0x00018C64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A9D RID: 2717
		// (get) Token: 0x06000FAF RID: 4015 RVA: 0x0001AA88 File Offset: 0x00018C88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A9E RID: 2718
		// (get) Token: 0x06000FB0 RID: 4016 RVA: 0x0001AAAC File Offset: 0x00018CAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A9F RID: 2719
		// (get) Token: 0x06000FB1 RID: 4017 RVA: 0x0001AAD0 File Offset: 0x00018CD0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06000FB2 RID: 4018 RVA: 0x0001AAF4 File Offset: 0x00018CF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000AA1 RID: 2721
		// (get) Token: 0x06000FB3 RID: 4019 RVA: 0x0001AB18 File Offset: 0x00018D18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06000FB4 RID: 4020 RVA: 0x0001AB3C File Offset: 0x00018D3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06000FB5 RID: 4021 RVA: 0x0001AB60 File Offset: 0x00018D60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_EMAIL
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06000FB6 RID: 4022 RVA: 0x0001AB84 File Offset: 0x00018D84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06000FB7 RID: 4023 RVA: 0x0001ABA8 File Offset: 0x00018DA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_KHOATHUCHIEN
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06000FB8 RID: 4024 RVA: 0x0001ABCC File Offset: 0x00018DCC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
