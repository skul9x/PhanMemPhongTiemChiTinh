using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.ExplorerBar.Internal
{
	// Token: 0x02000057 RID: 87
	internal class JNSQ
	{
		// Token: 0x06000570 RID: 1392 RVA: 0x00022B4F File Offset: 0x00020D4F
		private bool a(VisualStyleElement A_1)
		{
			if (!VisualStyleRenderer.IsElementDefined(A_1))
			{
				return false;
			}
			if (this.a == null)
			{
				this.a = new VisualStyleRenderer(A_1);
			}
			else
			{
				this.a.SetParameters(A_1);
			}
			return true;
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x00022B80 File Offset: 0x00020D80
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x00022BCC File Offset: 0x00020DCC
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000573 RID: 1395 RVA: 0x00022C18 File Offset: 0x00020E18
		public void a(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
			if (this.a(VisualStyleElement.ScrollBar.GripperVertical.Normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000574 RID: 1396 RVA: 0x00022C74 File Offset: 0x00020E74
		public void c(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x00022CC0 File Offset: 0x00020EC0
		public void d(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x00022D0C File Offset: 0x00020F0C
		public void e(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x00022D58 File Offset: 0x00020F58
		public void f(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightDisabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightPressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightNormal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00022DA4 File Offset: 0x00020FA4
		public void b(Graphics A_1, Rectangle A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
			if (this.a(VisualStyleElement.ScrollBar.GripperHorizontal.Normal))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00022E00 File Offset: 0x00021000
		public void g(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x0600057A RID: 1402 RVA: 0x00022E4C File Offset: 0x0002104C
		public void h(Graphics A_1, Rectangle A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_5)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Disabled;
			}
			else if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Pressed;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Normal;
			}
			if (this.a(a_))
			{
				this.a.DrawBackground(A_1, A_2);
			}
		}

		// Token: 0x040002DC RID: 732
		private VisualStyleRenderer a;
	}
}
