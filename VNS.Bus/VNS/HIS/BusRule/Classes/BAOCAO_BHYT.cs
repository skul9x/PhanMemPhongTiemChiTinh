using System;
using System.Data;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000015 RID: 21
	public class BAOCAO_BHYT
	{
		// Token: 0x06000161 RID: 353 RVA: 0x00016D2B File Offset: 0x00014F2B
		public BAOCAO_BHYT()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00016D44 File Offset: 0x00014F44
		public static bool BhytKiemtratruockhiHuyinphoiBHYT(long Id_benhnhan, string ma_luotkham)
		{
			int num = -1;
			StoredProcedure storedProcedure = SPs.BhytKiemtratruockhiHuyinphoiBHYT(new long?(Id_benhnhan), ma_luotkham, new int?(num));
			storedProcedure.Execute();
			num = Utility.Int32Dbnull(storedProcedure.OutputValues[0]);
			return num == 0;
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00016D88 File Offset: 0x00014F88
		public DataTable BHYT_80A(DateTime FromDate, DateTime ToDate, string ObjectTypeCode)
		{
			return SPs.Bhyt80a(new DateTime?(FromDate), new DateTime?(ToDate), ObjectTypeCode).GetDataSet().Tables[0];
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00016DBC File Offset: 0x00014FBC
		public DataTable BHYT_79A(DateTime FromDate, DateTime ToDate, string ObjectTypeCode)
		{
			return SPs.Bhyt79a(new DateTime?(FromDate), new DateTime?(ToDate), ObjectTypeCode).GetDataSet().Tables[0];
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00016DF0 File Offset: 0x00014FF0
		public DataTable BHYT_14A_NEW(DateTime? FromDate, DateTime? ToDate, string ObjecType, string Nhom)
		{
			return SPs.Bhyt14a(FromDate, ToDate, ObjecType, Nhom).GetDataSet().Tables[0];
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00016E1C File Offset: 0x0001501C
		public DataTable BHYT_05A_TH(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode, string Nhom, int? TrangThai, string InsObjectCodeTP, int? ThatAo)
		{
			return SPs.Bhyt05aTh(FromDate, ToDate, ObjectTypeCode, Nhom, TrangThai, InsObjectCodeTP, new int?(-1)).GetDataSet().Tables[0];
		}

		// Token: 0x06000167 RID: 359 RVA: 0x00016E54 File Offset: 0x00015054
		public DataTable BHYT_05A_CT(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode, int? Type, int? DungTuyen, string InsClinicCOde, string SurveysCode)
		{
			return SPs.Bhyt05aCt(FromDate, ToDate, ObjectTypeCode, Type, DungTuyen, InsClinicCOde, SurveysCode).GetDataSet().Tables[0];
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00016E88 File Offset: 0x00015088
		public DataTable BHYT_25A_TH(DateTime? FromDate, DateTime? ToDate, string DoiTuong, int? LoaiBHYT)
		{
			return SPs.Bhyt25aTh(FromDate, ToDate, DoiTuong, LoaiBHYT).GetDataSet().Tables[0];
		}

		// Token: 0x06000169 RID: 361 RVA: 0x00016EB4 File Offset: 0x000150B4
		public DataTable BHYT_25A_CT(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode, int? _Type, int? DungTuyen, string NgoaiTuyen, string InsObjectTP, int? NTNT)
		{
			return SPs.Bhyt25aCt(FromDate, ToDate, ObjectTypeCode, _Type, DungTuyen, NgoaiTuyen, InsObjectTP, NTNT).GetDataSet().Tables[0];
		}

		// Token: 0x0600016A RID: 362 RVA: 0x00016EE8 File Offset: 0x000150E8
		public DataTable BHYT_20A(string fromDate, string toDate, string ObjectTypeCode, int? NTNT, int? DrugID, short? DrugTypeID, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI, int? BacSyCD)
		{
			return SPs.Bhyt20a(fromDate, toDate, ObjectTypeCode, NTNT, DrugID, DrugTypeID, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI, BacSyCD).GetDataSet().Tables[0];
		}

		// Token: 0x0600016B RID: 363 RVA: 0x00016F28 File Offset: 0x00015128
		public DataTable BHYT_20A_PHANTUYEN(string fromDate, string toDate, string ObjectTypeCode, int? NTNT, int? DrugID, short? DrugTypeID, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI, int? BacSyCD)
		{
			return SPs.Bhyt20aPhantuyen(fromDate, toDate, ObjectTypeCode, NTNT, DrugID, DrugTypeID, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI, BacSyCD).GetDataSet().Tables[0];
		}

		// Token: 0x0600016C RID: 364 RVA: 0x00016F68 File Offset: 0x00015168
		public DataTable BHYT_19A(string fromDate, string toDate, string ObjectTypeCode, int? NTNT, int? DrugID, short? DrugTypeID, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI, int? BacSyCD)
		{
			return SPs.Bhyt19a(fromDate, toDate, ObjectTypeCode, NTNT, DrugID, DrugTypeID, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI, BacSyCD).GetDataSet().Tables[0];
		}

		// Token: 0x0600016D RID: 365 RVA: 0x00016FA8 File Offset: 0x000151A8
		public DataTable BHYT_19A_PHANTUYEN(string fromDate, string toDate, string ObjectTypeCode, int? NTNT, int? DrugID, short? DrugTypeID, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI, int? BacSyCD)
		{
			return SPs.Bhyt19aPhantuyen(fromDate, toDate, ObjectTypeCode, NTNT, DrugID, DrugTypeID, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI, BacSyCD).GetDataSet().Tables[0];
		}

		// Token: 0x0600016E RID: 366 RVA: 0x00016FE8 File Offset: 0x000151E8
		public DataTable BHYT_21A(DateTime? fromDate, DateTime? toDate, string ObjectTypeCode, int? NTNT, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI)
		{
			return SPs.Bhyt21a(fromDate, toDate, ObjectTypeCode, NTNT, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI).GetDataSet().Tables[0];
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00017020 File Offset: 0x00015220
		public DataTable BHYT_21A_PHANTUYEN(DateTime? fromDate, DateTime? toDate, string ObjectTypeCode, int? NTNT, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI)
		{
			return SPs.Bhyt21aPhantuyen(fromDate, toDate, ObjectTypeCode, NTNT, Nhom, Tuyen, InsClinicCode, InsObjectCodeTP, MaDKKCB, TRANGTHAI).GetDataSet().Tables[0];
		}

		// Token: 0x04000030 RID: 48
		private Logger log;
	}
}
