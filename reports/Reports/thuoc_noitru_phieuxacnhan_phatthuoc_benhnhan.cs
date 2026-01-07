using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200013C RID: 316
	public class thuoc_noitru_phieuxacnhan_phatthuoc_benhnhan : ReportClass
	{
		// Token: 0x17000CE1 RID: 3297
		// (get) Token: 0x060012FE RID: 4862 RVA: 0x0001FEBC File Offset: 0x0001E0BC
		// (set) Token: 0x060012FF RID: 4863 RVA: 0x0001FED3 File Offset: 0x0001E0D3
		public override string ResourceName
		{
			get
			{
				return "thuoc_noitru_phieuxacnhan_phatthuoc_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CE2 RID: 3298
		// (get) Token: 0x06001300 RID: 4864 RVA: 0x0001FED8 File Offset: 0x0001E0D8
		// (set) Token: 0x06001301 RID: 4865 RVA: 0x0001FEEB File Offset: 0x0001E0EB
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

		// Token: 0x17000CE3 RID: 3299
		// (get) Token: 0x06001302 RID: 4866 RVA: 0x0001FEF0 File Offset: 0x0001E0F0
		// (set) Token: 0x06001303 RID: 4867 RVA: 0x0001FF07 File Offset: 0x0001E107
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_noitru_phieuxacnhan_phatthuoc_benhnhan.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000CE4 RID: 3300
		// (get) Token: 0x06001304 RID: 4868 RVA: 0x0001FF0C File Offset: 0x0001E10C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06001305 RID: 4869 RVA: 0x0001FF30 File Offset: 0x0001E130
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06001306 RID: 4870 RVA: 0x0001FF54 File Offset: 0x0001E154
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000CE7 RID: 3303
		// (get) Token: 0x06001307 RID: 4871 RVA: 0x0001FF78 File Offset: 0x0001E178
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000CE8 RID: 3304
		// (get) Token: 0x06001308 RID: 4872 RVA: 0x0001FF9C File Offset: 0x0001E19C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000CE9 RID: 3305
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x0001FFC0 File Offset: 0x0001E1C0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000CEA RID: 3306
		// (get) Token: 0x0600130A RID: 4874 RVA: 0x0001FFE4 File Offset: 0x0001E1E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000CEB RID: 3307
		// (get) Token: 0x0600130B RID: 4875 RVA: 0x00020008 File Offset: 0x0001E208
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000CEC RID: 3308
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0002002C File Offset: 0x0001E22C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x0600130D RID: 4877 RVA: 0x00020050 File Offset: 0x0001E250
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x00020074 File Offset: 0x0001E274
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x0600130F RID: 4879 RVA: 0x00020098 File Offset: 0x0001E298
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ID_DONTHUOC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06001310 RID: 4880 RVA: 0x000200BC File Offset: 0x0001E2BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000CF1 RID: 3313
		// (get) Token: 0x06001311 RID: 4881 RVA: 0x000200E0 File Offset: 0x0001E2E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x06001312 RID: 4882 RVA: 0x00020104 File Offset: 0x0001E304
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ID_PHIEUCAPPHAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
