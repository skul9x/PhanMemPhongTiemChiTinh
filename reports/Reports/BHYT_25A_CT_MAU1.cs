using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200007E RID: 126
	public class BHYT_25A_CT_MAU1 : ReportClass
	{
		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x060007D0 RID: 2000 RVA: 0x0000E8F4 File Offset: 0x0000CAF4
		// (set) Token: 0x060007D1 RID: 2001 RVA: 0x0000E90B File Offset: 0x0000CB0B
		public override string ResourceName
		{
			get
			{
				return "BHYT_25A_CT_MAU1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x060007D2 RID: 2002 RVA: 0x0000E910 File Offset: 0x0000CB10
		// (set) Token: 0x060007D3 RID: 2003 RVA: 0x0000E923 File Offset: 0x0000CB23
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

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x060007D4 RID: 2004 RVA: 0x0000E928 File Offset: 0x0000CB28
		// (set) Token: 0x060007D5 RID: 2005 RVA: 0x0000E93F File Offset: 0x0000CB3F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.BHYT_25A_CT_MAU1.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700056C RID: 1388
		// (get) Token: 0x060007D6 RID: 2006 RVA: 0x0000E944 File Offset: 0x0000CB44
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700056D RID: 1389
		// (get) Token: 0x060007D7 RID: 2007 RVA: 0x0000E968 File Offset: 0x0000CB68
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700056E RID: 1390
		// (get) Token: 0x060007D8 RID: 2008 RVA: 0x0000E98C File Offset: 0x0000CB8C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700056F RID: 1391
		// (get) Token: 0x060007D9 RID: 2009 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection2
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000570 RID: 1392
		// (get) Token: 0x060007DA RID: 2010 RVA: 0x0000E9D4 File Offset: 0x0000CBD4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x060007DB RID: 2011 RVA: 0x0000E9F8 File Offset: 0x0000CBF8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection2
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x060007DC RID: 2012 RVA: 0x0000EA1C File Offset: 0x0000CC1C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x060007DD RID: 2013 RVA: 0x0000EA40 File Offset: 0x0000CC40
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[7];
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x060007DE RID: 2014 RVA: 0x0000EA64 File Offset: 0x0000CC64
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[8];
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x060007DF RID: 2015 RVA: 0x0000EA88 File Offset: 0x0000CC88
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_TITLE
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x060007E0 RID: 2016 RVA: 0x0000EAAC File Offset: 0x0000CCAC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060007E1 RID: 2017 RVA: 0x0000EAD0 File Offset: 0x0000CCD0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060007E2 RID: 2018 RVA: 0x0000EAF4 File Offset: 0x0000CCF4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060007E3 RID: 2019 RVA: 0x0000EB18 File Offset: 0x0000CD18
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060007E4 RID: 2020 RVA: 0x0000EB3C File Offset: 0x0000CD3C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_TongTien
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060007E5 RID: 2021 RVA: 0x0000EB60 File Offset: 0x0000CD60
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_NTN
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060007E6 RID: 2022 RVA: 0x0000EB84 File Offset: 0x0000CD84
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060007E7 RID: 2023 RVA: 0x0000EBA8 File Offset: 0x0000CDA8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
