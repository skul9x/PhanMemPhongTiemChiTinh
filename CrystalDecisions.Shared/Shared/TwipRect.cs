using System;
using System.Xml.Serialization;

namespace CrystalDecisions.Shared
{
	// Token: 0x02000145 RID: 325
	[CLSCompliant(true)]
	public struct TwipRect
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x000142D8 File Offset: 0x000132D8
		public TwipRect(int l, int t, int r, int b)
		{
			this.left = l;
			this.top = t;
			this.right = r;
			this.bottom = b;
		}

		// Token: 0x060004E7 RID: 1255 RVA: 0x000142F8 File Offset: 0x000132F8
		public TwipRect(TwipRect tr)
		{
			this.left = tr.left;
			this.top = tr.top;
			this.right = tr.right;
			this.bottom = tr.bottom;
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0001432F File Offset: 0x0001332F
		public TwipRect(TwipPoint topLeft, TwipPoint bottomRight)
		{
			this.left = topLeft.X;
			this.top = topLeft.Y;
			this.right = bottomRight.X;
			this.bottom = bottomRight.Y;
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x00014368 File Offset: 0x00013368
		public TwipRect(TwipPoint topLeft, TwipSize size)
		{
			this.left = topLeft.X;
			this.top = topLeft.Y;
			this.right = this.left + size.Width;
			this.bottom = this.top + size.Height;
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x000143B8 File Offset: 0x000133B8
		public TwipPoint getTopLeft()
		{
			return new TwipPoint(this.left, this.top);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x000143DC File Offset: 0x000133DC
		public TwipPoint getBottomLeft()
		{
			return new TwipPoint(this.left, this.bottom);
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00014400 File Offset: 0x00013400
		public TwipPoint getTopRight()
		{
			return new TwipPoint(this.right, this.top);
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x00014424 File Offset: 0x00013424
		public TwipPoint getBottomRight()
		{
			return new TwipPoint(this.right, this.bottom);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00014448 File Offset: 0x00013448
		public int getWidth()
		{
			return this.right - this.left;
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x00014468 File Offset: 0x00013468
		public int getHeight()
		{
			return this.bottom - this.top;
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x00014488 File Offset: 0x00013488
		public TwipSize getSize()
		{
			return new TwipSize(this.right - this.left, this.bottom - this.top);
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000144BC File Offset: 0x000134BC
		public bool containsPoint(TwipPoint pt)
		{
			return pt.X >= this.left && pt.X < this.right && pt.Y >= this.top && pt.Y < this.bottom;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x00014510 File Offset: 0x00013510
		public static TwipRect operator +(TwipRect rt, TwipSize sz)
		{
			return new TwipRect(rt.left + sz.Width, rt.top + sz.Height, rt.right + sz.Width, rt.bottom + sz.Height);
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00014564 File Offset: 0x00013564
		public static TwipRect operator -(TwipRect rt, TwipSize sz)
		{
			return new TwipRect(rt.left - sz.Width, rt.top - sz.Height, rt.right - sz.Width, rt.bottom - sz.Height);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000145B8 File Offset: 0x000135B8
		public static TwipRect operator -(TwipRect rt, TwipRect rt1)
		{
			return new TwipRect(rt.left + rt1.left, rt.top + rt1.top, rt.right - rt1.right, rt.bottom - rt1.bottom);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0001460C File Offset: 0x0001360C
		public void intersectRect(TwipRect other)
		{
			this.bottom = ((this.bottom < other.bottom) ? this.bottom : other.bottom);
			this.top = ((this.top > other.top) ? this.top : other.top);
			this.right = ((this.right < other.right) ? this.right : other.right);
			this.left = ((this.left > other.left) ? this.left : other.left);
			if (this.bottom < this.top)
			{
				this.bottom = this.top;
			}
			if (this.right < this.left)
			{
				this.right = this.left;
			}
		}

		// Token: 0x04000E45 RID: 3653
		[XmlAttribute]
		public int left;

		// Token: 0x04000E46 RID: 3654
		[XmlAttribute]
		public int top;

		// Token: 0x04000E47 RID: 3655
		[XmlAttribute]
		public int right;

		// Token: 0x04000E48 RID: 3656
		[XmlAttribute]
		public int bottom;
	}
}
