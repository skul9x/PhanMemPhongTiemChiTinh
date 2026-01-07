using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000056 RID: 86
	public class thuoc_thethuoc_chitiet : ReportClass
	{
		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x0600055D RID: 1373 RVA: 0x0000AA08 File Offset: 0x00008C08
		// (set) Token: 0x0600055E RID: 1374 RVA: 0x0000AA1F File Offset: 0x00008C1F
		public override string ResourceName
		{
			get
			{
				return "thuoc_thethuoc_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x0000AA24 File Offset: 0x00008C24
		// (set) Token: 0x06000560 RID: 1376 RVA: 0x0000AA37 File Offset: 0x00008C37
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06000561 RID: 1377 RVA: 0x0000AA3C File Offset: 0x00008C3C
		// (set) Token: 0x06000562 RID: 1378 RVA: 0x0000AA53 File Offset: 0x00008C53
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_thethuoc_chitiet.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06000563 RID: 1379 RVA: 0x0000AA58 File Offset: 0x00008C58
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06000564 RID: 1380 RVA: 0x0000AA7C File Offset: 0x00008C7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06000565 RID: 1381 RVA: 0x0000AAA0 File Offset: 0x00008CA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06000566 RID: 1382 RVA: 0x0000AAC4 File Offset: 0x00008CC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0000AAE8 File Offset: 0x00008CE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0000AB0C File Offset: 0x00008D0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0000AB30 File Offset: 0x00008D30
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0000AB54 File Offset: 0x00008D54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600056B RID: 1387 RVA: 0x0000AB78 File Offset: 0x00008D78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0000AB9C File Offset: 0x00008D9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x0600056D RID: 1389 RVA: 0x0000ABC0 File Offset: 0x00008DC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x0600056E RID: 1390 RVA: 0x0000ABE4 File Offset: 0x00008DE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Department_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x0000AC08 File Offset: 0x00008E08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06000570 RID: 1392 RVA: 0x0000AC2C File Offset: 0x00008E2C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Phone
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06000571 RID: 1393 RVA: 0x0000AC50 File Offset: 0x00008E50
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[9];
			}
		}
	}
}
