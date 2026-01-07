using System;
using VNS.HIS.UCs;
using VNS.HIS.UI.DANHMUC;
using VNS.Libs;

namespace VNS.HIS.UI.Classess
{
	// Token: 0x02000002 RID: 2
	public class dmucchunghelper
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public static void ShowMe(AutoCompleteTextbox_Danhmucchung txt)
		{
			try
			{
				DMUC_DCHUNG dmuc_DCHUNG = new DMUC_DCHUNG(txt.LOAI_DANHMUC);
				dmuc_DCHUNG.ShowDialog();
				if (!dmuc_DCHUNG.m_blnCancel)
				{
					string myCode = txt.myCode;
					txt.Init();
					txt.SetCode(myCode);
					txt.Focus();
				}
			}
			catch (Exception ex)
			{
				Utility.CatchException(ex);
			}
		}
	}
}
