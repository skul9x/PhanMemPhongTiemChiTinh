using System;
using System.Drawing;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.GridEX.Internal
{
	// Token: 0x0200002E RID: 46
	internal class JNSEF
	{
		// Token: 0x06000A92 RID: 2706 RVA: 0x00052A71 File Offset: 0x00050C71
		internal static bool a(VisualStyleElement A_0)
		{
			if (!JNSEF.a())
			{
				return false;
			}
			if (!VisualStyleRenderer.IsElementDefined(A_0))
			{
				return false;
			}
			if (JNSEF.a == null)
			{
				JNSEF.a = new VisualStyleRenderer(A_0);
			}
			else
			{
				JNSEF.a.SetParameters(A_0);
			}
			return true;
		}

		// Token: 0x06000A93 RID: 2707 RVA: 0x00052AA8 File Offset: 0x00050CA8
		public static bool a()
		{
			bool result;
			try
			{
				if (!VisualStyleInformation.IsSupportedByOS)
				{
					result = false;
				}
				else if (VisualStyleInformation.IsEnabledByUser)
				{
					result = VisualStyleRenderer.IsSupported;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A94 RID: 2708 RVA: 0x00052AEC File Offset: 0x00050CEC
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			bool result;
			try
			{
				VisualStyleElement a_ = VisualStyleElement.Button.PushButton.Normal;
				if (A_4)
				{
					a_ = VisualStyleElement.Button.PushButton.Disabled;
				}
				else if (A_3)
				{
					a_ = VisualStyleElement.Button.PushButton.Pressed;
				}
				else if (A_2)
				{
					a_ = VisualStyleElement.Button.PushButton.Hot;
				}
				if (JNSEF.a(a_))
				{
					JNSEF.a.DrawBackground(A_0, A_1);
					result = true;
				}
				else
				{
					result = false;
				}
			}
			catch
			{
				result = false;
			}
			return result;
		}

		// Token: 0x06000A95 RID: 2709 RVA: 0x00052B54 File Offset: 0x00050D54
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				if (A_3)
				{
					a_ = VisualStyleElement.Button.CheckBox.MixedPressed;
				}
				else if (A_2)
				{
					a_ = VisualStyleElement.Button.CheckBox.MixedHot;
				}
				else
				{
					a_ = VisualStyleElement.Button.CheckBox.MixedNormal;
				}
			}
			else if (A_5)
			{
				if (A_3)
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedPressed;
				}
				else if (A_2)
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedHot;
				}
				else
				{
					a_ = VisualStyleElement.Button.CheckBox.CheckedNormal;
				}
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Button.CheckBox.UncheckedPressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.Button.CheckBox.UncheckedHot;
			}
			else
			{
				a_ = VisualStyleElement.Button.CheckBox.UncheckedNormal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A96 RID: 2710 RVA: 0x00052BD8 File Offset: 0x00050DD8
		public static bool b(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4, bool A_5)
		{
			return JNSEF.a(A_0, A_1, A_2, A_3, A_4, A_5);
		}

		// Token: 0x06000A97 RID: 2711 RVA: 0x00052BE8 File Offset: 0x00050DE8
		public static bool b(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (!A_4)
			{
				a_ = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ComboBox.DropDownButton.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ComboBox.DropDownButton.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ComboBox.DropDownButton.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A98 RID: 2712 RVA: 0x00052C34 File Offset: 0x00050E34
		public static bool c(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpDisabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpPressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.UpNormal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A99 RID: 2713 RVA: 0x00052C80 File Offset: 0x00050E80
		public static bool d(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownDisabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownPressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.DownNormal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A9A RID: 2714 RVA: 0x00052CCC File Offset: 0x00050ECC
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3)
		{
			VisualStyleElement a_;
			if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonVertical.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				if (JNSEF.a(VisualStyleElement.ScrollBar.GripperVertical.Normal))
				{
					JNSEF.a.DrawBackground(A_0, A_1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000A9B RID: 2715 RVA: 0x00052D24 File Offset: 0x00050F24
		public static bool e(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LowerTrackVertical.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A9C RID: 2716 RVA: 0x00052D70 File Offset: 0x00050F70
		public static bool f(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.UpperTrackVertical.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A9D RID: 2717 RVA: 0x00052DBC File Offset: 0x00050FBC
		public static bool g(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftDisabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftPressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.LeftNormal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A9E RID: 2718 RVA: 0x00052E08 File Offset: 0x00051008
		public static bool h(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightDisabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightPressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightHot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ArrowButton.RightNormal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000A9F RID: 2719 RVA: 0x00052E54 File Offset: 0x00051054
		public static bool b(Graphics A_0, Rectangle A_1, bool A_2, bool A_3)
		{
			VisualStyleElement a_;
			if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.ThumbButtonHorizontal.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				if (JNSEF.a(VisualStyleElement.ScrollBar.GripperHorizontal.Normal))
				{
					JNSEF.a.DrawBackground(A_0, A_1);
				}
				return true;
			}
			return false;
		}

		// Token: 0x06000AA0 RID: 2720 RVA: 0x00052EAC File Offset: 0x000510AC
		public static bool i(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.LeftTrackHorizontal.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000AA1 RID: 2721 RVA: 0x00052EF8 File Offset: 0x000510F8
		public static bool j(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (A_4)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Hot;
			}
			else
			{
				a_ = VisualStyleElement.ScrollBar.RightTrackHorizontal.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000AA2 RID: 2722 RVA: 0x00052F44 File Offset: 0x00051144
		public static bool k(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (!A_4)
			{
				a_ = VisualStyleElement.Spin.Up.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Spin.Up.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.Spin.Up.Hot;
			}
			else
			{
				a_ = VisualStyleElement.Spin.Up.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000AA3 RID: 2723 RVA: 0x00052F90 File Offset: 0x00051190
		public static bool l(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement a_;
			if (!A_4)
			{
				a_ = VisualStyleElement.Spin.Down.Disabled;
			}
			else if (A_3)
			{
				a_ = VisualStyleElement.Spin.Down.Pressed;
			}
			else if (A_2)
			{
				a_ = VisualStyleElement.Spin.Down.Hot;
			}
			else
			{
				a_ = VisualStyleElement.Spin.Down.Normal;
			}
			if (JNSEF.a(a_))
			{
				JNSEF.a.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x040003E1 RID: 993
		private const string _Deleted;

		// Token: 0x040003E2 RID: 994
		private const int _Deleted;

		// Token: 0x040003E3 RID: 995
		private const int $FD$BF9;

		// Token: 0x040003E4 RID: 996
		private const int $FD$BFA;

		// Token: 0x040003E5 RID: 997
		private const int $FD$BFB;

		// Token: 0x040003E6 RID: 998
		private const int $FD$BFC;

		// Token: 0x040003E7 RID: 999
		private const int $FD$BFD;

		// Token: 0x040003E8 RID: 1000
		private const int $FD$BFE;

		// Token: 0x040003E9 RID: 1001
		private const int $FD$BFF;

		// Token: 0x040003EA RID: 1002
		private const int $FD$C00;

		// Token: 0x040003EB RID: 1003
		private const int $FD$C01;

		// Token: 0x040003EC RID: 1004
		internal static VisualStyleRenderer a;
	}
}
