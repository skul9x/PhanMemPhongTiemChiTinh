using System;
using System.Windows.Forms;

namespace VMS.HIS.KN
{
	// Token: 0x02000006 RID: 6
	internal static class Program
	{
		// Token: 0x06000055 RID: 85 RVA: 0x0000784E File Offset: 0x00005A4E
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
