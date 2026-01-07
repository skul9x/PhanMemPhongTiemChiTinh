using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000138 RID: 312
	public class thuoc_giathuoc_doituong : ReportClass
	{
		// Token: 0x17000CC1 RID: 3265
		// (get) Token: 0x060012CA RID: 4810 RVA: 0x0001FA0C File Offset: 0x0001DC0C
		// (set) Token: 0x060012CB RID: 4811 RVA: 0x0001FA23 File Offset: 0x0001DC23
		public override string ResourceName
		{
			get
			{
				return "thuoc_giathuoc_doituong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CC2 RID: 3266
		// (get) Token: 0x060012CC RID: 4812 RVA: 0x0001FA28 File Offset: 0x0001DC28
		// (set) Token: 0x060012CD RID: 4813 RVA: 0x0001FA3B File Offset: 0x0001DC3B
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

		// Token: 0x17000CC3 RID: 3267
		// (get) Token: 0x060012CE RID: 4814 RVA: 0x0001FA40 File Offset: 0x0001DC40
		// (set) Token: 0x060012CF RID: 4815 RVA: 0x0001FA57 File Offset: 0x0001DC57
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_giathuoc_doituong.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CC4 RID: 3268
		// (get) Token: 0x060012D0 RID: 4816 RVA: 0x0001FA5C File Offset: 0x0001DC5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000CC5 RID: 3269
		// (get) Token: 0x060012D1 RID: 4817 RVA: 0x0001FA80 File Offset: 0x0001DC80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000CC6 RID: 3270
		// (get) Token: 0x060012D2 RID: 4818 RVA: 0x0001FAA4 File Offset: 0x0001DCA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CC7 RID: 3271
		// (get) Token: 0x060012D3 RID: 4819 RVA: 0x0001FAC8 File Offset: 0x0001DCC8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x060012D4 RID: 4820 RVA: 0x0001FAEC File Offset: 0x0001DCEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x060012D5 RID: 4821 RVA: 0x0001FB10 File Offset: 0x0001DD10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x060012D6 RID: 4822 RVA: 0x0001FB34 File Offset: 0x0001DD34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x060012D7 RID: 4823 RVA: 0x0001FB58 File Offset: 0x0001DD58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000CCC RID: 3276
		// (get) Token: 0x060012D8 RID: 4824 RVA: 0x0001FB7C File Offset: 0x0001DD7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x060012D9 RID: 4825 RVA: 0x0001FBA0 File Offset: 0x0001DDA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x060012DA RID: 4826 RVA: 0x0001FBC4 File Offset: 0x0001DDC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Nhomthuoc
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x060012DB RID: 4827 RVA: 0x0001FBE8 File Offset: 0x0001DDE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}
	}
}
