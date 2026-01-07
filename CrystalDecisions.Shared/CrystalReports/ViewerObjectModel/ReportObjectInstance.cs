using System;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x02000187 RID: 391
	public class ReportObjectInstance
	{
		// Token: 0x0600072E RID: 1838 RVA: 0x0001BAF4 File Offset: 0x0001AAF4
		public ReportObjectInstance()
		{
			this.m_Offset.X = 0;
			this.m_Offset.Y = 0;
			this.m_Size.Width = 0;
			this.m_Size.Height = 0;
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600072F RID: 1839 RVA: 0x0001BB9C File Offset: 0x0001AB9C
		public ReportObjectInstanceKind Kind
		{
			get
			{
				return this.m_Kind;
			}
		}

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0001BBB4 File Offset: 0x0001ABB4
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x0001BBCC File Offset: 0x0001ABCC
		public bool SplitAtTop
		{
			get
			{
				return this.m_SplitAtTop;
			}
			set
			{
				this.m_SplitAtTop = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x0001BBD8 File Offset: 0x0001ABD8
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x0001BC16 File Offset: 0x0001AC16
		public string ObjectName
		{
			get
			{
				string objectName;
				if (this.m_ObjectName == null && this.m_ReportObject != null)
				{
					objectName = this.m_ReportObject.ObjectName;
				}
				else
				{
					objectName = this.m_ObjectName;
				}
				return objectName;
			}
			set
			{
				this.m_ObjectName = value;
			}
		}

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x0001BC20 File Offset: 0x0001AC20
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x0001BC38 File Offset: 0x0001AC38
		public string DataContext
		{
			get
			{
				return this.m_DataContext;
			}
			set
			{
				this.m_DataContext = value;
			}
		}

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x0001BC44 File Offset: 0x0001AC44
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x0001BC5C File Offset: 0x0001AC5C
		public bool SplitAtBottom
		{
			get
			{
				return this.m_SplitAtBottom;
			}
			set
			{
				this.m_SplitAtBottom = value;
			}
		}

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x0001BC68 File Offset: 0x0001AC68
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x0001BC80 File Offset: 0x0001AC80
		public bool Visible
		{
			get
			{
				return this.m_Visible;
			}
			set
			{
				this.m_Visible = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x0001BC8C File Offset: 0x0001AC8C
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x0001BCA4 File Offset: 0x0001ACA4
		public bool Highlight
		{
			get
			{
				return this.m_Highlight;
			}
			set
			{
				this.m_Highlight = value;
			}
		}

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0001BCB0 File Offset: 0x0001ACB0
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x0001BCC8 File Offset: 0x0001ACC8
		public TwipPoint Offset
		{
			get
			{
				return this.m_Offset;
			}
			set
			{
				this.m_Offset = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0001BCD4 File Offset: 0x0001ACD4
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x0001BCEC File Offset: 0x0001ACEC
		public TwipSize Size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				this.m_Size = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x0001BCF8 File Offset: 0x0001ACF8
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x0001BD44 File Offset: 0x0001AD44
		public string ToolTip
		{
			get
			{
				string toolTip;
				if ((this.m_ToolTip == null || this.m_ToolTip.Length <= 0) && this.m_ReportObject != null)
				{
					toolTip = this.m_ReportObject.ToolTip;
				}
				else
				{
					toolTip = this.m_ToolTip;
				}
				return toolTip;
			}
			set
			{
				this.m_ToolTip = value;
			}
		}

		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x0001BD50 File Offset: 0x0001AD50
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x0001BD68 File Offset: 0x0001AD68
		public string HyperLink
		{
			get
			{
				return this.m_HyperLink;
			}
			set
			{
				this.m_HyperLink = value;
			}
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x0001BD74 File Offset: 0x0001AD74
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x0001BD8C File Offset: 0x0001AD8C
		public Adornment Adornment
		{
			get
			{
				return this.m_Adornment;
			}
			set
			{
				this.m_Adornment = value;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x0001BD98 File Offset: 0x0001AD98
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x0001BDB0 File Offset: 0x0001ADB0
		public ObjectFormat ObjectFormat
		{
			get
			{
				return this.m_ObjectFormat;
			}
			set
			{
				this.m_ObjectFormat = value;
			}
		}

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x0001BDBC File Offset: 0x0001ADBC
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x0001BDD4 File Offset: 0x0001ADD4
		internal virtual ReportObject ReportObject
		{
			get
			{
				return this.m_ReportObject;
			}
			set
			{
				this.m_ReportObject = value;
			}
		}

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x0001BDE0 File Offset: 0x0001ADE0
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x0001BDF8 File Offset: 0x0001ADF8
		public ReportPartBookmark ReportPartBookmark
		{
			get
			{
				return this.m_ReportPartBookmark;
			}
			set
			{
				this.m_ReportPartBookmark = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x0001BE04 File Offset: 0x0001AE04
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x0001BE1C File Offset: 0x0001AE1C
		public string GroupNamePath
		{
			get
			{
				return this.m_GroupNamePath;
			}
			set
			{
				if (value != null && value.Length == 0)
				{
					this.m_GroupNamePath = null;
				}
				else
				{
					this.m_GroupNamePath = value;
				}
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x0001BE50 File Offset: 0x0001AE50
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x0001BE68 File Offset: 0x0001AE68
		public bool HasObjectEnded
		{
			get
			{
				return this.m_HasObjectEnded;
			}
			set
			{
				this.m_HasObjectEnded = value;
			}
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x0001BE74 File Offset: 0x0001AE74
		public virtual bool canBeCopied()
		{
			return false;
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x0001BE88 File Offset: 0x0001AE88
		public virtual string getObjectText()
		{
			return null;
		}

		// Token: 0x06000752 RID: 1874 RVA: 0x0001BE9C File Offset: 0x0001AE9C
		public virtual string getObjectTitle()
		{
			return this.getObjectText();
		}

		// Token: 0x06000753 RID: 1875 RVA: 0x0001BEB4 File Offset: 0x0001AEB4
		public virtual bool canDrillDown()
		{
			return false;
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x0001BEC8 File Offset: 0x0001AEC8
		public virtual bool findString(string searchString, ref int nInstancesToIgnore)
		{
			return false;
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x0001BEDC File Offset: 0x0001AEDC
		public bool HasHyperLink()
		{
			return this.m_HyperLink != null && this.m_HyperLink.Length > 0;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x0001BF08 File Offset: 0x0001AF08
		public bool HasReportPartBookmark()
		{
			return this.m_ReportPartBookmark != null && this.m_ReportPartBookmark.BookmarkType == ReportPartBookmarkType.Bookmark && this.m_ReportPartBookmark.ObjectName != null && this.m_ReportPartBookmark.ObjectName.Length > 0;
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x0001BF54 File Offset: 0x0001AF54
		public bool HasReportPartDrillDown()
		{
			return this.m_ReportPartBookmark != null && this.m_ReportPartBookmark.BookmarkType == ReportPartBookmarkType.Drilldown && this.m_ReportPartBookmark.ObjectName != null && this.m_ReportPartBookmark.ObjectName.Length > 0;
		}

		// Token: 0x04000FAE RID: 4014
		protected bool m_SplitAtTop = false;

		// Token: 0x04000FAF RID: 4015
		protected bool m_SplitAtBottom = false;

		// Token: 0x04000FB0 RID: 4016
		protected bool m_Visible = true;

		// Token: 0x04000FB1 RID: 4017
		protected bool m_Highlight = false;

		// Token: 0x04000FB2 RID: 4018
		protected TwipPoint m_Offset;

		// Token: 0x04000FB3 RID: 4019
		protected TwipSize m_Size;

		// Token: 0x04000FB4 RID: 4020
		protected string m_ToolTip = null;

		// Token: 0x04000FB5 RID: 4021
		protected string m_HyperLink = null;

		// Token: 0x04000FB6 RID: 4022
		protected Adornment m_Adornment = null;

		// Token: 0x04000FB7 RID: 4023
		protected ObjectFormat m_ObjectFormat = null;

		// Token: 0x04000FB8 RID: 4024
		protected string m_ObjectName = null;

		// Token: 0x04000FB9 RID: 4025
		protected string m_DataContext = null;

		// Token: 0x04000FBA RID: 4026
		protected ReportObject m_ReportObject = null;

		// Token: 0x04000FBB RID: 4027
		protected ReportObjectInstanceKind m_Kind = (ReportObjectInstanceKind)0;

		// Token: 0x04000FBC RID: 4028
		protected ReportPartBookmark m_ReportPartBookmark = null;

		// Token: 0x04000FBD RID: 4029
		protected string m_GroupNamePath;

		// Token: 0x04000FBE RID: 4030
		protected bool m_HasObjectEnded = true;
	}
}
