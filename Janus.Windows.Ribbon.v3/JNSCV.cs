using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000030 RID: 48
	internal class JNSCV : JNSAF
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x0002642D File Offset: 0x0002462D
		public JNSCV(Ribbon ribbon)
		{
			this.a = ribbon;
			this.a = true;
		}

		// Token: 0x06000666 RID: 1638 RVA: 0x00026443 File Offset: 0x00024643
		internal JNSD a()
		{
			return this.a;
		}

		// Token: 0x06000667 RID: 1639 RVA: 0x0002644C File Offset: 0x0002464C
		internal void a(JNSD A_1)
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
				if (this.a != null)
				{
					this.a.d(this.a);
					return;
				}
			}
			else if (this.a != null && !this.a.Hot)
			{
				this.a.Hot = true;
			}
		}

		// Token: 0x06000668 RID: 1640 RVA: 0x00026521 File Offset: 0x00024721
		internal bool a(JNSD A_1)
		{
			return A_1 == this.a || A_1 == this.a || (this.a != null && this.a.Contains(A_1));
		}

		// Token: 0x06000669 RID: 1641 RVA: 0x00026550 File Offset: 0x00024750
		private JNSD a(CommandBase A_1)
		{
			if (A_1 is DropDownCommand)
			{
				return new JNSL(A_1 as DropDownCommand, this.a, this);
			}
			if (A_1 is RibbonGroup)
			{
				return new JNSCL(A_1 as RibbonGroup, this.a, this);
			}
			if (A_1 is SeparatorCommand)
			{
				return new JNSH(A_1, this.a, null);
			}
			return new JNSCA(A_1 as ButtonCommand, this.a, this);
		}

		// Token: 0x0600066A RID: 1642 RVA: 0x000265BC File Offset: 0x000247BC
		internal void a()
		{
			this.a = new List<JNSD>();
			foreach (object obj in this.a.QuickAccessCommands)
			{
				CommandBase commandBase = (CommandBase)obj;
				if (commandBase.Visible)
				{
					JNSD item = this.a(commandBase);
					this.a.Add(item);
				}
			}
			if (this.a.ShowCustomizeButton)
			{
				this.a = new JNSBE(this.a, this);
			}
			else
			{
				this.a = null;
			}
			this.a = false;
		}

		// Token: 0x0600066B RID: 1643 RVA: 0x0002666C File Offset: 0x0002486C
		public bool a()
		{
			if (this.a != null && this.a.a)
			{
				return true;
			}
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600066C RID: 1644 RVA: 0x000266D8 File Offset: 0x000248D8
		public virtual void Shrink(Graphics g)
		{
			if (this.a != null && this.a.a)
			{
				this.a.a = false;
			}
			if (this.a == null)
			{
				this.a = new JNSCD(this.a, this);
			}
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				JNSD jnsd = this.a[i];
				if (jnsd.a)
				{
					jnsd.a = false;
					break;
				}
			}
			this.a = 0;
			new JNSF(!this.a.UseCompatibleTextRendering);
			foreach (JNSD jnsd2 in this.a)
			{
				if (jnsd2.a)
				{
					this.a += jnsd2.a;
				}
			}
			if (this.a > 0)
			{
				this.a += 2;
			}
			if (this.a != null)
			{
				this.a.CalculateFullItemWidth(g, null, null);
				this.a.ComputeLayout(g, null, this.a.X + this.a, this.a.Y, this.a.a, this.a.Height);
				this.a += this.a.a;
			}
		}

		// Token: 0x0600066D RID: 1645 RVA: 0x0002684C File Offset: 0x00024A4C
		public virtual void ComputeLayout(Graphics g, int x, int y)
		{
			if (this.a)
			{
				this.a();
			}
			this.a = null;
			if (this.a.Count > 0 || this.a.ShowCustomizeButton)
			{
				int num = 0;
				this.a = 0;
				int num2 = this.a.ClientRectangle.Bottom - y;
				int itemHeight = num2 - 4;
				JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
				foreach (JNSD jnsd in this.a)
				{
					jnsd.CalculateFullItemWidth(g, textRenderer, this.a.Font);
					num += jnsd.a;
				}
				if (num > 0)
				{
					num += 2;
				}
				if (this.a != null)
				{
					this.a.CalculateFullItemWidth(g, textRenderer, this.a.Font);
					num += this.a.a;
				}
				this.a = num;
				this.a = new Rectangle(x, y, this.a.ClientRectangle.Width - 2, num2);
				x += 2;
				y += 2;
				foreach (JNSD jnsd2 in this.a)
				{
					jnsd2.ComputeLayout(g, null, x, y, jnsd2.a, itemHeight);
					jnsd2.a = true;
					x += jnsd2.a.Width;
				}
				x += 2;
				if (this.a != null)
				{
					this.a.ComputeLayout(g, null, x, y, this.a.a, itemHeight);
					this.a.a = true;
					return;
				}
			}
			else
			{
				this.a = Rectangle.Empty;
			}
		}

		// Token: 0x0600066E RID: 1646 RVA: 0x00026A34 File Offset: 0x00024C34
		internal ArrayList a()
		{
			ArrayList arrayList = new ArrayList();
			foreach (JNSD jnsd in this.a)
			{
				if (!jnsd.a)
				{
					arrayList.Add(jnsd);
				}
			}
			if (this.a != null)
			{
				arrayList.Add(this.a);
			}
			return arrayList;
		}

		// Token: 0x0600066F RID: 1647 RVA: 0x00026AA8 File Offset: 0x00024CA8
		internal virtual JNSD GetItemAt(Point pt)
		{
			if (this.a != null && this.a.a && this.a.a.Contains(pt))
			{
				return this.a;
			}
			if (this.a != null && this.a.a.Contains(pt))
			{
				return this.a;
			}
			if (this.a != null)
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a && jnsd.a.Contains(pt))
					{
						return jnsd;
					}
				}
			}
			return null;
		}

		// Token: 0x06000670 RID: 1648 RVA: 0x00026B64 File Offset: 0x00024D64
		public virtual void OnPaint(Graphics g, JNSDG colorScheme, Rectangle clipRectangle)
		{
			if (this.a.Width <= 0 || this.a.Height <= 0)
			{
				return;
			}
			Brush brush = new LinearGradientBrush(this.a, colorScheme.ai, colorScheme.aj, LinearGradientMode.Vertical);
			g.FillRectangle(brush, this.a);
			SmoothingMode smoothingMode = g.SmoothingMode;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			this.a(g, colorScheme);
			g.SmoothingMode = smoothingMode;
			JNSF textRenderer = new JNSF(!this.a.UseCompatibleTextRendering);
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a)
				{
					Rectangle rectangle = Rectangle.Intersect(clipRectangle, jnsd.a);
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						jnsd.Paint(g, textRenderer, this.a.a, null, this.a.ForeColorDark, clipRectangle);
					}
				}
			}
			if (this.a != null && this.a.a)
			{
				this.a.Paint(g, textRenderer, this.a.a, null, this.a.ForeColorDark, clipRectangle);
			}
			if (this.a != null)
			{
				this.a.Paint(g, textRenderer, this.a.a, null, this.a.ForeColorDark, clipRectangle);
			}
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x00026CD4 File Offset: 0x00024ED4
		public bool a(Point A_1)
		{
			JNSD itemAt = this.GetItemAt(A_1);
			this.a(itemAt);
			if (itemAt != null)
			{
				itemAt.OnMouseMove(new MouseEventArgs(MouseButtons.None, 0, A_1.X, A_1.Y, 0));
				return true;
			}
			return false;
		}

		// Token: 0x06000672 RID: 1650 RVA: 0x00026D14 File Offset: 0x00024F14
		public bool a(Point A_1, MouseButtons A_2)
		{
			this.a.d(null);
			JNSD itemAt = this.GetItemAt(A_1);
			this.a.b(itemAt);
			if (itemAt != null && A_2 == MouseButtons.Left)
			{
				itemAt.Pushed = true;
			}
			if (itemAt != null)
			{
				itemAt.OnMouseDown(new MouseEventArgs(A_2, 1, A_1.X, A_1.Y, 0));
				if (Control.MouseButtons != MouseButtons.None)
				{
					this.b = true;
				}
				return true;
			}
			if (this.a.Contains(A_1))
			{
				this.b = true;
				return true;
			}
			return false;
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x00026D9C File Offset: 0x00024F9C
		public bool b(Point A_1, MouseButtons A_2)
		{
			if (this.b && this.a != null)
			{
				this.b = false;
				JNSD itemAt = this.GetItemAt(A_1);
				if (A_2 == MouseButtons.Right && itemAt == null)
				{
					this.a.a(null, false);
				}
				if (itemAt != null)
				{
					this.a.t = true;
					itemAt.OnMouseUp(new MouseEventArgs(A_2, 1, A_1.X, A_1.Y, 0));
					this.a.t = false;
					this.a.b(null);
					return true;
				}
				this.a.b(null);
			}
			return false;
		}

		// Token: 0x06000674 RID: 1652 RVA: 0x00026E35 File Offset: 0x00025035
		internal void b()
		{
			this.a = true;
			this.Invalidate();
		}

		// Token: 0x06000675 RID: 1653 RVA: 0x00026E44 File Offset: 0x00025044
		internal virtual void Invalidate()
		{
			if (this.a != null)
			{
				this.a.Invalidate(this.a);
			}
		}

		// Token: 0x06000676 RID: 1654 RVA: 0x00026E5F File Offset: 0x0002505F
		internal virtual Point PointToScreen(JNSD item, Point clientPt)
		{
			if (item.a() is JNSAM)
			{
				return item.a().PointToScreen(clientPt);
			}
			return this.a.PointToScreen(clientPt);
		}

		// Token: 0x06000677 RID: 1655 RVA: 0x00026E88 File Offset: 0x00025088
		private void a(Graphics A_1, JNSDG A_2)
		{
			Color ah = A_2.ah;
			Rectangle rect = this.a;
			LinearGradientBrush linearGradientBrush = new LinearGradientBrush(rect, Color.FromArgb(150, Color.White), Color.FromArgb(130, Color.White), LinearGradientMode.Vertical);
			Pen pen = new Pen(ah);
			Pen pen2 = new Pen(linearGradientBrush);
			Rectangle rectangle = this.a;
			SmoothingMode smoothingMode = A_1.SmoothingMode;
			A_1.SmoothingMode = SmoothingMode.AntiAlias;
			rectangle.Offset(1, 1);
			rectangle.Height--;
			GraphicsPath graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen2, graphicsPath);
			rectangle.Offset(-1, -1);
			graphicsPath = new GraphicsPath();
			graphicsPath.AddArc(rectangle.X, rectangle.Y, 6, 6, -180f, 90f);
			graphicsPath.AddLine(rectangle.X + 2, rectangle.Y, rectangle.Right - 3, rectangle.Y);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Y, 6, 6, -90f, 90f);
			graphicsPath.AddLine(rectangle.Right - 1, rectangle.Y + 2, rectangle.Right - 1, rectangle.Bottom - 3);
			graphicsPath.AddArc(rectangle.Right - 7, rectangle.Bottom - 7, 6, 6, 0f, 90f);
			graphicsPath.AddLine(rectangle.Right - 3, rectangle.Bottom - 1, rectangle.X + 2, rectangle.Bottom - 1);
			graphicsPath.AddArc(rectangle.X, rectangle.Bottom - 7, 6, 6, 90f, 90f);
			graphicsPath.AddLine(rectangle.X, rectangle.Bottom - 3, rectangle.X, rectangle.Y + 2);
			A_1.DrawPath(pen, graphicsPath);
			A_1.SmoothingMode = smoothingMode;
			linearGradientBrush.Dispose();
			pen2.Dispose();
			pen.Dispose();
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x000271AC File Offset: 0x000253AC
		public bool a(int A_1)
		{
			JNSD itemAt = this.GetItemAt(new Point(A_1, this.a.Y + 2));
			if (itemAt != null)
			{
				this.a.a(itemAt);
				return true;
			}
			if (A_1 < this.a.X)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			return ((JNSAF)this).SelectLastItem();
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x00027200 File Offset: 0x00025400
		private int a()
		{
			for (int i = this.a.Count - 1; i >= 0; i--)
			{
				if (this.a[i].a)
				{
					return i;
				}
			}
			return 0;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0002723C File Offset: 0x0002543C
		bool JNSAF.MoveNext(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			int num;
			if (selectedItem == this.a || selectedItem == this.a)
			{
				num = this.a.Count + 1;
			}
			else
			{
				num = this.a.IndexOf(selectedItem) + 1;
				int num2 = this.a();
				if (num > num2)
				{
					num = this.a.Count;
				}
			}
			JNSD jnsd = null;
			if (num < this.a.Count)
			{
				jnsd = this.a[num];
			}
			else if (this.a.Count == num && (this.a != null || this.a != null))
			{
				if (this.a != null && this.a.a)
				{
					jnsd = this.a;
				}
				else
				{
					jnsd = this.a;
				}
			}
			if (jnsd != null)
			{
				this.a.a(jnsd);
				return true;
			}
			if (this.a != null)
			{
				JNSAY jnsay = this.a.a.a(this.a.SelectedTab);
				if (jnsay != null)
				{
					this.a.a(jnsay);
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00027346 File Offset: 0x00025546
		bool JNSAF.MovePrevious(JNSD selectedItem)
		{
			return ((JNSAF)this).MoveLeft(selectedItem);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x00027350 File Offset: 0x00025550
		bool JNSAF.MoveRight(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectFirstItem();
			}
			int num;
			if (selectedItem == this.a || selectedItem == this.a)
			{
				num = this.a.Count + 1;
			}
			else
			{
				num = this.a.IndexOf(selectedItem) + 1;
				int num2 = this.a();
				if (num > num2)
				{
					num = this.a.Count;
				}
			}
			JNSD jnsd = null;
			if (num < this.a.Count)
			{
				jnsd = this.a[num];
			}
			else if (this.a.Count == num && (this.a != null || this.a != null))
			{
				if (this.a != null && this.a.a)
				{
					jnsd = this.a;
				}
				else
				{
					jnsd = this.a;
				}
			}
			else if (this.a.QuickAccessPosition == QuickAccessPosition.AboveRibbon && this.a.a != null)
			{
				jnsd = this.a.a;
			}
			else if (this.a.Count > 0)
			{
				jnsd = this.a[0];
			}
			if (jnsd != null)
			{
				this.a.a(jnsd);
				return true;
			}
			return false;
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x00027470 File Offset: 0x00025670
		bool JNSAF.MoveLeft(JNSD selectedItem)
		{
			if (selectedItem == null)
			{
				return ((JNSAF)this).SelectLastItem();
			}
			int num;
			if (selectedItem == this.a || selectedItem == this.a)
			{
				num = this.a.Count - 1;
			}
			else
			{
				num = this.a.IndexOf(selectedItem) - 1;
			}
			JNSD jnsd = null;
			if (num >= 0)
			{
				jnsd = this.a[num];
			}
			else if (this.a.QuickAccessPosition == QuickAccessPosition.AboveRibbon && this.a.a != null)
			{
				jnsd = this.a.a;
			}
			else if (this.a != null && this.a.a)
			{
				jnsd = this.a;
			}
			else if (this.a != null)
			{
				jnsd = this.a;
			}
			else if (this.a.Count > 0)
			{
				jnsd = this.a[this.a.Count - 1];
			}
			if (jnsd != null)
			{
				this.a.a(jnsd);
				return true;
			}
			return false;
		}

		// Token: 0x0600067E RID: 1662 RVA: 0x00027560 File Offset: 0x00025760
		bool JNSAF.MoveDown(JNSD selectedItem)
		{
			if (this.a.QuickAccessPosition == QuickAccessPosition.AboveRibbon)
			{
				int a_ = selectedItem.a.X + selectedItem.a.Width / 2;
				JNSAY jnsay = this.a.a.a(a_, this.a.a.a.Top + 6);
				if (jnsay != null)
				{
					this.a.SelectedTab = jnsay.a();
					this.a.a(jnsay);
					return true;
				}
				this.a.a.c();
			}
			return false;
		}

		// Token: 0x0600067F RID: 1663 RVA: 0x000275F0 File Offset: 0x000257F0
		bool JNSAF.MoveUp(JNSD selectedItem)
		{
			if (this.a.QuickAccessPosition == QuickAccessPosition.BelowRibbon)
			{
				if (this.a.Minimized)
				{
					int a_ = selectedItem.a.X + selectedItem.a.Width / 2;
					JNSAY jnsay = this.a.a.a(a_, this.a.a.a.Top + 6);
					if (jnsay != null)
					{
						this.a.SelectedTab = jnsay.a();
						this.a.a(jnsay);
						return true;
					}
					this.a.a.c();
				}
				else if (this.a.a != null)
				{
					this.a.a.c(null);
				}
			}
			return false;
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x000276B4 File Offset: 0x000258B4
		bool JNSAF.SelectLastItem()
		{
			if (this.a != null && this.a.a)
			{
				this.a.a(this.a);
				return true;
			}
			if (this.a != null)
			{
				this.a.a(this.a);
				return true;
			}
			if (this.a.Count > 0)
			{
				this.a.a(this.a[this.a.Count - 1]);
				return true;
			}
			return false;
		}

		// Token: 0x06000681 RID: 1665 RVA: 0x00027738 File Offset: 0x00025938
		bool JNSAF.SelectFirstItem()
		{
			if (this.a.Count > 0)
			{
				this.a.a(this.a[0]);
				return true;
			}
			return false;
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00027764 File Offset: 0x00025964
		void JNSAF.AddKeyTips(Graphics g, JNSF textRenderer, Font font, IList<JNSCY> keyTips, bool showToolTip)
		{
			int num = 1;
			string text = global::a.a("");
			bool flag = false;
			string text2 = global::a.a("ᒪᒫᒬᒭᒮᒯᒰᒱᒲᒳᒴᒵᒶᒷᒸᒹᒺᒻᒼᒽᒾᒿᓀᓁᓂᓃ");
			foreach (JNSD jnsd in this.a)
			{
				if (jnsd.a)
				{
					string text3;
					if (!flag)
					{
						text3 = text + num.ToString();
					}
					else
					{
						text3 = text + text2.Substring(num, 1);
					}
					JNSG jnsg = new JNSG(font, this.a.UseCompatibleTextRendering, text3, this.a.a);
					jnsg.b(true);
					jnsg.d = jnsd.a().IsEnabled;
					if (showToolTip)
					{
						jnsg.a(this.a, jnsd.GetKeyTipLocation(g, textRenderer, font, text3));
					}
					JNSCY item = new JNSCY(text3, jnsd.a(), jnsd, jnsg, jnsg.d);
					keyTips.Add(item);
					if (!flag && text.Length > 0)
					{
						num--;
						if (num <= 0)
						{
							flag = true;
						}
					}
					else
					{
						num++;
					}
					if (!flag && num > 9)
					{
						text = global::a.a("ᒙ");
						num = 9;
					}
				}
			}
			if (this.a != null)
			{
				JNSG jnsg2 = new JNSG(font, this.a.UseCompatibleTextRendering, global::a.a("ᓂᓂ"), this.a.a);
				jnsg2.b(true);
				jnsg2.a(this.a, this.a.GetKeyTipLocation(g, textRenderer, font, global::a.a("ᓂᓂ")));
				JNSCY item2 = new JNSCY(global::a.a("ᓂᓂ"), null, this.a, jnsg2, jnsg2.d);
				keyTips.Add(item2);
			}
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00027938 File Offset: 0x00025B38
		CommandBase JNSAF.GetCommandAt(int x, int y)
		{
			if (this.a.Contains(x, y))
			{
				foreach (JNSD jnsd in this.a)
				{
					if (jnsd.a.Contains(x, y))
					{
						return jnsd.a();
					}
				}
			}
			return null;
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x000279A8 File Offset: 0x00025BA8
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

		// Token: 0x06000685 RID: 1669 RVA: 0x00027A00 File Offset: 0x00025C00
		void JNSAF.RemoveControls()
		{
		}

		// Token: 0x04000429 RID: 1065
		public Rectangle a;

		// Token: 0x0400042A RID: 1066
		protected Ribbon a;

		// Token: 0x0400042B RID: 1067
		public IList<JNSD> a;

		// Token: 0x0400042C RID: 1068
		protected bool a;

		// Token: 0x0400042D RID: 1069
		private JNSD a;

		// Token: 0x0400042E RID: 1070
		protected internal JNSBE a;

		// Token: 0x0400042F RID: 1071
		protected internal JNSCD a;

		// Token: 0x04000430 RID: 1072
		internal int a;

		// Token: 0x04000431 RID: 1073
		private bool b;
	}
}
