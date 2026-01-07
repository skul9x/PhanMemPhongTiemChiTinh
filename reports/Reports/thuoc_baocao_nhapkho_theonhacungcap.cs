using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200012E RID: 302
	public class thuoc_baocao_nhapkho_theonhacungcap : ReportClass
	{
		// Token: 0x17000C3C RID: 3132
		// (get) Token: 0x06001213 RID: 4627 RVA: 0x0001E6E0 File Offset: 0x0001C8E0
		// (set) Token: 0x06001214 RID: 4628 RVA: 0x0001E6F7 File Offset: 0x0001C8F7
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapkho_theonhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C3D RID: 3133
		// (get) Token: 0x06001215 RID: 4629 RVA: 0x0001E6FC File Offset: 0x0001C8FC
		// (set) Token: 0x06001216 RID: 4630 RVA: 0x0001E70F File Offset: 0x0001C90F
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

		// Token: 0x17000C3E RID: 3134
		// (get) Token: 0x06001217 RID: 4631 RVA: 0x0001E714 File Offset: 0x0001C914
		// (set) Token: 0x06001218 RID: 4632 RVA: 0x0001E72B File Offset: 0x0001C92B
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapkho_theonhacungcap.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06001219 RID: 4633 RVA: 0x0001E730 File Offset: 0x0001C930
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x0600121A RID: 4634 RVA: 0x0001E754 File Offset: 0x0001C954
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x0600121B RID: 4635 RVA: 0x0001E778 File Offset: 0x0001C978
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x0600121C RID: 4636 RVA: 0x0001E79C File Offset: 0x0001C99C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x0600121D RID: 4637 RVA: 0x0001E7C0 File Offset: 0x0001C9C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x0600121E RID: 4638 RVA: 0x0001E7E4 File Offset: 0x0001C9E4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x0600121F RID: 4639 RVA: 0x0001E808 File Offset: 0x0001CA08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000C46 RID: 3142
		// (get) Token: 0x06001220 RID: 4640 RVA: 0x0001E82C File Offset: 0x0001CA2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000C47 RID: 3143
		// (get) Token: 0x06001221 RID: 4641 RVA: 0x0001E850 File Offset: 0x0001CA50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000C48 RID: 3144
		// (get) Token: 0x06001222 RID: 4642 RVA: 0x0001E874 File Offset: 0x0001CA74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x06001223 RID: 4643 RVA: 0x0001E898 File Offset: 0x0001CA98
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C4A RID: 3146
		// (get) Token: 0x06001224 RID: 4644 RVA: 0x0001E8BC File Offset: 0x0001CABC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C4B RID: 3147
		// (get) Token: 0x06001225 RID: 4645 RVA: 0x0001E8E0 File Offset: 0x0001CAE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C4C RID: 3148
		// (get) Token: 0x06001226 RID: 4646 RVA: 0x0001E904 File Offset: 0x0001CB04
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x06001227 RID: 4647 RVA: 0x0001E928 File Offset: 0x0001CB28
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ColName
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06001228 RID: 4648 RVA: 0x0001E94C File Offset: 0x0001CB4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TruongKhoaTCKT
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06001229 RID: 4649 RVA: 0x0001E970 File Offset: 0x0001CB70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TongSoTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600122A RID: 4650 RVA: 0x0001E994 File Offset: 0x0001CB94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiBanGiao
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x0600122B RID: 4651 RVA: 0x0001E9B8 File Offset: 0x0001CBB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NguoiNhanBanGiao
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x0600122C RID: 4652 RVA: 0x0001E9DC File Offset: 0x0001CBDC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000C53 RID: 3155
		// (get) Token: 0x0600122D RID: 4653 RVA: 0x0001EA00 File Offset: 0x0001CC00
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000C54 RID: 3156
		// (get) Token: 0x0600122E RID: 4654 RVA: 0x0001EA24 File Offset: 0x0001CC24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000C55 RID: 3157
		// (get) Token: 0x0600122F RID: 4655 RVA: 0x0001EA48 File Offset: 0x0001CC48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000C56 RID: 3158
		// (get) Token: 0x06001230 RID: 4656 RVA: 0x0001EA6C File Offset: 0x0001CC6C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000C57 RID: 3159
		// (get) Token: 0x06001231 RID: 4657 RVA: 0x0001EA90 File Offset: 0x0001CC90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000C58 RID: 3160
		// (get) Token: 0x06001232 RID: 4658 RVA: 0x0001EAB4 File Offset: 0x0001CCB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}

		// Token: 0x17000C59 RID: 3161
		// (get) Token: 0x06001233 RID: 4659 RVA: 0x0001EAD8 File Offset: 0x0001CCD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[17];
			}
		}

		// Token: 0x17000C5A RID: 3162
		// (get) Token: 0x06001234 RID: 4660 RVA: 0x0001EAFC File Offset: 0x0001CCFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[18];
			}
		}

		// Token: 0x17000C5B RID: 3163
		// (get) Token: 0x06001235 RID: 4661 RVA: 0x0001EB20 File Offset: 0x0001CD20
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[19];
			}
		}
	}
}
