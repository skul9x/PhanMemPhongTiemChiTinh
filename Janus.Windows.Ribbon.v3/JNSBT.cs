using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x020000A5 RID: 165
	internal class JNSBT : JNSK, JNSAF, JNSJ
	{
		// Token: 0x06000DE3 RID: 3555 RVA: 0x0005D654 File Offset: 0x0005B854
		public JNSBT(Gallery gallery, JNSAG owner, JNSD itemOwner, int maxColumns) : base(gallery, owner, itemOwner)
		{
			this.a = gallery;
			this.d = 0;
			if (maxColumns > 0)
			{
				this.a = maxColumns;
			}
			else
			{
				int num = 0;
				foreach (object obj in gallery.GalleryItems)
				{
					GalleryItem galleryItem = (GalleryItem)obj;
					if (galleryItem.Visible)
					{
						num++;
					}
				}
				this.a = num;
			}
			this.a = gallery.Ribbon;
			this.b = (gallery.Text.IndexOf(global::a.a("ᒉ")) <= 0);
		}

		// Token: 0x1700025F RID: 607
		// (get) Token: 0x06000DE4 RID: 3556 RVA: 0x0005D710 File Offset: 0x0005B910
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Gallery;
			}
		}

		// Token: 0x17000260 RID: 608
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0005D714 File Offset: 0x0005B914
		// (set) Token: 0x06000DE6 RID: 3558 RVA: 0x0005D71C File Offset: 0x0005B91C
		public virtual int Columns
		{
			get
			{
				return this.a;
			}
			set
			{
				if (this.a != value)
				{
					this.a = value;
				}
			}
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0005D72E File Offset: 0x0005B92E
		internal new bool a()
		{
			return (this.a.MinGalleryColumns > 0 || (this.a != null && this.a.Count != 0)) && this.a < this.a.b();
		}

		// Token: 0x17000261 RID: 609
		// (get) Token: 0x06000DE8 RID: 3560 RVA: 0x0005D76B File Offset: 0x0005B96B
		// (set) Token: 0x06000DE9 RID: 3561 RVA: 0x0005D773 File Offset: 0x0005B973
		public override bool Hot
		{
			get
			{
				return base.Hot;
			}
			set
			{
				if (base.Hot != value)
				{
					if (!value)
					{
						this.a(null);
						this.a(null);
					}
					base.Hot = value;
				}
			}
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0005D796 File Offset: 0x0005B996
		internal new JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0005D7A0 File Offset: 0x0005B9A0
		internal new void a(JNSD A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.b();
					this.a.Hot = false;
					if (this.a.a() is JNSP)
					{
						((JNSP)this.a.a()).InvokeMouseLeave();
					}
				}
				if (A_1 != null && A_1.a() is JNSP)
				{
					((JNSP)A_1.a()).InvokeMouseEnter();
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				if (base.a().Ribbon != null)
				{
					base.a().Ribbon.d(this.a);
				}
			}
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0005D85D File Offset: 0x0005BA5D
		public new JNSAX a()
		{
			return this.b;
		}

		// Token: 0x06000DED RID: 3565 RVA: 0x0005D868 File Offset: 0x0005BA68
		public new void a(JNSAX A_1)
		{
			if (this.b != A_1)
			{
				if (this.b != null)
				{
					this.b.Hot = false;
				}
				this.b = A_1;
				if (this.b != null)
				{
					this.b.Hot = true;
					if (base.a().FocusItem != this)
					{
						base.a().FocusItem = null;
					}
				}
			}
		}

		// Token: 0x06000DEE RID: 3566 RVA: 0x0005D8C7 File Offset: 0x0005BAC7
		public new JNSAX b()
		{
			return this.a;
		}

		// Token: 0x06000DEF RID: 3567 RVA: 0x0005D8CF File Offset: 0x0005BACF
		public new void b(JNSAX A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.d();
					this.a.Pushed = false;
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.c(this.a);
				}
			}
		}

		// Token: 0x17000262 RID: 610
		// (get) Token: 0x06000DF0 RID: 3568 RVA: 0x0005D90F File Offset: 0x0005BB0F
		// (set) Token: 0x06000DF1 RID: 3569 RVA: 0x0005D917 File Offset: 0x0005BB17
		public override bool Active
		{
			get
			{
				return base.Active;
			}
			set
			{
				base.Active = value;
				if (this.e != null)
				{
					if (value)
					{
						this.e.Hot = true;
						return;
					}
					this.e.Hot = false;
				}
			}
		}

		// Token: 0x06000DF2 RID: 3570 RVA: 0x0005D944 File Offset: 0x0005BB44
		public new int a()
		{
			return this.d;
		}

		// Token: 0x06000DF3 RID: 3571 RVA: 0x0005D94C File Offset: 0x0005BB4C
		public new void a(int A_1)
		{
			if (A_1 < 0)
			{
				this.d();
				A_1 = 0;
			}
			if (A_1 > this.e)
			{
				this.d();
				A_1 = this.e;
			}
			if (this.d != A_1)
			{
				this.d = A_1;
				this.b();
				this.Invalidate();
			}
		}

		// Token: 0x06000DF4 RID: 3572 RVA: 0x0005D99C File Offset: 0x0005BB9C
		private new Size a(GalleryItem A_1)
		{
			bool flag = JNSDL.a(A_1.Icon, A_1.Image, this.a.ImageList, A_1.ImageIndex, A_1.ImageKey);
			if (flag)
			{
				if (!this.a.ImageSize.IsEmpty)
				{
					return this.a.ImageSize;
				}
				if (A_1.Icon != null)
				{
					return A_1.Icon.Size;
				}
				if (A_1.Image != null)
				{
					return A_1.Image.Size;
				}
				if (this.a.ImageList != null)
				{
					return this.a.ImageList.ImageSize;
				}
			}
			return Size.Empty;
		}

		// Token: 0x06000DF5 RID: 3573 RVA: 0x0005DA44 File Offset: 0x0005BC44
		protected virtual int GetItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			if (this.a.ItemsWidth > 0)
			{
				return this.a.ItemsWidth;
			}
			int num = base.a().LargeImageSize.Width;
			bool flag = this.a.ItemsTextImageRelation == TextImageRelation.ImageAboveText || this.a.ItemsTextImageRelation == TextImageRelation.TextAboveImage;
			foreach (object obj in this.a.GalleryItems)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				int num2 = 0;
				Size size = this.a(galleryItem);
				if (!size.IsEmpty)
				{
					num2 = size.Width + 4;
				}
				if (galleryItem.Text.Length > 0 && galleryItem.b() != CommandStyle.Image)
				{
					int num3 = (int)textRenderer.a(g, galleryItem.Text, galleryItem.ForegroundStyle, font, 0, 0).Width + 3;
					if (flag)
					{
						if (num3 > num2)
						{
							num2 = num3;
						}
					}
					else
					{
						num2 += num3;
					}
				}
				num2 += 4;
				if (num2 > num)
				{
					num = num2;
				}
			}
			if (num == 0)
			{
				return base.a().LargeImageSize.Width;
			}
			return num;
		}

		// Token: 0x06000DF6 RID: 3574 RVA: 0x0005DB88 File Offset: 0x0005BD88
		protected virtual int GetItemHeight(Graphics g, JNSF textRenderer, Font font)
		{
			if (this.a.ItemsHeight > 0)
			{
				return this.a.ItemsHeight;
			}
			if (this.a.GalleryItems.Count == 0)
			{
				return base.a().LargeImageSize.Height;
			}
			bool flag = this.a.ItemsTextImageRelation == TextImageRelation.ImageAboveText || this.a.ItemsTextImageRelation == TextImageRelation.TextAboveImage;
			int num = base.a().SmallItemHeight;
			foreach (object obj in this.a.GalleryItems)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				int num2 = 0;
				Size size = this.a(galleryItem);
				if (!size.IsEmpty)
				{
					num2 = size.Height + 4;
				}
				if (galleryItem.Text.Length > 0 && galleryItem.b() != CommandStyle.Image)
				{
					int num3 = font.Height + 4;
					if (flag)
					{
						num2 += num3;
					}
					else if (num3 > num2)
					{
						num2 = num3;
					}
				}
				num2 += 4;
				if (num2 > num)
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06000DF7 RID: 3575 RVA: 0x0005DCB0 File Offset: 0x0005BEB0
		public new bool a(bool A_1)
		{
			return !this.a() && (this.a > this.a.b() || A_1);
		}

		// Token: 0x06000DF8 RID: 3576 RVA: 0x0005DCD8 File Offset: 0x0005BED8
		public new void a()
		{
			if (this.c == null)
			{
				this.c = new JNSAX(this.a, JNSAX.ScrollButtonType.ScrollUp);
			}
			if (this.d == null)
			{
				this.d = new JNSAX(this.a, JNSAX.ScrollButtonType.ScrollDown);
			}
			if (this.e == null)
			{
				this.e = new JNSAX(this.a, JNSAX.ScrollButtonType.Expand);
			}
			int num = this.b.Height / 3;
			int num2 = this.b.Height % 3;
			int num3 = this.b.Top;
			int x = this.b.Right - 15;
			Rectangle rectangle = new Rectangle(x, num3, 15, num);
			if (num2 > 0)
			{
				rectangle.Height++;
				num3++;
				num2--;
			}
			this.c.a = rectangle;
			num3 += num;
			rectangle = new Rectangle(x, num3, 15, num);
			if (num2 > 0)
			{
				rectangle.Height++;
				num3++;
				num2--;
			}
			this.d.a = rectangle;
			num3 += num;
			rectangle = new Rectangle(x, num3, 15, num);
			this.e.a = rectangle;
		}

		// Token: 0x06000DF9 RID: 3577 RVA: 0x0005DDF4 File Offset: 0x0005BFF4
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			foreach (object obj in this.a.GalleryItems)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (galleryItem.ItemType == GalleryItemType.Item)
				{
					this.a.Add(new JNSCH(galleryItem, base.a(), this, false));
				}
			}
			this.b = this.GetItemWidth(g, textRenderer, font);
			this.c = this.GetItemHeight(g, textRenderer, font);
			if (this.a.Count == 0)
			{
				if (this.a != null)
				{
					this.a = this.a.s().Height;
				}
				else
				{
					this.a = 48;
				}
				this.b = this.a;
				return;
			}
			if (this.a())
			{
				base.CalculateFullItemWidth(g, textRenderer, font);
			}
			else
			{
				this.a = this.b * this.a + 15 + 4;
			}
			this.b = this.a;
		}

		// Token: 0x06000DFA RID: 3578 RVA: 0x0005DF14 File Offset: 0x0005C114
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int itemHeight)
		{
			if (width == 0)
			{
				this.a = Rectangle.Empty;
				this.a();
				return;
			}
			if (!this.a())
			{
				this.a = this.a.MaxGalleryColumns;
				if (this.a <= 0 && this.b > 0)
				{
					this.a = width / this.b;
				}
				this.a = new Rectangle(left, top, width, itemHeight);
				this.b = new Rectangle(left, top + 3, width, itemHeight - 6);
				this.a = new Rectangle(left + 2, top + 5, width - 4 - 15, this.a.Height - 10);
				int num = this.a.X;
				int num2 = this.a.Y;
				num2 -= this.d * this.c;
				int num3 = left + width - 15 - 2;
				this.a();
				int num4 = 1;
				foreach (JNSD jnsd in this.a)
				{
					JNSCH jnsch = (JNSCH)jnsd;
					if (num + this.b > num3)
					{
						num2 += this.c;
						num = this.a.X;
						num4++;
					}
					jnsch.ComputeLayout(g, textRenderer, num, num2, this.b, this.c);
					jnsch.f = this.f;
					jnsch.a = num4 - 1;
					num += this.b;
				}
				int num5 = this.a.Height / this.c;
				if (num5 < 1)
				{
					num5 = 1;
				}
				this.e = num4 - num5;
				this.c.b = (this.d != 0);
				this.d.b = (this.d < this.e);
				return;
			}
			base.ComputeLayout(g, textRenderer, left, top, width, itemHeight);
		}

		// Token: 0x06000DFB RID: 3579 RVA: 0x0005E104 File Offset: 0x0005C304
		private new void b()
		{
			Graphics graphics = this.a.CreateGraphics();
			JNSF textRenderer = new JNSF(!base.a().UseCompatibleTextRendering);
			this.ComputeLayout(graphics, textRenderer, this.a.Left, this.a.Top, this.a.Width, this.a.Height);
			graphics.Dispose();
		}

		// Token: 0x06000DFC RID: 3580 RVA: 0x0005E16C File Offset: 0x0005C36C
		internal new void a(GalleryItem A_1)
		{
			if (this.a != null)
			{
				JNSCH jnsch = null;
				foreach (JNSD jnsd in this.a)
				{
					JNSCH jnsch2 = (JNSCH)jnsd;
					if (jnsch2.a() == A_1)
					{
						jnsch = jnsch2;
						break;
					}
				}
				if (jnsch != null)
				{
					int num = this.a.Height / this.c;
					this.a(jnsch.a - (num - 1));
				}
			}
		}

		// Token: 0x06000DFD RID: 3581 RVA: 0x0005E1F4 File Offset: 0x0005C3F4
		internal new JNSD a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a.Contains(A_1, A_2))
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x0005E258 File Offset: 0x0005C458
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			long num = DateTime.Now.Ticks;
			if (this.a())
			{
				base.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
				return;
			}
			Color color = colorScheme.ar;
			if (this.Hot)
			{
				color = colorScheme.@as;
			}
			using (Brush brush = new SolidBrush(color))
			{
				g.FillRectangle(brush, this.b);
			}
			using (Pen pen = new Pen(colorScheme.at))
			{
				JNSDL.a(g, pen, this.b);
			}
			ContentAlignment itemsTextAlignment = this.a.ItemsTextAlignment;
			if (itemsTextAlignment <= ContentAlignment.BottomLeft)
			{
				switch (itemsTextAlignment)
				{
				case ContentAlignment.TopLeft:
				case ContentAlignment.TopCenter:
				case ContentAlignment.TopRight:
					textRenderer.b(StringAlignment.Near);
					goto IL_E8;
				case (ContentAlignment)3:
					goto IL_E1;
				default:
					if (itemsTextAlignment != ContentAlignment.BottomLeft)
					{
						goto IL_E1;
					}
					break;
				}
			}
			else if (itemsTextAlignment != ContentAlignment.BottomCenter && itemsTextAlignment != ContentAlignment.BottomRight)
			{
				goto IL_E1;
			}
			textRenderer.b(StringAlignment.Far);
			goto IL_E8;
			IL_E1:
			textRenderer.b(StringAlignment.Center);
			IL_E8:
			ContentAlignment itemsTextAlignment2 = this.a.ItemsTextAlignment;
			if (itemsTextAlignment2 <= ContentAlignment.MiddleLeft)
			{
				if (itemsTextAlignment2 != ContentAlignment.TopLeft)
				{
					if (itemsTextAlignment2 == ContentAlignment.TopRight)
					{
						goto IL_130;
					}
					if (itemsTextAlignment2 != ContentAlignment.MiddleLeft)
					{
						goto IL_139;
					}
				}
			}
			else
			{
				if (itemsTextAlignment2 == ContentAlignment.MiddleRight)
				{
					goto IL_130;
				}
				if (itemsTextAlignment2 != ContentAlignment.BottomLeft)
				{
					if (itemsTextAlignment2 != ContentAlignment.BottomRight)
					{
						goto IL_139;
					}
					goto IL_130;
				}
			}
			textRenderer.a(StringAlignment.Near);
			goto IL_140;
			IL_130:
			textRenderer.a(StringAlignment.Far);
			goto IL_140;
			IL_139:
			textRenderer.a(StringAlignment.Center);
			IL_140:
			Region region = new Region(this.a);
			Region clip = g.Clip;
			g.Clip = region;
			foreach (JNSD jnsd in this.a)
			{
				Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					jnsd.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
				}
			}
			region.Dispose();
			g.Clip = clip;
			this.c.a(g, colorScheme);
			this.d.a(g, colorScheme);
			this.e.a(g, colorScheme);
			num = DateTime.Now.Ticks - num;
		}

		// Token: 0x06000DFF RID: 3583 RVA: 0x0005E494 File Offset: 0x0005C694
		public override void OnMouseMove(MouseEventArgs e)
		{
			if (this.a())
			{
				base.OnMouseMove(e);
				return;
			}
			JNSAX jnsax = this.a(e.X, e.Y);
			this.a(jnsax);
			if (jnsax != null)
			{
				this.a(null);
				return;
			}
			JNSD jnsd = this.a(e.X, e.Y);
			this.a(jnsd);
			if (jnsd != null)
			{
				jnsd.OnMouseMove(e);
			}
		}

		// Token: 0x06000E00 RID: 3584 RVA: 0x0005E4FC File Offset: 0x0005C6FC
		public override void OnMouseUp(MouseEventArgs e)
		{
			if (this.a())
			{
				base.OnMouseUp(e);
				return;
			}
			this.b(null);
			JNSD jnsd = this.a(e.X, e.Y);
			if (jnsd != null)
			{
				jnsd.OnMouseUp(e);
			}
		}

		// Token: 0x06000E01 RID: 3585 RVA: 0x0005E540 File Offset: 0x0005C740
		public override void OnMouseDown(MouseEventArgs e)
		{
			if (this.a())
			{
				base.OnMouseDown(e);
				return;
			}
			JNSAX jnsax = this.a(e.X, e.Y);
			if (e.Button == MouseButtons.Left)
			{
				this.b(jnsax);
			}
			if (jnsax == null)
			{
				JNSD jnsd = this.a(e.X, e.Y);
				base.a().MouseDownItem = jnsd;
				if (jnsd != null && e.Button == MouseButtons.Left)
				{
					jnsd.Pushed = true;
				}
				if (jnsd != null)
				{
					jnsd.OnMouseDown(e);
					return;
				}
			}
			else if (e.Button == MouseButtons.Right && this.a != null)
			{
				((JNSAG)this.a).ShowQuickCustomizeMenu(base.a());
			}
		}

		// Token: 0x06000E02 RID: 3586 RVA: 0x0005E5F0 File Offset: 0x0005C7F0
		internal new JNSAX a(int A_1, int A_2)
		{
			if (this.c != null && this.c.a.Contains(A_1, A_2))
			{
				return this.c;
			}
			if (this.d != null && this.d.a.Contains(A_1, A_2))
			{
				return this.d;
			}
			if (this.e != null && this.e.a.Contains(A_1, A_2))
			{
				return this.e;
			}
			return null;
		}

		// Token: 0x06000E03 RID: 3587 RVA: 0x0005E668 File Offset: 0x0005C868
		public new void c(JNSAX A_1)
		{
			if (A_1.b)
			{
				A_1.Pushed = true;
				switch (A_1.a())
				{
				case JNSAX.ScrollButtonType.ScrollUp:
					this.a(this.a() - 1);
					this.c();
					break;
				case JNSAX.ScrollButtonType.ScrollDown:
					this.a(this.a() + 1);
					this.c();
					return;
				case JNSAX.ScrollButtonType.Expand:
					this.DropDown(false);
					return;
				default:
					return;
				}
			}
		}

		// Token: 0x06000E04 RID: 3588 RVA: 0x0005E6D0 File Offset: 0x0005C8D0
		private new void c()
		{
			if (this.a == null)
			{
				this.a = new Timer();
				this.a.Interval = 500;
				this.a.Tick += this.a;
				this.a.Start();
			}
		}

		// Token: 0x06000E05 RID: 3589 RVA: 0x0005E722 File Offset: 0x0005C922
		private new void d()
		{
			if (this.a != null)
			{
				this.a.Stop();
				this.a.Tick -= this.a;
				this.a.Dispose();
				this.a = null;
			}
		}

		// Token: 0x06000E06 RID: 3590 RVA: 0x0005E760 File Offset: 0x0005C960
		private new void a(object A_1, EventArgs A_2)
		{
			this.a.Interval = 100;
			if (this.a != null)
			{
				if (this.a.a() == JNSAX.ScrollButtonType.ScrollUp)
				{
					this.a(this.a() - 1);
					return;
				}
				this.a(this.a() + 1);
			}
		}

		// Token: 0x06000E07 RID: 3591 RVA: 0x0005E7AC File Offset: 0x0005C9AC
		public override void DropDown(bool selectFirstItem)
		{
			if (this.a.c())
			{
				if (this.a())
				{
					base.DropDown(selectFirstItem);
					return;
				}
				JNSAG jnsag = base.a().ParentControl as JNSAG;
				if (jnsag == null && base.a() is Ribbon)
				{
					jnsag = (Ribbon)base.a();
				}
				JNSAM jnsam = new JNSAM(jnsag, this.a.Commands, null, this.a);
				Point a_;
				if (jnsag != null)
				{
					a_ = jnsag.PointToScreen(this.a.Location);
				}
				else
				{
					a_ = base.a().PointToScreen(this.a.Location);
				}
				jnsam.b = this.a.Size;
				jnsam.b(this.a.Width / this.b);
				jnsam.c = selectFirstItem;
				jnsam.a(a_);
				this.b(null);
			}
		}

		// Token: 0x06000E08 RID: 3592 RVA: 0x0005E88B File Offset: 0x0005CA8B
		bool JNSAF.SelectLastItem()
		{
			base.a().ActiveInputItem = this;
			return true;
		}

		// Token: 0x06000E09 RID: 3593 RVA: 0x0005E89A File Offset: 0x0005CA9A
		bool JNSAF.SelectFirstItem()
		{
			base.a().ActiveInputItem = this;
			return true;
		}

		// Token: 0x06000E0A RID: 3594 RVA: 0x0005E8A9 File Offset: 0x0005CAA9
		bool JNSAF.MoveNext(JNSD selectedItem)
		{
			return ((JNSAF)this).MoveRight(selectedItem);
		}

		// Token: 0x06000E0B RID: 3595 RVA: 0x0005E8B2 File Offset: 0x0005CAB2
		bool JNSAF.MovePrevious(JNSD selectedItem)
		{
			return ((JNSAF)this).MoveLeft(selectedItem);
		}

		// Token: 0x06000E0C RID: 3596 RVA: 0x0005E8BB File Offset: 0x0005CABB
		bool JNSAF.MoveRight(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			return this.a is JNSAF && ((JNSAF)this.a).MoveRight(this);
		}

		// Token: 0x06000E0D RID: 3597 RVA: 0x0005E8E7 File Offset: 0x0005CAE7
		bool JNSAF.MoveLeft(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			return this.a is JNSAF && ((JNSAF)this.a).MoveLeft(this);
		}

		// Token: 0x06000E0E RID: 3598 RVA: 0x0005E913 File Offset: 0x0005CB13
		bool JNSAF.MoveDown(JNSD selectedItem)
		{
			return this.a is JNSAF && ((JNSAF)this.a).MoveDown(this);
		}

		// Token: 0x06000E0F RID: 3599 RVA: 0x0005E935 File Offset: 0x0005CB35
		bool JNSAF.MoveUp(JNSD selectedItem)
		{
			return this.a is JNSAF && ((JNSAF)this.a).MoveUp(this);
		}

		// Token: 0x06000E10 RID: 3600 RVA: 0x0005E958 File Offset: 0x0005CB58
		CommandBase JNSAF.GetCommandAt(int x, int y)
		{
			if (!this.a.Contains(x, y))
			{
				return null;
			}
			JNSD jnsd = this.a(x, y);
			if (jnsd != null)
			{
				return jnsd.a();
			}
			return base.a();
		}

		// Token: 0x06000E11 RID: 3601 RVA: 0x0005E990 File Offset: 0x0005CB90
		JNSD JNSAF.GetCommandLayoutItem(CommandBase command)
		{
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a() == command)
				{
					return jnsd;
				}
			}
			return null;
		}

		// Token: 0x06000E12 RID: 3602 RVA: 0x0005E9E8 File Offset: 0x0005CBE8
		void JNSAF.AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip)
		{
			JNSA jnsa = this.a;
			if (jnsa.HasKeyTip)
			{
				JNSG jnsg = new JNSG(font, base.a().UseCompatibleTextRendering, jnsa.KeyTip, this.a.a);
				jnsg.b(true);
				jnsg.d = this.a.IsEnabled;
				jnsg.a(base.a().ParentControl, base.a().PointToScreen(this.GetKeyTipLocation(g, textRenderer, font, jnsa.KeyTip)));
				JNSCY item = new JNSCY(jnsa.KeyTip, this.a, this, jnsg, jnsg.d);
				keyTips.Add(item);
			}
		}

		// Token: 0x06000E13 RID: 3603 RVA: 0x0005EA90 File Offset: 0x0005CC90
		void JNSAF.RemoveControls()
		{
			if (base.a() != null && base.a().ParentControl != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd is JNSAV)
					{
						Control control = ((JNSAV)jnsd).a();
						if (base.a().ParentControl.Controls.Contains(control))
						{
							base.a().ParentControl.Controls.Remove(control);
						}
					}
					else if (jnsd is JNSAF)
					{
						((JNSAF)jnsd).RemoveControls();
					}
				}
			}
		}

		// Token: 0x06000E14 RID: 3604 RVA: 0x0005EB48 File Offset: 0x0005CD48
		void JNSJ.DropDown(bool selectFirstItem)
		{
			this.DropDown(selectFirstItem);
		}

		// Token: 0x06000E15 RID: 3605 RVA: 0x0005EB54 File Offset: 0x0005CD54
		public override Point GetKeyTipLocation(Graphics g, JNSF textRenderer, Font font, string keyTip)
		{
			if (this.e != null)
			{
				int x = this.e.a.X + 8;
				int y = this.e.a.Bottom - 3;
				return new Point(x, y);
			}
			return base.GetKeyTipLocation(g, textRenderer, font, keyTip);
		}

		// Token: 0x04000705 RID: 1797
		private const int _Deleted;

		// Token: 0x04000706 RID: 1798
		private new int a;

		// Token: 0x04000707 RID: 1799
		private new IList<JNSD> a;

		// Token: 0x04000708 RID: 1800
		private new Gallery a;

		// Token: 0x04000709 RID: 1801
		private new int b;

		// Token: 0x0400070A RID: 1802
		private new int c;

		// Token: 0x0400070B RID: 1803
		private new Rectangle a;

		// Token: 0x0400070C RID: 1804
		private new JNSAX a;

		// Token: 0x0400070D RID: 1805
		private new JNSAX b;

		// Token: 0x0400070E RID: 1806
		private new JNSAX c;

		// Token: 0x0400070F RID: 1807
		private new JNSAX d;

		// Token: 0x04000710 RID: 1808
		private new JNSAX e;

		// Token: 0x04000711 RID: 1809
		private new int d;

		// Token: 0x04000712 RID: 1810
		private new Timer a;

		// Token: 0x04000713 RID: 1811
		private new int e;

		// Token: 0x04000714 RID: 1812
		private new Rectangle b;

		// Token: 0x04000715 RID: 1813
		private new Ribbon a;

		// Token: 0x04000716 RID: 1814
		private new JNSD a;
	}
}
