using System;
using System.Windows.Forms;

namespace CheckHoSoThongTuyen
{
	// Token: 0x02000029 RID: 41
	internal static class Program
	{
		// Token: 0x06000293 RID: 659 RVA: 0x00005C74 File Offset: 0x00003E74
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
