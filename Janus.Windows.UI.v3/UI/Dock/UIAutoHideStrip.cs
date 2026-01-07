using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Janus.Windows.Common;
using Janus.Windows.UI.Dock.Internal;

namespace Janus.Windows.UI.Dock
{
	// Token: 0x02000041 RID: 65
	[ToolboxItem(false)]
	public class UIAutoHideStrip : Control, ISupportVisualStyles
	{
		// Token: 0x06000D5F RID: 3423 RVA: 0x0004BD0C File Offset: 0x00049F0C
		internal UIAutoHideStrip(UIPanelManager panelManager, AutoHideStripDock autoHideDock)
		{
			base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
			base.SetStyle(ControlStyles.UserPaint, true);
			base.SetStyle(ControlStyles.Selectable, false);
			this.a = panelManager;
			this.a = autoHideDock;
			switch (this.a)
			{
			case AutoHideStripDock.Left:
				this.Dock = DockStyle.Left;
				break;
			case AutoHideStripDock.Top:
				this.Dock = DockStyle.Top;
				break;
			case AutoHideStripDock.Bottom:
				this.Dock = DockStyle.Bottom;
				break;
			case AutoHideStripDock.Right:
				this.Dock = DockStyle.Right;
				break;
			}
			this.a = new ArrayList();
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000D60 RID: 3424 RVA: 0x0004BDA5 File Offset: 0x00049FA5
		// (set) Token: 0x06000D61 RID: 3425 RVA: 0x0004BDAD File Offset: 0x00049FAD
		string ISupportVisualStyles.ColorScheme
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x06000D62 RID: 3426 RVA: 0x0004BDC4 File Offset: 0x00049FC4
		// (set) Token: 0x06000D63 RID: 3427 RVA: 0x0004BDCC File Offset: 0x00049FCC
		VisualStyleManager ISupportVisualStyles.VisualStyleManager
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
					this.a();
				}
			}
		}

		// Token: 0x06000D64 RID: 3428 RVA: 0x0004BDE4 File Offset: 0x00049FE4
		private void a()
		{
			if (this.a != null)
			{
				foreach (object obj in this.a)
				{
					UIPanelBase ctl = (UIPanelBase)obj;
					this.a.AddControl(ctl, true);
				}
			}
		}

		// Token: 0x06000D65 RID: 3429 RVA: 0x0004BE4C File Offset: 0x0004A04C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing && this.a != null)
				{
					foreach (object obj in this.a)
					{
						UIPanelBase uipanelBase = (UIPanelBase)obj;
						uipanelBase.Dispose();
					}
				}
			}
			catch
			{
			}
			base.Dispose(disposing);
		}

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x06000D66 RID: 3430 RVA: 0x0004BEC8 File Offset: 0x0004A0C8
		[DefaultValue(AutoHideStripDock.Left)]
		[Localizable(false)]
		public AutoHideStripDock AutoHideDock
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000D67 RID: 3431 RVA: 0x0004BED0 File Offset: 0x0004A0D0
		private void b()
		{
			this.a = new Timer();
			this.a.Interval = 500;
			this.a.Tick += this.a;
			this.a.Start();
		}

		// Token: 0x06000D68 RID: 3432 RVA: 0x0004BF10 File Offset: 0x0004A110
		private void c()
		{
			try
			{
				if (this.a != null)
				{
					Timer timer = this.a;
					this.a = null;
					timer.Stop();
					timer.Tick -= this.a;
					if (timer != null)
					{
						timer.Dispose();
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D69 RID: 3433 RVA: 0x0004BF6C File Offset: 0x0004A16C
		private void a(object A_1, EventArgs A_2)
		{
			if (this.a != null)
			{
				this.a(this.a, false);
			}
		}

		// Token: 0x06000D6A RID: 3434 RVA: 0x0004BF83 File Offset: 0x0004A183
		internal void d()
		{
			this.a = null;
		}

		// Token: 0x06000D6B RID: 3435 RVA: 0x0004BF8C File Offset: 0x0004A18C
		internal void e()
		{
			if (this.a != null)
			{
				this.a.a(false);
			}
		}

		// Token: 0x06000D6C RID: 3436 RVA: 0x0004BFA4 File Offset: 0x0004A1A4
		internal UIPanelBase a(UIPanelBase A_1)
		{
			if (A_1 != null && A_1.ParentGroup != null && A_1.ParentGroup.AutoHide && A_1.ParentGroup.StaticGroup && A_1.ParentGroup.k() && A_1.ParentGroup.SelectedPanel == A_1)
			{
				return A_1.ParentGroup;
			}
			return A_1;
		}

		// Token: 0x06000D6D RID: 3437 RVA: 0x0004BFFC File Offset: 0x0004A1FC
		internal void a(UIPanelBase A_1, bool A_2)
		{
			if (A_1 != null && A_1.ParentGroup != null && A_1.ParentGroup.AutoHide)
			{
				if (A_1.ParentGroup.SelectedPanel != A_1 && A_1.ParentGroup.k())
				{
					if (this.a != null && this.a.e() == A_1.ParentGroup)
					{
						if (A_1.ParentGroup.SelectedPanel.Focused)
						{
							A_1.ParentGroup.SelectedPanel = A_1;
							A_1.Activate();
						}
						else
						{
							A_1.ParentGroup.SelectedPanel = A_1;
						}
					}
					else
					{
						A_1.ParentGroup.SelectedPanel = A_1;
					}
				}
				else
				{
					A_1.ParentGroup.SelectedPanel = A_1;
				}
			}
			A_1 = this.a(A_1);
			if (this.a == null || this.a.e() != A_1)
			{
				this.a.G();
			}
			if (this.a == null)
			{
				foreach (object obj in this.c)
				{
					JNSAM jnsam = (JNSAM)obj;
					foreach (object obj2 in ((IEnumerable)jnsam))
					{
						JNSAN jnsan = (JNSAN)obj2;
						if (jnsan.a().ParentGroup == A_1.ParentGroup)
						{
							jnsan.a().a(false);
						}
					}
				}
				A_1.a(true);
				this.i();
				if (A_1.ParentGroup != null && A_1.ParentGroup.AutoHide && A_1.ParentGroup.SelectedPanel != A_1 && A_1.ParentGroup.k())
				{
					A_1.ParentGroup.SelectedPanel = A_1;
				}
				this.a = new JNSCM(this.a, A_1, this);
				this.a.a(true, A_2);
			}
		}

		// Token: 0x06000D6E RID: 3438 RVA: 0x0004C1F4 File Offset: 0x0004A3F4
		internal void f()
		{
			if (this.a != null)
			{
				this.a.a(false);
			}
		}

		// Token: 0x06000D6F RID: 3439 RVA: 0x0004C20C File Offset: 0x0004A40C
		protected override void OnMouseDown(MouseEventArgs e)
		{
			this.b(null);
			if (e.Button == MouseButtons.Left)
			{
				JNSAN jnsan = this.a(e.X, e.Y);
				if (jnsan != null && jnsan.a().Enabled)
				{
					jnsan.a().Activate();
					if (!jnsan.a().ContainsFocus)
					{
						jnsan.a().Focus();
					}
				}
			}
			base.OnMouseDown(e);
		}

		// Token: 0x06000D70 RID: 3440 RVA: 0x0004C27C File Offset: 0x0004A47C
		protected override void OnMouseMove(MouseEventArgs e)
		{
			Form form = JNSBD.a(this);
			if (e.Button == MouseButtons.None && form != null && (form.ContainsFocus || form.ActiveControl == this.a.ContainerControl))
			{
				UIPanelBase uipanelBase = this.PanelFromPoint(e.X, e.Y);
				if (uipanelBase != null && !uipanelBase.Enabled)
				{
					uipanelBase = null;
				}
				this.b(uipanelBase);
			}
			base.OnMouseMove(e);
		}

		// Token: 0x06000D71 RID: 3441 RVA: 0x0004C2E4 File Offset: 0x0004A4E4
		protected override void OnMouseLeave(EventArgs e)
		{
			this.b(null);
			base.OnMouseLeave(e);
		}

		// Token: 0x06000D72 RID: 3442 RVA: 0x0004C2F4 File Offset: 0x0004A4F4
		protected override void OnSystemColorsChanged(EventArgs e)
		{
			base.OnSystemColorsChanged(e);
			base.Invalidate();
		}

		// Token: 0x06000D73 RID: 3443 RVA: 0x0004C304 File Offset: 0x0004A504
		private void g()
		{
			this.b = new ArrayList();
			foreach (object obj in this.a)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj;
				if (!uipanelBase.Closed && UIPanelManager.l(uipanelBase))
				{
					if (uipanelBase is UIPanelGroup)
					{
						UIPanelGroup uipanelGroup = (UIPanelGroup)uipanelBase;
						if (uipanelGroup.k())
						{
							using (IEnumerator enumerator2 = ((IEnumerable)uipanelGroup.Panels).GetEnumerator())
							{
								while (enumerator2.MoveNext())
								{
									object obj2 = enumerator2.Current;
									UIPanelBase uipanelBase2 = (UIPanelBase)obj2;
									if (!uipanelBase2.Closed)
									{
										this.b.Add(uipanelBase2);
									}
								}
								continue;
							}
						}
						this.b.Add(uipanelBase);
					}
					else
					{
						this.b.Add(uipanelBase);
					}
				}
			}
			this.c = new ArrayList();
			for (int i = this.b.Count - 1; i >= 0; i--)
			{
				UIPanelBase uipanelBase3 = (UIPanelBase)this.b[i];
				if (uipanelBase3.ParentGroup != null)
				{
					int j = i - 1;
					while (j >= 0)
					{
						UIPanelBase uipanelBase4 = (UIPanelBase)this.b[j];
						if (uipanelBase3.ParentGroup == uipanelBase4.ParentGroup)
						{
							int num = j + 1;
							if (num != i)
							{
								this.b.RemoveAt(i);
								this.b.Insert(num, uipanelBase3);
								i++;
								break;
							}
							break;
						}
						else
						{
							j--;
						}
					}
				}
			}
			JNSAM jnsam = null;
			for (int k = 0; k < this.b.Count; k++)
			{
				UIPanelBase uipanelBase5 = (UIPanelBase)this.b[k];
				if (jnsam == null || uipanelBase5.ParentGroup == null || jnsam.a(0).a().ParentGroup != uipanelBase5.ParentGroup)
				{
					jnsam = new JNSAM();
					jnsam.a(0);
					this.c.Add(jnsam);
				}
				JNSAN jnsan = new JNSAN(uipanelBase5);
				if (uipanelBase5 == this.h())
				{
					jnsan.a = true;
				}
				jnsam.a(jnsan);
			}
			foreach (object obj3 in this.c)
			{
				JNSAM jnsam2 = (JNSAM)obj3;
				bool flag = false;
				foreach (object obj4 in ((IEnumerable)jnsam2))
				{
					JNSAN jnsan2 = (JNSAN)obj4;
					jnsan2.a().a(false);
				}
				if (!flag)
				{
					foreach (object obj5 in ((IEnumerable)jnsam2))
					{
						JNSAN jnsan3 = (JNSAN)obj5;
						if (jnsan3.a().ParentGroup != null && jnsan3.a() == jnsan3.a().ParentGroup.a.a())
						{
							jnsan3.a().a(true);
							flag = true;
						}
					}
					if (!flag)
					{
						jnsam2.a(jnsam2.a() - 1).a().a(true);
					}
				}
			}
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x0004C6E4 File Offset: 0x0004A8E4
		private UIPanelBase h()
		{
			return this.a;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x0004C6EC File Offset: 0x0004A8EC
		private void b(UIPanelBase A_1)
		{
			if (this.a != A_1)
			{
				if (this.a != null)
				{
					this.c();
					base.Invalidate();
				}
				this.a = A_1;
				if (this.a != null)
				{
					base.Invalidate();
					this.b();
				}
				this.i();
			}
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0004C72C File Offset: 0x0004A92C
		public bool IsVisible()
		{
			return this.b != null && this.b.Count > 0;
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x0004C748 File Offset: 0x0004A948
		internal void i()
		{
			if (base.IsDisposed)
			{
				return;
			}
			try
			{
				this.g();
				bool flag = true;
				this.a = 0;
				this.a = base.ClientRectangle;
				switch (this.a)
				{
				case AutoHideStripDock.Left:
					this.b = this.a.PanelPadding.Left;
					this.b = base.ClientRectangle;
					this.b.Height = this.a.AutoHideTopStrip.Height;
					this.a.Y = this.a.Y + this.b.Height;
					this.a.Height = this.a.Height - this.b.Height;
					this.c = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Bottom - this.a.AutoHideBottomStrip.Height, base.ClientRectangle.Width, this.a.AutoHideBottomStrip.Height);
					this.a.Height = this.a.Height - this.c.Height;
					break;
				case AutoHideStripDock.Top:
					flag = false;
					this.b = this.a.PanelPadding.Top;
					this.c = new Rectangle(base.ClientRectangle.Right - this.a.AutoHideRightStrip.Width, base.ClientRectangle.Top, this.a.AutoHideRightStrip.Width, base.ClientRectangle.Height);
					this.a.Width = this.a.Width - this.c.Width;
					break;
				case AutoHideStripDock.Bottom:
					flag = false;
					this.b = this.a.PanelPadding.Bottom;
					break;
				case AutoHideStripDock.Right:
					this.b = this.a.PanelPadding.Right;
					this.c = new Rectangle(base.ClientRectangle.X, base.ClientRectangle.Bottom - this.a.AutoHideBottomStrip.Height, base.ClientRectangle.Width, this.a.AutoHideBottomStrip.Height);
					this.a.Height = this.a.Height - this.c.Height;
					break;
				}
				if (this.b.Count > 0)
				{
					Graphics graphics = base.CreateGraphics();
					if (!flag)
					{
						int num = this.DisplayRectangle.X + 2;
						int num2 = this.DisplayRectangle.Y;
						if (this.a == AutoHideStripDock.Bottom)
						{
							num2 += this.b + 1;
						}
						else
						{
							num2--;
						}
						int num3 = 0;
						foreach (object obj in this.c)
						{
							JNSAM jnsam = (JNSAM)obj;
							if (num3 > 0 && this.a != null && this.a.VisualStyle == PanelVisualStyle.Office2007)
							{
								num3 -= 6;
							}
							foreach (object obj2 in ((IEnumerable)jnsam))
							{
								JNSAN jnsan = (JNSAN)obj2;
								jnsan.b(true);
							}
							jnsam.a(graphics, this.Font, 1);
							int num4 = 0;
							foreach (object obj3 in ((IEnumerable)jnsam))
							{
								JNSAN jnsan2 = (JNSAN)obj3;
								if (jnsan2.a().Width > num4)
								{
									num4 = jnsan2.a().Width;
								}
								if (jnsan2.a().Height > num3)
								{
									num3 = jnsan2.a().Height;
								}
								switch (jnsan2.a().o())
								{
								case TabDisplayMode.ImageAndTextOnSelected:
									if (!jnsan2.a().e())
									{
										jnsan2.b(false);
									}
									break;
								case TabDisplayMode.Image:
									jnsan2.a(true);
									jnsan2.b(false);
									break;
								case TabDisplayMode.Text:
									jnsan2.a(false);
									jnsan2.b(true);
									break;
								}
							}
							if (this.a != null && this.a.VisualStyle == PanelVisualStyle.Office2007)
							{
								num3 += 6;
							}
							jnsam.a(graphics, this.Font, 1);
							foreach (object obj4 in ((IEnumerable)jnsam))
							{
								JNSAN jnsan3 = (JNSAN)obj4;
								jnsan3.a(new Point(num, num2));
								jnsan3.b();
								if (jnsan3.a().Height > this.a)
								{
									this.a = num3;
								}
								num += jnsan3.a().Width - 1;
							}
							num += 10;
						}
						using (IEnumerator enumerator5 = this.c.GetEnumerator())
						{
							while (enumerator5.MoveNext())
							{
								object obj5 = enumerator5.Current;
								JNSAM jnsam2 = (JNSAM)obj5;
								foreach (object obj6 in ((IEnumerable)jnsam2))
								{
									JNSAN jnsan4 = (JNSAN)obj6;
									jnsan4.a(new Size(jnsan4.a().Width, num3));
									if (jnsan4.a().ContainsFocus)
									{
										jnsan4.a = false;
										jnsan4.b = true;
									}
									else
									{
										jnsan4.b = false;
										if (jnsan4.a() == this.a)
										{
											jnsan4.a = true;
										}
										else
										{
											jnsan4.a = false;
										}
									}
								}
							}
							goto IL_9B7;
						}
					}
					int num5 = this.DisplayRectangle.X;
					int num6 = this.DisplayRectangle.Y + 2;
					if (this.a == AutoHideStripDock.Left)
					{
						num6 += this.a.AutoHideTopStrip.Height;
						num5--;
					}
					else
					{
						num5 += this.b + 1;
					}
					int num7 = 0;
					foreach (object obj7 in this.c)
					{
						JNSAM jnsam3 = (JNSAM)obj7;
						if (num7 > 0 && this.a != null && this.a.VisualStyle == PanelVisualStyle.Office2007)
						{
							num7 -= 6;
						}
						jnsam3.a(ItemOrientation.Vertical);
						foreach (object obj8 in ((IEnumerable)jnsam3))
						{
							JNSAN jnsan5 = (JNSAN)obj8;
							jnsan5.b(true);
						}
						jnsam3.a(graphics, this.Font, 1);
						int num8 = 0;
						foreach (object obj9 in ((IEnumerable)jnsam3))
						{
							JNSAN jnsan6 = (JNSAN)obj9;
							if (jnsan6.a().Height > num8)
							{
								num8 = jnsan6.a().Height;
							}
							if (jnsan6.a().Width > num7)
							{
								num7 = jnsan6.a().Width;
							}
							switch (jnsan6.a().o())
							{
							case TabDisplayMode.ImageAndTextOnSelected:
								if (!jnsan6.a().e())
								{
									jnsan6.b(false);
								}
								break;
							case TabDisplayMode.Image:
								jnsan6.a(true);
								jnsan6.b(false);
								break;
							case TabDisplayMode.Text:
								jnsan6.a(false);
								jnsan6.b(true);
								break;
							}
						}
						if (this.a != null && this.a.VisualStyle == PanelVisualStyle.Office2007)
						{
							num7 += 6;
						}
						jnsam3.a(graphics, this.Font, 1);
						foreach (object obj10 in ((IEnumerable)jnsam3))
						{
							JNSAN jnsan7 = (JNSAN)obj10;
							jnsan7.a(new Point(num5, num6));
							jnsan7.b();
							if (num7 > this.a)
							{
								this.a = num7;
							}
							num6 += jnsan7.a().Height - 1;
						}
						num6 += 10;
					}
					foreach (object obj11 in this.c)
					{
						JNSAM jnsam4 = (JNSAM)obj11;
						foreach (object obj12 in ((IEnumerable)jnsam4))
						{
							JNSAN jnsan8 = (JNSAN)obj12;
							jnsan8.a(new Size(num7, jnsan8.a().Height));
							if (jnsan8.a().ContainsFocus || (this.a != null && jnsan8.b))
							{
								jnsan8.a = false;
								jnsan8.b = true;
							}
							else
							{
								jnsan8.b = false;
								if (jnsan8.a() == this.a)
								{
									jnsan8.a = true;
								}
								else
								{
									jnsan8.a = false;
								}
							}
						}
					}
					IL_9B7:
					graphics.Dispose();
				}
				if (flag)
				{
					this.a += this.b;
					base.Width = this.a;
				}
				else
				{
					this.a += this.b;
					base.Height = this.a;
				}
				if (this.a != null)
				{
					this.a.Bounds = this.a.a(this.a, this.a.e());
				}
				base.Invalidate();
			}
			catch
			{
			}
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x0004D2CC File Offset: 0x0004B4CC
		protected override void OnPaint(PaintEventArgs e)
		{
			try
			{
				JNSAH jnsah = this.a.j();
				if (this.b == null || this.b.Count == 0)
				{
					jnsah.DrawBackground(e.Graphics, this, base.ClientRectangle);
				}
				else
				{
					if (this.a == AutoHideStripDock.Left)
					{
						if (this.a.AutoHideTopStrip.IsVisible())
						{
							jnsah.DrawAutoHideStripCorner(e.Graphics, this, this.b, ContentAlignment.TopLeft);
						}
						else
						{
							jnsah.DrawBackground(e.Graphics, this, this.b);
						}
						if (this.a.AutoHideBottomStrip.IsVisible())
						{
							jnsah.DrawAutoHideStripCorner(e.Graphics, this, this.c, ContentAlignment.BottomLeft);
						}
						else
						{
							jnsah.DrawBackground(e.Graphics, this, this.c);
						}
					}
					else if (this.a == AutoHideStripDock.Top)
					{
						if (this.a.AutoHideRightStrip.IsVisible())
						{
							jnsah.DrawAutoHideStripCorner(e.Graphics, this, this.c, ContentAlignment.TopRight);
						}
						else
						{
							jnsah.DrawBackground(e.Graphics, this, this.c);
						}
					}
					else if (this.a == AutoHideStripDock.Right)
					{
						if (this.a.AutoHideBottomStrip.IsVisible())
						{
							jnsah.DrawAutoHideStripCorner(e.Graphics, this, this.c, ContentAlignment.BottomRight);
						}
						else
						{
							jnsah.DrawBackground(e.Graphics, this, this.c);
						}
					}
					Rectangle bounds = this.a;
					jnsah.DrawAutoHideStripBackground(e.Graphics, this, bounds, this.a);
				}
				if (this.c != null)
				{
					foreach (object obj in this.c)
					{
						JNSAM jnsam = (JNSAM)obj;
						foreach (object obj2 in ((IEnumerable)jnsam))
						{
							JNSAN a_ = (JNSAN)obj2;
							this.a(e.Graphics, jnsah, a_);
						}
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x0004D528 File Offset: 0x0004B728
		private void a(Graphics A_1, JNSAH A_2, JNSAN A_3)
		{
			A_3.a();
			ButtonState buttonState = ButtonState.Normal;
			if (this.a.VisualStyle != PanelVisualStyle.VS2005)
			{
				if (A_3.b)
				{
					buttonState = ButtonState.Selected;
				}
				else if (A_3.a)
				{
					buttonState = ButtonState.Hot;
				}
			}
			UIFormatStyle uiformatStyle = A_3.a().b(buttonState);
			Font font = A_3.a().a(uiformatStyle);
			if (this.a == AutoHideStripDock.Top || this.a == AutoHideStripDock.Bottom)
			{
				A_2.DrawAutoHideTabHorizontal(A_1, A_3.a(), uiformatStyle, font, buttonState, A_3.a(), A_3.b(), A_3.a(), this.a == AutoHideStripDock.Top);
			}
			else
			{
				A_2.DrawAutoHideTabVertical(A_1, A_3.a(), uiformatStyle, font, buttonState, A_3.a(), A_3.b(), A_3.a(), this.a == AutoHideStripDock.Left);
			}
			uiformatStyle.b();
		}

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000D7A RID: 3450 RVA: 0x0004D5EC File Offset: 0x0004B7EC
		public UIPanelBase[] Panels
		{
			get
			{
				if (this.b == null)
				{
					this.b = new ArrayList();
				}
				UIPanelBase[] array = new UIPanelBase[this.b.Count];
				this.b.CopyTo(array);
				return array;
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x0004D62C File Offset: 0x0004B82C
		public UIPanelBase PanelFromPoint(int x, int y)
		{
			JNSAN jnsan = this.a(x, y);
			if (jnsan != null)
			{
				return jnsan.a();
			}
			return null;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x0004D650 File Offset: 0x0004B850
		private JNSAN a(int A_1, int A_2)
		{
			if (this.c != null)
			{
				foreach (object obj in this.c)
				{
					JNSAM jnsam = (JNSAM)obj;
					foreach (object obj2 in ((IEnumerable)jnsam))
					{
						JNSAN jnsan = (JNSAN)obj2;
						if (jnsan.a().Contains(A_1, A_2))
						{
							return jnsan;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x0004D710 File Offset: 0x0004B910
		private JNSAN c(UIPanelBase A_1)
		{
			if (this.c != null)
			{
				foreach (object obj in this.c)
				{
					JNSAM jnsam = (JNSAM)obj;
					foreach (object obj2 in ((IEnumerable)jnsam))
					{
						JNSAN jnsan = (JNSAN)obj2;
						if (jnsan.a() == A_1)
						{
							return jnsan;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x0004D7C0 File Offset: 0x0004B9C0
		protected override void OnResize(EventArgs e)
		{
			switch (this.a)
			{
			case AutoHideStripDock.Left:
			case AutoHideStripDock.Right:
				if (base.Width != this.a)
				{
					base.Width = this.a;
					return;
				}
				break;
			case AutoHideStripDock.Top:
			case AutoHideStripDock.Bottom:
				if (base.Height != this.a)
				{
					base.Height = this.a;
					return;
				}
				break;
			}
			if (this.a != null)
			{
				this.a.K();
			}
			base.OnResize(e);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0004D83C File Offset: 0x0004BA3C
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			if (this.a != null)
			{
				this.a.K();
			}
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0004D858 File Offset: 0x0004BA58
		internal void d(UIPanelBase A_1)
		{
			if (this.a.Contains(A_1))
			{
				this.a.Remove(A_1);
				A_1.a(null);
				if (this.a != null)
				{
					this.a.d();
				}
				this.c();
				this.i();
			}
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x0004D8A8 File Offset: 0x0004BAA8
		internal void j()
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in this.a)
			{
				UIPanelBase value = (UIPanelBase)obj;
				arrayList.Add(value);
			}
			foreach (object obj2 in arrayList)
			{
				UIPanelBase uipanelBase = (UIPanelBase)obj2;
				if (uipanelBase.PanelManager != this.a)
				{
					this.a.Remove(uipanelBase);
				}
			}
			this.i();
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0004D970 File Offset: 0x0004BB70
		internal void e(UIPanelBase A_1)
		{
			if (!this.a.Contains(A_1))
			{
				this.a.Add(A_1);
				A_1.a(this);
				this.i();
			}
		}

		// Token: 0x040004BE RID: 1214
		private UIPanelManager a;

		// Token: 0x040004BF RID: 1215
		private AutoHideStripDock a;

		// Token: 0x040004C0 RID: 1216
		private ArrayList a;

		// Token: 0x040004C1 RID: 1217
		private ArrayList b;

		// Token: 0x040004C2 RID: 1218
		private Timer a;

		// Token: 0x040004C3 RID: 1219
		private string a;

		// Token: 0x040004C4 RID: 1220
		private VisualStyleManager a;

		// Token: 0x040004C5 RID: 1221
		private JNSCM a;

		// Token: 0x040004C6 RID: 1222
		private UIPanelBase a;

		// Token: 0x040004C7 RID: 1223
		private int a;

		// Token: 0x040004C8 RID: 1224
		private int b;

		// Token: 0x040004C9 RID: 1225
		private ArrayList c;

		// Token: 0x040004CA RID: 1226
		private Rectangle a;

		// Token: 0x040004CB RID: 1227
		private Rectangle b;

		// Token: 0x040004CC RID: 1228
		private Rectangle c;
	}
}
