using System;
using System.Data;
using NLog;
using VNS.HIS.DAL;

namespace VNS.HIS.NGHIEPVU.THUOC
{
	// Token: 0x0200002A RID: 42
	public class DuocNoitru
	{
		// Token: 0x060002D5 RID: 725 RVA: 0x00038E49 File Offset: 0x00037049
		public DuocNoitru()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x00038E60 File Offset: 0x00037060
		public static DataTable ThuocNoitruTimkiemPhieutrathuocthua(int? Id, string tungay, string denngay, byte? kieungay, int? idkhoatra, int? idkhonhan, int? nguoitra, int? nguoinhan, byte? trangthai, string kieuthuocvt)
		{
			return SPs.ThuocNoitruTimkiemPhieutrathuocthua(Id, tungay, denngay, kieungay, idkhoatra, idkhonhan, nguoitra, nguoinhan, trangthai, kieuthuocvt).GetDataSet().Tables[0];
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x00038E98 File Offset: 0x00037098
		public static DataSet ThuocNoitruLayChitietPhieutrathuocthua(int Id, byte tonghoplai)
		{
			return SPs.ThuocNoitruLayChitietPhieutrathuocthua(new int?(Id), new byte?(tonghoplai)).GetDataSet();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00038EC0 File Offset: 0x000370C0
		public static DataSet ThuocNoitruTimkiemThuocthuatralai(int? idkhoanoitru, int? idkholinh, string kieuthuocvt)
		{
			return SPs.ThuocNoitruTimkiemThuocthuatralai(idkhoanoitru, idkholinh, kieuthuocvt).GetDataSet();
		}

		// Token: 0x04000076 RID: 118
		private Logger log;
	}
}
