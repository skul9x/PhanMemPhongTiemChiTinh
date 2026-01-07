using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000130 RID: 304
	public class thuoc_baocao_nhapxuattonkhole_theonhom : ReportClass
	{
		// Token: 0x17000C5F RID: 3167
		// (get) Token: 0x06001240 RID: 4672 RVA: 0x0001EBE4 File Offset: 0x0001CDE4
		// (set) Token: 0x06001241 RID: 4673 RVA: 0x0001EBFB File Offset: 0x0001CDFB
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocao_nhapxuattonkhole_theonhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C60 RID: 3168
		// (get) Token: 0x06001242 RID: 4674 RVA: 0x0001EC00 File Offset: 0x0001CE00
		// (set) Token: 0x06001243 RID: 4675 RVA: 0x0001EC13 File Offset: 0x0001CE13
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

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06001244 RID: 4676 RVA: 0x0001EC18 File Offset: 0x0001CE18
		// (set) Token: 0x06001245 RID: 4677 RVA: 0x0001EC2F File Offset: 0x0001CE2F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocao_nhapxuattonkhole_theonhom.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06001246 RID: 4678 RVA: 0x0001EC34 File Offset: 0x0001CE34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06001247 RID: 4679 RVA: 0x0001EC58 File Offset: 0x0001CE58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06001248 RID: 4680 RVA: 0x0001EC7C File Offset: 0x0001CE7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06001249 RID: 4681 RVA: 0x0001ECA0 File Offset: 0x0001CEA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000C66 RID: 3174
		// (get) Token: 0x0600124A RID: 4682 RVA: 0x0001ECC4 File Offset: 0x0001CEC4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000C67 RID: 3175
		// (get) Token: 0x0600124B RID: 4683 RVA: 0x0001ECE8 File Offset: 0x0001CEE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000C68 RID: 3176
		// (get) Token: 0x0600124C RID: 4684 RVA: 0x0001ED0C File Offset: 0x0001CF0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000C69 RID: 3177
		// (get) Token: 0x0600124D RID: 4685 RVA: 0x0001ED30 File Offset: 0x0001CF30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000C6A RID: 3178
		// (get) Token: 0x0600124E RID: 4686 RVA: 0x0001ED54 File Offset: 0x0001CF54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000C6B RID: 3179
		// (get) Token: 0x0600124F RID: 4687 RVA: 0x0001ED78 File Offset: 0x0001CF78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TruongKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000C6C RID: 3180
		// (get) Token: 0x06001250 RID: 4688 RVA: 0x0001ED9C File Offset: 0x0001CF9C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_NguoiLamBaoCao
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000C6D RID: 3181
		// (get) Token: 0x06001251 RID: 4689 RVA: 0x0001EDC0 File Offset: 0x0001CFC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TuNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000C6E RID: 3182
		// (get) Token: 0x06001252 RID: 4690 RVA: 0x0001EDE4 File Offset: 0x0001CFE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DenNgay
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000C6F RID: 3183
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0001EE08 File Offset: 0x0001D008
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TenBC
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06001254 RID: 4692 RVA: 0x0001EE2C File Offset: 0x0001D02C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Print
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000C71 RID: 3185
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x0001EE50 File Offset: 0x0001D050
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ThuKho
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x17000C72 RID: 3186
		// (get) Token: 0x06001256 RID: 4694 RVA: 0x0001EE74 File Offset: 0x0001D074
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000C73 RID: 3187
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x0001EE98 File Offset: 0x0001D098
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06001258 RID: 4696 RVA: 0x0001EEBC File Offset: 0x0001D0BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x17000C75 RID: 3189
		// (get) Token: 0x06001259 RID: 4697 RVA: 0x0001EEE0 File Offset: 0x0001D0E0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}

		// Token: 0x17000C76 RID: 3190
		// (get) Token: 0x0600125A RID: 4698 RVA: 0x0001EF04 File Offset: 0x0001D104
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[13];
			}
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x0600125B RID: 4699 RVA: 0x0001EF28 File Offset: 0x0001D128
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[14];
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x0600125C RID: 4700 RVA: 0x0001EF4C File Offset: 0x0001D14C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[15];
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x0600125D RID: 4701 RVA: 0x0001EF70 File Offset: 0x0001D170
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[16];
			}
		}
	}
}
