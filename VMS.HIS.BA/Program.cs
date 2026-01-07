using System;
using System.Windows.Forms;
using VMS.HIS.BA.Forms;

namespace VMS.HIS.BA
{
	// Token: 0x02000004 RID: 4
	internal static class Program
	{
		// Token: 0x0600001E RID: 30 RVA: 0x00023AE0 File Offset: 0x00021CE0
		[STAThread]
		private static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new FrmHoSoCayThuocTranhThai());
		}
	}
}
