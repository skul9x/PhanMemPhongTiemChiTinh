using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010C RID: 268
	public class thanhtoan_Thongkechiphikhambenh_v2 : ReportClass
	{
		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0001B1F4 File Offset: 0x000193F4
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x0001B20B File Offset: 0x0001940B
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Thongkechiphikhambenh_v2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x0001B210 File Offset: 0x00019410
		// (set) Token: 0x06000FFF RID: 4095 RVA: 0x0001B223 File Offset: 0x00019423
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

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x0001B228 File Offset: 0x00019428
		// (set) Token: 0x06001001 RID: 4097 RVA: 0x0001B23F File Offset: 0x0001943F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Thongkechiphikhambenh_v2.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x0001B244 File Offset: 0x00019444
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x0001B268 File Offset: 0x00019468
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x0001B28C File Offset: 0x0001948C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x0001B2B0 File Offset: 0x000194B0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x0001B2D4 File Offset: 0x000194D4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x0001B2F8 File Offset: 0x000194F8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x0001B31C File Offset: 0x0001951C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0001B340 File Offset: 0x00019540
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x0001B364 File Offset: 0x00019564
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x0001B388 File Offset: 0x00019588
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacDiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x0001B3AC File Offset: 0x000195AC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacPatientLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x0001B3D0 File Offset: 0x000195D0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacSurcharge
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0001B3F4 File Offset: 0x000195F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacterCT
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x0001B418 File Offset: 0x00019618
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x0001B43C File Offset: 0x0001963C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x0001B460 File Offset: 0x00019660
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_InsuranceBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x0001B484 File Offset: 0x00019684
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_HospitalBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x0001B4A8 File Offset: 0x000196A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_AccountName
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x0001B4CC File Offset: 0x000196CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CreatedBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}
	}
}
