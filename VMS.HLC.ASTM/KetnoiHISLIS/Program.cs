using System;
using System.Windows.Forms;

namespace KetnoiHISLIS
{
	// Token: 0x0200000E RID: 14
	internal static class Program
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00002EFE File Offset: 0x000010FE
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
