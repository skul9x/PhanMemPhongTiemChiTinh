using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.Schedule
{
	// Token: 0x02000067 RID: 103
	internal class JNSAV
	{
		// Token: 0x06000A4D RID: 2637 RVA: 0x0004F54C File Offset: 0x0004D74C
		public static bool a(bool A_0)
		{
			bool result;
			try
			{
				bool flag = VisualStyleInformation.IsEnabledByUser && VisualStyleInformation.IsSupportedByOS;
				if (flag && A_0)
				{
					if (VisualStyleInformation.ColorScheme == global::a.a("ᒷᓘᓛᓖᓊᓕᒬᓘᓕᓘᓛ"))
					{
						result = true;
					}
					else
					{
						IntPtr a_ = JNSC.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSC.a(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSC.a(ref a_);
						a_ = IntPtr.Zero;
						if (color.R == 49 && color.G == 106 && color.B == 197)
						{
							result = true;
						}
						else if (color.R == 147 && color.G == 160 && color.B == 112)
						{
							result = true;
						}
						else if (color.R == 178 && color.G == 180 && color.B == 191)
						{
							result = true;
						}
						else
						{
							result = false;
						}
					}
				}
				else
				{
					result = flag;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0004F66C File Offset: 0x0004D86C
		public static bool a()
		{
			SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
			securityPermission.Assert();
			bool result;
			try
			{
				if (!OSFeature.Feature.IsPresent(OSFeature.LayeredWindows))
				{
					result = false;
				}
				else
				{
					IntPtr intPtr = JNSC.a(IntPtr.Zero);
					int num = JNSC.a(intPtr, 12).ToInt32();
					JNSC.a(IntPtr.Zero, intPtr);
					if (num < 16)
					{
						result = false;
					}
					else
					{
						result = true;
					}
				}
			}
			catch
			{
				result = false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0004F700 File Offset: 0x0004D900
		public static bool b()
		{
			bool result;
			try
			{
				SecurityPermission securityPermission = new SecurityPermission(SecurityPermissionFlag.UnmanagedCode);
				securityPermission.Assert();
				result = true;
			}
			catch
			{
				result = false;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0004F748 File Offset: 0x0004D948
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

		// Token: 0x06000A51 RID: 2641 RVA: 0x0004F778 File Offset: 0x0004D978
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

		// Token: 0x06000A52 RID: 2642 RVA: 0x0004F7C4 File Offset: 0x0004D9C4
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

		// Token: 0x06000A53 RID: 2643 RVA: 0x0004F810 File Offset: 0x0004DA10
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

		// Token: 0x06000A54 RID: 2644 RVA: 0x0004F86C File Offset: 0x0004DA6C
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

		// Token: 0x06000A55 RID: 2645 RVA: 0x0004F8B8 File Offset: 0x0004DAB8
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

		// Token: 0x06000A56 RID: 2646 RVA: 0x0004F904 File Offset: 0x0004DB04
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

		// Token: 0x06000A57 RID: 2647 RVA: 0x0004F950 File Offset: 0x0004DB50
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

		// Token: 0x06000A58 RID: 2648 RVA: 0x0004F99C File Offset: 0x0004DB9C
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

		// Token: 0x06000A59 RID: 2649 RVA: 0x0004F9F8 File Offset: 0x0004DBF8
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

		// Token: 0x06000A5A RID: 2650 RVA: 0x0004FA44 File Offset: 0x0004DC44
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

		// Token: 0x040004D5 RID: 1237
		private VisualStyleRenderer a;
	}
}
