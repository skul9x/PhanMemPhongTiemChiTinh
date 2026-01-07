using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000058 RID: 88
	public class thuoc_phieuxuatkho_mau1 : ReportClass
	{
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x0600057C RID: 1404 RVA: 0x0000AD14 File Offset: 0x00008F14
		// (set) Token: 0x0600057D RID: 1405 RVA: 0x0000AD2B File Offset: 0x00008F2B
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieuxuatkho_mau1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x0600057E RID: 1406 RVA: 0x0000AD30 File Offset: 0x00008F30
		// (set) Token: 0x0600057F RID: 1407 RVA: 0x0000AD43 File Offset: 0x00008F43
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

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000580 RID: 1408 RVA: 0x0000AD48 File Offset: 0x00008F48
		// (set) Token: 0x06000581 RID: 1409 RVA: 0x0000AD5F File Offset: 0x00008F5F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieuxuatkho_mau1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000582 RID: 1410 RVA: 0x0000AD64 File Offset: 0x00008F64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x0000AD88 File Offset: 0x00008F88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x06000584 RID: 1412 RVA: 0x0000ADAC File Offset: 0x00008FAC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x06000585 RID: 1413 RVA: 0x0000ADD0 File Offset: 0x00008FD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x06000586 RID: 1414 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x06000587 RID: 1415 RVA: 0x0000AE18 File Offset: 0x00009018
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x06000588 RID: 1416 RVA: 0x0000AE3C File Offset: 0x0000903C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000589 RID: 1417 RVA: 0x0000AE60 File Offset: 0x00009060
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x170003D8 RID: 984
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0000AE84 File Offset: 0x00009084
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x170003D9 RID: 985
		// (get) Token: 0x0600058B RID: 1419 RVA: 0x0000AEA8 File Offset: 0x000090A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0000AECC File Offset: 0x000090CC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x0600058D RID: 1421 RVA: 0x0000AEF0 File Offset: 0x000090F0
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
