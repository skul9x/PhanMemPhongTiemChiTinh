using System;
using System.Windows.Forms;

namespace xvLogs
{
	// Token: 0x02000004 RID: 4
	internal static class Program
	{
		// Token: 0x06000008 RID: 8 RVA: 0x0000213D File Offset: 0x0000033D
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
