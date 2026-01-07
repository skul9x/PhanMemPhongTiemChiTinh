using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000100 RID: 256
	public class thanhtoan_PhieuKCB : ReportClass
	{
		// Token: 0x17000A61 RID: 2657
		// (get) Token: 0x06000F52 RID: 3922 RVA: 0x0001A1EC File Offset: 0x000183EC
		// (set) Token: 0x06000F53 RID: 3923 RVA: 0x0001A203 File Offset: 0x00018403
		public override string ResourceName
		{
			get
			{
				return "thanhtoan_PhieuKCB.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A62 RID: 2658
		// (get) Token: 0x06000F54 RID: 3924 RVA: 0x0001A208 File Offset: 0x00018408
		// (set) Token: 0x06000F55 RID: 3925 RVA: 0x0001A21B File Offset: 0x0001841B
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

		// Token: 0x17000A63 RID: 2659
		// (get) Token: 0x06000F56 RID: 3926 RVA: 0x0001A220 File Offset: 0x00018420
		// (set) Token: 0x06000F57 RID: 3927 RVA: 0x0001A237 File Offset: 0x00018437
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thanhtoan_PhieuKCB.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000A64 RID: 2660
		// (get) Token: 0x06000F58 RID: 3928 RVA: 0x0001A23C File Offset: 0x0001843C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000A65 RID: 2661
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x0001A260 File Offset: 0x00018460
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000A66 RID: 2662
		// (get) Token: 0x06000F5A RID: 3930 RVA: 0x0001A284 File Offset: 0x00018484
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000A67 RID: 2663
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x0001A2A8 File Offset: 0x000184A8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000A68 RID: 2664
		// (get) Token: 0x06000F5C RID: 3932 RVA: 0x0001A2CC File Offset: 0x000184CC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000A69 RID: 2665
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x0001A2F0 File Offset: 0x000184F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x17000A6A RID: 2666
		// (get) Token: 0x06000F5E RID: 3934 RVA: 0x0001A314 File Offset: 0x00018514
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_CurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x17000A6B RID: 2667
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x0001A338 File Offset: 0x00018538
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x17000A6C RID: 2668
		// (get) Token: 0x06000F60 RID: 3936 RVA: 0x0001A35C File Offset: 0x0001855C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x17000A6D RID: 2669
		// (get) Token: 0x06000F61 RID: 3937 RVA: 0x0001A380 File Offset: 0x00018580
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Telephone
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000A6E RID: 2670
		// (get) Token: 0x06000F62 RID: 3938 RVA: 0x0001A3A4 File Offset: 0x000185A4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Address
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000A6F RID: 2671
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0001A3C8 File Offset: 0x000185C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_Staff_Name
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}
	}
}
