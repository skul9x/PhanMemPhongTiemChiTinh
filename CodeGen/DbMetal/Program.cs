using System;
using System.Windows.Forms;

namespace DbMetal
{
	// Token: 0x0200002F RID: 47
	public class Program
	{
		// Token: 0x060001FD RID: 509 RVA: 0x0000E0E0 File Offset: 0x0000C2E0
		[STAThread]
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new CodeGenerator());
		}
	}
}
