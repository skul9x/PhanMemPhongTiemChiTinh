using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000110 RID: 272
	public class thuoc_baocaokedon_theobacsy : ReportClass
	{
		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x0001B854 File Offset: 0x00019A54
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x0001B86B File Offset: 0x00019A6B
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocaokedon_theobacsy.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x0001B870 File Offset: 0x00019A70
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x0001B883 File Offset: 0x00019A83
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

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001040 RID: 4160 RVA: 0x0001B888 File Offset: 0x00019A88
		// (set) Token: 0x06001041 RID: 4161 RVA: 0x0001B89F File Offset: 0x00019A9F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocaokedon_theobacsy.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001042 RID: 4162 RVA: 0x0001B8A4 File Offset: 0x00019AA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x0001B8C8 File Offset: 0x00019AC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001044 RID: 4164 RVA: 0x0001B8EC File Offset: 0x00019AEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x0001B910 File Offset: 0x00019B10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001046 RID: 4166 RVA: 0x0001B934 File Offset: 0x00019B34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x0001B958 File Offset: 0x00019B58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001048 RID: 4168 RVA: 0x0001B97C File Offset: 0x00019B7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x0600104A RID: 4170 RVA: 0x0001B9C4 File Offset: 0x00019BC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x0001B9E8 File Offset: 0x00019BE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x0600104C RID: 4172 RVA: 0x0001BA0C File Offset: 0x00019C0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x0001BA30 File Offset: 0x00019C30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x0600104E RID: 4174 RVA: 0x0001BA54 File Offset: 0x00019C54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x0001BA78 File Offset: 0x00019C78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06001050 RID: 4176 RVA: 0x0001BA9C File Offset: 0x00019C9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x0001BAC0 File Offset: 0x00019CC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Bacsychidinh
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001052 RID: 4178 RVA: 0x0001BAE4 File Offset: 0x00019CE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TienBangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x0001BB08 File Offset: 0x00019D08
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001054 RID: 4180 RVA: 0x0001BB2C File Offset: 0x00019D2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
