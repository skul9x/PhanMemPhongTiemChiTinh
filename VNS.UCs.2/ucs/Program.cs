using System;
using System.Windows.Forms;

namespace ucs
{
	// Token: 0x02000025 RID: 37
	internal static class Program
	{
		// Token: 0x060002BF RID: 703 RVA: 0x000124A7 File Offset: 0x000106A7
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
