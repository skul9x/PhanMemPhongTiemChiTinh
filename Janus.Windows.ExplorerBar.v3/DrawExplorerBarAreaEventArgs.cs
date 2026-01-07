using System;
using System.Drawing;

namespace Janus.Windows.ExplorerBar
{
	// Token: 0x02000031 RID: 49
	public class DrawExplorerBarAreaEventArgs : EventArgs
	{
		// Token: 0x0600049F RID: 1183 RVA: 0x0001C160 File Offset: 0x0001A360
		internal DrawExplorerBarAreaEventArgs(Graphics g, ExplorerBar explorer, ExplorerBarArea area, Rectangle rect, object itemDrawn)
		{
			this.a = g;
			this.a = area;
			this.a = rect;
			this.a = itemDrawn;
			this.a = explorer;
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x0001C1B9 File Offset: 0x0001A3B9
		public Graphics Graphics
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0001C1C1 File Offset: 0x0001A3C1
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0001C1C9 File Offset: 0x0001A3C9
		public ExplorerBarGroup Group
		{
			get
			{
				if (this.a == ExplorerBarArea.Background)
				{
					return null;
				}
				if (this.a == ExplorerBarArea.Items)
				{
					return this.Item.Group;
				}
				return this.a as ExplorerBarGroup;
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x060004A3 RID: 1187 RVA: 0x0001C1F6 File Offset: 0x0001A3F6
		public ExplorerBarItem Item
		{
			get
			{
				if (this.a == ExplorerBarArea.Items)
				{
					return this.a as ExplorerBarItem;
				}
				return null;
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001C20E File Offset: 0x0001A40E
		public void PaintBackground()
		{
			this.a.a(this.a, (ExplorerArea)this.a, this.a);
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x060004A5 RID: 1189 RVA: 0x0001C22D File Offset: 0x0001A42D
		public Brush BackBrush
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.b((ExplorerArea)this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0001C25C File Offset: 0x0001A45C
		public Brush ForeBrush
		{
			get
			{
				if (this.a == ExplorerBarArea.Background || this.a == ExplorerBarArea.Items)
				{
					return null;
				}
				if (this.b == null)
				{
					this.b = this.a.d((ExplorerArea)this.a, this.a);
				}
				return this.b;
			}
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x0001C2A8 File Offset: 0x0001A4A8
		public Color BackColor
		{
			get
			{
				if (this.a != Color.Empty)
				{
					this.a = this.a.c((ExplorerArea)this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x0001C2DF File Offset: 0x0001A4DF
		public Color ForeColor
		{
			get
			{
				if (this.b != Color.Empty)
				{
					this.b = this.a.e((ExplorerArea)this.a, this.a);
				}
				return this.b;
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004A9 RID: 1193 RVA: 0x0001C316 File Offset: 0x0001A516
		public ExplorerBarArea ExplorerBarArea
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004AA RID: 1194 RVA: 0x0001C31E File Offset: 0x0001A51E
		// (set) Token: 0x060004AB RID: 1195 RVA: 0x0001C326 File Offset: 0x0001A526
		public bool Handled
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x0400023A RID: 570
		private ExplorerBar a;

		// Token: 0x0400023B RID: 571
		private object a;

		// Token: 0x0400023C RID: 572
		private Graphics a;

		// Token: 0x0400023D RID: 573
		private Rectangle a = Rectangle.Empty;

		// Token: 0x0400023E RID: 574
		private Brush a;

		// Token: 0x0400023F RID: 575
		private Brush b;

		// Token: 0x04000240 RID: 576
		private Color a = Color.Empty;

		// Token: 0x04000241 RID: 577
		private Color b = Color.Empty;

		// Token: 0x04000242 RID: 578
		private ExplorerBarArea a;

		// Token: 0x04000243 RID: 579
		private bool a;
	}
}
