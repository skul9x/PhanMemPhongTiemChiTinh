using System;
using System.Collections;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000096 RID: 150
	internal class JNSL : JNSK, IMessageFilter
	{
		// Token: 0x0600117E RID: 4478 RVA: 0x00067B56 File Offset: 0x00065D56
		internal JNSL(UIPanelGroup panelGroup, JNSL.TileOrientation tileOrientation) : base(panelGroup)
		{
			this.a = tileOrientation;
			this.a = -1;
			this.a = null;
		}

		// Token: 0x0600117F RID: 4479 RVA: 0x00067B74 File Offset: 0x00065D74
		internal override bool ShouldDragGroup()
		{
			return base.a().Count == 1 && this.a.a == null && this.a.DockState == PanelDockState.Floating;
		}

		// Token: 0x06001180 RID: 4480 RVA: 0x00067BA4 File Offset: 0x00065DA4
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 168)
			{
				if (msg <= 162)
				{
					if (msg == 15)
					{
						this.a();
						return false;
					}
					if (msg != 162)
					{
						return false;
					}
				}
				else if (msg != 165 && msg != 168)
				{
					return false;
				}
			}
			else if (msg <= 256)
			{
				if (msg != 172)
				{
					if (msg != 256)
					{
						return false;
					}
					if ((int)m.WParam == 27)
					{
						this.a(0, 0, true);
						return false;
					}
					return false;
				}
			}
			else if (msg != 517 && msg != 520 && msg != 524)
			{
				return false;
			}
			return true;
		}

		// Token: 0x06001181 RID: 4481 RVA: 0x00067C42 File Offset: 0x00065E42
		private new bool a()
		{
			return this.a == JNSL.TileOrientation.Vertical;
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x00067C4D File Offset: 0x00065E4D
		internal override bool AcceptsGroups
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001183 RID: 4483 RVA: 0x00067C50 File Offset: 0x00065E50
		internal override bool ProcessMouseDown(MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				this.a = this.a(e.X, e.Y);
				if (this.a != -1)
				{
					this.a(e.X, e.Y);
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001184 RID: 4484 RVA: 0x00067CA0 File Offset: 0x00065EA0
		internal override void ProcessChildDropInfo(PanelDropInfo dropInfo)
		{
			if (dropInfo.a && dropInfo.a == this.a.GroupStyle)
			{
				dropInfo.a = false;
				dropInfo.a = dropInfo.a.A() + dropInfo.a;
				dropInfo.a = this.a;
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x00067CF3 File Offset: 0x00065EF3
		internal override bool IsTab
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x00067CF6 File Offset: 0x00065EF6
		internal override bool HasCaption
		{
			get
			{
				return this.a.H() && base.a().Count > 1;
			}
		}

		// Token: 0x06001187 RID: 4487 RVA: 0x00067D15 File Offset: 0x00065F15
		internal override bool ProcessMouseMove(MouseEventArgs e)
		{
			if (this.a != -1)
			{
				this.b(e.X, e.Y);
				return false;
			}
			return true;
		}

		// Token: 0x06001188 RID: 4488 RVA: 0x00067D35 File Offset: 0x00065F35
		internal override bool ProcessMouseUp(MouseEventArgs e)
		{
			if (this.a != -1)
			{
				this.a(e.X, e.Y, false);
				return false;
			}
			return true;
		}

		// Token: 0x06001189 RID: 4489 RVA: 0x00067D58 File Offset: 0x00065F58
		internal override void ProcessPaint(PaintEventArgs e)
		{
			if (this.a != null)
			{
				UIPanelManager uipanelManager = null;
				if (this.a != null)
				{
					uipanelManager = this.a.PanelManager;
				}
				if (uipanelManager != null)
				{
					JNSAH jnsah = uipanelManager.j();
					foreach (JNSL.a a in this.a)
					{
						jnsah.DrawBackground(e.Graphics, this.a, a.a);
					}
				}
			}
		}

		// Token: 0x0600118A RID: 4490 RVA: 0x00067DCD File Offset: 0x00065FCD
		internal override bool ProcessCaptionDoubleClick(UIPanelBase panel)
		{
			return false;
		}

		// Token: 0x0600118B RID: 4491 RVA: 0x00067DD0 File Offset: 0x00065FD0
		internal override void OnPanelResize(UIPanelBase panel)
		{
			if (!base.a().Contains(panel))
			{
				return;
			}
			if (base.a().Count < 1)
			{
				this.RefreshGroupLayout();
				return;
			}
			if (this.DisplayRectangle.IsEmpty)
			{
				return;
			}
			int num = 0;
			foreach (object obj in base.a())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				num += uipanelBase.av();
			}
			int num2 = 0;
			if (this.a())
			{
				num2 = this.DisplayRectangle.Width;
			}
			else
			{
				num2 = this.DisplayRectangle.Height;
			}
			num2 -= this.a.j() * (base.a().Count - 1);
			float num3 = (float)num2 / (float)num;
			foreach (object obj2 in base.a())
			{
				UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
				uipanelBase2.a((int)((float)uipanelBase2.av() * num3));
			}
			num = 0;
			foreach (object obj3 in base.a())
			{
				UIPanelBase uipanelBase3 = (UIPanelBase)obj3;
				num += uipanelBase3.av();
			}
			if (num != num2)
			{
				panel.a(panel.av() - (num - num2));
			}
			int a_ = base.a().IndexOf(panel);
			UIPanelBase uipanelBase4 = this.a(a_, true);
			if (uipanelBase4 == null)
			{
				uipanelBase4 = this.a(a_, false);
			}
			if (uipanelBase4 == null)
			{
				this.RefreshGroupLayout();
				return;
			}
			int num4;
			if (this.a())
			{
				num4 = panel.Width;
			}
			else
			{
				num4 = panel.Height;
			}
			num = panel.av() + uipanelBase4.av();
			panel.a(num4);
			uipanelBase4.a(num - num4);
			this.RefreshGroupLayout();
		}

		// Token: 0x0600118C RID: 4492 RVA: 0x00067FF4 File Offset: 0x000661F4
		private new UIPanelBase a(int A_1, bool A_2)
		{
			int num = -1;
			for (int i = A_1 + 1; i < base.a().Count; i++)
			{
				UIPanelBase uipanelBase = (UIPanelBase)base.a()[i];
				if (A_2 || uipanelBase.ap())
				{
					num = i;
					break;
				}
			}
			if (num == -1)
			{
				for (int j = A_1 - 1; j >= 0; j--)
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)base.a()[j];
					if (A_2 || uipanelBase2.ap())
					{
						num = j;
						break;
					}
				}
			}
			if (num == -1)
			{
				return null;
			}
			return (UIPanelBase)base.a()[num];
		}

		// Token: 0x0600118D RID: 4493 RVA: 0x00068088 File Offset: 0x00066288
		internal override void RefreshGroupLayout()
		{
			if (base.a().Count == 0 || this.DisplayRectangle.Size.IsEmpty)
			{
				return;
			}
			base.c();
			int[] array = new int[base.a().Count];
			this.a = new JNSL.a[base.a().Count - 1];
			int num = this.a.Length * this.a.j();
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			bool flag = true;
			int num5 = 0;
			foreach (object obj in base.a())
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (uipanelBase.av() <= -1)
				{
					num5++;
				}
				else
				{
					num2 += uipanelBase.av();
				}
			}
			if (num2 == 0)
			{
				num2 = this.a(this.DisplayRectangle.Size) - num;
			}
			if (num5 > 0)
			{
				int num6 = this.a.Panels.Count - num5;
				int a_ = this.a(this.DisplayRectangle.Size) / base.a().Count;
				if (num6 > 0)
				{
					a_ = num2 / num6;
				}
				foreach (object obj2 in ((IEnumerable)this.a.Panels))
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
					if (uipanelBase2.av() <= -1)
					{
						uipanelBase2.a(a_);
					}
				}
			}
			num2 = 0;
			foreach (object obj3 in base.a())
			{
				UIPanelBase uipanelBase3 = (UIPanelBase)obj3;
				int num7 = this.a(uipanelBase3.GetMinimumSize());
				if (num7 < 0)
				{
					num7 = 0;
				}
				num3 += num7;
				if (flag)
				{
					int num8 = this.a(uipanelBase3.GetMaximumSize());
					if (num8 <= 0)
					{
						flag = false;
					}
					else
					{
						num4 += num8;
					}
				}
				num2 += uipanelBase3.av();
			}
			int num9 = this.a(this.DisplayRectangle.Size) - num - num3;
			int num10 = 0;
			if (num9 < 0)
			{
				for (int i = 0; i < base.a().Count; i++)
				{
					UIPanelBase uipanelBase4 = base.a()[i] as UIPanelBase;
					array[i] = this.a(uipanelBase4.GetMinimumSize());
				}
			}
			else
			{
				for (int j = 0; j < base.a().Count; j++)
				{
					UIPanelBase uipanelBase5 = (UIPanelBase)base.a()[j];
					array[j] = uipanelBase5.av();
					int num11 = this.a(uipanelBase5.GetMinimumSize());
					int num12 = this.a(uipanelBase5.GetMaximumSize());
					if (num11 < 0)
					{
						num11 = 0;
					}
					int num13;
					if (num2 > 0)
					{
						num13 = (int)Math.Floor((double)((float)uipanelBase5.av() / (float)num2 * (float)(num9 + num3)));
					}
					else
					{
						num13 = 0;
					}
					num13 -= num11;
					if (num13 < 0)
					{
						num13 = 0;
					}
					if (uipanelBase5.ap())
					{
						if (num12 > 0 && num12 < num11 + num13)
						{
							num10 += num12 - num11;
							array[j] = num12;
						}
						else if (num13 > 0)
						{
							array[j] = num11 + num13;
							num10 += num13;
						}
						else
						{
							array[j] = num11;
						}
					}
					else if (array[j] > num11)
					{
						num10 += array[j] - num11;
					}
					else
					{
						array[j] = num11;
					}
				}
				int num14 = 0;
				int num15 = num10;
				if (num10 > num9)
				{
					int num16 = -1;
					while (num10 != num9)
					{
						if (num14 >= base.a().Count)
						{
							if (num10 == num15)
							{
								break;
							}
							num15 = num10;
							num14 = 0;
						}
						UIPanelBase uipanelBase6 = (UIPanelBase)base.a()[num14];
						if (uipanelBase6.ap())
						{
							int num17 = this.a(uipanelBase6.GetMinimumSize());
							int num18 = array[num14] + num16;
							if (num18 >= num17)
							{
								array[num14] = num18;
								num10 += num16;
							}
						}
						num14++;
					}
					int num19 = -1;
					for (int k = base.a().Count - 1; k >= 0; k--)
					{
						if (((UIPanelBase)base.a()[k]).ap())
						{
							num19 = k;
							break;
						}
					}
					if (num19 == -1)
					{
						num19 = base.a().Count - 1;
					}
					array[num19] += num9 - num10;
				}
				else
				{
					int num16 = 1;
					while (num10 != num9)
					{
						if (num14 >= base.a().Count)
						{
							if (num10 == num15)
							{
								break;
							}
							num15 = num10;
							num14 = 0;
						}
						UIPanelBase uipanelBase7 = (UIPanelBase)base.a()[num14];
						if (uipanelBase7.ap())
						{
							int num20 = this.a(uipanelBase7.GetMaximumSize());
							int num21 = this.a(uipanelBase7.GetMinimumSize());
							int num22 = array[num14] + num16;
							if (num20 <= 0)
							{
								if (num22 >= num21)
								{
									array[num14] = num22;
									num10 += num16;
								}
							}
							else if (num22 <= num20 && num22 >= num21)
							{
								array[num14] = num22;
								num10 += num16;
							}
						}
						num14++;
					}
					int num23 = -1;
					for (int l = base.a().Count - 1; l >= 0; l--)
					{
						if (((UIPanelBase)base.a()[l]).ap())
						{
							num23 = l;
							break;
						}
					}
					if (num23 == -1)
					{
						num23 = base.a().Count - 1;
					}
					array[num23] += num9 - num10;
				}
			}
			int num24;
			if (this.a())
			{
				num24 = this.DisplayRectangle.X;
			}
			else
			{
				num24 = this.DisplayRectangle.Y;
			}
			for (int m = 0; m < base.a().Count; m++)
			{
				UIPanelBase uipanelBase8 = (UIPanelBase)base.a()[m];
				if (this.a())
				{
					uipanelBase8.Bounds = new Rectangle(num24, this.DisplayRectangle.Y, array[m], this.DisplayRectangle.Height);
				}
				else
				{
					uipanelBase8.Bounds = new Rectangle(this.DisplayRectangle.X, num24, this.DisplayRectangle.Width, array[m]);
				}
				num24 += this.a(uipanelBase8.Size);
				if (m < this.a.Length)
				{
					Rectangle bounds;
					if (this.a())
					{
						bounds = new Rectangle(num24, this.DisplayRectangle.Y, this.a.j(), this.DisplayRectangle.Height);
					}
					else
					{
						bounds = new Rectangle(this.DisplayRectangle.X, num24, this.DisplayRectangle.Width, this.a.j());
					}
					this.a[m] = new JNSL.a(bounds, uipanelBase8, (UIPanelBase)base.a()[m + 1]);
					num24 += this.a.j();
				}
			}
			base.b();
		}

		// Token: 0x0600118E RID: 4494 RVA: 0x000687E8 File Offset: 0x000669E8
		private new int a(Size A_1)
		{
			if (this.a())
			{
				return A_1.Width;
			}
			return A_1.Height;
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600118F RID: 4495 RVA: 0x00068804 File Offset: 0x00066A04
		internal override Size MinimumSize
		{
			get
			{
				int num = 0;
				int num2 = -1;
				if (!this.a())
				{
					num = -1;
					num2 = 0;
					using (IEnumerator enumerator = base.a().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UIPanelBase uipanelBase = (UIPanelBase)obj;
							Size minimumSize = uipanelBase.GetMinimumSize();
							num2 += minimumSize.Height;
							if (num < minimumSize.Width)
							{
								num = minimumSize.Width;
							}
						}
						goto IL_D1;
					}
				}
				foreach (object obj2 in base.a())
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
					Size minimumSize2 = uipanelBase2.GetMinimumSize();
					num += minimumSize2.Width;
					if (num2 < minimumSize2.Height)
					{
						num2 = minimumSize2.Height;
					}
				}
				IL_D1:
				num += (base.a().Count - 1) * this.a.j();
				if (num2 > 0)
				{
					num2 += this.a.d();
				}
				return new Size(num, num2);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06001190 RID: 4496 RVA: 0x00068934 File Offset: 0x00066B34
		internal override Size MaximumSize
		{
			get
			{
				int num = 0;
				int num2 = 0;
				bool flag = base.a().Count > 0;
				foreach (object obj in base.a())
				{
					UIPanelBase uipanelBase = (UIPanelBase)obj;
					Size maximumSize = uipanelBase.GetMaximumSize();
					if (flag)
					{
						if (maximumSize.Width == 0)
						{
							flag = false;
						}
						else
						{
							num += maximumSize.Width;
						}
					}
					if (num2 > maximumSize.Height || num2 == 0)
					{
						num2 = maximumSize.Height;
					}
				}
				if (flag)
				{
					num += (base.a().Count - 1) * this.a.j();
					if (num2 > 0)
					{
						num2 += this.a.d();
					}
				}
				return new Size(num, num2);
			}
		}

		// Token: 0x06001191 RID: 4497 RVA: 0x00068A10 File Offset: 0x00066C10
		internal override Cursor GetCursor(Point pt)
		{
			if (this.a != null)
			{
				int num = this.a(pt.X, pt.Y);
				if (num != -1)
				{
					if (this.a())
					{
						return Cursors.VSplit;
					}
					return Cursors.HSplit;
				}
			}
			return base.GetCursor(pt);
		}

		// Token: 0x06001192 RID: 4498 RVA: 0x00068A5C File Offset: 0x00066C5C
		protected new int a(int A_1, int A_2)
		{
			if (this.a != null)
			{
				for (int i = 0; i < this.a.Length; i++)
				{
					JNSL.a a = this.a[i];
					if (a.a.Contains(A_1, A_2) && a.a.ap() && a.b.ap())
					{
						return i;
					}
				}
			}
			return -1;
		}

		// Token: 0x06001193 RID: 4499 RVA: 0x00068AC8 File Offset: 0x00066CC8
		private new void a(int A_1, int A_2)
		{
			this.a = this.a(A_1, A_2);
			if (this.a == -1)
			{
				return;
			}
			JNSL.a a = this.a[this.a];
			if (!this.a())
			{
				Rectangle rectangle = new Rectangle(this.DisplayRectangle.Left, a.a.Top, this.DisplayRectangle.Width, a.a.Height + a.b.Height);
				Rectangle rectangle2 = rectangle;
				int height = a.a.GetMaximumSize().Height;
				if (height > 0 && height < rectangle2.Height)
				{
					rectangle2.Height = height;
				}
				int height2 = a.a.GetMinimumSize().Height;
				if (height2 > 0)
				{
					rectangle2.Y += height2;
					rectangle2.Height -= height2;
				}
				rectangle2.Height += a.a.Height;
				Rectangle rectangle3 = rectangle;
				height = a.b.GetMaximumSize().Height;
				if (height > 0 && height < rectangle3.Height)
				{
					rectangle3.Y = rectangle3.Bottom - height;
					rectangle3.Height = height;
				}
				height2 = a.b.GetMinimumSize().Height;
				if (height2 > 0)
				{
					rectangle3.Height -= height2;
				}
				rectangle3.Height += a.a.Height;
				this.a = Rectangle.Intersect(rectangle2, rectangle3);
				if (this.a.IsEmpty)
				{
					this.a = a.a;
				}
			}
			else
			{
				Rectangle rectangle4 = new Rectangle(a.a.Left, this.DisplayRectangle.Top, a.a.Width + a.b.Width, this.DisplayRectangle.Height);
				Rectangle rectangle5 = rectangle4;
				int width = a.a.GetMaximumSize().Width;
				if (width > 0 && width < rectangle5.Width)
				{
					rectangle5.Width = width;
				}
				int width2 = a.a.GetMinimumSize().Width;
				if (width2 > 0)
				{
					rectangle5.X += width2;
					rectangle5.Width -= width2;
				}
				rectangle5.Width += a.a.Width;
				Rectangle rectangle6 = rectangle4;
				width = a.b.GetMaximumSize().Width;
				if (width > 0 && width < rectangle6.Width)
				{
					rectangle6.X = rectangle6.Right - width;
					rectangle6.Width = width;
				}
				width2 = a.b.GetMinimumSize().Width;
				if (width2 > 0)
				{
					rectangle6.Width -= width2;
				}
				rectangle6.Width += a.a.Width;
				this.a = Rectangle.Intersect(rectangle5, rectangle6);
				if (this.a.IsEmpty)
				{
					this.a = a.a;
				}
			}
			this.a.Location = this.a.PointToScreen(this.a.Location);
			this.b = a.a;
			this.b.Location = this.a.PointToScreen(this.b.Location);
			JNSN.a(this.b, this.a.j());
			this.a = this.b.Location;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.AddMessageFilter(this);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06001194 RID: 4500 RVA: 0x00068EC0 File Offset: 0x000670C0
		private new Rectangle a(int A_1, int A_2)
		{
			Point point = this.a.PointToScreen(new Point(A_1, A_2));
			Rectangle empty = Rectangle.Empty;
			if (!this.a())
			{
				int num = point.Y - this.a.j() / 2;
				if (num < this.a.Y)
				{
					num = this.a.Y;
				}
				else if (num + this.a.j() > this.a.Bottom)
				{
					num = this.a.Bottom - this.a.j();
				}
				empty = new Rectangle(this.a.X, num, this.a.Width, this.a.j());
			}
			else
			{
				int num = point.X - this.a.j() / 2;
				if (num < this.a.Left)
				{
					num = this.a.Left;
				}
				else if (num + this.a.j() > this.a.Right)
				{
					num = this.a.Right - this.a.j();
				}
				empty = new Rectangle(num, this.a.Y, this.a.j(), this.a.Height);
			}
			return empty;
		}

		// Token: 0x06001195 RID: 4501 RVA: 0x00069014 File Offset: 0x00067214
		private void b(int A_1, int A_2)
		{
			Rectangle left = this.a(A_1, A_2);
			if (left != this.b)
			{
				if (!this.a)
				{
					JNSN.a(this.b, this.a.j());
				}
				this.b = left;
				JNSN.a(this.b, this.a.j());
				this.a = false;
				return;
			}
			if (this.a)
			{
				JNSN.a(this.b, this.a.j());
				this.a = false;
			}
		}

		// Token: 0x06001196 RID: 4502 RVA: 0x000690A0 File Offset: 0x000672A0
		internal new void a()
		{
			if (!this.a)
			{
				JNSN.a(this.b, this.a.j());
				this.a = true;
			}
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x000690C8 File Offset: 0x000672C8
		internal new void a(int A_1, int A_2, bool A_3)
		{
			this.a();
			if (!A_3)
			{
				JNSL.a a = this.a[this.a];
				if (this.a.PanelManager != null)
				{
					this.a.PanelManager.aa();
				}
				base.c();
				if (!this.a())
				{
					int num = a.a.Height;
					num += this.b.Y - this.a.Y;
					a.a.Height = num;
					num = a.b.Height;
					num += this.a.Y - this.b.Y;
					a.b.Height = num;
					using (IEnumerator enumerator = base.a().GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							object obj = enumerator.Current;
							UIPanelBase uipanelBase = (UIPanelBase)obj;
							uipanelBase.a(uipanelBase.Height);
						}
						goto IL_1B7;
					}
				}
				int num2 = a.a.Width;
				num2 += this.b.X - this.a.X;
				a.a.Width = num2;
				num2 = a.b.Width;
				num2 += this.a.X - this.b.X;
				a.b.Width = num2;
				foreach (object obj2 in base.a())
				{
					UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
					uipanelBase2.a(uipanelBase2.Width);
				}
				IL_1B7:
				base.b();
				this.RefreshGroupLayout();
				if (this.a.PanelManager != null)
				{
					this.a.PanelManager.ab();
				}
			}
			else
			{
				JNSBD.a(this.a, false);
			}
			this.a = Rectangle.Empty;
			this.a = -1;
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			try
			{
				Application.RemoveMessageFilter(this);
			}
			catch
			{
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			this.b = Rectangle.Empty;
			this.a = false;
		}

		// Token: 0x040006B4 RID: 1716
		private new JNSL.TileOrientation a;

		// Token: 0x040006B5 RID: 1717
		protected new JNSL.a[] a;

		// Token: 0x040006B6 RID: 1718
		private new int a;

		// Token: 0x040006B7 RID: 1719
		private new Rectangle a;

		// Token: 0x040006B8 RID: 1720
		private new Rectangle b;

		// Token: 0x040006B9 RID: 1721
		private new Point a;

		// Token: 0x040006BA RID: 1722
		private new bool a;

		// Token: 0x02000097 RID: 151
		internal new struct a
		{
			// Token: 0x06001198 RID: 4504 RVA: 0x00069340 File Offset: 0x00067540
			internal a(Rectangle bounds, UIPanelBase panel1, UIPanelBase panel2)
			{
				this.a = bounds;
				this.a = panel1;
				this.b = panel2;
			}

			// Token: 0x040006BB RID: 1723
			internal Rectangle a;

			// Token: 0x040006BC RID: 1724
			internal UIPanelBase a;

			// Token: 0x040006BD RID: 1725
			internal UIPanelBase b;
		}

		// Token: 0x02000098 RID: 152
		internal enum TileOrientation
		{
			// Token: 0x040006BF RID: 1727
			Vertical,
			// Token: 0x040006C0 RID: 1728
			Horizontal
		}
	}
}
