using System;
using System.Drawing;
using System.Windows.Forms;

namespace Janus.Windows.UI.Dock.Internal
{
	// Token: 0x02000095 RID: 149
	internal class JNSDN
	{
		// Token: 0x0600116B RID: 4459 RVA: 0x000670ED File Offset: 0x000652ED
		internal JNSDN(UIPanelBase panel)
		{
			this.a = panel;
			this.c();
		}

		// Token: 0x0600116C RID: 4460 RVA: 0x00067102 File Offset: 0x00065302
		internal JNSDN.a a()
		{
			return this.e;
		}

		// Token: 0x0600116D RID: 4461 RVA: 0x0006710C File Offset: 0x0006530C
		internal void a(JNSDN.a A_1)
		{
			if (A_1 == this.d)
			{
				A_1 = null;
			}
			if (this.e != A_1)
			{
				if (this.e != null)
				{
					this.e.b(false);
				}
				this.e = A_1;
				if (this.e != null)
				{
					this.e.b(true);
				}
			}
		}

		// Token: 0x0600116E RID: 4462 RVA: 0x0006715D File Offset: 0x0006535D
		internal JNSDN.a b()
		{
			return this.f;
		}

		// Token: 0x0600116F RID: 4463 RVA: 0x00067168 File Offset: 0x00065368
		internal void b(JNSDN.a A_1)
		{
			if (this.f != A_1)
			{
				if (this.f != null)
				{
					this.f.a(false);
				}
				this.f = A_1;
				if (this.f != null)
				{
					switch (this.f.a)
					{
					case PanelButtonType.CloseButton:
						this.a.b(this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.ClosePanelToolTip]);
						break;
					case PanelButtonType.AutoHideButton:
						this.a.b(this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.AutoHidePanelToolTip]);
						break;
					case PanelButtonType.CaptionButton:
						this.a.b(this.a.PanelManager.BuiltInTexts[PanelsBuiltInText.TaskPaneSelectorToolTip]);
						break;
					}
					this.f.a(true);
					return;
				}
				this.a.b(global::a.a(""));
			}
		}

		// Token: 0x06001170 RID: 4464 RVA: 0x00067250 File Offset: 0x00065450
		private JNSDN.a a(int A_1, int A_2)
		{
			if (this.b != null && this.b.a(A_1, A_2))
			{
				return this.b;
			}
			if (this.c != null && this.c.a(A_1, A_2))
			{
				return this.c;
			}
			if (this.d != null && this.d.a(A_1, A_2))
			{
				return this.d;
			}
			if (this.a != null && this.a.a(A_1, A_2))
			{
				return this.a;
			}
			return null;
		}

		// Token: 0x06001171 RID: 4465 RVA: 0x000672D8 File Offset: 0x000654D8
		private void a(Graphics A_1, UIFormatStyle A_2, Font A_3, JNSDN.a A_4, Image A_5)
		{
			if (this.a.PanelManager != null)
			{
				ButtonState buttonState = ButtonState.Normal;
				if (!this.a.Enabled)
				{
					buttonState = ButtonState.Disabled;
				}
				else if (A_4.b())
				{
					buttonState = ButtonState.Pressed;
				}
				else if (A_4.a())
				{
					buttonState = ButtonState.Hot;
				}
				UIFormatStyle uiformatStyle;
				if (buttonState != ButtonState.Normal)
				{
					uiformatStyle = this.a.PanelManager.a(PanelCaptionStyle.Standard, false);
					uiformatStyle = this.a.a(uiformatStyle, buttonState);
				}
				else
				{
					uiformatStyle = A_2;
				}
				this.a.PanelManager.j().DrawPanelButton(A_1, this.a, this.a, A_4.a, A_4.a, buttonState, A_3, uiformatStyle, A_5);
				uiformatStyle.b();
			}
		}

		// Token: 0x06001172 RID: 4466 RVA: 0x00067384 File Offset: 0x00065584
		internal bool a(MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.None)
			{
				this.b(this.a(A_1.X, A_1.Y));
			}
			else if (this.a() != null)
			{
				this.a().b(this.a().a(A_1.X, A_1.Y));
				return true;
			}
			return false;
		}

		// Token: 0x06001173 RID: 4467 RVA: 0x000673E0 File Offset: 0x000655E0
		internal bool b(MouseEventArgs A_1)
		{
			if (this.a() != null)
			{
				if (this.a().a(A_1.X, A_1.Y))
				{
					this.c(this.a());
				}
				this.a(null);
				this.b(null);
				return true;
			}
			return false;
		}

		// Token: 0x06001174 RID: 4468 RVA: 0x00067420 File Offset: 0x00065620
		internal void a()
		{
			this.b(null);
		}

		// Token: 0x06001175 RID: 4469 RVA: 0x0006742C File Offset: 0x0006562C
		internal bool c(MouseEventArgs A_1)
		{
			if (A_1.Button == MouseButtons.Left)
			{
				JNSDN.a a = this.a(A_1.X, A_1.Y);
				if (a != null && a != this.a)
				{
					this.d(a);
					this.a(a);
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001176 RID: 4470 RVA: 0x00067478 File Offset: 0x00065678
		internal void b()
		{
			this.a = this.a.DisplayRectangle;
			if (this.a.am() && this.a.p())
			{
				this.a.Inflate(1, 1);
			}
			this.a.Height = this.a.Z();
			if (this.a.ParentGroup != null)
			{
				BorderEdges borderEdges = this.a.ParentGroup.a(this.a);
				if ((borderEdges & BorderEdges.Top) == BorderEdges.None)
				{
					this.a.Y = this.a.Y - 1;
				}
				if ((borderEdges & BorderEdges.Left) == BorderEdges.None)
				{
					this.a.X = this.a.X - 1;
					this.a.Width = this.a.Width + 1;
				}
				if ((borderEdges & BorderEdges.Right) == BorderEdges.None)
				{
					this.a.Width = this.a.Width + 1;
				}
				if ((borderEdges & BorderEdges.Bottom) == BorderEdges.None)
				{
					this.a.Height = this.a.Height + 1;
				}
			}
			int num = this.a.Right - 2;
			int num2 = this.a.Height - 2;
			if (this.a.Height > 18)
			{
				num2 = 18;
			}
			this.a = this.a.PreferredCaptionHeight;
			if (this.a.F())
			{
				this.b = new JNSDN.a();
				this.b.a = PanelButtonType.CloseButton;
				this.b.a = new Rectangle(num - num2 - 1, this.a.Y + 1, num2, num2);
				num -= num2 + 2;
				JNSDN.a a = this.b;
				a.a.Y = a.a.Y + ((this.a - this.b.a.Height) / 2 - 1);
				this.b.a = this.a;
			}
			else
			{
				this.b = null;
			}
			if (this.a.D())
			{
				this.c = new JNSDN.a();
				this.c.a = PanelButtonType.AutoHideButton;
				this.c.a = new Rectangle(num - num2 - 1, this.a.Y + 1, num2, num2);
				num -= num2 + 2;
				JNSDN.a a2 = this.c;
				a2.a.Y = a2.a.Y + ((this.a - this.c.a.Height) / 2 - 1);
				this.c.a = this.a;
			}
			else
			{
				this.c = null;
			}
			int num3;
			if (this.a.v())
			{
				this.a = new JNSDN.a();
				this.a.a = PanelButtonType.DragHandle;
				this.a.a = new Rectangle(this.a.X, this.a.Y - 1, 8, this.a.Height + 2);
				num3 = 8;
			}
			else
			{
				this.a = null;
				num3 = 8;
			}
			if (this.a.E())
			{
				num2++;
				this.d = new JNSDN.a();
				this.d.a = PanelButtonType.CaptionButton;
				this.d.a = Rectangle.FromLTRB(this.a.Left + num3, this.a.Y + 1, num - 2, this.a.Top + 1 + num2);
				JNSDN.a a3 = this.d;
				a3.a.Y = a3.a.Y + ((this.a.Height - this.d.a.Height) / 2 - 1);
				this.d.a = this.a;
				return;
			}
			this.d = null;
		}

		// Token: 0x06001177 RID: 4471 RVA: 0x00067804 File Offset: 0x00065A04
		private void c(JNSDN.a A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1.a);
			}
		}

		// Token: 0x06001178 RID: 4472 RVA: 0x0006781F File Offset: 0x00065A1F
		private void d(JNSDN.a A_1)
		{
			if (this.a != null)
			{
				this.a.a(A_1.a, A_1.a);
			}
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x00067840 File Offset: 0x00065A40
		private void c()
		{
			this.b();
		}

		// Token: 0x0600117A RID: 4474 RVA: 0x00067848 File Offset: 0x00065A48
		internal Rectangle a()
		{
			return this.a;
		}

		// Token: 0x0600117B RID: 4475 RVA: 0x00067850 File Offset: 0x00065A50
		internal void a(Rectangle A_1)
		{
			this.a = A_1;
		}

		// Token: 0x0600117C RID: 4476 RVA: 0x0006785C File Offset: 0x00065A5C
		internal void a(Graphics A_1, bool A_2, int A_3, int A_4)
		{
			this.a = this.a.h();
			UIFormatStyle uiformatStyle = this.a.a(this.a.H(), this.a.Enabled);
			Font font = this.a.a(uiformatStyle);
			JNSAH jnsah = this.a.PanelManager.j();
			this.a.Offset(A_3, A_4);
			if (this.b != null)
			{
				this.b.a.Offset(A_3, A_4);
			}
			if (this.c != null)
			{
				this.c.a.Offset(A_3, A_4);
			}
			if (this.d == null)
			{
				int right = this.a.Right;
				if (this.b != null)
				{
					right = this.b.a.X - 2;
				}
				if (this.c != null)
				{
					right = this.c.a.X - 2;
				}
				Rectangle textBounds = Rectangle.FromLTRB(this.a.X + 4, this.a.Y, right, this.a.Y + this.a);
				jnsah.DrawPanelCaptionBackground(A_1, this.a, this.a, this.a, uiformatStyle);
				UIFormatStyle infoTextStyle = null;
				if (this.a.InfoText.Length > 0)
				{
					infoTextStyle = this.a.b(this.a.H());
				}
				jnsah.DrawPanelCaptionForeground(A_1, this.a, this.a, textBounds, font, uiformatStyle, infoTextStyle);
			}
			else
			{
				jnsah.DrawPanelCaptionBackground(A_1, this.a, this.a, this.a, uiformatStyle);
			}
			if (this.a.p())
			{
				jnsah.DrawCaptionBorder(A_1, this.a, this.a);
			}
			if (this.b != null)
			{
				this.a(A_1, uiformatStyle, font, this.b, UIPanelManager.a(0, this.a.PanelManager.DefaultPanelSettings));
			}
			if (this.c != null)
			{
				int a_;
				if (this.a.r())
				{
					a_ = this.a.s();
				}
				else
				{
					a_ = this.a.t();
				}
				this.a(A_1, uiformatStyle, font, this.c, UIPanelManager.a(a_, this.a.PanelManager.DefaultPanelSettings));
			}
			if (this.d != null)
			{
				this.a(A_1, uiformatStyle, font, this.d, UIPanelManager.a(5, this.a.PanelManager.DefaultPanelSettings));
				if (A_2)
				{
					Rectangle captionBounds = this.d.a;
					jnsah.DrawCaptionBorder(A_1, this.a, captionBounds);
				}
			}
			if (this.a != null)
			{
				jnsah.DrawGrabItem(A_1, this.a.a);
			}
			this.a.Offset(-A_3, -A_4);
			if (this.b != null)
			{
				this.b.a.Offset(-A_3, -A_4);
			}
			if (this.c != null)
			{
				this.c.a.Offset(-A_3, -A_4);
			}
		}

		// Token: 0x0600117D RID: 4477 RVA: 0x00067B4E File Offset: 0x00065D4E
		internal JNSDN.a c()
		{
			return this.a;
		}

		// Token: 0x040006AA RID: 1706
		private UIPanelBase a;

		// Token: 0x040006AB RID: 1707
		private Rectangle a;

		// Token: 0x040006AC RID: 1708
		private JNSDN.a a;

		// Token: 0x040006AD RID: 1709
		private JNSDN.a b;

		// Token: 0x040006AE RID: 1710
		private JNSDN.a c;

		// Token: 0x040006AF RID: 1711
		private JNSDN.a d;

		// Token: 0x040006B0 RID: 1712
		private int a;

		// Token: 0x040006B1 RID: 1713
		private JNSDN.a e;

		// Token: 0x040006B2 RID: 1714
		private JNSDN.a f;

		// Token: 0x040006B3 RID: 1715
		internal PanelCaptionStyle a;

		// Token: 0x020000E9 RID: 233
		internal class a
		{
			// Token: 0x0600195C RID: 6492 RVA: 0x000A21B5 File Offset: 0x000A03B5
			internal bool a()
			{
				return this.a;
			}

			// Token: 0x0600195D RID: 6493 RVA: 0x000A21BD File Offset: 0x000A03BD
			internal void a(bool A_1)
			{
				if (this.a != A_1)
				{
					this.a = A_1;
					this.a();
				}
			}

			// Token: 0x0600195E RID: 6494 RVA: 0x000A21D5 File Offset: 0x000A03D5
			internal bool b()
			{
				return this.b;
			}

			// Token: 0x0600195F RID: 6495 RVA: 0x000A21DD File Offset: 0x000A03DD
			internal void b(bool A_1)
			{
				if (this.b != A_1)
				{
					this.b = A_1;
					this.a();
				}
			}

			// Token: 0x06001960 RID: 6496 RVA: 0x000A21F5 File Offset: 0x000A03F5
			internal bool a(int A_1, int A_2)
			{
				return this.a.Contains(A_1, A_2);
			}

			// Token: 0x06001961 RID: 6497 RVA: 0x000A2204 File Offset: 0x000A0404
			private void a()
			{
				if (this.a != null)
				{
					if (this.a is UIPanelBase)
					{
						UIPanelBase uipanelBase = this.a as UIPanelBase;
						if (uipanelBase.ContainerCaptionControl != null)
						{
							uipanelBase.ContainerCaptionControl.Invalidate();
						}
					}
					this.a.Invalidate(this.a);
				}
			}

			// Token: 0x04000A6D RID: 2669
			internal PanelButtonType a;

			// Token: 0x04000A6E RID: 2670
			internal Rectangle a;

			// Token: 0x04000A6F RID: 2671
			internal Control a;

			// Token: 0x04000A70 RID: 2672
			private bool a;

			// Token: 0x04000A71 RID: 2673
			private bool b;
		}
	}
}
