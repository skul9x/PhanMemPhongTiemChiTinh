using System;
using System.Windows.Forms;

namespace VMS.HIS.BHYT
{
	// Token: 0x0200000E RID: 14
	internal class Program
	{
		// Token: 0x060000A9 RID: 169 RVA: 0x0001F64C File Offset: 0x0001D84C
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new FrmDanhsachBenhnhanInphoiBhyt());
		}
	}
}
