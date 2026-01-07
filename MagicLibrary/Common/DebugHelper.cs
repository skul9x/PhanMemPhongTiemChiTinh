using System;
using System.Windows.Forms;

namespace Crownwood.Magic.Common
{
	// Token: 0x02000014 RID: 20
	public class DebugHelper
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00003B37 File Offset: 0x00002B37
		public static void ListControls(Control.ControlCollection controls)
		{
			DebugHelper.ListControls("Control Collection", controls, false);
		}

		// Token: 0x060000AF RID: 175 RVA: 0x00003B45 File Offset: 0x00002B45
		public static void ListControls(string title, Control.ControlCollection controls)
		{
			DebugHelper.ListControls(title, controls, false);
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00003B50 File Offset: 0x00002B50
		public static void ListControls(string title, Control.ControlCollection controls, bool fullName)
		{
			Console.WriteLine("\n{0}", title);
			int count = controls.Count;
			for (int i = 0; i < count; i++)
			{
				Control control = controls[i];
				string text;
				if (fullName)
				{
					text = control.GetType().FullName;
				}
				else
				{
					text = control.GetType().Name;
				}
				Console.WriteLine("{0} V:{1} T:{2} N:{3}", new object[]
				{
					i,
					control.Visible,
					text,
					control.Name
				});
			}
		}
	}
}
