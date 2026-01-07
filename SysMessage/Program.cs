using System;
using System.Windows.Forms;

namespace VietBa.HISLink.CommonLibrary
{
	// Token: 0x02000006 RID: 6
	internal static class Program
	{
		// Token: 0x06000035 RID: 53 RVA: 0x00006144 File Offset: 0x00004344
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new frmMessageList());
		}
	}
}
