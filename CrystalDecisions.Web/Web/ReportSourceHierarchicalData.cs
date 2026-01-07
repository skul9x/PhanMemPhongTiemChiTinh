using System;
using System.Web.UI;
using CrystalDecisions.CrystalReports.Engine;

namespace CrystalDecisions.Web
{
	// Token: 0x02000059 RID: 89
	public class ReportSourceHierarchicalData : IHierarchyData
	{
		// Token: 0x06000589 RID: 1417 RVA: 0x0001F5A4 File Offset: 0x0001E5A4
		public ReportSourceHierarchicalData(ReportSourceHierarchicalView parentView, object item, CrystalReportSource rptSource)
		{
			this.m_ParentView = parentView;
			this.m_item = item;
			this.m_RptSourceControl = rptSource;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600058A RID: 1418 RVA: 0x0001F608 File Offset: 0x0001E608
		// (set) Token: 0x0600058B RID: 1419 RVA: 0x0001F620 File Offset: 0x0001E620
		public bool HasChildren
		{
			get
			{
				return this.m_hasChildren;
			}
			set
			{
				this.m_hasChildren = value;
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x0001F62C File Offset: 0x0001E62C
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x0001F644 File Offset: 0x0001E644
		public object Item
		{
			get
			{
				return this.m_item;
			}
			set
			{
				this.m_item = value;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x0001F650 File Offset: 0x0001E650
		// (set) Token: 0x0600058F RID: 1423 RVA: 0x0001F668 File Offset: 0x0001E668
		public string Path
		{
			get
			{
				return this.m_path;
			}
			set
			{
				this.m_path = value;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000590 RID: 1424 RVA: 0x0001F674 File Offset: 0x0001E674
		// (set) Token: 0x06000591 RID: 1425 RVA: 0x0001F68C File Offset: 0x0001E68C
		public string Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
			}
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x0001F698 File Offset: 0x0001E698
		public IHierarchicalEnumerable GetChildren()
		{
			IHierarchicalEnumerable result;
			if (!this.m_hasChildren)
			{
				result = null;
			}
			else
			{
				if (this.m_ChildView == null)
				{
					string toStringFormat = "";
					if (this.m_ParentView != null)
					{
						toStringFormat = this.m_ParentView.ToStringFormat;
					}
					try
					{
						this.m_ChildView = new ReportSourceHierarchicalView(this.m_ParentView, this.m_RptSourceControl, this.m_path, toStringFormat);
					}
					catch (InvalidGroupException)
					{
						return null;
					}
				}
				result = this.m_ChildView.Select();
			}
			return result;
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x0001F730 File Offset: 0x0001E730
		public IHierarchyData GetParent()
		{
			IHierarchyData result;
			if (this.m_ParentView != null && this.m_ParentView.Select() != null)
			{
				result = this.m_ParentView.Select().GetHierarchyData(null);
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0001F778 File Offset: 0x0001E778
		public override string ToString()
		{
			return this.m_item.ToString();
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x0001F798 File Offset: 0x0001E798
		private string getParentPath()
		{
			string result;
			if (this.m_path == null || this.m_path.Length == 0)
			{
				result = null;
			}
			else
			{
				int num = this.m_path.LastIndexOf('-');
				if (num < 0)
				{
					num = this.m_path.LastIndexOf('/');
					if (num < 0)
					{
						return "";
					}
				}
				result = this.m_path.Substring(0, num);
			}
			return result;
		}

		// Token: 0x040002D5 RID: 725
		internal const char GROUP_PATH_SEPARATOR_DASH = '-';

		// Token: 0x040002D6 RID: 726
		internal const char GROUP_PATH_SEPARATOR_SLASH = '/';

		// Token: 0x040002D7 RID: 727
		private ReportSourceHierarchicalView m_ParentView = null;

		// Token: 0x040002D8 RID: 728
		private ReportSourceHierarchicalView m_ChildView = null;

		// Token: 0x040002D9 RID: 729
		private bool m_hasChildren = false;

		// Token: 0x040002DA RID: 730
		private object m_item = null;

		// Token: 0x040002DB RID: 731
		private string m_path = string.Empty;

		// Token: 0x040002DC RID: 732
		private string m_type = string.Empty;

		// Token: 0x040002DD RID: 733
		private CrystalReportSource m_RptSourceControl = null;
	}
}
