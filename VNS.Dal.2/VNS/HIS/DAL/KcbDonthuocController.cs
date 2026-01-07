using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D9 RID: 217
	[DataObject]
	public class KcbDonthuocController
	{
		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x06001DC8 RID: 7624 RVA: 0x000729BC File Offset: 0x00070BBC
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

		// Token: 0x06001DC9 RID: 7625 RVA: 0x00072A2C File Offset: 0x00070C2C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDonthuocCollection FetchAll()
		{
			KcbDonthuocCollection kcbDonthuocCollection = new KcbDonthuocCollection();
			Query query = new Query(KcbDonthuoc.Schema);
			kcbDonthuocCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDonthuocCollection;
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x00072A60 File Offset: 0x00070C60
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDonthuocCollection FetchByID(object IdDonthuoc)
		{
			return new KcbDonthuocCollection().Where("id_donthuoc", IdDonthuoc).Load();
		}

		// Token: 0x06001DCB RID: 7627 RVA: 0x00072A8C File Offset: 0x00070C8C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDonthuocCollection FetchByQuery(Query qry)
		{
			KcbDonthuocCollection kcbDonthuocCollection = new KcbDonthuocCollection();
			kcbDonthuocCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDonthuocCollection;
		}

		// Token: 0x06001DCC RID: 7628 RVA: 0x00072AB4 File Offset: 0x00070CB4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDonthuoc)
		{
			return ActiveRecord<KcbDonthuoc>.Delete(IdDonthuoc) == 1;
		}

		// Token: 0x06001DCD RID: 7629 RVA: 0x00072AD0 File Offset: 0x00070CD0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDonthuoc)
		{
			return ActiveRecord<KcbDonthuoc>.Destroy(IdDonthuoc) == 1;
		}

		// Token: 0x06001DCE RID: 7630 RVA: 0x00072AEC File Offset: 0x00070CEC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long? IdPhieudieutri, int? IdKhoadieutri, long? IdDonthuocthaythe, long? IdKham, long? IdBenhnhan, string MaLuotkham, DateTime NgayKedon, short? IdBacsiChidinh, byte TrangThai, byte? TthaiTonghop, byte TrangthaiThanhtoan, DateTime? NgayThanhtoan, int? IdGoi, byte? TrongGoi, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, string MotaThem, string TenDonthuoc, string MaDoituongKcb, byte? Noitru, byte? KieuDonthuoc, short? IdPhongkham, long? IdBuongGiuong, short? IdBuongNoitru, short? IdGiuongNoitru, string LoidanBacsi, DateTime? NgayTaikham, string TaiKham, string MaKhoaThuchien, DateTime? NgayCapphat, string KieuThuocvattu, DateTime? NgayChot, int? IdChot, DateTime? NgayHuychot, string NguoiHuychot, string LydoHuychot, DateTime? NgayHuyxacnhan, string NguoiHuyxacnhan, string LydoHuyxacnhan, DateTime? NgayXacnhan, string NguoiXacnhan, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string LastActionName)
		{
			new KcbDonthuoc
			{
				IdPhieudieutri = IdPhieudieutri,
				IdKhoadieutri = IdKhoadieutri,
				IdDonthuocthaythe = IdDonthuocthaythe,
				IdKham = IdKham,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayKedon = NgayKedon,
				IdBacsiChidinh = IdBacsiChidinh,
				TrangThai = TrangThai,
				TthaiTonghop = TthaiTonghop,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				MotaThem = MotaThem,
				TenDonthuoc = TenDonthuoc,
				MaDoituongKcb = MaDoituongKcb,
				Noitru = Noitru,
				KieuDonthuoc = KieuDonthuoc,
				IdPhongkham = IdPhongkham,
				IdBuongGiuong = IdBuongGiuong,
				IdBuongNoitru = IdBuongNoitru,
				IdGiuongNoitru = IdGiuongNoitru,
				LoidanBacsi = LoidanBacsi,
				NgayTaikham = NgayTaikham,
				TaiKham = TaiKham,
				MaKhoaThuchien = MaKhoaThuchien,
				NgayCapphat = NgayCapphat,
				KieuThuocvattu = KieuThuocvattu,
				NgayChot = NgayChot,
				IdChot = IdChot,
				NgayHuychot = NgayHuychot,
				NguoiHuychot = NguoiHuychot,
				LydoHuychot = LydoHuychot,
				NgayHuyxacnhan = NgayHuyxacnhan,
				NguoiHuyxacnhan = NguoiHuyxacnhan,
				LydoHuyxacnhan = LydoHuyxacnhan,
				NgayXacnhan = NgayXacnhan,
				NguoiXacnhan = NguoiXacnhan,
				IdLichsuDoituongKcb = IdLichsuDoituongKcb,
				MatheBhyt = MatheBhyt,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				LastActionName = LastActionName
			}.Save(this.UserName);
		}

		// Token: 0x06001DCF RID: 7631 RVA: 0x00072CCC File Offset: 0x00070ECC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdDonthuoc, long? IdPhieudieutri, int? IdKhoadieutri, long? IdDonthuocthaythe, long? IdKham, long? IdBenhnhan, string MaLuotkham, DateTime NgayKedon, short? IdBacsiChidinh, byte TrangThai, byte? TthaiTonghop, byte TrangthaiThanhtoan, DateTime? NgayThanhtoan, int? IdGoi, byte? TrongGoi, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, string MotaThem, string TenDonthuoc, string MaDoituongKcb, byte? Noitru, byte? KieuDonthuoc, short? IdPhongkham, long? IdBuongGiuong, short? IdBuongNoitru, short? IdGiuongNoitru, string LoidanBacsi, DateTime? NgayTaikham, string TaiKham, string MaKhoaThuchien, DateTime? NgayCapphat, string KieuThuocvattu, DateTime? NgayChot, int? IdChot, DateTime? NgayHuychot, string NguoiHuychot, string LydoHuychot, DateTime? NgayHuyxacnhan, string NguoiHuyxacnhan, string LydoHuyxacnhan, DateTime? NgayXacnhan, string NguoiXacnhan, long? IdLichsuDoituongKcb, string MatheBhyt, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string LastActionName)
		{
			KcbDonthuoc kcbDonthuoc = new KcbDonthuoc();
			kcbDonthuoc.MarkOld();
			kcbDonthuoc.IsLoaded = true;
			kcbDonthuoc.IdDonthuoc = IdDonthuoc;
			kcbDonthuoc.IdPhieudieutri = IdPhieudieutri;
			kcbDonthuoc.IdKhoadieutri = IdKhoadieutri;
			kcbDonthuoc.IdDonthuocthaythe = IdDonthuocthaythe;
			kcbDonthuoc.IdKham = IdKham;
			kcbDonthuoc.IdBenhnhan = IdBenhnhan;
			kcbDonthuoc.MaLuotkham = MaLuotkham;
			kcbDonthuoc.NgayKedon = NgayKedon;
			kcbDonthuoc.IdBacsiChidinh = IdBacsiChidinh;
			kcbDonthuoc.TrangThai = TrangThai;
			kcbDonthuoc.TthaiTonghop = TthaiTonghop;
			kcbDonthuoc.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbDonthuoc.NgayThanhtoan = NgayThanhtoan;
			kcbDonthuoc.IdGoi = IdGoi;
			kcbDonthuoc.TrongGoi = TrongGoi;
			kcbDonthuoc.NguoiTao = NguoiTao;
			kcbDonthuoc.NgayTao = NgayTao;
			kcbDonthuoc.NguoiSua = NguoiSua;
			kcbDonthuoc.NgaySua = NgaySua;
			kcbDonthuoc.MotaThem = MotaThem;
			kcbDonthuoc.TenDonthuoc = TenDonthuoc;
			kcbDonthuoc.MaDoituongKcb = MaDoituongKcb;
			kcbDonthuoc.Noitru = Noitru;
			kcbDonthuoc.KieuDonthuoc = KieuDonthuoc;
			kcbDonthuoc.IdPhongkham = IdPhongkham;
			kcbDonthuoc.IdBuongGiuong = IdBuongGiuong;
			kcbDonthuoc.IdBuongNoitru = IdBuongNoitru;
			kcbDonthuoc.IdGiuongNoitru = IdGiuongNoitru;
			kcbDonthuoc.LoidanBacsi = LoidanBacsi;
			kcbDonthuoc.NgayTaikham = NgayTaikham;
			kcbDonthuoc.TaiKham = TaiKham;
			kcbDonthuoc.MaKhoaThuchien = MaKhoaThuchien;
			kcbDonthuoc.NgayCapphat = NgayCapphat;
			kcbDonthuoc.KieuThuocvattu = KieuThuocvattu;
			kcbDonthuoc.NgayChot = NgayChot;
			kcbDonthuoc.IdChot = IdChot;
			kcbDonthuoc.NgayHuychot = NgayHuychot;
			kcbDonthuoc.NguoiHuychot = NguoiHuychot;
			kcbDonthuoc.LydoHuychot = LydoHuychot;
			kcbDonthuoc.NgayHuyxacnhan = NgayHuyxacnhan;
			kcbDonthuoc.NguoiHuyxacnhan = NguoiHuyxacnhan;
			kcbDonthuoc.LydoHuyxacnhan = LydoHuyxacnhan;
			kcbDonthuoc.NgayXacnhan = NgayXacnhan;
			kcbDonthuoc.NguoiXacnhan = NguoiXacnhan;
			kcbDonthuoc.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbDonthuoc.MatheBhyt = MatheBhyt;
			kcbDonthuoc.IpMaytao = IpMaytao;
			kcbDonthuoc.IpMaysua = IpMaysua;
			kcbDonthuoc.TenMaytao = TenMaytao;
			kcbDonthuoc.TenMaysua = TenMaysua;
			kcbDonthuoc.LastActionName = LastActionName;
			kcbDonthuoc.Save(this.UserName);
		}

		// Token: 0x040006A8 RID: 1704
		private KcbDonthuoc thisSchemaLoad = new KcbDonthuoc();

		// Token: 0x040006A9 RID: 1705
		private string userName = string.Empty;
	}
}
