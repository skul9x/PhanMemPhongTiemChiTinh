using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200009B RID: 155
	internal class JNSP
	{
		// Token: 0x0600125E RID: 4702 RVA: 0x00076730 File Offset: 0x00074930
		public JNSP()
		{
		}

		// Token: 0x0600125F RID: 4703 RVA: 0x0007673F File Offset: 0x0007493F
		internal JNSP(Graphics g, JNSN item, int width, int height)
		{
			this.a(g, item, width, height);
		}

		// Token: 0x06001260 RID: 4704 RVA: 0x00076759 File Offset: 0x00074959
		private void a(Graphics A_1, JNSN A_2, int A_3, int A_4)
		{
			this.a = A_2;
			this.a = new Rectangle(0, 0, A_3, A_4);
			this.b = new Bitmap(A_3, A_4, PixelFormat.Format48bppRgb);
			this.a = new Bitmap(A_3, A_4, PixelFormat.Format48bppRgb);
		}

		// Token: 0x06001261 RID: 4705 RVA: 0x00076798 File Offset: 0x00074998
		internal virtual void Move()
		{
			int x = Cursor.Position.X;
			int y = Cursor.Position.Y;
			Point point = new Point(x - this.b.X, y - this.b.Y);
			this.a = point;
		}

		// Token: 0x06001262 RID: 4706 RVA: 0x000767EC File Offset: 0x000749EC
		public virtual Graphics GetGraphics()
		{
			Graphics graphics = Graphics.FromImage(this.a);
			graphics.TextRenderingHint = TextRenderingHint.AntiAlias;
			return graphics;
		}

		// Token: 0x06001263 RID: 4707 RVA: 0x0007680D File Offset: 0x00074A0D
		public virtual void EraseHeader()
		{
		}

		// Token: 0x06001264 RID: 4708 RVA: 0x0007680F File Offset: 0x00074A0F
		public virtual void EraseArrows()
		{
		}

		// Token: 0x06001265 RID: 4709 RVA: 0x00076814 File Offset: 0x00074A14
		private void a(Graphics A_1, Rectangle A_2)
		{
			Pen pen = new Pen(Color.Red);
			for (int i = 0; i < 4; i++)
			{
				A_1.DrawLine(pen, 3, i, 6, i);
			}
			A_1.DrawLine(pen, 0, 4, 9, 4);
			A_1.DrawLine(pen, 1, 5, 8, 5);
			A_1.DrawLine(pen, 2, 6, 7, 6);
			A_1.DrawLine(pen, 3, 7, 6, 7);
			A_1.DrawLine(pen, 4, 8, 5, 8);
			for (int i = 1; i < 5; i++)
			{
				A_1.DrawLine(pen, 3, A_2.Height - i, 6, A_2.Height - i);
			}
			A_1.DrawLine(pen, 0, A_2.Height - 5, 9, A_2.Height - 5);
			A_1.DrawLine(pen, 1, A_2.Height - 6, 8, A_2.Height - 6);
			A_1.DrawLine(pen, 2, A_2.Height - 7, 7, A_2.Height - 7);
			A_1.DrawLine(pen, 3, A_2.Height - 8, 6, A_2.Height - 8);
			A_1.DrawLine(pen, 4, A_2.Height - 9, 5, A_2.Height - 9);
			pen.Dispose();
		}

		// Token: 0x06001266 RID: 4710 RVA: 0x00076934 File Offset: 0x00074B34
		public virtual void DrawArrows(Rectangle rect)
		{
		}

		// Token: 0x06001267 RID: 4711 RVA: 0x00076936 File Offset: 0x00074B36
		private Bitmap a(IntPtr A_1, int A_2, int A_3, int A_4, int A_5)
		{
			return null;
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0007693C File Offset: 0x00074B3C
		public virtual void Dispose()
		{
			if (this.a != null)
			{
				this.a.Dispose();
				this.a = null;
			}
			if (this.b != null)
			{
				this.b.Dispose();
				this.b = null;
			}
			if (this.c != null)
			{
				this.c.Dispose();
				this.c = null;
			}
		}

		// Token: 0x06001269 RID: 4713 RVA: 0x00076997 File Offset: 0x00074B97
		public bool a()
		{
			return this.a;
		}

		// Token: 0x0600126A RID: 4714 RVA: 0x0007699F File Offset: 0x00074B9F
		public void a(bool A_1)
		{
			if (A_1 != this.a)
			{
				this.a = A_1;
				if (this.a)
				{
					Cursor.Current = Cursors.Arrow;
					return;
				}
				this.EraseArrows();
				this.a = -1;
				Cursor.Current = Cursors.No;
			}
		}

		// Token: 0x0400065B RID: 1627
		internal int a = -1;

		// Token: 0x0400065C RID: 1628
		internal JNSM a;

		// Token: 0x0400065D RID: 1629
		internal JNSN a;

		// Token: 0x0400065E RID: 1630
		private Rectangle a;

		// Token: 0x0400065F RID: 1631
		private Bitmap a;

		// Token: 0x04000660 RID: 1632
		private Bitmap b;

		// Token: 0x04000661 RID: 1633
		private Point a;

		// Token: 0x04000662 RID: 1634
		private Bitmap c;

		// Token: 0x04000663 RID: 1635
		internal Point b;

		// Token: 0x04000664 RID: 1636
		private bool a;
	}
}
