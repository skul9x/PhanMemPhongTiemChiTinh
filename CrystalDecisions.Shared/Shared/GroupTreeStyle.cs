using System;
using System.Collections;
using System.ComponentModel;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000176 RID: 374
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[ToolboxItem(false)]
	[CLSCompliant(true)]
	public class GroupTreeStyle : SimpleStyle
	{
		// Token: 0x06000651 RID: 1617 RVA: 0x00018C8D File Offset: 0x00017C8D
		public GroupTreeStyle()
		{
			this.CssClass = "crgrptr";
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x00018CC0 File Offset: 0x00017CC0
		// (set) Token: 0x06000653 RID: 1619 RVA: 0x00018CD8 File Offset: 0x00017CD8
		[DefaultValue("crgrptr")]
		public new virtual string CssClass
		{
			get
			{
				return base.CssClass;
			}
			set
			{
				if (value.Length == 0)
				{
					base.CssClass = "crgrptr";
				}
				else
				{
					base.CssClass = value;
				}
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000654 RID: 1620 RVA: 0x00018D0C File Offset: 0x00017D0C
		// (set) Token: 0x06000655 RID: 1621 RVA: 0x00018D24 File Offset: 0x00017D24
		[NotifyParentProperty(true)]
		[SharedSysDescription("IDS_SHOW_LINES")]
		[DefaultValue(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
		public bool ShowLines
		{
			get
			{
				return this.m_bShowLines;
			}
			set
			{
				this.m_bShowLines = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000656 RID: 1622 RVA: 0x00018D30 File Offset: 0x00017D30
		// (set) Token: 0x06000657 RID: 1623 RVA: 0x00018D48 File Offset: 0x00017D48
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public Hashtable ImageUrlTable
		{
			get
			{
				return this.m_groupTreeImageUrlTable;
			}
			set
			{
				this.m_groupTreeImageUrlTable = value;
			}
		}

		// Token: 0x04000EF4 RID: 3828
		public const string TREE_IMAGE_URL = "/CrystalReportWebFormViewer4/images/tree/";

		// Token: 0x04000EF5 RID: 3829
		public const string CR_GROUPTREE = "crgrptr";

		// Token: 0x04000EF6 RID: 3830
		public const string BEGINPLUS = "beginplus.gif";

		// Token: 0x04000EF7 RID: 3831
		public const string PLUS = "plus.gif";

		// Token: 0x04000EF8 RID: 3832
		public const string LASTPLUS = "lastplus.gif";

		// Token: 0x04000EF9 RID: 3833
		public const string SINGLEPLUS = "singleplus.gif";

		// Token: 0x04000EFA RID: 3834
		public const string BEGINMINUS = "beginminus.gif";

		// Token: 0x04000EFB RID: 3835
		public const string MINUS = "minus.gif";

		// Token: 0x04000EFC RID: 3836
		public const string LASTMINUS = "lastminus.gif";

		// Token: 0x04000EFD RID: 3837
		public const string SINGLEMINUS = "singleminus.gif";

		// Token: 0x04000EFE RID: 3838
		public const string BLANKDOTS = "blankdots.gif";

		// Token: 0x04000EFF RID: 3839
		public const string BEGINDOTS = "begindots.gif";

		// Token: 0x04000F00 RID: 3840
		public const string DOTS = "dots.gif";

		// Token: 0x04000F01 RID: 3841
		public const string LASTDOTS = "lastdots.gif";

		// Token: 0x04000F02 RID: 3842
		public const string MINUSBOX = "minusbox.gif";

		// Token: 0x04000F03 RID: 3843
		public const string PLUSBOX = "plusbox.gif";

		// Token: 0x04000F04 RID: 3844
		public const string MAGNIFY = "magnify.gif";

		// Token: 0x04000F05 RID: 3845
		public const string BLANK = "blank.gif";

		// Token: 0x04000F06 RID: 3846
		private SimpleStyle m_selectedNodeStyle = new SimpleStyle();

		// Token: 0x04000F07 RID: 3847
		private bool m_bShowLines = true;

		// Token: 0x04000F08 RID: 3848
		private Hashtable m_groupTreeImageUrlTable = null;
	}
}
