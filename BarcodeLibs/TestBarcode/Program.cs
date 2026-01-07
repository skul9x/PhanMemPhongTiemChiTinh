using System;
using System.Windows.Forms;
using BarcodeLibs;

namespace TestBarcode
{
	// Token: 0x02000004 RID: 4
	internal static class Program
	{
		// Token: 0x06000006 RID: 6 RVA: 0x000022AE File Offset: 0x000004AE
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
