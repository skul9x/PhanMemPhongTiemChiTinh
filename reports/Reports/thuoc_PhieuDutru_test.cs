using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000052 RID: 82
	public class thuoc_PhieuDutru_test : ReportClass
	{
		// Token: 0x1700038C RID: 908
		// (get) Token: 0x0600051D RID: 1309 RVA: 0x0000A3A8 File Offset: 0x000085A8
		// (set) Token: 0x0600051E RID: 1310 RVA: 0x0000A3BF File Offset: 0x000085BF
		public override string ResourceName
		{
			get
			{
				return "thuoc_PhieuDutru_test.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600051F RID: 1311 RVA: 0x0000A3C4 File Offset: 0x000085C4
		// (set) Token: 0x06000520 RID: 1312 RVA: 0x0000A3D7 File Offset: 0x000085D7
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

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000521 RID: 1313 RVA: 0x0000A3DC File Offset: 0x000085DC
		// (set) Token: 0x06000522 RID: 1314 RVA: 0x0000A3F3 File Offset: 0x000085F3
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_PhieuDutru_test.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000523 RID: 1315 RVA: 0x0000A3F8 File Offset: 0x000085F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000A41C File Offset: 0x0000861C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000525 RID: 1317 RVA: 0x0000A440 File Offset: 0x00008640
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000526 RID: 1318 RVA: 0x0000A464 File Offset: 0x00008664
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000527 RID: 1319 RVA: 0x0000A488 File Offset: 0x00008688
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000528 RID: 1320 RVA: 0x0000A4AC File Offset: 0x000086AC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000529 RID: 1321 RVA: 0x0000A4D0 File Offset: 0x000086D0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x0600052A RID: 1322 RVA: 0x0000A4F4 File Offset: 0x000086F4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x0600052B RID: 1323 RVA: 0x0000A518 File Offset: 0x00008718
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000398 RID: 920
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x0000A53C File Offset: 0x0000873C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000399 RID: 921
		// (get) Token: 0x0600052D RID: 1325 RVA: 0x0000A560 File Offset: 0x00008760
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700039A RID: 922
		// (get) Token: 0x0600052E RID: 1326 RVA: 0x0000A584 File Offset: 0x00008784
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
