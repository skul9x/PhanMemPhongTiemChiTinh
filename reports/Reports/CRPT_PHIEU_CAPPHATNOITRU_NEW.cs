using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000090 RID: 144
	public class CRPT_PHIEU_CAPPHATNOITRU_NEW : ReportClass
	{
		// Token: 0x17000647 RID: 1607
		// (get) Token: 0x06000908 RID: 2312 RVA: 0x00010904 File Offset: 0x0000EB04
		// (set) Token: 0x06000909 RID: 2313 RVA: 0x0001091B File Offset: 0x0000EB1B
		public override string ResourceName
		{
			get
			{
				return "CRPT_PHIEU_CAPPHATNOITRU_NEW.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000648 RID: 1608
		// (get) Token: 0x0600090A RID: 2314 RVA: 0x00010920 File Offset: 0x0000EB20
		// (set) Token: 0x0600090B RID: 2315 RVA: 0x00010933 File Offset: 0x0000EB33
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

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x0600090C RID: 2316 RVA: 0x00010938 File Offset: 0x0000EB38
		// (set) Token: 0x0600090D RID: 2317 RVA: 0x0001094F File Offset: 0x0000EB4F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.CRPT_PHIEU_CAPPHATNOITRU_NEW.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x0600090E RID: 2318 RVA: 0x00010954 File Offset: 0x0000EB54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x0600090F RID: 2319 RVA: 0x00010978 File Offset: 0x0000EB78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06000910 RID: 2320 RVA: 0x0001099C File Offset: 0x0000EB9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06000911 RID: 2321 RVA: 0x000109C0 File Offset: 0x0000EBC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06000912 RID: 2322 RVA: 0x000109E4 File Offset: 0x0000EBE4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x00010A08 File Offset: 0x0000EC08
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06000914 RID: 2324 RVA: 0x00010A2C File Offset: 0x0000EC2C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00010A50 File Offset: 0x0000EC50
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00010A74 File Offset: 0x0000EC74
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_Tieude
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06000917 RID: 2327 RVA: 0x00010A98 File Offset: 0x0000EC98
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000654 RID: 1620
		// (get) Token: 0x06000918 RID: 2328 RVA: 0x00010ABC File Offset: 0x0000ECBC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000655 RID: 1621
		// (get) Token: 0x06000919 RID: 2329 RVA: 0x00010AE0 File Offset: 0x0000ECE0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
