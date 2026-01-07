using System;
using System.Windows.Forms;

namespace USBSecurity
{
	// Token: 0x02000003 RID: 3
	internal static class Program
	{
		// Token: 0x06000004 RID: 4 RVA: 0x00002119 File Offset: 0x00000319
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new fUSBDongle());
		}
	}
}
