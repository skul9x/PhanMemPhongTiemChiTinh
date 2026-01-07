using System;
using CrystalDecisions.CrystalReports.ViewerObjectModel;
using CrystalDecisions.Shared;

namespace CrystalDecisions.Web
{
	// Token: 0x02000014 RID: 20
	public class ReportPartBookmarkNavigationEventArgs : ViewerEventArgs
	{
		// Token: 0x0600009A RID: 154 RVA: 0x000043A9 File Offset: 0x000033A9
		public ReportPartBookmarkNavigationEventArgs()
		{
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000043C2 File Offset: 0x000033C2
		public ReportPartBookmarkNavigationEventArgs(ReportPartBookmark bookmark)
		{
			this.m_ReportPartBookmark = bookmark;
		}

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x0600009C RID: 156 RVA: 0x000043E4 File Offset: 0x000033E4
		// (set) Token: 0x0600009D RID: 157 RVA: 0x000043FC File Offset: 0x000033FC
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

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x0600009E RID: 158 RVA: 0x00004408 File Offset: 0x00003408
		// (set) Token: 0x0600009F RID: 159 RVA: 0x00004420 File Offset: 0x00003420
		public ReportPartNavigationResult NavigationResult
		{
			get
			{
				return this.m_NavigationResult;
			}
			set
			{
				this.m_NavigationResult = value;
			}
		}

		// Token: 0x040000A1 RID: 161
		protected ReportPartBookmark m_ReportPartBookmark = null;

		// Token: 0x040000A2 RID: 162
		protected ReportPartNavigationResult m_NavigationResult = null;
	}
}
