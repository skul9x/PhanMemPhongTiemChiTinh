using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200010A RID: 266
	public class thanhtoan_Thongkechiphikhambenh : ReportClass
	{
		// Token: 0x17000AB6 RID: 2742
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x0001AE58 File Offset: 0x00019058
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x0001AE6F File Offset: 0x0001906F
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_Thongkechiphikhambenh.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AB7 RID: 2743
		// (get) Token: 0x06000FDB RID: 4059 RVA: 0x0001AE74 File Offset: 0x00019074
		// (set) Token: 0x06000FDC RID: 4060 RVA: 0x0001AE87 File Offset: 0x00019087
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

		// Token: 0x17000AB8 RID: 2744
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0001AE8C File Offset: 0x0001908C
		// (set) Token: 0x06000FDE RID: 4062 RVA: 0x0001AEA3 File Offset: 0x000190A3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_Thongkechiphikhambenh.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000AB9 RID: 2745
		// (get) Token: 0x06000FDF RID: 4063 RVA: 0x0001AEA8 File Offset: 0x000190A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000ABA RID: 2746
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x0001AECC File Offset: 0x000190CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06000FE1 RID: 4065 RVA: 0x0001AEF0 File Offset: 0x000190F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000ABC RID: 2748
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x0001AF14 File Offset: 0x00019114
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000ABD RID: 2749
		// (get) Token: 0x06000FE3 RID: 4067 RVA: 0x0001AF38 File Offset: 0x00019138
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000ABE RID: 2750
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x0001AF5C File Offset: 0x0001915C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000ABF RID: 2751
		// (get) Token: 0x06000FE5 RID: 4069 RVA: 0x0001AF80 File Offset: 0x00019180
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000AC0 RID: 2752
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x0001AFA4 File Offset: 0x000191A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000AC1 RID: 2753
		// (get) Token: 0x06000FE7 RID: 4071 RVA: 0x0001AFC8 File Offset: 0x000191C8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000AC2 RID: 2754
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x0001AFEC File Offset: 0x000191EC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacDiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000AC3 RID: 2755
		// (get) Token: 0x06000FE9 RID: 4073 RVA: 0x0001B010 File Offset: 0x00019210
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacPatientLastPrice
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000AC4 RID: 2756
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x0001B034 File Offset: 0x00019234
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CharacSurcharge
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000AC5 RID: 2757
		// (get) Token: 0x06000FEB RID: 4075 RVA: 0x0001B058 File Offset: 0x00019258
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CharacterCT
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000AC6 RID: 2758
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x0001B07C File Offset: 0x0001927C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000AC7 RID: 2759
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x0001B0A0 File Offset: 0x000192A0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DiscountRate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000AC8 RID: 2760
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x0001B0C4 File Offset: 0x000192C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_InsuranceBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000AC9 RID: 2761
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x0001B0E8 File Offset: 0x000192E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_HospitalBy
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000ACA RID: 2762
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x0001B10C File Offset: 0x0001930C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_AccountName
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000ACB RID: 2763
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x0001B130 File Offset: 0x00019330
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
