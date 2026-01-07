using System;
using System.Drawing;
using System.Security;
using System.Security.Permissions;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.UI.Internal
{
	// Token: 0x0200003C RID: 60
	internal class JNSG
	{
		// Token: 0x06000CE9 RID: 3305 RVA: 0x0004B200 File Offset: 0x00049400
		public static bool a()
		{
			return VisualStyleInformation.IsEnabledByUser && VisualStyleInformation.IsSupportedByOS;
		}

		// Token: 0x06000CEA RID: 3306 RVA: 0x0004B220 File Offset: 0x00049420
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
						IntPtr a_ = JNSBI.a(IntPtr.Zero, global::a.a("ᒫᓞᓝᓝᓘᓗ"));
						int oleColor = JNSBI.b(a_, 13);
						Color color = ColorTranslator.FromOle(oleColor);
						JNSBI.a(ref a_);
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

		// Token: 0x06000CEB RID: 3307 RVA: 0x0004B340 File Offset: 0x00049540
		public static bool b()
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
					IntPtr intPtr = JNSBI.b(IntPtr.Zero);
					int num = JNSBI.a(intPtr, 12).ToInt32();
					JNSBI.b(IntPtr.Zero, intPtr);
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

		// Token: 0x06000CEC RID: 3308 RVA: 0x0004B3D4 File Offset: 0x000495D4
		public static bool c()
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

		// Token: 0x06000CED RID: 3309 RVA: 0x0004B41C File Offset: 0x0004961C
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3)
		{
			VisualStyleElement element = VisualStyleElement.ComboBox.DropDownButton.Normal;
			if (!A_2)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			if (!VisualStyleRenderer.IsElementDefined(element))
			{
				return false;
			}
			VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
			Color color = visualStyleRenderer.GetColor(ColorProperty.BorderColor);
			Pen pen = new Pen(color);
			A_1 = JNSBD.a(A_0, pen, A_1);
			pen.Dispose();
			if (!A_3)
			{
				pen = new Pen(SystemColors.ControlLightLight);
				JNSBD.a(A_0, pen, A_1);
				pen.Dispose();
			}
			return true;
		}

		// Token: 0x06000CEE RID: 3310 RVA: 0x0004B48C File Offset: 0x0004968C
		public static bool b(Graphics A_0, Rectangle A_1, bool A_2, bool A_3)
		{
			VisualStyleElement element = VisualStyleElement.ComboBox.DropDownButton.Normal;
			if (!A_2)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Hot;
			}
			if (!VisualStyleRenderer.IsElementDefined(element))
			{
				return false;
			}
			VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
			Color color = visualStyleRenderer.GetColor(ColorProperty.BorderColor);
			Pen pen = new Pen(color);
			A_1 = JNSBD.a(A_0, pen, A_1);
			pen.Dispose();
			if (VisualStyleInformation.DisplayName == global::a.a("ᓀᓒᓗᓍᓘᓠᓜᒉᓁᒹᒉᓜᓝᓢᓕᓎ"))
			{
				pen = new Pen(SystemColors.ControlLightLight);
				JNSBD.a(A_0, pen, A_1);
				pen.Dispose();
			}
			return true;
		}
	}
}
