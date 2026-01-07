using System;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x0200001E RID: 30
	public class KCB_QMS
	{
		// Token: 0x060001F6 RID: 502 RVA: 0x00024313 File Offset: 0x00022513
		public KCB_QMS()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0002432C File Offset: 0x0002252C
		public void LaySoKhamQMS(string MaQuay, string MaKhoa, string madoituongkcb, ref int SoKham, ref int idDichvukcb, ref int idQMS, byte uutien, int loaiqms, string loaiqmsbo)
		{
			SoKham = 0;
			idDichvukcb = 0;
			StoredProcedure storedProcedure = SPs.QmsLayso(MaQuay, MaKhoa, madoituongkcb, new int?(SoKham), new int?(idDichvukcb), new int?(idQMS), new byte?(uutien), new int?(loaiqms), loaiqmsbo);
			storedProcedure.Execute();
			SoKham = Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
			idDichvukcb = Utility.Int32Dbnull(storedProcedure.OutputValues[1]);
			idQMS = Utility.Int32Dbnull(storedProcedure.OutputValues[2]);
		}

		// Token: 0x04000045 RID: 69
		private Logger log;
	}
}
