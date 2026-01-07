using System;
using System.Drawing;

namespace Janus.Windows.ButtonBar
{
	// Token: 0x0200005C RID: 92
	public class DrawButtonBarAreaEventArgs : EventArgs
	{
		// Token: 0x060004E7 RID: 1255 RVA: 0x00023374 File Offset: 0x00021574
		internal DrawButtonBarAreaEventArgs(Graphics g, ButtonBar buttonBar, ButtonBarArea area, Rectangle rect, object itemDrawn)
		{
			this.a = g;
			this.a = area;
			this.a = rect;
			this.a = itemDrawn;
			this.a = buttonBar;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060004E8 RID: 1256 RVA: 0x000233CD File Offset: 0x000215CD
		public Graphics Graphics
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x000233D5 File Offset: 0x000215D5
		public Rectangle Bounds
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x000233DD File Offset: 0x000215DD
		public ButtonBarGroup Group
		{
			get
			{
				if (this.a != ButtonBarArea.Background)
				{
					if (this.a != ButtonBarArea.Item)
					{
						return this.a as ButtonBarGroup;
					}
					if (this.Item != null)
					{
						return this.Item.Group;
					}
				}
				return null;
			}
		}

		// Token: 0x170000D7 RID: 215
		// (get) Token: 0x060004EB RID: 1259 RVA: 0x00023411 File Offset: 0x00021611
		public ButtonBarItem Item
		{
			get
			{
				if (this.a == ButtonBarArea.Item)
				{
					return this.a as ButtonBarItem;
				}
				return null;
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x00023429 File Offset: 0x00021629
		public void PaintBackground()
		{
			this.a.a(this.a, this.a, this.a);
		}

		// Token: 0x170000D8 RID: 216
		// (get) Token: 0x060004ED RID: 1261 RVA: 0x00023448 File Offset: 0x00021648
		public Brush BackBrush
		{
			get
			{
				if (this.a == null)
				{
					this.a = this.a.b(this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x170000D9 RID: 217
		// (get) Token: 0x060004EE RID: 1262 RVA: 0x00023475 File Offset: 0x00021675
		public Brush ForeBrush
		{
			get
			{
				if (this.a == ButtonBarArea.Background || this.a == ButtonBarArea.GroupBackground)
				{
					return null;
				}
				if (this.b == null)
				{
					this.b = this.a.d(this.a, this.a);
				}
				return this.b;
			}
		}

		// Token: 0x170000DA RID: 218
		// (get) Token: 0x060004EF RID: 1263 RVA: 0x000234B5 File Offset: 0x000216B5
		public Color BackColor
		{
			get
			{
				if (this.a != Color.Empty)
				{
					this.a = this.a.c(this.a, this.a);
				}
				return this.a;
			}
		}

		// Token: 0x170000DB RID: 219
		// (get) Token: 0x060004F0 RID: 1264 RVA: 0x000234EC File Offset: 0x000216EC
		public Color ForeColor
		{
			get
			{
				if (this.b != Color.Empty)
				{
					this.b = this.a.e(this.a, this.a);
				}
				return this.b;
			}
		}

		// Token: 0x170000DC RID: 220
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00023523 File Offset: 0x00021723
		public ButtonBarArea ButtonBarArea
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000DD RID: 221
		// (get) Token: 0x060004F2 RID: 1266 RVA: 0x0002352B File Offset: 0x0002172B
		// (set) Token: 0x060004F3 RID: 1267 RVA: 0x00023533 File Offset: 0x00021733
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

		// Token: 0x040002DB RID: 731
		private ButtonBar a;

		// Token: 0x040002DC RID: 732
		private object a;

		// Token: 0x040002DD RID: 733
		private Graphics a;

		// Token: 0x040002DE RID: 734
		private Rectangle a = Rectangle.Empty;

		// Token: 0x040002DF RID: 735
		private Brush a;

		// Token: 0x040002E0 RID: 736
		private Brush b;

		// Token: 0x040002E1 RID: 737
		private Color a = Color.Empty;

		// Token: 0x040002E2 RID: 738
		private Color b = Color.Empty;

		// Token: 0x040002E3 RID: 739
		private ButtonBarArea a;

		// Token: 0x040002E4 RID: 740
		private bool a;
	}
}
