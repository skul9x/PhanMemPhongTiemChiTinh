using System;
using System.ComponentModel;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;

namespace reports.Reports
{
	// Token: 0x02000066 RID: 102
	public class thuoc_phieu_xuatkho_1lien : ReportClass
	{
		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0000C70C File Offset: 0x0000A90C
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x0000C723 File Offset: 0x0000A923
		public override string ResourceName
		{
			get
			{
				return "thuoc_phieu_xuatkho_1lien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0000C728 File Offset: 0x0000A928
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x0000C73B File Offset: 0x0000A93B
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

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600067A RID: 1658 RVA: 0x0000C740 File Offset: 0x0000A940
		// (set) Token: 0x0600067B RID: 1659 RVA: 0x0000C757 File Offset: 0x0000A957
		public override string FullResourceName
		{
			get
			{
				return "reports.Reports.thuoc_phieu_xuatkho_1lien.rpt";
			}
			set
			{
			}
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600067C RID: 1660 RVA: 0x0000C75C File Offset: 0x0000A95C
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section1
		{
			get
			{
				return this.ReportDefinition.Sections[0];
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x0600067D RID: 1661 RVA: 0x0000C780 File Offset: 0x0000A980
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section2
		{
			get
			{
				return this.ReportDefinition.Sections[1];
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x0600067E RID: 1662 RVA: 0x0000C7A4 File Offset: 0x0000A9A4
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupHeaderSection1
		{
			get
			{
				return this.ReportDefinition.Sections[2];
			}
		}

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0000C7C8 File Offset: 0x0000A9C8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public Section Section3
		{
			get
			{
				return this.ReportDefinition.Sections[3];
			}
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0000C7EC File Offset: 0x0000A9EC
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section GroupFooterSection1
		{
			get
			{
				return this.ReportDefinition.Sections[4];
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0000C810 File Offset: 0x0000AA10
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section4
		{
			get
			{
				return this.ReportDefinition.Sections[5];
			}
		}

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000682 RID: 1666 RVA: 0x0000C834 File Offset: 0x0000AA34
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public Section Section5
		{
			get
			{
				return this.ReportDefinition.Sections[6];
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000683 RID: 1667 RVA: 0x0000C858 File Offset: 0x0000AA58
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_BranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[0];
			}
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000684 RID: 1668 RVA: 0x0000C87C File Offset: 0x0000AA7C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_ParentBranchName
		{
			get
			{
				return this.DataDefinition.ParameterFields[1];
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000685 RID: 1669 RVA: 0x0000C8A0 File Offset: 0x0000AAA0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sCurrentDate
		{
			get
			{
				return this.DataDefinition.ParameterFields[2];
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000686 RID: 1670 RVA: 0x0000C8C4 File Offset: 0x0000AAC4
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_sTitleReport
		{
			get
			{
				return this.DataDefinition.ParameterFields[3];
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000687 RID: 1671 RVA: 0x0000C8E8 File Offset: 0x0000AAE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_DVI_XUAT
		{
			get
			{
				return this.DataDefinition.ParameterFields[4];
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000688 RID: 1672 RVA: 0x0000C90C File Offset: 0x0000AB0C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_DVI_NHAN
		{
			get
			{
				return this.DataDefinition.ParameterFields[5];
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000689 RID: 1673 RVA: 0x0000C930 File Offset: 0x0000AB30
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_SO_PHIEU
		{
			get
			{
				return this.DataDefinition.ParameterFields[6];
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x0600068A RID: 1674 RVA: 0x0000C954 File Offset: 0x0000AB54
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IParameterField Parameter_txtTrinhky
		{
			get
			{
				return this.DataDefinition.ParameterFields[7];
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x0600068B RID: 1675 RVA: 0x0000C978 File Offset: 0x0000AB78
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Browsable(false)]
		public IParameterField Parameter_sMoneyLetter
		{
			get
			{
				return this.DataDefinition.ParameterFields[8];
			}
		}
	}
}
