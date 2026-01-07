using System;
using System.Drawing;

namespace CrystalDecisions.CrystalReports.ViewerObjectModel
{
	// Token: 0x020001A0 RID: 416
	public class BoxObjectInstance : LineObjectInstance
	{
		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x0001E3B4 File Offset: 0x0001D3B4
		// (set) Token: 0x06000837 RID: 2103 RVA: 0x0001E3CC File Offset: 0x0001D3CC
		public bool TopClosed
		{
			get
			{
				return this.m_TopClosed;
			}
			set
			{
				this.m_TopClosed = value;
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x0001E3D8 File Offset: 0x0001D3D8
		// (set) Token: 0x06000839 RID: 2105 RVA: 0x0001E3F0 File Offset: 0x0001D3F0
		public bool BottomClosed
		{
			get
			{
				return this.m_BottomClosed;
			}
			set
			{
				this.m_BottomClosed = value;
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x0001E3FC File Offset: 0x0001D3FC
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x0001E414 File Offset: 0x0001D414
		public Color FillColor
		{
			get
			{
				return this.m_FillColor;
			}
			set
			{
				this.m_FillColor = value;
			}
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x0600083C RID: 2108 RVA: 0x0001E420 File Offset: 0x0001D420
		// (set) Token: 0x0600083D RID: 2109 RVA: 0x0001E438 File Offset: 0x0001D438
		public int CornerEllipseWidth
		{
			get
			{
				return this.m_CornerEllipseWidth;
			}
			set
			{
				this.m_CornerEllipseWidth = value;
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x0600083E RID: 2110 RVA: 0x0001E444 File Offset: 0x0001D444
		// (set) Token: 0x0600083F RID: 2111 RVA: 0x0001E45C File Offset: 0x0001D45C
		public int CornerEllipseHeight
		{
			get
			{
				return this.m_CornerEllipseHeight;
			}
			set
			{
				this.m_CornerEllipseHeight = value;
			}
		}

		// Token: 0x170001EE RID: 494
		// (set) Token: 0x06000840 RID: 2112 RVA: 0x0001E466 File Offset: 0x0001D466
		internal bool HasDropShadow
		{
			set
			{
				this.m_HasDropShadow = value;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x0001E470 File Offset: 0x0001D470
		public int DropShadowWidth
		{
			get
			{
				int result;
				if (this.m_HasDropShadow)
				{
					result = 60;
				}
				else
				{
					result = 0;
				}
				return result;
			}
		}

		// Token: 0x0400101F RID: 4127
		protected const int m_ShadowWidth = 60;

		// Token: 0x04001020 RID: 4128
		protected bool m_TopClosed = false;

		// Token: 0x04001021 RID: 4129
		protected bool m_BottomClosed = false;

		// Token: 0x04001022 RID: 4130
		protected Color m_FillColor = Color.Empty;

		// Token: 0x04001023 RID: 4131
		protected int m_CornerEllipseWidth = 0;

		// Token: 0x04001024 RID: 4132
		protected int m_CornerEllipseHeight = 0;

		// Token: 0x04001025 RID: 4133
		protected bool m_HasDropShadow = false;
	}
}
