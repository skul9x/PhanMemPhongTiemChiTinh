using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x0200004A RID: 74
	public class thuoc_bienban_thanhly : ReportClass
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x00009808 File Offset: 0x00007A08
		// (set) Token: 0x060004A6 RID: 1190 RVA: 0x0000981F File Offset: 0x00007A1F
		public override string ResourceName
		{
			get
			{
				return "thuoc_bienban_thanhly.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x00009824 File Offset: 0x00007A24
		// (set) Token: 0x060004A8 RID: 1192 RVA: 0x00009837 File Offset: 0x00007A37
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

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0000983C File Offset: 0x00007A3C
		// (set) Token: 0x060004AA RID: 1194 RVA: 0x00009853 File Offset: 0x00007A53
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_bienban_thanhly.rpt";
			}
			set
			{
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x00009858 File Offset: 0x00007A58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060004AC RID: 1196 RVA: 0x0000987C File Offset: 0x00007A7C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x000098A0 File Offset: 0x00007AA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060004AE RID: 1198 RVA: 0x000098C4 File Offset: 0x00007AC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x000098E8 File Offset: 0x00007AE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060004B0 RID: 1200 RVA: 0x0000990C File Offset: 0x00007B0C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00009930 File Offset: 0x00007B30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x00009954 File Offset: 0x00007B54
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x00009978 File Offset: 0x00007B78
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000999C File Offset: 0x00007B9C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BottomCondition
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000099C0 File Offset: 0x00007BC0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_FromDateToDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000099E4 File Offset: 0x00007BE4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x060004B7 RID: 1207 RVA: 0x00009A08 File Offset: 0x00007C08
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
