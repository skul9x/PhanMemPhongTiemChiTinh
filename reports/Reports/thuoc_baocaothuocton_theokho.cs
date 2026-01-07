using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000054 RID: 84
	public class thuoc_baocaothuocton_theokho : ReportClass
	{
		// Token: 0x1700039E RID: 926
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x0000A648 File Offset: 0x00008848
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x0000A65F File Offset: 0x0000885F
		public override string ResourceName
		{
			get
			{
				return "thuoc_baocaothuocton_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700039F RID: 927
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x0000A664 File Offset: 0x00008864
		// (set) Token: 0x0600053C RID: 1340 RVA: 0x0000A677 File Offset: 0x00008877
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

		// Token: 0x170003A0 RID: 928
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0000A67C File Offset: 0x0000887C
		// (set) Token: 0x0600053E RID: 1342 RVA: 0x0000A693 File Offset: 0x00008893
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_baocaothuocton_theokho.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003A1 RID: 929
		// (get) Token: 0x0600053F RID: 1343 RVA: 0x0000A698 File Offset: 0x00008898
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170003A2 RID: 930
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000A6BC File Offset: 0x000088BC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170003A3 RID: 931
		// (get) Token: 0x06000541 RID: 1345 RVA: 0x0000A6E0 File Offset: 0x000088E0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170003A4 RID: 932
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000A704 File Offset: 0x00008904
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170003A5 RID: 933
		// (get) Token: 0x06000543 RID: 1347 RVA: 0x0000A728 File Offset: 0x00008928
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170003A6 RID: 934
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000A74C File Offset: 0x0000894C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x170003A7 RID: 935
		// (get) Token: 0x06000545 RID: 1349 RVA: 0x0000A770 File Offset: 0x00008970
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x170003A8 RID: 936
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0000A794 File Offset: 0x00008994
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170003A9 RID: 937
		// (get) Token: 0x06000547 RID: 1351 RVA: 0x0000A7B8 File Offset: 0x000089B8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170003AA RID: 938
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000A7DC File Offset: 0x000089DC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170003AB RID: 939
		// (get) Token: 0x06000549 RID: 1353 RVA: 0x0000A800 File Offset: 0x00008A00
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170003AC RID: 940
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000A824 File Offset: 0x00008A24
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BangChu
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170003AD RID: 941
		// (get) Token: 0x0600054B RID: 1355 RVA: 0x0000A848 File Offset: 0x00008A48
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_LydoNopTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0000A86C File Offset: 0x00008A6C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportTitle
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0000A890 File Offset: 0x00008A90
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ReportCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x0600054E RID: 1358 RVA: 0x0000A8B4 File Offset: 0x00008AB4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DayOfWarning
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0000A8D8 File Offset: 0x00008AD8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06000550 RID: 1360 RVA: 0x0000A8FC File Offset: 0x00008AFC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[10];
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000A920 File Offset: 0x00008B20
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ngay_in
		{
			get
			{
				return this.DataDefinition.ParameterFields[11];
			}
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06000552 RID: 1362 RVA: 0x0000A944 File Offset: 0x00008B44
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[12];
			}
		}
	}
}
