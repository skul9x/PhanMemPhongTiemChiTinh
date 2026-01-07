using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000F9 RID: 249
	[DataObject]
	public class KcbPhieuchuyenvienController
	{
		// Token: 0x17000DB9 RID: 3513
		// (get) Token: 0x06002254 RID: 8788 RVA: 0x00084390 File Offset: 0x00082590
		protected string UserName
		{
			get
			{
				if (this.userName.Length == 0)
				{
					if (HttpContext.Current != null)
					{
						this.userName = HttpContext.Current.User.Identity.Name;
					}
					else
					{
						this.userName = Thread.CurrentPrincipal.Identity.Name;
					}
				}
				return this.userName;
			}
		}

		// Token: 0x06002255 RID: 8789 RVA: 0x00084400 File Offset: 0x00082600
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbPhieuchuyenvienCollection FetchAll()
		{
			KcbPhieuchuyenvienCollection kcbPhieuchuyenvienCollection = new KcbPhieuchuyenvienCollection();
			Query query = new Query(KcbPhieuchuyenvien.Schema);
			kcbPhieuchuyenvienCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbPhieuchuyenvienCollection;
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x00084434 File Offset: 0x00082634
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuchuyenvienCollection FetchByID(object IdPhieu)
		{
			return new KcbPhieuchuyenvienCollection().Where("id_phieu", IdPhieu).Load();
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x00084460 File Offset: 0x00082660
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbPhieuchuyenvienCollection FetchByQuery(Query qry)
		{
			KcbPhieuchuyenvienCollection kcbPhieuchuyenvienCollection = new KcbPhieuchuyenvienCollection();
			kcbPhieuchuyenvienCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbPhieuchuyenvienCollection;
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x00084488 File Offset: 0x00082688
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdPhieu)
		{
			return ActiveRecord<KcbPhieuchuyenvien>.Delete(IdPhieu) == 1;
		}

		// Token: 0x06002259 RID: 8793 RVA: 0x000844A4 File Offset: 0x000826A4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdPhieu)
		{
			return ActiveRecord<KcbPhieuchuyenvien>.Destroy(IdPhieu) == 1;
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000844C0 File Offset: 0x000826C0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long SoChuyentuyen, long IdBenhnhan, string MaLuotkham, DateTime NgayChuyenvien, short IdBenhvienChuyenden, string DauhieuCls, string KetquaXnCls, string Mabenh, string ChanDoan, string ThuocSudung, string TrangthaiBenhnhan, string LydoChuyen, string HuongDieutri, string PhuongtienChuyen, string TenNguoichuyen, int? IdKhoanoitru, int? IdBuong, int? IdGiuong, int? IdRavien, byte NoiTru, short? IdBacsiChuyenvien, DateTime NgayTao, string NguoiTao, string IpMaytao, string NguoiSua, DateTime? NgaySua)
		{
			new KcbPhieuchuyenvien
			{
				SoChuyentuyen = SoChuyentuyen,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayChuyenvien = NgayChuyenvien,
				IdBenhvienChuyenden = IdBenhvienChuyenden,
				DauhieuCls = DauhieuCls,
				KetquaXnCls = KetquaXnCls,
				Mabenh = Mabenh,
				ChanDoan = ChanDoan,
				ThuocSudung = ThuocSudung,
				TrangthaiBenhnhan = TrangthaiBenhnhan,
				LydoChuyen = LydoChuyen,
				HuongDieutri = HuongDieutri,
				PhuongtienChuyen = PhuongtienChuyen,
				TenNguoichuyen = TenNguoichuyen,
				IdKhoanoitru = IdKhoanoitru,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				IdRavien = IdRavien,
				NoiTru = NoiTru,
				IdBacsiChuyenvien = IdBacsiChuyenvien,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				IpMaytao = IpMaytao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000845C8 File Offset: 0x000827C8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdPhieu, long SoChuyentuyen, long IdBenhnhan, string MaLuotkham, DateTime NgayChuyenvien, short IdBenhvienChuyenden, string DauhieuCls, string KetquaXnCls, string Mabenh, string ChanDoan, string ThuocSudung, string TrangthaiBenhnhan, string LydoChuyen, string HuongDieutri, string PhuongtienChuyen, string TenNguoichuyen, int? IdKhoanoitru, int? IdBuong, int? IdGiuong, int? IdRavien, byte NoiTru, short? IdBacsiChuyenvien, DateTime NgayTao, string NguoiTao, string IpMaytao, string NguoiSua, DateTime? NgaySua)
		{
			KcbPhieuchuyenvien kcbPhieuchuyenvien = new KcbPhieuchuyenvien();
			kcbPhieuchuyenvien.MarkOld();
			kcbPhieuchuyenvien.IsLoaded = true;
			kcbPhieuchuyenvien.IdPhieu = IdPhieu;
			kcbPhieuchuyenvien.SoChuyentuyen = SoChuyentuyen;
			kcbPhieuchuyenvien.IdBenhnhan = IdBenhnhan;
			kcbPhieuchuyenvien.MaLuotkham = MaLuotkham;
			kcbPhieuchuyenvien.NgayChuyenvien = NgayChuyenvien;
			kcbPhieuchuyenvien.IdBenhvienChuyenden = IdBenhvienChuyenden;
			kcbPhieuchuyenvien.DauhieuCls = DauhieuCls;
			kcbPhieuchuyenvien.KetquaXnCls = KetquaXnCls;
			kcbPhieuchuyenvien.Mabenh = Mabenh;
			kcbPhieuchuyenvien.ChanDoan = ChanDoan;
			kcbPhieuchuyenvien.ThuocSudung = ThuocSudung;
			kcbPhieuchuyenvien.TrangthaiBenhnhan = TrangthaiBenhnhan;
			kcbPhieuchuyenvien.LydoChuyen = LydoChuyen;
			kcbPhieuchuyenvien.HuongDieutri = HuongDieutri;
			kcbPhieuchuyenvien.PhuongtienChuyen = PhuongtienChuyen;
			kcbPhieuchuyenvien.TenNguoichuyen = TenNguoichuyen;
			kcbPhieuchuyenvien.IdKhoanoitru = IdKhoanoitru;
			kcbPhieuchuyenvien.IdBuong = IdBuong;
			kcbPhieuchuyenvien.IdGiuong = IdGiuong;
			kcbPhieuchuyenvien.IdRavien = IdRavien;
			kcbPhieuchuyenvien.NoiTru = NoiTru;
			kcbPhieuchuyenvien.IdBacsiChuyenvien = IdBacsiChuyenvien;
			kcbPhieuchuyenvien.NgayTao = NgayTao;
			kcbPhieuchuyenvien.NguoiTao = NguoiTao;
			kcbPhieuchuyenvien.IpMaytao = IpMaytao;
			kcbPhieuchuyenvien.NguoiSua = NguoiSua;
			kcbPhieuchuyenvien.NgaySua = NgaySua;
			kcbPhieuchuyenvien.Save(this.UserName);
		}

		// Token: 0x04000794 RID: 1940
		private KcbPhieuchuyenvien thisSchemaLoad = new KcbPhieuchuyenvien();

		// Token: 0x04000795 RID: 1941
		private string userName = string.Empty;
	}
}
