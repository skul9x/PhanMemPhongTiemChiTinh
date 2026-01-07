using System;
using System.Windows.Forms;
using VNS.Properties;

namespace ConfigProperty
{
	// Token: 0x02000003 RID: 3
	internal static class Program
	{
		// Token: 0x0600000C RID: 12 RVA: 0x00002796 File Offset: 0x00000996
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new VNS.Properties.frm_Properties());
		}
	}
}
