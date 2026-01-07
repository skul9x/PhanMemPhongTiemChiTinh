using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000048 RID: 72
	public class thuoc_bienban_huythuoc : ReportClass
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00009544 File Offset: 0x00007744
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x0000955B File Offset: 0x0000775B
		public override string ResourceName
		{
			get
			{
				return "thuoc_bienban_huythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00009560 File Offset: 0x00007760
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x00009573 File Offset: 0x00007773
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

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00009578 File Offset: 0x00007778
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x0000958F File Offset: 0x0000778F
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_bienban_huythuoc.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00009594 File Offset: 0x00007794
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x000095B8 File Offset: 0x000077B8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x000095DC File Offset: 0x000077DC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00009600 File Offset: 0x00007800
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x00009624 File Offset: 0x00007824
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06000493 RID: 1171 RVA: 0x00009648 File Offset: 0x00007848
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000966C File Offset: 0x0000786C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06000495 RID: 1173 RVA: 0x00009690 File Offset: 0x00007890
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x000096B4 File Offset: 0x000078B4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x000096D8 File Offset: 0x000078D8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x000096FC File Offset: 0x000078FC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x06000499 RID: 1177 RVA: 0x00009720 File Offset: 0x00007920
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x00009744 File Offset: 0x00007944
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
