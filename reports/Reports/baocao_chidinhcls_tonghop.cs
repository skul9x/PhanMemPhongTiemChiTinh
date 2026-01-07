using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200001A RID: 26
	public class baocao_chidinhcls_tonghop : ReportClass
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00004990 File Offset: 0x00002B90
		// (set) Token: 0x06000198 RID: 408 RVA: 0x000049A7 File Offset: 0x00002BA7
		public override string ResourceName
		{
			get
			{
				return "baocao_chidinhcls_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000199 RID: 409 RVA: 0x000049AC File Offset: 0x00002BAC
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000049BF File Offset: 0x00002BBF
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

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600019B RID: 411 RVA: 0x000049C4 File Offset: 0x00002BC4
		// (set) Token: 0x0600019C RID: 412 RVA: 0x000049DB File Offset: 0x00002BDB
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.baocao_chidinhcls_tonghop.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600019D RID: 413 RVA: 0x000049E0 File Offset: 0x00002BE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600019E RID: 414 RVA: 0x00004A04 File Offset: 0x00002C04
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00004A28 File Offset: 0x00002C28
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00004A4C File Offset: 0x00002C4C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00004A70 File Offset: 0x00002C70
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00004A94 File Offset: 0x00002C94
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00004AB8 File Offset: 0x00002CB8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00004ADC File Offset: 0x00002CDC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060001A5 RID: 421 RVA: 0x00004B00 File Offset: 0x00002D00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00004B24 File Offset: 0x00002D24
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x060001A7 RID: 423 RVA: 0x00004B48 File Offset: 0x00002D48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x060001A8 RID: 424 RVA: 0x00004B6C File Offset: 0x00002D6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00004B90 File Offset: 0x00002D90
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TenKhoa
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00004BB4 File Offset: 0x00002DB4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TONGTIEN_CHU
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x1700012F RID: 303
		// (get) Token: 0x060001AB RID: 427 RVA: 0x00004BD8 File Offset: 0x00002DD8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_StaffName
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00004BFC File Offset: 0x00002DFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}
	}
}
