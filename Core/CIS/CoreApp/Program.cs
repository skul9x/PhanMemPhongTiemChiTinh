using System;
using System.Windows.Forms;

namespace CIS.CoreApp
{
	// Token: 0x02000018 RID: 24
	internal static class Program
	{
		// Token: 0x060000EB RID: 235 RVA: 0x0000FB58 File Offset: 0x0000DD58
		[STAThread]
		private static void Main()
		{
			try
			{
				Application.EnableVisualStyles();
				Application.SetCompatibleTextRenderingDefault(false);
				Application.Run(new frm_MainForm_new());
			}
			catch
			{
			}
		}
	}
}
