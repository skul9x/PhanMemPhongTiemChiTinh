using System;
using System.Drawing;
using System.Windows.Forms;

namespace VNS.Libs
{
	// Token: 0x02000030 RID: 48
	public static class FormExtensions
	{
		// Token: 0x060003D1 RID: 977 RVA: 0x0000AC18 File Offset: 0x00008E18
		public static bool? SetScreenToFirstNonPrimary(this Form self)
		{
			bool? result;
			try
			{
				Screen[] allScreens = Screen.AllScreens;
				if (allScreens.Length <= 1)
				{
					result = new bool?(false);
				}
				else
				{
					Screen obj = Screen.FromControl(self);
					foreach (Screen screen in allScreens)
					{
						if (!screen.Primary && !screen.Equals(obj))
						{
							Rectangle bounds = screen.Bounds;
							FormWindowState windowState = self.WindowState;
							if (windowState == FormWindowState.Maximized)
							{
								self.WindowState = FormWindowState.Normal;
								self.StartPosition = FormStartPosition.Manual;
								self.Location = bounds.Location;
								self.WindowState = FormWindowState.Maximized;
							}
							else
							{
								self.StartPosition = FormStartPosition.Manual;
								Size size = bounds.Size - self.Size;
								int x = bounds.Left + size.Width / 2;
								int y = bounds.Top + size.Height / 2;
								self.Location = new Point(x, y);
							}
							return new bool?(true);
						}
					}
					result = new bool?(false);
				}
			}
			catch (Exception ex)
			{
				result = null;
			}
			return result;
		}
	}
}
