using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000050 RID: 80
	public class thuoc_phieudutru : ReportClass
	{
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x0000A09C File Offset: 0x0000829C
		// (set) Token: 0x060004FF RID: 1279 RVA: 0x0000A0B3 File Offset: 0x000082B3
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieudutru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x0000A0B8 File Offset: 0x000082B8
		// (set) Token: 0x06000501 RID: 1281 RVA: 0x0000A0CB File Offset: 0x000082CB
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

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000502 RID: 1282 RVA: 0x0000A0D0 File Offset: 0x000082D0
		// (set) Token: 0x06000503 RID: 1283 RVA: 0x0000A0E7 File Offset: 0x000082E7
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieudutru.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000504 RID: 1284 RVA: 0x0000A0EC File Offset: 0x000082EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000505 RID: 1285 RVA: 0x0000A110 File Offset: 0x00008310
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000506 RID: 1286 RVA: 0x0000A134 File Offset: 0x00008334
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700037D RID: 893
		// (get) Token: 0x06000507 RID: 1287 RVA: 0x0000A158 File Offset: 0x00008358
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700037E RID: 894
		// (get) Token: 0x06000508 RID: 1288 RVA: 0x0000A17C File Offset: 0x0000837C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x0000A1A0 File Offset: 0x000083A0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x0000A1C4 File Offset: 0x000083C4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x0000A1E8 File Offset: 0x000083E8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x0000A20C File Offset: 0x0000840C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x0000A230 File Offset: 0x00008430
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x0000A254 File Offset: 0x00008454
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Tieude
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600050F RID: 1295 RVA: 0x0000A278 File Offset: 0x00008478
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000510 RID: 1296 RVA: 0x0000A29C File Offset: 0x0000849C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000511 RID: 1297 RVA: 0x0000A2C0 File Offset: 0x000084C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x0000A2E4 File Offset: 0x000084E4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}
	}
}
