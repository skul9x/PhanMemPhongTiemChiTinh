using System;
using System.Windows.Forms;

namespace GetComInfor
{
	// Token: 0x02000009 RID: 9
	internal static class Program
	{
		// Token: 0x06000060 RID: 96 RVA: 0x00006746 File Offset: 0x00004946
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new Form1());
		}
	}
}
