using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200003A RID: 58
	internal class JNSX
	{
		// Token: 0x0600070F RID: 1807 RVA: 0x0002D570 File Offset: 0x0002B770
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
						IntPtr a_ = JNSO.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSO.a(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSO.a(ref a_);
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

		// Token: 0x06000710 RID: 1808 RVA: 0x0002D690 File Offset: 0x0002B890
		public static bool a()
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

		// Token: 0x06000711 RID: 1809 RVA: 0x0002D6D8 File Offset: 0x0002B8D8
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

		// Token: 0x06000712 RID: 1810 RVA: 0x0002D724 File Offset: 0x0002B924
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

		// Token: 0x06000713 RID: 1811 RVA: 0x0002D770 File Offset: 0x0002B970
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

		// Token: 0x06000714 RID: 1812 RVA: 0x0002D7CC File Offset: 0x0002B9CC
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

		// Token: 0x06000715 RID: 1813 RVA: 0x0002D818 File Offset: 0x0002BA18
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

		// Token: 0x06000716 RID: 1814 RVA: 0x0002D864 File Offset: 0x0002BA64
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

		// Token: 0x06000717 RID: 1815 RVA: 0x0002D8B0 File Offset: 0x0002BAB0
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

		// Token: 0x06000718 RID: 1816 RVA: 0x0002D8FC File Offset: 0x0002BAFC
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

		// Token: 0x06000719 RID: 1817 RVA: 0x0002D958 File Offset: 0x0002BB58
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

		// Token: 0x0600071A RID: 1818 RVA: 0x0002D9A4 File Offset: 0x0002BBA4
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

		// Token: 0x0600071B RID: 1819 RVA: 0x0002D9F0 File Offset: 0x0002BBF0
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

		// Token: 0x0600071C RID: 1820 RVA: 0x0002DA20 File Offset: 0x0002BC20
		public static bool a(Graphics A_0, Rectangle A_1, Font A_2, string A_3, bool A_4, bool A_5)
		{
			VisualStyleElement element;
			if (A_5)
			{
				element = VisualStyleElement.Button.PushButton.Pressed;
			}
			else if (A_4)
			{
				element = VisualStyleElement.Button.PushButton.Hot;
			}
			else
			{
				element = VisualStyleElement.Button.PushButton.Normal;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
				if (A_3 != null && A_3.Length > 0)
				{
					TextFormatFlags flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter;
					TextRenderer.DrawText(A_0, A_3, A_2, A_1, SystemColors.ControlText, flags);
				}
				return true;
			}
			return false;
		}

		// Token: 0x040002FC RID: 764
		private VisualStyleRenderer a;
	}
}
