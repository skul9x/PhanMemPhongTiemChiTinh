using System;
using System.Drawing;
using CrystalDecisions.Shared;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x0200018E RID: 398
	public class LineObjectInstance
	{
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x0600078B RID: 1931 RVA: 0x0001C4E0 File Offset: 0x0001B4E0
		// (set) Token: 0x0600078C RID: 1932 RVA: 0x0001C4F8 File Offset: 0x0001B4F8
		public TwipPoint TopLeft
		{
			get
			{
				return this.m_TopLeft;
			}
			set
			{
				this.m_TopLeft = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x0600078D RID: 1933 RVA: 0x0001C504 File Offset: 0x0001B504
		// (set) Token: 0x0600078E RID: 1934 RVA: 0x0001C51C File Offset: 0x0001B51C
		public TwipPoint BottomRight
		{
			get
			{
				return this.m_BottomRight;
			}
			set
			{
				this.m_BottomRight = value;
			}
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600078F RID: 1935 RVA: 0x0001C528 File Offset: 0x0001B528
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x0001C540 File Offset: 0x0001B540
		public Color LineColor
		{
			get
			{
				return this.m_LineColor;
			}
			set
			{
				this.m_LineColor = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000791 RID: 1937 RVA: 0x0001C54C File Offset: 0x0001B54C
		// (set) Token: 0x06000792 RID: 1938 RVA: 0x0001C564 File Offset: 0x0001B564
		public LineStyle LineStyle
		{
			get
			{
				return this.m_LineStyle;
			}
			set
			{
				this.m_LineStyle = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000793 RID: 1939 RVA: 0x0001C570 File Offset: 0x0001B570
		// (set) Token: 0x06000794 RID: 1940 RVA: 0x0001C588 File Offset: 0x0001B588
		public int LineWidth
		{
			get
			{
				return this.m_LineWidth;
			}
			set
			{
				this.m_LineWidth = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x06000795 RID: 1941 RVA: 0x0001C594 File Offset: 0x0001B594
		// (set) Token: 0x06000796 RID: 1942 RVA: 0x0001C5AC File Offset: 0x0001B5AC
		public string ObjectName
		{
			get
			{
				return this.m_ObjectName;
			}
			set
			{
				this.m_ObjectName = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x06000797 RID: 1943 RVA: 0x0001C5B8 File Offset: 0x0001B5B8
		// (set) Token: 0x06000798 RID: 1944 RVA: 0x0001C5D0 File Offset: 0x0001B5D0
		public string StyleSheetName
		{
			get
			{
				return this.m_StyleSheetName;
			}
			set
			{
				this.m_StyleSheetName = value;
			}
		}

		// Token: 0x04000FD6 RID: 4054
		protected TwipPoint m_TopLeft;

		// Token: 0x04000FD7 RID: 4055
		protected TwipPoint m_BottomRight;

		// Token: 0x04000FD8 RID: 4056
		protected Color m_LineColor = Color.Empty;

		// Token: 0x04000FD9 RID: 4057
		protected LineStyle m_LineStyle;

		// Token: 0x04000FDA RID: 4058
		protected int m_LineWidth = 0;

		// Token: 0x04000FDB RID: 4059
		protected string m_ObjectName = null;

		// Token: 0x04000FDC RID: 4060
		protected string m_StyleSheetName = null;
	}
}
