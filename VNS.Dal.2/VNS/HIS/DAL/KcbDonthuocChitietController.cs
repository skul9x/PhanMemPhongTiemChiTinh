using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D8 RID: 216
	[DataObject]
	public class KcbDonthuocChitietController
	{
		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x0007229C File Offset: 0x0007049C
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

		// Token: 0x06001DC0 RID: 7616 RVA: 0x0007230C File Offset: 0x0007050C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbDonthuocChitietCollection FetchAll()
		{
			KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new KcbDonthuocChitietCollection();
			Query query = new Query(KcbDonthuocChitiet.Schema);
			kcbDonthuocChitietCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbDonthuocChitietCollection;
		}

		// Token: 0x06001DC1 RID: 7617 RVA: 0x00072340 File Offset: 0x00070540
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDonthuocChitietCollection FetchByID(object IdChitietdonthuoc)
		{
			return new KcbDonthuocChitietCollection().Where("id_chitietdonthuoc", IdChitietdonthuoc).Load();
		}

		// Token: 0x06001DC2 RID: 7618 RVA: 0x0007236C File Offset: 0x0007056C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbDonthuocChitietCollection FetchByQuery(Query qry)
		{
			KcbDonthuocChitietCollection kcbDonthuocChitietCollection = new KcbDonthuocChitietCollection();
			kcbDonthuocChitietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbDonthuocChitietCollection;
		}

		// Token: 0x06001DC3 RID: 7619 RVA: 0x00072394 File Offset: 0x00070594
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChitietdonthuoc)
		{
			return ActiveRecord<KcbDonthuocChitiet>.Delete(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06001DC4 RID: 7620 RVA: 0x000723B0 File Offset: 0x000705B0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChitietdonthuoc)
		{
			return ActiveRecord<KcbDonthuocChitiet>.Destroy(IdChitietdonthuoc) == 1;
		}

		// Token: 0x06001DC5 RID: 7621 RVA: 0x000723CC File Offset: 0x000705CC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdDonthuoc, long? IdDonthuocChuyengoi, long? IdBenhnhan, string MaLuotkham, long? IdKham, int? IdKho, int IdThuoc, DateTime NgayHethan, decimal SoLuong, decimal? SluongMua, decimal? SluongLinh, decimal DonGia, long? IdThuockho, DateTime? NgayNhap, decimal? GiaNhap, decimal? GiaBan, decimal? GiaBhyt, string SoLo, decimal? Vat, string MaNhacungcap, decimal? PhuThu, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, int? SoluongHuy, byte? TrangthaiHuy, string NguoiHuy, DateTime? NgayHuy, byte? TuTuc, byte? TrangThai, byte? TrangthaiTonghop, DateTime? NgayXacnhan, byte? TrangthaiBhyt, short? SttIn, string MadoituongGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, string MaDoituongKcb, int? IdThanhtoan, byte? TrangthaiThanhtoan, DateTime? NgayThanhtoan, string CachDung, string ChidanThem, string DonviTinh, string SolanDung, string SoluongDung, byte? TrangthaiChuyen, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, string KieuBiendong, byte? NguonThanhtoan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DaDung, string LydoTiemchung, short? NguoiTiem, string VitriTiem, byte? MuiThu, DateTime? NgayhenMuiketiep, string PhanungSautiem, string Xutri, string KetluanNguyennhan, string KetQua, DateTime? NgaySudung, string SoDky, string SoQdinhthau, decimal? SluongTralai)
		{
			new KcbDonthuocChitiet
			{
				IdDonthuoc = IdDonthuoc,
				IdDonthuocChuyengoi = IdDonthuocChuyengoi,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				IdKham = IdKham,
				IdKho = IdKho,
				IdThuoc = IdThuoc,
				NgayHethan = NgayHethan,
				SoLuong = SoLuong,
				SluongMua = SluongMua,
				SluongLinh = SluongLinh,
				DonGia = DonGia,
				IdThuockho = IdThuockho,
				NgayNhap = NgayNhap,
				GiaNhap = GiaNhap,
				GiaBan = GiaBan,
				GiaBhyt = GiaBhyt,
				SoLo = SoLo,
				Vat = Vat,
				MaNhacungcap = MaNhacungcap,
				PhuThu = PhuThu,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				MotaThem = MotaThem,
				SoluongHuy = SoluongHuy,
				TrangthaiHuy = TrangthaiHuy,
				NguoiHuy = NguoiHuy,
				NgayHuy = NgayHuy,
				TuTuc = TuTuc,
				TrangThai = TrangThai,
				TrangthaiTonghop = TrangthaiTonghop,
				NgayXacnhan = NgayXacnhan,
				TrangthaiBhyt = TrangthaiBhyt,
				SttIn = SttIn,
				MadoituongGia = MadoituongGia,
				PtramBhytGoc = PtramBhytGoc,
				PtramBhyt = PtramBhyt,
				BhytChitra = BhytChitra,
				BnhanChitra = BnhanChitra,
				MaDoituongKcb = MaDoituongKcb,
				IdThanhtoan = IdThanhtoan,
				TrangthaiThanhtoan = TrangthaiThanhtoan,
				NgayThanhtoan = NgayThanhtoan,
				CachDung = CachDung,
				ChidanThem = ChidanThem,
				DonviTinh = DonviTinh,
				SolanDung = SolanDung,
				SoluongDung = SoluongDung,
				TrangthaiChuyen = TrangthaiChuyen,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				TileChietkhau = TileChietkhau,
				TienChietkhau = TienChietkhau,
				KieuChietkhau = KieuChietkhau,
				IdGoi = IdGoi,
				TrongGoi = TrongGoi,
				KieuBiendong = KieuBiendong,
				NguonThanhtoan = NguonThanhtoan,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				DaDung = DaDung,
				LydoTiemchung = LydoTiemchung,
				NguoiTiem = NguoiTiem,
				VitriTiem = VitriTiem,
				MuiThu = MuiThu,
				NgayhenMuiketiep = NgayhenMuiketiep,
				PhanungSautiem = PhanungSautiem,
				Xutri = Xutri,
				KetluanNguyennhan = KetluanNguyennhan,
				KetQua = KetQua,
				NgaySudung = NgaySudung,
				SoDky = SoDky,
				SoQdinhthau = SoQdinhthau,
				SluongTralai = SluongTralai
			}.Save(this.UserName);
		}

		// Token: 0x06001DC6 RID: 7622 RVA: 0x000726A8 File Offset: 0x000708A8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChitietdonthuoc, long IdDonthuoc, long? IdDonthuocChuyengoi, long? IdBenhnhan, string MaLuotkham, long? IdKham, int? IdKho, int IdThuoc, DateTime NgayHethan, decimal SoLuong, decimal? SluongMua, decimal? SluongLinh, decimal DonGia, long? IdThuockho, DateTime? NgayNhap, decimal? GiaNhap, decimal? GiaBan, decimal? GiaBhyt, string SoLo, decimal? Vat, string MaNhacungcap, decimal? PhuThu, decimal? PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, int? SoluongHuy, byte? TrangthaiHuy, string NguoiHuy, DateTime? NgayHuy, byte? TuTuc, byte? TrangThai, byte? TrangthaiTonghop, DateTime? NgayXacnhan, byte? TrangthaiBhyt, short? SttIn, string MadoituongGia, decimal? PtramBhytGoc, decimal? PtramBhyt, decimal? BhytChitra, decimal? BnhanChitra, string MaDoituongKcb, int? IdThanhtoan, byte? TrangthaiThanhtoan, DateTime? NgayThanhtoan, string CachDung, string ChidanThem, string DonviTinh, string SolanDung, string SoluongDung, byte? TrangthaiChuyen, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, decimal? TileChietkhau, decimal? TienChietkhau, string KieuChietkhau, int? IdGoi, byte? TrongGoi, string KieuBiendong, byte? NguonThanhtoan, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, byte? DaDung, string LydoTiemchung, short? NguoiTiem, string VitriTiem, byte? MuiThu, DateTime? NgayhenMuiketiep, string PhanungSautiem, string Xutri, string KetluanNguyennhan, string KetQua, DateTime? NgaySudung, string SoDky, string SoQdinhthau, decimal? SluongTralai)
		{
			KcbDonthuocChitiet kcbDonthuocChitiet = new KcbDonthuocChitiet();
			kcbDonthuocChitiet.MarkOld();
			kcbDonthuocChitiet.IsLoaded = true;
			kcbDonthuocChitiet.IdChitietdonthuoc = IdChitietdonthuoc;
			kcbDonthuocChitiet.IdDonthuoc = IdDonthuoc;
			kcbDonthuocChitiet.IdDonthuocChuyengoi = IdDonthuocChuyengoi;
			kcbDonthuocChitiet.IdBenhnhan = IdBenhnhan;
			kcbDonthuocChitiet.MaLuotkham = MaLuotkham;
			kcbDonthuocChitiet.IdKham = IdKham;
			kcbDonthuocChitiet.IdKho = IdKho;
			kcbDonthuocChitiet.IdThuoc = IdThuoc;
			kcbDonthuocChitiet.NgayHethan = NgayHethan;
			kcbDonthuocChitiet.SoLuong = SoLuong;
			kcbDonthuocChitiet.SluongMua = SluongMua;
			kcbDonthuocChitiet.SluongLinh = SluongLinh;
			kcbDonthuocChitiet.DonGia = DonGia;
			kcbDonthuocChitiet.IdThuockho = IdThuockho;
			kcbDonthuocChitiet.NgayNhap = NgayNhap;
			kcbDonthuocChitiet.GiaNhap = GiaNhap;
			kcbDonthuocChitiet.GiaBan = GiaBan;
			kcbDonthuocChitiet.GiaBhyt = GiaBhyt;
			kcbDonthuocChitiet.SoLo = SoLo;
			kcbDonthuocChitiet.Vat = Vat;
			kcbDonthuocChitiet.MaNhacungcap = MaNhacungcap;
			kcbDonthuocChitiet.PhuThu = PhuThu;
			kcbDonthuocChitiet.PhuthuDungtuyen = PhuthuDungtuyen;
			kcbDonthuocChitiet.PhuthuTraituyen = PhuthuTraituyen;
			kcbDonthuocChitiet.MotaThem = MotaThem;
			kcbDonthuocChitiet.SoluongHuy = SoluongHuy;
			kcbDonthuocChitiet.TrangthaiHuy = TrangthaiHuy;
			kcbDonthuocChitiet.NguoiHuy = NguoiHuy;
			kcbDonthuocChitiet.NgayHuy = NgayHuy;
			kcbDonthuocChitiet.TuTuc = TuTuc;
			kcbDonthuocChitiet.TrangThai = TrangThai;
			kcbDonthuocChitiet.TrangthaiTonghop = TrangthaiTonghop;
			kcbDonthuocChitiet.NgayXacnhan = NgayXacnhan;
			kcbDonthuocChitiet.TrangthaiBhyt = TrangthaiBhyt;
			kcbDonthuocChitiet.SttIn = SttIn;
			kcbDonthuocChitiet.MadoituongGia = MadoituongGia;
			kcbDonthuocChitiet.PtramBhytGoc = PtramBhytGoc;
			kcbDonthuocChitiet.PtramBhyt = PtramBhyt;
			kcbDonthuocChitiet.BhytChitra = BhytChitra;
			kcbDonthuocChitiet.BnhanChitra = BnhanChitra;
			kcbDonthuocChitiet.MaDoituongKcb = MaDoituongKcb;
			kcbDonthuocChitiet.IdThanhtoan = IdThanhtoan;
			kcbDonthuocChitiet.TrangthaiThanhtoan = TrangthaiThanhtoan;
			kcbDonthuocChitiet.NgayThanhtoan = NgayThanhtoan;
			kcbDonthuocChitiet.CachDung = CachDung;
			kcbDonthuocChitiet.ChidanThem = ChidanThem;
			kcbDonthuocChitiet.DonviTinh = DonviTinh;
			kcbDonthuocChitiet.SolanDung = SolanDung;
			kcbDonthuocChitiet.SoluongDung = SoluongDung;
			kcbDonthuocChitiet.TrangthaiChuyen = TrangthaiChuyen;
			kcbDonthuocChitiet.NgayTao = NgayTao;
			kcbDonthuocChitiet.NguoiTao = NguoiTao;
			kcbDonthuocChitiet.NgaySua = NgaySua;
			kcbDonthuocChitiet.NguoiSua = NguoiSua;
			kcbDonthuocChitiet.TileChietkhau = TileChietkhau;
			kcbDonthuocChitiet.TienChietkhau = TienChietkhau;
			kcbDonthuocChitiet.KieuChietkhau = KieuChietkhau;
			kcbDonthuocChitiet.IdGoi = IdGoi;
			kcbDonthuocChitiet.TrongGoi = TrongGoi;
			kcbDonthuocChitiet.KieuBiendong = KieuBiendong;
			kcbDonthuocChitiet.NguonThanhtoan = NguonThanhtoan;
			kcbDonthuocChitiet.IpMaytao = IpMaytao;
			kcbDonthuocChitiet.IpMaysua = IpMaysua;
			kcbDonthuocChitiet.TenMaytao = TenMaytao;
			kcbDonthuocChitiet.TenMaysua = TenMaysua;
			kcbDonthuocChitiet.DaDung = DaDung;
			kcbDonthuocChitiet.LydoTiemchung = LydoTiemchung;
			kcbDonthuocChitiet.NguoiTiem = NguoiTiem;
			kcbDonthuocChitiet.VitriTiem = VitriTiem;
			kcbDonthuocChitiet.MuiThu = MuiThu;
			kcbDonthuocChitiet.NgayhenMuiketiep = NgayhenMuiketiep;
			kcbDonthuocChitiet.PhanungSautiem = PhanungSautiem;
			kcbDonthuocChitiet.Xutri = Xutri;
			kcbDonthuocChitiet.KetluanNguyennhan = KetluanNguyennhan;
			kcbDonthuocChitiet.KetQua = KetQua;
			kcbDonthuocChitiet.NgaySudung = NgaySudung;
			kcbDonthuocChitiet.SoDky = SoDky;
			kcbDonthuocChitiet.SoQdinhthau = SoQdinhthau;
			kcbDonthuocChitiet.SluongTralai = SluongTralai;
			kcbDonthuocChitiet.Save(this.UserName);
		}

		// Token: 0x040006A6 RID: 1702
		private KcbDonthuocChitiet thisSchemaLoad = new KcbDonthuocChitiet();

		// Token: 0x040006A7 RID: 1703
		private string userName = string.Empty;
	}
}
