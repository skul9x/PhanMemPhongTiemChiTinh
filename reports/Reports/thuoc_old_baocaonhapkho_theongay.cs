using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000114 RID: 276
	public class thuoc_old_baocaonhapkho_theongay : ReportClass
	{
		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x0600107E RID: 4222 RVA: 0x0001BEFC File Offset: 0x0001A0FC
		// (set) Token: 0x0600107F RID: 4223 RVA: 0x0001BF13 File Offset: 0x0001A113
		public override string ResourceName
		{
			get
			{
				return "thuoc_old_baocaonhapkho_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x06001080 RID: 4224 RVA: 0x0001BF18 File Offset: 0x0001A118
		// (set) Token: 0x06001081 RID: 4225 RVA: 0x0001BF2B File Offset: 0x0001A12B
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

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x06001082 RID: 4226 RVA: 0x0001BF30 File Offset: 0x0001A130
		// (set) Token: 0x06001083 RID: 4227 RVA: 0x0001BF47 File Offset: 0x0001A147
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_old_baocaonhapkho_theongay.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000B2C RID: 2860
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x0001BF4C File Offset: 0x0001A14C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000B2D RID: 2861
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x0001BF70 File Offset: 0x0001A170
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000B2E RID: 2862
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x0001BF94 File Offset: 0x0001A194
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000B2F RID: 2863
		// (get) Token: 0x06001087 RID: 4231 RVA: 0x0001BFB8 File Offset: 0x0001A1B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000B30 RID: 2864
		// (get) Token: 0x06001088 RID: 4232 RVA: 0x0001BFDC File Offset: 0x0001A1DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06001089 RID: 4233 RVA: 0x0001C000 File Offset: 0x0001A200
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x0600108A RID: 4234 RVA: 0x0001C024 File Offset: 0x0001A224
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x0600108B RID: 4235 RVA: 0x0001C048 File Offset: 0x0001A248
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x0600108C RID: 4236 RVA: 0x0001C06C File Offset: 0x0001A26C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000B35 RID: 2869
		// (get) Token: 0x0600108D RID: 4237 RVA: 0x0001C090 File Offset: 0x0001A290
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000B36 RID: 2870
		// (get) Token: 0x0600108E RID: 4238 RVA: 0x0001C0B4 File Offset: 0x0001A2B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000B37 RID: 2871
		// (get) Token: 0x0600108F RID: 4239 RVA: 0x0001C0D8 File Offset: 0x0001A2D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000B38 RID: 2872
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x0001C0FC File Offset: 0x0001A2FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000B39 RID: 2873
		// (get) Token: 0x06001091 RID: 4241 RVA: 0x0001C120 File Offset: 0x0001A320
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000B3A RID: 2874
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x0001C144 File Offset: 0x0001A344
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
