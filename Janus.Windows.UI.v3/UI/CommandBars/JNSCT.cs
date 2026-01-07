using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using Janus.Windows.UI.Internal;
using Janus.Windows.UI.StatusBar;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000AC RID: 172
	internal class JNSCT : IMessageFilter
	{
		// Token: 0x06001346 RID: 4934 RVA: 0x00074B00 File Offset: 0x00072D00
		internal JNSCT(UICommandManager commandManager, UICommandBar dragBar, Point ptOffset)
		{
			this.a = commandManager;
			this.a = dragBar;
			this.c = this.a.PointToScreen(new Point(0, 0));
			this.a = ptOffset;
			if (this.a.I())
			{
				this.b.Y = (int)((float)this.a.Y / (float)this.a.Height * (float)this.a.FloatingSize.Height);
				this.b.X = 0;
			}
			else
			{
				this.b.X = (int)((float)this.a.X / (float)this.a.Width * (float)this.a.FloatingSize.Width);
			}
			if (this.a.L() != null && !this.a.M().m().Contains(this.a.L()))
			{
				this.a.RowIndex = this.a.RowIndex + 1;
			}
		}

		// Token: 0x06001347 RID: 4935 RVA: 0x00074C54 File Offset: 0x00072E54
		internal JNSCT(UICommandBar dragBar, ResizeMode resizeMode, Point originalPoint, Point offsetPoint)
		{
			this.a = dragBar.CommandManager;
			this.a = dragBar;
			this.a = resizeMode;
			this.b = offsetPoint;
			switch (this.a)
			{
			case ResizeMode.Top:
			case ResizeMode.Left:
				this.c = this.a.K().Location;
				break;
			case ResizeMode.Right:
			case ResizeMode.Bottom:
				this.c = new Point(this.a.K().Right, this.a.K().Bottom);
				break;
			default:
				this.c = originalPoint;
				break;
			}
			this.c = true;
			if (this.a.L() != null && !this.a.M().m().Contains(this.a.L()))
			{
				this.a.RowIndex = this.a.RowIndex + 1;
			}
		}

		// Token: 0x06001348 RID: 4936 RVA: 0x00074D80 File Offset: 0x00072F80
		public void a()
		{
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
			this.a.c(EventArgs.Empty);
			if (this.a != null)
			{
				this.a.a(false);
			}
			if (this.a != IntPtr.Zero)
			{
				JNSBI.d(this.a);
				this.a = IntPtr.Zero;
			}
			this.a.aN();
		}

		// Token: 0x06001349 RID: 4937 RVA: 0x00074E24 File Offset: 0x00073024
		private void b()
		{
			int num = this.a.al() / (this.a.aq() + 1);
			if (num < this.a.ak())
			{
				num = this.a.ak();
			}
			int i = this.a.al() / num;
			if (this.a.al() % num != 0)
			{
				i++;
			}
			while (i > this.a.aq() + 1)
			{
				num++;
				i = this.a.al() / num;
				if (this.a.al() % num != 0)
				{
					i++;
				}
			}
			this.a.FloatingSize = new Size(num, this.a.FloatingSize.Height);
			this.a.Z();
			if (this.a.al() / this.a.FloatingSize.Width < i)
			{
				this.a.Z();
			}
			this.a.K().b(null);
		}

		// Token: 0x0600134A RID: 4938 RVA: 0x00074F2A File Offset: 0x0007312A
		private void c()
		{
			this.a(this.a.aq(), 0);
		}

		// Token: 0x0600134B RID: 4939 RVA: 0x00074F40 File Offset: 0x00073140
		private void a(int A_1, int A_2)
		{
			if (A_1 > 1)
			{
				this.a.FloatingSize = new Size(this.a.al() / (this.a.aq() - 1) + A_2, this.a.FloatingSize.Height);
				this.a.Z();
				this.a.K().b(null);
				if (this.a.aq() == A_1)
				{
					this.a(A_1, A_2 + 4);
				}
			}
		}

		// Token: 0x0600134C RID: 4940 RVA: 0x00074FC4 File Offset: 0x000731C4
		private void a(Point A_1)
		{
			int num = this.a.aq();
			switch (this.a)
			{
			case ResizeMode.Top:
				if (A_1.Y > this.c.Y)
				{
					if (A_1.Y > this.a.K().Top)
					{
						int height = this.a.Height;
						this.c();
						if (num != this.a.aq())
						{
							this.a.K().Top -= this.a.Height - height;
						}
						if (this.a.K().f() != null)
						{
							this.a.K().f().Update();
						}
						this.c.Y = this.a.K().Top;
						return;
					}
				}
				else if (A_1.Y < this.c.Y && A_1.Y < this.a.K().Top)
				{
					this.c.Y = this.a.K().Top;
					int height2 = this.a.Height;
					this.b();
					if (num != this.a.aq())
					{
						this.a.K().Top -= this.a.Height - height2;
					}
					if (this.a.K().f() != null)
					{
						this.a.K().f().Update();
						return;
					}
				}
				break;
			case ResizeMode.Left:
				if (A_1.X < this.c.X)
				{
					if (A_1.X < this.a.K().Left)
					{
						int width = this.a.Width;
						this.c();
						if (num != this.a.aq())
						{
							this.a.K().Left -= this.a.Width - width;
						}
						if (this.a.K().f() != null)
						{
							this.a.K().f().Update();
						}
						this.c.X = this.a.K().Left;
						return;
					}
				}
				else if (A_1.X > this.c.X && A_1.X > this.a.K().Left)
				{
					this.c.X = this.a.K().Left;
					int width2 = this.a.Width;
					this.b();
					if (num != this.a.aq())
					{
						this.a.K().Left -= this.a.Width - width2;
					}
					if (this.a.K().f() != null)
					{
						this.a.K().f().Update();
						return;
					}
				}
				break;
			case ResizeMode.Right:
			{
				Point point = this.a.PointToScreen(new Point(this.a.Right, this.a.Top));
				if (A_1.X > this.c.X)
				{
					if (A_1.X > point.X)
					{
						this.c();
						if (this.a.K().f() != null)
						{
							this.a.K().f().Update();
						}
						this.c.X = point.X;
						return;
					}
				}
				else if (A_1.X < point.X)
				{
					this.c.X = point.X;
					this.b();
					if (this.a.K().f() != null)
					{
						this.a.K().f().Update();
						return;
					}
				}
				break;
			}
			case ResizeMode.Bottom:
			{
				Point point = this.a.PointToScreen(new Point(this.a.Left, this.a.Height));
				if (A_1.Y > this.c.Y)
				{
					if (A_1.Y > point.Y)
					{
						this.b();
						if (this.a.K().f() != null)
						{
							this.a.K().f().Update();
						}
						this.c.Y = point.Y;
						return;
					}
				}
				else if (A_1.Y < point.Y)
				{
					this.c.Y = point.Y;
					this.c();
					if (this.a.K().f() != null)
					{
						this.a.K().f().Update();
					}
				}
				break;
			}
			default:
				return;
			}
		}

		// Token: 0x0600134D RID: 4941 RVA: 0x000754B0 File Offset: 0x000736B0
		public void b(Point A_1)
		{
			this.a.j = -1;
			if (this.a.J() != null && this.a != null && this.a.Contains(A_1))
			{
				JNSBD.a(this.a, true);
				this.a.CommandBars.Remove(this.a);
				this.a.Visible = true;
				this.a();
				return;
			}
			if (this.c && this.a != ResizeMode.Floating)
			{
				this.a(A_1);
				return;
			}
			if (this.a == IntPtr.Zero)
			{
				this.a = JNSBI.d(JNSBI.a(IntPtr.Zero, 32646U));
			}
			if (!this.a && !this.a(A_1))
			{
				A_1.Y -= this.b.Y;
				A_1.X -= this.b.X;
				try
				{
					this.a.FloatingLocation = A_1;
					if (this.a.K() == null)
					{
						this.a.DockStyle = BarsDockStyle.Floating;
					}
					if (this.a.K() != null)
					{
						this.a.K().j();
						this.a.X();
						if (this.a.K().f() != null)
						{
							this.a.K().f().Update();
						}
						this.a.K().Update();
					}
					return;
				}
				catch
				{
					return;
				}
			}
			if (!this.a.u())
			{
				UIRebar uirebar = this.a.M();
				if (uirebar != null)
				{
					Point point = uirebar.PointToClient(A_1);
					this.a.a(true);
					if (this.a.I())
					{
						if (this.a.L().d() && this.b)
						{
							if (this.a)
							{
								if (this.a != IntPtr.Zero)
								{
									JNSBI.d(this.a);
									this.a = IntPtr.Zero;
								}
								this.a = JNSBI.d(JNSBI.a(IntPtr.Zero, 32644U));
							}
							else if (A_1.X < this.c.X - 7 || A_1.X > this.c.X + 7)
							{
								this.a = true;
							}
						}
						if (point.X < 0)
						{
							point.X = 0;
						}
						else if (point.X > this.a.L().a.Right)
						{
							point.X = this.a.L().a.Right;
						}
						if (!this.a)
						{
							this.a.d(new Point(point.X, this.a.ai().Y));
						}
						this.a.Location = new Point(point.X, this.a.ai().Y);
					}
					else
					{
						if (this.a.L().d() && this.b)
						{
							if (this.a)
							{
								if (this.a != IntPtr.Zero)
								{
									JNSBI.d(this.a);
									this.a = IntPtr.Zero;
								}
								this.a = JNSBI.d(JNSBI.a(IntPtr.Zero, 32644U));
							}
							else if (A_1.Y <= this.c.Y - 5 || A_1.Y >= this.c.Y + 5)
							{
								this.a = true;
							}
						}
						if (point.Y < 0)
						{
							point.Y = 0;
						}
						else if (point.Y > this.a.L().a.Bottom)
						{
							point.Y = this.a.L().a.Bottom;
						}
						if (!this.a)
						{
							this.a.d(new Point(this.a.ai().X, point.Y));
						}
						this.a.Location = new Point(this.a.ai().X, point.Y);
					}
					if (this.a.Location != this.a.ai())
					{
						this.a.d(this.a.Location);
					}
					else if (this.a.I())
					{
						this.a.e(this.a.ai().X);
					}
					else
					{
						this.a.d(this.a.ai().Y);
					}
					this.a.a(false);
					uirebar.Update();
				}
			}
		}

		// Token: 0x0600134E RID: 4942 RVA: 0x000759C4 File Offset: 0x00073BC4
		private void a(UIRebar A_1, Point A_2)
		{
			if (A_2.X < 0)
			{
				A_2.X = 0;
			}
			if (A_2.Y < 0)
			{
				A_2.Y = 0;
			}
			if (this.a.a == null)
			{
				JNSBD.a(this.a, true);
				this.a.a = this;
			}
			bool flag = false;
			int num = A_1.a(A_2.X, A_2.Y, ref flag);
			if (num >= 0)
			{
				if (this.a.L() != null)
				{
					if (num < this.a.M().m().Count)
					{
						JNST jnst = (JNST)this.a.M().m()[num];
						if (jnst.a().Count > 1)
						{
							if (this.a.I())
							{
								if (this.a.M().Dock == DockStyle.Bottom)
								{
									if (A_2.Y >= jnst.a.Bottom - 5)
									{
										flag = true;
										num++;
									}
								}
								else if (A_2.Y <= jnst.a.Top + 5)
								{
									flag = true;
								}
							}
							else if (this.a.M().Dock == DockStyle.Right)
							{
								if (A_2.X >= jnst.a.Right - 5)
								{
									flag = true;
									num++;
								}
							}
							else if (A_2.X <= jnst.a.X + 5)
							{
								flag = true;
							}
						}
						else
						{
							if (!jnst.a(this.a) && num > this.a.RowIndex)
							{
								switch (A_1.Dock)
								{
								case DockStyle.Top:
									if (A_2.Y < jnst.a.Bottom - 5)
									{
										num = this.a.RowIndex;
									}
									break;
								case DockStyle.Bottom:
									if (A_2.Y > jnst.a.Top + 5)
									{
										num = this.a.RowIndex;
									}
									break;
								case DockStyle.Left:
									if (A_2.X < jnst.a.Right - 5)
									{
										num = this.a.RowIndex;
									}
									break;
								case DockStyle.Right:
									if (A_2.X < jnst.a.X + 5)
									{
										num = this.a.RowIndex;
									}
									break;
								}
							}
							flag = false;
						}
					}
					else if (this.a.L().a().Count == 1)
					{
						num--;
					}
				}
				this.a.a(true);
				if (flag || num != this.a.RowIndex)
				{
					this.b = false;
				}
				this.a.o = flag;
				int rowIndex = this.a.RowIndex;
				this.a.RowIndex = num;
				this.a.DockStyle = A_1.b();
				if (rowIndex != this.a.RowIndex && this.a.L() != null)
				{
					this.a.L().e();
				}
				this.a.a(false);
			}
		}

		// Token: 0x0600134F RID: 4943 RVA: 0x00075CD4 File Offset: 0x00073ED4
		private bool a(Point A_1)
		{
			if (this.a.u)
			{
				return false;
			}
			Point point;
			Rectangle rectangle;
			if (this.a.M() != null)
			{
				point = this.a.M().PointToClient(A_1);
				rectangle = this.a.M().ClientRectangle;
				rectangle.Inflate(4, 4);
				if (rectangle.Contains(point))
				{
					if (!this.a.M().c)
					{
						if (point.X > this.a.M().Width)
						{
							point.X = this.a.M().Width;
						}
					}
					else if (point.Y > this.a.M().Height)
					{
						point.Y = this.a.M().Height;
					}
					this.a(this.a.M(), point);
					return true;
				}
			}
			if (this.a.TopRebar.v())
			{
				point = this.a.TopRebar.PointToClient(A_1);
				rectangle = this.a.TopRebar.ClientRectangle;
				rectangle.Height += 10;
			}
			else
			{
				rectangle = this.a.ContainerControl.DisplayRectangle;
				rectangle.Height = 10;
				point = this.a.ContainerControl.PointToClient(A_1);
			}
			if (rectangle.Contains(point))
			{
				this.a(this.a.TopRebar, point);
				return true;
			}
			if (this.a.LeftRebar.v())
			{
				point = this.a.LeftRebar.PointToClient(A_1);
				rectangle = this.a.LeftRebar.ClientRectangle;
				rectangle.Width += 10;
			}
			else
			{
				rectangle = this.a.ContainerControl.DisplayRectangle;
				rectangle.Width = 10;
				point = this.a.ContainerControl.PointToClient(A_1);
			}
			if (rectangle.Contains(point))
			{
				this.a(this.a.LeftRebar, point);
				return true;
			}
			if (this.a.BottomRebar.v())
			{
				point = this.a.BottomRebar.PointToClient(A_1);
				rectangle = this.a.BottomRebar.ClientRectangle;
				rectangle.Y -= 10;
				rectangle.Height += 10;
			}
			else
			{
				rectangle = this.a.ContainerControl.DisplayRectangle;
				rectangle.Y = rectangle.Bottom - 10;
				rectangle.Height = 10;
				foreach (object obj in this.a.ContainerControl.Controls)
				{
					Control control = (Control)obj;
					if (control.Dock == DockStyle.Bottom && (control is UIStatusBar || control is StatusBar))
					{
						rectangle.Y -= control.Height;
					}
				}
				point = this.a.ContainerControl.PointToClient(A_1);
			}
			if (rectangle.Contains(point))
			{
				this.a(this.a.BottomRebar, point);
				return true;
			}
			if (this.a.RightRebar.v())
			{
				point = this.a.RightRebar.PointToClient(A_1);
				rectangle = this.a.RightRebar.ClientRectangle;
				rectangle.X -= 10;
				rectangle.Width += 10;
			}
			else
			{
				rectangle = this.a.ContainerControl.DisplayRectangle;
				rectangle.X = rectangle.Right - 10;
				rectangle.Width = 10;
				point = this.a.ContainerControl.PointToClient(A_1);
			}
			if (rectangle.Contains(point))
			{
				this.a(this.a.RightRebar, point);
				return true;
			}
			return false;
		}

		// Token: 0x06001350 RID: 4944 RVA: 0x000760CC File Offset: 0x000742CC
		bool IMessageFilter.PreFilterMessage(ref Message m)
		{
			int msg = m.Msg;
			if (msg > 28)
			{
				switch (msg)
				{
				case 161:
				case 164:
				case 167:
				case 171:
					break;
				case 162:
				case 165:
				case 168:
				case 172:
					return true;
				case 163:
				case 166:
				case 169:
				case 170:
					return false;
				default:
					if (msg != 256)
					{
						switch (msg)
						{
						case 516:
						case 519:
						case 523:
							break;
						case 517:
						case 520:
						case 524:
							return true;
						case 518:
						case 521:
						case 522:
							return false;
						default:
							return false;
						}
					}
					else
					{
						if ((int)m.WParam == 27)
						{
							this.a();
							return false;
						}
						return false;
					}
					break;
				}
				this.a();
				return false;
			}
			if (msg == 6 || msg == 28)
			{
				this.a();
			}
			return false;
		}

		// Token: 0x04000745 RID: 1861
		private UICommandBar a;

		// Token: 0x04000746 RID: 1862
		internal UICommandManager a;

		// Token: 0x04000747 RID: 1863
		private IntPtr a = IntPtr.Zero;

		// Token: 0x04000748 RID: 1864
		private bool a;

		// Token: 0x04000749 RID: 1865
		private bool b = true;

		// Token: 0x0400074A RID: 1866
		private Point a = Point.Empty;

		// Token: 0x0400074B RID: 1867
		internal JNSCZ a;

		// Token: 0x0400074C RID: 1868
		internal Rectangle a = Rectangle.Empty;

		// Token: 0x0400074D RID: 1869
		internal Point b = Point.Empty;

		// Token: 0x0400074E RID: 1870
		private bool c;

		// Token: 0x0400074F RID: 1871
		private ResizeMode a;

		// Token: 0x04000750 RID: 1872
		private Point c = Point.Empty;
	}
}
