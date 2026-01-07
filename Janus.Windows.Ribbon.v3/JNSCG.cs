using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200005E RID: 94
	internal class JNSCG : JNSD, JNST
	{
		// Token: 0x06000987 RID: 2439 RVA: 0x00040876 File Offset: 0x0003EA76
		public JNSCG(Gallery gallery, JNSAG owner, int proposedColumns, JNSAM menuOwner) : this(gallery, owner, proposedColumns, menuOwner, true)
		{
		}

		// Token: 0x06000988 RID: 2440 RVA: 0x00040884 File Offset: 0x0003EA84
		public JNSCG(Gallery gallery, JNSAG owner, int proposedColumns, JNSAM menuOwner, bool displayDescription) : base(gallery, owner, null)
		{
			this.a = gallery;
			this.a = menuOwner;
			if (proposedColumns > 0)
			{
				this.a = proposedColumns;
				this.g = proposedColumns;
			}
			else
			{
				this.a = gallery.MaxGalleryColumns;
				this.g = gallery.b();
			}
			this.h = gallery.MaxGalleryColumns;
			this.b = true;
			this.a = true;
			this.b = displayDescription;
		}

		// Token: 0x06000989 RID: 2441 RVA: 0x000408F7 File Offset: 0x0003EAF7
		bool JNST.CanAddCommand(CommandType commandType)
		{
			return true;
		}

		// Token: 0x0600098A RID: 2442 RVA: 0x000408FA File Offset: 0x0003EAFA
		void JNST.AddNewCommand(CommandBase command, bool editItem)
		{
			if (this.a != null)
			{
				this.a.a(command, this.a(), editItem);
			}
		}

		// Token: 0x0600098B RID: 2443 RVA: 0x00040917 File Offset: 0x0003EB17
		Point JNST.PointToScreen(Point clientPoint)
		{
			if (this.a != null)
			{
				return this.a.PointToScreen(clientPoint);
			}
			return clientPoint;
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600098C RID: 2444 RVA: 0x0004092F File Offset: 0x0003EB2F
		Control JNST.Control
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600098D RID: 2445 RVA: 0x00040937 File Offset: 0x0003EB37
		ImageList JNST.DesingerImageList
		{
			get
			{
				if (this.a() != null)
				{
					return this.a().e;
				}
				return null;
			}
		}

		// Token: 0x0600098E RID: 2446 RVA: 0x00040950 File Offset: 0x0003EB50
		public override void Dispose()
		{
			if (this.a != null)
			{
				this.a.MouseUp -= this.a;
				this.a.MouseDown -= this.b;
				this.a.b(new ScrollEventHandler(this.a));
			}
			base.Dispose();
		}

		// Token: 0x0600098F RID: 2447 RVA: 0x000409B0 File Offset: 0x0003EBB0
		public new Ribbon a()
		{
			if (this.a != null)
			{
				return this.a.Ribbon;
			}
			return null;
		}

		// Token: 0x06000990 RID: 2448 RVA: 0x000409C7 File Offset: 0x0003EBC7
		public new bool a()
		{
			return this.c;
		}

		// Token: 0x06000991 RID: 2449 RVA: 0x000409CF File Offset: 0x0003EBCF
		public new void a(bool A_1)
		{
			if (this.c != A_1)
			{
				this.c = A_1;
				if (this.a() != null)
				{
					this.a().F();
				}
			}
		}

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x06000992 RID: 2450 RVA: 0x000409F4 File Offset: 0x0003EBF4
		public override CommandType CommandType
		{
			get
			{
				return CommandType.Gallery;
			}
		}

		// Token: 0x06000993 RID: 2451 RVA: 0x000409F8 File Offset: 0x0003EBF8
		public new int a()
		{
			return this.f;
		}

		// Token: 0x06000994 RID: 2452 RVA: 0x00040A00 File Offset: 0x0003EC00
		public new void a(int A_1)
		{
			if (this.f != A_1)
			{
				this.f = A_1;
				if (this.a != null)
				{
					this.a.x();
				}
			}
		}

		// Token: 0x06000995 RID: 2453 RVA: 0x00040A25 File Offset: 0x0003EC25
		public new Gallery a()
		{
			return this.a;
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00040A2D File Offset: 0x0003EC2D
		public new Size a()
		{
			return this.a;
		}

		// Token: 0x06000997 RID: 2455 RVA: 0x00040A35 File Offset: 0x0003EC35
		public new void a(Size A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.a();
			}
		}

		// Token: 0x06000998 RID: 2456 RVA: 0x00040A52 File Offset: 0x0003EC52
		public new Size b()
		{
			return this.b;
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00040A5A File Offset: 0x0003EC5A
		public new void b(Size A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
			}
		}

		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x0600099A RID: 2458 RVA: 0x00040A71 File Offset: 0x0003EC71
		// (set) Token: 0x0600099B RID: 2459 RVA: 0x00040A79 File Offset: 0x0003EC79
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
					base.Hot = value;
					if (!this.Hot)
					{
						this.a(null);
					}
				}
			}
		}

		// Token: 0x0600099C RID: 2460 RVA: 0x00040A9A File Offset: 0x0003EC9A
		public new JNSD a()
		{
			return this.a;
		}

		// Token: 0x0600099D RID: 2461 RVA: 0x00040AA4 File Offset: 0x0003ECA4
		public new void a(JNSD A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Hot = false;
					if (this.a.a() is JNSP)
					{
						((JNSP)this.a.a()).InvokeMouseLeave();
					}
				}
				if (A_1 != null)
				{
					if (A_1.a() is JNSP)
					{
						((JNSP)A_1.a()).InvokeMouseEnter();
					}
					if (A_1.a().Ribbon != null)
					{
						A_1.a().Ribbon.d(A_1);
					}
				}
				this.a = A_1;
				if (this.a != null)
				{
					this.a.Hot = true;
				}
				this.Invalidate();
			}
		}

		// Token: 0x0600099E RID: 2462 RVA: 0x00040B57 File Offset: 0x0003ED57
		public new int b()
		{
			return this.a;
		}

		// Token: 0x0600099F RID: 2463 RVA: 0x00040B5F File Offset: 0x0003ED5F
		public new void b(int A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.b();
			}
		}

		// Token: 0x060009A0 RID: 2464 RVA: 0x00040B77 File Offset: 0x0003ED77
		public new JNSBN a()
		{
			if (this.a == null)
			{
				this.a = new JNSBN(base.a(), this, true);
			}
			return this.a;
		}

		// Token: 0x060009A1 RID: 2465 RVA: 0x00040B9A File Offset: 0x0003ED9A
		public new void a(JNSBN A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.a.Dispose();
				}
				this.a = A_1;
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x00040BBF File Offset: 0x0003EDBF
		internal new CommandBase a()
		{
			return this.a;
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x00040BC7 File Offset: 0x0003EDC7
		internal new void a(CommandBase A_1)
		{
			if (this.a != A_1)
			{
				this.a = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x00040BDF File Offset: 0x0003EDDF
		internal new JNSD b()
		{
			return this.b;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x00040BE7 File Offset: 0x0003EDE7
		internal new void b(JNSD A_1)
		{
			if (this.b != A_1)
			{
				this.b = A_1;
				this.Invalidate();
			}
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x00040BFF File Offset: 0x0003EDFF
		public override void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x00040C1C File Offset: 0x0003EE1C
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

		// Token: 0x060009A8 RID: 2472 RVA: 0x00040C80 File Offset: 0x0003EE80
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

		// Token: 0x060009A9 RID: 2473 RVA: 0x00040D28 File Offset: 0x0003EF28
		protected new int a(Graphics A_1, JNSF A_2, Font A_3)
		{
			if (this.a.ItemsWidth > 0)
			{
				return this.a.ItemsWidth;
			}
			if (this.a.GalleryItems.Count == 0)
			{
				return 100;
			}
			int num = 0;
			bool flag = this.a.ItemsTextImageRelation != TextImageRelation.TextAboveImage && this.a.ItemsTextImageRelation != TextImageRelation.ImageAboveText;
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
					int num3 = (int)A_2.a(A_1, galleryItem.Text, galleryItem.ForegroundStyle, A_3, 0, 0).Width + 3;
					if (flag || size.IsEmpty)
					{
						if (galleryItem.Description.Length > 0)
						{
							int num4 = JNSDL.a(A_1, A_2, galleryItem.Description, galleryItem.DescriptionForegroundStyle, A_3, num3, 0);
							if (num4 > num3)
							{
								num3 = num4;
							}
						}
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
			if (num == 0)
			{
				return base.a().LargeImageSize.Width;
			}
			return num;
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x00040EA8 File Offset: 0x0003F0A8
		protected new int b(Graphics A_1, JNSF A_2, Font A_3)
		{
			if (this.a.ItemsHeight > 0)
			{
				return this.a.ItemsHeight;
			}
			if (this.a.GalleryItems.Count == 0)
			{
				return base.a().LargeImageSize.Height;
			}
			int num = base.a().SmallItemHeight;
			bool flag = this.a.ItemsTextImageRelation != TextImageRelation.TextAboveImage && this.a.ItemsTextImageRelation != TextImageRelation.ImageAboveText;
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
					if (!flag || size.IsEmpty)
					{
						num2 += A_3.Height + 4;
					}
					else
					{
						int num3 = A_3.Height + 3;
						if (galleryItem.Description.Length > 0)
						{
							num3 += (A_3.Height + 3) * 2;
						}
						if (num3 > num2)
						{
							num2 = num3;
						}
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

		// Token: 0x060009AB RID: 2475 RVA: 0x00041004 File Offset: 0x0003F204
		public override void ComputeLayout(Graphics g, JNSF textRenderer, int left, int top, int width, int height)
		{
			if (this.f < 0)
			{
				this.f = 0;
			}
			Font font = base.a().Font;
			this.a = new Rectangle(left, top, width, height);
			this.a = new Size(width, height);
			this.a(g, textRenderer, font, left, top);
			this.a();
			if (this.a)
			{
				this.a(this.a, 0, this.e - 1, this.a.Height, this.f, this.b);
			}
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x00041094 File Offset: 0x0003F294
		public override void CalculateFullItemWidth(Graphics g, JNSF textRenderer, Font font)
		{
			this.a = new List<JNSD>();
			foreach (object obj in this.a.GalleryItems)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (galleryItem.ItemType == GalleryItemType.GalleryTitle)
				{
					this.a.Add(new JNSDB(galleryItem, base.a()));
				}
				else
				{
					this.a.Add(new JNSCH(galleryItem, base.a(), this, this.b));
				}
			}
			if (this.a() != null && this.a().p())
			{
				this.a.Add(new JNSCQ(this.a(), this.a));
			}
			this.b();
			this.d = font.Height + 6;
			this.c = this.a(g, textRenderer, font);
			this.b = this.b(g, textRenderer, font);
			this.a();
			this.a = this.b.Width;
		}

		// Token: 0x060009AD RID: 2477 RVA: 0x000411B0 File Offset: 0x0003F3B0
		private new void a()
		{
			if (this.a == null)
			{
				return;
			}
			int num = this.a;
			int num2 = this.a.MaxGalleryRows;
			int num3 = 0;
			int num4 = 0;
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.CommandType == CommandType.Separator)
				{
					num4++;
				}
				else
				{
					num3++;
				}
			}
			int num6;
			if (!this.a().IsEmpty)
			{
				if (this.a)
				{
					num = (this.a().Width - SystemInformation.VerticalScrollBarWidth) / this.c;
				}
				else
				{
					num = this.a().Width / this.c;
				}
				if (num < this.g)
				{
					num = this.g;
				}
				if (num > this.h && this.h > 0)
				{
					num = this.h;
				}
				this.b(num);
				num2 = this.a().Height / this.b;
				if (this.a.MaxGalleryRows > 0 && num2 > this.a.MaxGalleryRows)
				{
					num2 = this.a.MaxGalleryRows;
				}
				if (num2 < this.a.c())
				{
					num2 = this.a.c();
				}
				int num5 = num2 * this.b;
				if (this.a().Height > num5)
				{
					if (num2 <= this.a.MaxGalleryRows)
					{
						this.a = new Size(this.a.Width, num5);
					}
					num6 = this.a().Height;
				}
				else
				{
					num6 = num5;
				}
			}
			else
			{
				if (num < this.g)
				{
					num = this.g;
				}
				int num7 = num3 / num;
				if (num7 == 0 || num3 % num != 0)
				{
					num7++;
				}
				if (num2 <= 0)
				{
					num2 = num7 + num4;
				}
				if (num2 < this.a.c())
				{
					num2 = this.a.c();
				}
				this.b(num);
				num6 = num7 * this.b + num4 * this.d;
				if (num7 * this.b() + num4 < num2)
				{
					this.a = true;
				}
				if (this.a.Commands.Count > 0)
				{
					num6++;
				}
			}
			Size size = new Size(num * this.c, num6);
			if (this.a.AllowDropDownResize)
			{
				this.a = true;
			}
			if (this.a)
			{
				size.Width += SystemInformation.VerticalScrollBarWidth;
				if (size.Height < SystemInformation.VerticalScrollBarArrowHeight * 2)
				{
					size.Height = SystemInformation.VerticalScrollBarArrowHeight * 2;
				}
			}
			if (size.Width < this.a.Width)
			{
				size.Width = this.a.Width;
			}
			if (size.Height < this.a.Height)
			{
				size.Height = this.a.Height;
			}
			this.b = size;
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x000414B4 File Offset: 0x0003F6B4
		public new void b()
		{
			this.a = new List<List<JNSD>>();
			List<JNSD> list = new List<JNSD>();
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.CommandType == CommandType.Separator)
				{
					if (list.Count > 0)
					{
						this.a.Add(list);
						list = new List<JNSD>();
					}
					list.Add(jnsd);
					this.a.Add(list);
					list = new List<JNSD>();
				}
				else
				{
					if (list.Count >= this.b())
					{
						this.a.Add(list);
						list = new List<JNSD>();
						list.Add(jnsd);
					}
					else
					{
						list.Add(jnsd);
					}
					((JNSCH)jnsd).a = this.a.Count;
					((JNSCH)jnsd).b = list.Count - 1;
				}
			}
			if (list.Count > 0)
			{
				this.a.Add(list);
			}
		}

		// Token: 0x060009AF RID: 2479 RVA: 0x000415C0 File Offset: 0x0003F7C0
		private new void a(Graphics A_1, JNSF A_2, Font A_3, int A_4, int A_5)
		{
			int num = 0;
			int num2 = A_5;
			int num3 = A_4;
			int num4 = 0;
			if (this.b() == 1)
			{
				int num5 = this.b.Width;
				if (this.a)
				{
					num5 -= SystemInformation.VerticalScrollBarWidth;
				}
			}
			this.e = 0;
			new ArrayList();
			num2 -= this.a();
			foreach (List<JNSD> list in this.a)
			{
				foreach (JNSD jnsd in list)
				{
					int num5;
					if (jnsd.CommandType == CommandType.Separator)
					{
						num5 = this.a.Width;
						if (this.a)
						{
							num5 -= SystemInformation.VerticalScrollBarWidth;
						}
						num4 = ((JNSDB)jnsd).a(A_3);
					}
					else
					{
						num5 = this.c;
						num4 = this.b;
					}
					jnsd.ComputeLayout(A_1, A_2, num3, num2, num5, num4);
					num3 += this.c;
				}
				num2 += num4;
				num3 = A_4;
				this.e += num4;
			}
			if (num > 0)
			{
				this.e += num4;
				num2 += num4;
			}
			if (num2 < this.a.Bottom)
			{
				this.f -= this.a.Bottom - num2;
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x00041748 File Offset: 0x0003F948
		internal new void a(Rectangle A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
		{
			try
			{
				if (this.a == null)
				{
					this.a = new JNSBC(ScrollBarType.Vertical);
					this.a.a(new ScrollEventHandler(this.a));
					this.a.MouseDown += this.b;
					this.a.MouseUp += this.a;
				}
				this.a.b(A_2);
				this.a.c(A_3);
				if (A_4 > 0)
				{
					this.a.a(A_4);
				}
				else
				{
					this.a.a(A_6);
				}
				this.a.e(A_6);
				this.a.d(A_5);
				if (A_3 <= A_4)
				{
					this.a.Enabled = false;
				}
				else
				{
					this.a.Enabled = true;
				}
				int verticalScrollBarWidth = SystemInformation.VerticalScrollBarWidth;
				if (this.a.RightToLeft == RightToLeft.Yes)
				{
					this.a.Location = new Point(A_1.X, A_1.Top);
				}
				else
				{
					this.a.Location = new Point(A_1.Right - verticalScrollBarWidth, A_1.Top);
				}
				this.a.Size = new Size(verticalScrollBarWidth, A_1.Height);
				if (!this.a.Controls.Contains(this.a))
				{
					this.a.Controls.Add(this.a);
				}
			}
			catch
			{
			}
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x000418DC File Offset: 0x0003FADC
		private new void a(object A_1, MouseEventArgs A_2)
		{
			this.a.a(null);
		}

		// Token: 0x060009B2 RID: 2482 RVA: 0x000418EA File Offset: 0x0003FAEA
		private new void b(object A_1, MouseEventArgs A_2)
		{
			this.a.a(this.a);
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x000418FD File Offset: 0x0003FAFD
		private new void a(object A_1, ScrollEventArgs A_2)
		{
			this.a(A_2.NewValue);
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0004190C File Offset: 0x0003FB0C
		public new void c()
		{
			if (this.a() != null)
			{
				JNSCH jnsch = (JNSCH)this.a();
				int num = jnsch.a - 1;
				int num2 = jnsch.b;
				for (int i = num; i >= 0; i--)
				{
					List<JNSD> list = this.a[i];
					if (list.Count > num2)
					{
						JNSD jnsd = list[num2];
						if (jnsd.CommandType != CommandType.Separator)
						{
							this.a(jnsd);
							return;
						}
					}
				}
				if (this.a != null)
				{
					this.a.SelectPrevious();
				}
			}
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x00041994 File Offset: 0x0003FB94
		public new void d()
		{
			if (this.a() != null)
			{
				JNSCH jnsch = (JNSCH)this.a();
				int num = jnsch.a + 1;
				int num2 = jnsch.b;
				for (int i = num; i < this.a.Count; i++)
				{
					List<JNSD> list = this.a[i];
					if (list.Count > num2)
					{
						JNSD jnsd = list[num2];
						if (jnsd.CommandType != CommandType.Separator)
						{
							this.a(jnsd);
							return;
						}
					}
				}
				if (this.a != null)
				{
					this.a.SelectNext();
				}
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x00041A24 File Offset: 0x0003FC24
		public new void e()
		{
			if (this.a() != null && this.b() > 0)
			{
				JNSCH jnsch = (JNSCH)this.a();
				List<JNSD> list = this.a[jnsch.a];
				if (list.Count == 1)
				{
					return;
				}
				int num = jnsch.b - 1;
				for (int i = num; i >= 0; i--)
				{
					JNSD jnsd = list[i];
					if (jnsd.CommandType != CommandType.Separator)
					{
						this.a(jnsd);
						return;
					}
				}
				for (int j = list.Count - 1; j >= 0; j--)
				{
					JNSD jnsd2 = list[j];
					if (jnsd2.CommandType != CommandType.Separator)
					{
						this.a(jnsd2);
						return;
					}
				}
			}
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x00041AD8 File Offset: 0x0003FCD8
		public new void f()
		{
			if (this.a() != null && this.b() > 0)
			{
				JNSCH jnsch = (JNSCH)this.a();
				List<JNSD> list = this.a[jnsch.a];
				if (list.Count == 1)
				{
					return;
				}
				int num = jnsch.b + 1;
				for (int i = num; i < list.Count; i++)
				{
					JNSD jnsd = list[i];
					if (jnsd.CommandType != CommandType.Separator)
					{
						this.a(jnsd);
						return;
					}
				}
				for (int j = 0; j < list.Count; j++)
				{
					JNSD jnsd2 = list[j];
					if (jnsd2.CommandType != CommandType.Separator)
					{
						this.a(jnsd2);
						return;
					}
				}
			}
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x00041B8E File Offset: 0x0003FD8E
		public void g()
		{
			if (this.a() != null && this.a().a().Enabled && this.a().a().CanBeClicked)
			{
				this.a().a().InvokeOnClick();
			}
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x00041BCC File Offset: 0x0003FDCC
		public new void c(int A_1)
		{
			if (this.a != null)
			{
				if (A_1 < 0)
				{
					JNSBC jnsbc = this.a;
					jnsbc.d(jnsbc.g() + this.a.h());
				}
				else if (A_1 > 0)
				{
					JNSBC jnsbc2 = this.a;
					jnsbc2.d(jnsbc2.g() - this.a.h());
				}
				this.a(this.a.g());
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x00041C38 File Offset: 0x0003FE38
		internal new bool b()
		{
			if (this.a != null)
			{
				for (int i = this.a.Count - 1; i >= 0; i--)
				{
					JNSD jnsd = this.a[i];
					if (jnsd.CommandType != CommandType.Separator && jnsd.b)
					{
						this.a(jnsd);
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x00041C90 File Offset: 0x0003FE90
		internal new bool c()
		{
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.CommandType != CommandType.Separator && jnsd.b)
					{
						this.a(jnsd);
						return true;
					}
				}
				return false;
			}
			return false;
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x00041D00 File Offset: 0x0003FF00
		public override void OnMouseDown(MouseEventArgs e)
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
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00041D50 File Offset: 0x0003FF50
		public override void OnMouseMove(MouseEventArgs e)
		{
			JNSD jnsd = this.a(e.X, e.Y);
			if (jnsd != null && jnsd.CommandType == CommandType.Separator)
			{
				jnsd = null;
			}
			if (jnsd != null && e.Button != MouseButtons.None)
			{
				base.a().MouseDownItem = jnsd;
				if (e.Button == MouseButtons.Left)
				{
					jnsd.Pushed = true;
				}
			}
			this.a(jnsd);
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00041DB4 File Offset: 0x0003FFB4
		public override void OnMouseUp(MouseEventArgs e)
		{
			JNSD jnsd = this.a(e.X, e.Y);
			if (jnsd != null && jnsd.a().Enabled)
			{
				if (!jnsd.Pushed && e.Button == MouseButtons.Left)
				{
					jnsd.a().InvokeOnClick();
				}
				jnsd.OnMouseUp(e);
			}
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00041E0C File Offset: 0x0004000C
		public override void Paint(Graphics g, JNSF textRenderer, JNSDG colorScheme, Font font, Color foreColor, Rectangle clipRectangle)
		{
			ContentAlignment itemsTextAlignment = this.a.ItemsTextAlignment;
			if (itemsTextAlignment <= ContentAlignment.BottomLeft)
			{
				switch (itemsTextAlignment)
				{
				case ContentAlignment.TopLeft:
				case ContentAlignment.TopCenter:
				case ContentAlignment.TopRight:
					textRenderer.b(StringAlignment.Near);
					goto IL_65;
				case (ContentAlignment)3:
					goto IL_5E;
				default:
					if (itemsTextAlignment != ContentAlignment.BottomLeft)
					{
						goto IL_5E;
					}
					break;
				}
			}
			else if (itemsTextAlignment != ContentAlignment.BottomCenter && itemsTextAlignment != ContentAlignment.BottomRight)
			{
				goto IL_5E;
			}
			textRenderer.b(StringAlignment.Far);
			goto IL_65;
			IL_5E:
			textRenderer.b(StringAlignment.Center);
			IL_65:
			ContentAlignment itemsTextAlignment2 = this.a.ItemsTextAlignment;
			if (itemsTextAlignment2 <= ContentAlignment.MiddleLeft)
			{
				if (itemsTextAlignment2 != ContentAlignment.TopLeft)
				{
					if (itemsTextAlignment2 == ContentAlignment.TopRight)
					{
						goto IL_AD;
					}
					if (itemsTextAlignment2 != ContentAlignment.MiddleLeft)
					{
						goto IL_B6;
					}
				}
			}
			else
			{
				if (itemsTextAlignment2 == ContentAlignment.MiddleRight)
				{
					goto IL_AD;
				}
				if (itemsTextAlignment2 != ContentAlignment.BottomLeft)
				{
					if (itemsTextAlignment2 != ContentAlignment.BottomRight)
					{
						goto IL_B6;
					}
					goto IL_AD;
				}
			}
			textRenderer.a(StringAlignment.Near);
			goto IL_BD;
			IL_AD:
			textRenderer.a(StringAlignment.Far);
			goto IL_BD;
			IL_B6:
			textRenderer.a(StringAlignment.Center);
			IL_BD:
			Region clip = g.Clip;
			Region region = new Region(this.a);
			g.Clip = region;
			textRenderer.a(StringTrimming.EllipsisCharacter);
			foreach (JNSD jnsd in this.a)
			{
				jnsd.Paint(g, textRenderer, colorScheme, font, foreColor, clipRectangle);
			}
			if (this.a.m)
			{
				this.a(g);
			}
			if (this.a.Commands.Count > 0)
			{
				using (Pen pen = new Pen(colorScheme.o))
				{
					g.DrawLine(pen, this.a.X, this.a.Bottom - 1, this.a.Right - 1, this.a.Bottom - 1);
				}
			}
			region.Dispose();
			g.Clip = clip;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00041FD8 File Offset: 0x000401D8
		private new void a(Graphics A_1)
		{
			if (this.b() != null)
			{
				this.a(A_1, this.b().a, DashStyle.Dot);
			}
			if (this.a() != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a() == this.a())
					{
						this.a(A_1, jnsd.a, DashStyle.Solid);
						break;
					}
				}
			}
			ISelectionService selectionService = (ISelectionService)base.a().Site.GetService(typeof(ISelectionService));
			if (selectionService != null && selectionService.SelectionCount > 1)
			{
				foreach (object obj in selectionService.GetSelectedComponents())
				{
					Component component = (Component)obj;
					if (component is GalleryItem)
					{
						foreach (JNSD jnsd2 in this.a)
						{
							if (jnsd2.a() == component)
							{
								this.a(A_1, jnsd2.a, DashStyle.Dot);
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0004213C File Offset: 0x0004033C
		private new void a(Graphics A_1, Rectangle A_2, DashStyle A_3)
		{
			Pen pen = new Pen(Color.Black);
			pen.DashStyle = A_3;
			if (A_2.Height <= 4)
			{
				A_2.Y -= 2;
				A_2.Height = 4;
			}
			JNSDL.a(A_1, pen, A_2);
			pen.Dispose();
		}

		// Token: 0x04000577 RID: 1399
		internal new IList<JNSD> a;

		// Token: 0x04000578 RID: 1400
		private new Gallery a;

		// Token: 0x04000579 RID: 1401
		private new Size a;

		// Token: 0x0400057A RID: 1402
		private new Size b;

		// Token: 0x0400057B RID: 1403
		private new int a;

		// Token: 0x0400057C RID: 1404
		private new int b;

		// Token: 0x0400057D RID: 1405
		private new int c;

		// Token: 0x0400057E RID: 1406
		private new JNSAM a;

		// Token: 0x0400057F RID: 1407
		internal new bool a;

		// Token: 0x04000580 RID: 1408
		private new int d;

		// Token: 0x04000581 RID: 1409
		private new int e;

		// Token: 0x04000582 RID: 1410
		private new int f;

		// Token: 0x04000583 RID: 1411
		private new JNSD a;

		// Token: 0x04000584 RID: 1412
		private new JNSBN a;

		// Token: 0x04000585 RID: 1413
		private new JNSBC a;

		// Token: 0x04000586 RID: 1414
		private new JNSD b;

		// Token: 0x04000587 RID: 1415
		private new CommandBase a;

		// Token: 0x04000588 RID: 1416
		private new bool b;

		// Token: 0x04000589 RID: 1417
		private int g;

		// Token: 0x0400058A RID: 1418
		private int h;

		// Token: 0x0400058B RID: 1419
		private new bool c;

		// Token: 0x0400058C RID: 1420
		private new IList<List<JNSD>> a;
	}
}
