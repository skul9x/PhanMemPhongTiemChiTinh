using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;

namespace Janus.Windows.CalendarCombo
{
	// Token: 0x02000029 RID: 41
	internal class JNSJ
	{
		// Token: 0x06000371 RID: 881 RVA: 0x000131AC File Offset: 0x000113AC
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2)
		{
			VisualStyleElement element;
			if (A_2)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Normal;
			}
			else
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				Color color = visualStyleRenderer.GetColor(ColorProperty.BorderColor);
				Pen pen = new Pen(color);
				A_1 = JNSN.a(A_0, pen, A_1);
				JNSN.a(A_0, SystemPens.Window, A_1);
				pen.Dispose();
				return true;
			}
			return false;
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00013210 File Offset: 0x00011410
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement element;
			if (!A_4)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Disabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Pressed;
			}
			else if (A_2)
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Hot;
			}
			else
			{
				element = VisualStyleElement.ComboBox.DropDownButton.Normal;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00013260 File Offset: 0x00011460
		public static bool b(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement element;
			if (!A_4)
			{
				element = VisualStyleElement.Spin.Up.Disabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.Spin.Up.Pressed;
			}
			else if (A_2)
			{
				element = VisualStyleElement.Spin.Up.Hot;
			}
			else
			{
				element = VisualStyleElement.Spin.Up.Normal;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x000132B0 File Offset: 0x000114B0
		public static bool c(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4)
		{
			VisualStyleElement element;
			if (!A_4)
			{
				element = VisualStyleElement.Spin.Down.Disabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.Spin.Down.Pressed;
			}
			else if (A_2)
			{
				element = VisualStyleElement.Spin.Down.Hot;
			}
			else
			{
				element = VisualStyleElement.Spin.Down.Normal;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000375 RID: 885 RVA: 0x00013300 File Offset: 0x00011500
		public static bool a(Graphics A_0, Rectangle A_1, bool A_2, bool A_3, bool A_4, bool A_5)
		{
			VisualStyleElement element;
			if (A_4)
			{
				if (!A_5)
				{
					element = VisualStyleElement.Button.CheckBox.CheckedDisabled;
				}
				else if (A_3)
				{
					element = VisualStyleElement.Button.CheckBox.CheckedPressed;
				}
				else if (A_2)
				{
					element = VisualStyleElement.Button.CheckBox.CheckedHot;
				}
				else
				{
					element = VisualStyleElement.Button.CheckBox.CheckedNormal;
				}
			}
			else if (!A_5)
			{
				element = VisualStyleElement.Button.CheckBox.UncheckedDisabled;
			}
			else if (A_3)
			{
				element = VisualStyleElement.Button.CheckBox.UncheckedPressed;
			}
			else if (A_2)
			{
				element = VisualStyleElement.Button.CheckBox.UncheckedHot;
			}
			else
			{
				element = VisualStyleElement.Button.CheckBox.UncheckedNormal;
			}
			if (VisualStyleRenderer.IsElementDefined(element))
			{
				VisualStyleRenderer visualStyleRenderer = new VisualStyleRenderer(element);
				visualStyleRenderer.DrawBackground(A_0, A_1);
				return true;
			}
			return false;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x00013380 File Offset: 0x00011580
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
	}
}
