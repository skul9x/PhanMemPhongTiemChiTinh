using System;
using System.Windows.Forms;

namespace VNS.QMS
{
	// Token: 0x02000009 RID: 9
	internal static class Program
	{
		// Token: 0x06000060 RID: 96 RVA: 0x000085B2 File Offset: 0x000067B2
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new frm_SoKham());
		}
	}
}
