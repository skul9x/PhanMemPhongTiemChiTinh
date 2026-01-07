using System;
using System.Windows.Forms;

namespace ucs
{
	// Token: 0x02000016 RID: 22
	internal static class Program
	{
		// Token: 0x06000139 RID: 313 RVA: 0x000078D5 File Offset: 0x00005AD5
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
