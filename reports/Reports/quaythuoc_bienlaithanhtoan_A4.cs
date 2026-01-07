using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000024 RID: 36
	public class quaythuoc_bienlaithanhtoan_A4 : ReportClass
	{
		// Token: 0x17000189 RID: 393
		// (get) Token: 0x06000234 RID: 564 RVA: 0x00005914 File Offset: 0x00003B14
		// (set) Token: 0x06000235 RID: 565 RVA: 0x0000592B File Offset: 0x00003B2B
		public override string ResourceName
		{
			get
			{
				return "quaythuoc_bienlaithanhtoan_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x06000236 RID: 566 RVA: 0x00005930 File Offset: 0x00003B30
		// (set) Token: 0x06000237 RID: 567 RVA: 0x00005943 File Offset: 0x00003B43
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

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x06000238 RID: 568 RVA: 0x00005948 File Offset: 0x00003B48
		// (set) Token: 0x06000239 RID: 569 RVA: 0x0000595F File Offset: 0x00003B5F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.quaythuoc_bienlaithanhtoan_A4.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700018C RID: 396
		// (get) Token: 0x0600023A RID: 570 RVA: 0x00005964 File Offset: 0x00003B64
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700018D RID: 397
		// (get) Token: 0x0600023B RID: 571 RVA: 0x00005988 File Offset: 0x00003B88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700018E RID: 398
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000059AC File Offset: 0x00003BAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700018F RID: 399
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000059D0 File Offset: 0x00003BD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x0600023E RID: 574 RVA: 0x000059F4 File Offset: 0x00003BF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x0600023F RID: 575 RVA: 0x00005A18 File Offset: 0x00003C18
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000240 RID: 576 RVA: 0x00005A3C File Offset: 0x00003C3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000241 RID: 577 RVA: 0x00005A60 File Offset: 0x00003C60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00005A84 File Offset: 0x00003C84
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000243 RID: 579 RVA: 0x00005AA8 File Offset: 0x00003CA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000244 RID: 580 RVA: 0x00005ACC File Offset: 0x00003CCC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000245 RID: 581 RVA: 0x00005AF0 File Offset: 0x00003CF0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00005B14 File Offset: 0x00003D14
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyCharacter
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00005B38 File Offset: 0x00003D38
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00005B5C File Offset: 0x00003D5C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000249 RID: 585 RVA: 0x00005B80 File Offset: 0x00003D80
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600024A RID: 586 RVA: 0x00005BA4 File Offset: 0x00003DA4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x0600024B RID: 587 RVA: 0x00005BC8 File Offset: 0x00003DC8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tienmiengiam_hdon
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600024C RID: 588 RVA: 0x00005BEC File Offset: 0x00003DEC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tongmiengiam_chitiet
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00005C10 File Offset: 0x00003E10
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tong_miengiam
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00005C34 File Offset: 0x00003E34
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tongtien_BN
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600024F RID: 591 RVA: 0x00005C58 File Offset: 0x00003E58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}
	}
}
