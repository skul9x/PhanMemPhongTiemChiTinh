using System;
using System.Data;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D2 RID: 466
	public class SPs
	{
		// Token: 0x06003C17 RID: 15383 RVA: 0x000DFF9C File Offset: 0x000DE19C
		public static StoredProcedure BaoCaoChiDinhGuimau(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? TrangThai, string kieukham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("BaoCao_ChiDinh_guimau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieukham", kieukham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x000E0090 File Offset: 0x000DE290
		public static StoredProcedure BaoCaoChiDinhHangNgay(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("BaoCao_ChiDinh_HangNgay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x000E0160 File Offset: 0x000DE360
		public static StoredProcedure BaocaoChidinhclsChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string Loaidichvu, string CreateBy, string MAKHOATHIEN, int? hasexam, string KieuBenhNhan, string BacSyChiDinh, int? IdChiTietDichVu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Chidinhcls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Loaidichvu", Loaidichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@has_exam", hasexam, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuBenhNhan", KieuBenhNhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@BacSyChiDinh", BacSyChiDinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdChiTietDichVu", IdChiTietDichVu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x000E0318 File Offset: 0x000DE518
		public static StoredProcedure BaocaoChidinhclsTonghop(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, string Loaidichvu, string MAKHOATHIEN, int? hasexam, string KieuBenhNhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Chidinhcls_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Loaidichvu", Loaidichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@has_exam", hasexam, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuBenhNhan", KieuBenhNhan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x000E0484 File Offset: 0x000DE684
		public static StoredProcedure BaocaoChiphikcbNoitruChitiet(DateTime? fromDate, DateTime? toDate, int? ObjectType, int? IdKhoaNoiTru, string MaKhoaThucHien, int? TrangThaiTuyen)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_chiphikcb_noitru_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNoiTru", IdKhoaNoiTru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThaiTuyen", TrangThaiTuyen, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x000E05A0 File Offset: 0x000DE7A0
		public static StoredProcedure BaocaoChiphikcbNoitruTonghop(DateTime? fromDate, DateTime? toDate, int? ObjectType, int? IdKhoaNoiTru, string MaKhoaThucHien, int? TrangThaiTuyen)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_chiphikcb_noitru_tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNoiTru", IdKhoaNoiTru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThaiTuyen", TrangThaiTuyen, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x000E06BC File Offset: 0x000DE8BC
		public static StoredProcedure BaocaoDanhsachThongtinNghiom(DateTime? tuNgay, DateTime? denNgay, string makhoaThuHien, int? trangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_danhsach_thongtin_nghiom", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tuNgay", tuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denNgay", denNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@makhoaThuHien", makhoaThuHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangThai", trangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x000E078C File Offset: 0x000DE98C
		public static StoredProcedure BaocaoDanhsachhoadonThuphi(DateTime? TuNgay, DateTime? DenNgay, int? LoaiTimKiem, string DoiTuong, string NguoiThu, int? NTNT, int? cohoadon, string maquyen, int? fromserie, int? toserie, string KhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Danhsachhoadon_Thuphi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@TuNgay", TuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DenNgay", DenNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@LoaiTimKiem", LoaiTimKiem, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NguoiThu", NguoiThu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@cohoadon", cohoadon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@maquyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@from_serie", fromserie, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@to_serie", toserie, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KhoaThucHien", KhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x000E096C File Offset: 0x000DEB6C
		public static StoredProcedure BaocaoDoanhthuphongkham(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, byte? noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Doanhthuphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x000E0A88 File Offset: 0x000DEC88
		public static StoredProcedure BaocaoDoanhthuphongkhamTonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, byte? noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Doanhthuphongkham_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x000E0BA4 File Offset: 0x000DEDA4
		public static StoredProcedure BaocaoHenTiemchung(DateTime? tungay, DateTime? denngay, string loaitiemchung, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_hen_tiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@loaitiemchung", loaitiemchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x000E0C74 File Offset: 0x000DEE74
		public static StoredProcedure BaocaoHuytien(int? IdTNV, string tungay, string denngay, byte? loaiphieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Huytien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_TNV", IdTNV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiphieu", loaiphieu, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x000E0D38 File Offset: 0x000DEF38
		public static StoredProcedure BaocaoMiengiam(int? idnhanvienthanhtoan, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Miengiam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_nhanvien_thanhtoan", idnhanvienthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x000E0DD8 File Offset: 0x000DEFD8
		public static StoredProcedure BaocaoNoitruChiphiKCB(DateTime? FromDate, DateTime? ToDate, byte? timtheongaythanhtoan, string maDoituongKCB, string maTNV, byte? noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Noitru_ChiphiKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@timtheo_ngaythanhtoan", timtheongaythanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x000E0F18 File Offset: 0x000DF118
		public static StoredProcedure BaocaoNoitruChiphiKCBTonghop(DateTime? FromDate, DateTime? ToDate, byte? timtheongaythanhtoan, string maDoituongKCB, string maTNV, short? idKieuthanhtoan, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Noitru_ChiphiKCB_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@timtheo_ngaythanhtoan", timtheongaythanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idKieuthanhtoan", idKieuthanhtoan, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x000E1058 File Offset: 0x000DF258
		public static StoredProcedure BaocaoSoluongbenhnhanTheobacsy(DateTime? FromDate, DateTime? ToDate, int? idDoituongKCB, int? idPhongThuchien, int? idBacSy, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_soluongbenhnhan_theobacsy", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@idDoituongKCB", idDoituongKCB, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idPhongThuchien", idPhongThuchien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idBacSy", idBacSy, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x000E1174 File Offset: 0x000DF374
		public static StoredProcedure BaocaoTamungHoanung(int? IdTNV, string tungay, string denngay, short? IdKhoanoitru, short? IdDoituongKcb, byte? kieutamung)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_TamungHoanung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_TNV", IdTNV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdKhoanoitru", IdKhoanoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@IdDoituongKcb", IdDoituongKcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@kieutamung", kieutamung, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x000E1284 File Offset: 0x000DF484
		public static StoredProcedure BaocaoThanhtoanChitiet(DateTime? tuNgay, DateTime? denNgay, string loai, int? doituong, string makhoa)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thanhtoan_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tuNgay", tuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denNgay", denNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@loai", loai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@doituong", doituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@makhoa", makhoa, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x000E1378 File Offset: 0x000DF578
		public static StoredProcedure BaocaoThongkeChuyenvienden(DateTime? FromDate, DateTime? ToDate, int? NoiChuyenDen, int? TrangThai, int? DoiTuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_chuyenvienden", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NoiChuyenDen", NoiChuyenDen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x000E146C File Offset: 0x000DF66C
		public static StoredProcedure BaocaoThongkeChuyenviendi(DateTime? FromDate, DateTime? ToDate, int? NoiChuyenDen, string mabenh, int? idBacSy, int? TrangThai, int? DoiTuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_chuyenviendi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NoiChuyenDen", NoiChuyenDen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mabenh", mabenh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBacSy", idBacSy, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x000E15B0 File Offset: 0x000DF7B0
		public static StoredProcedure BaocaoThongkeDanhsachBenhnhan(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_danhsach_benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x000E16CC File Offset: 0x000DF8CC
		public static StoredProcedure BaocaoThongkeKhamchuabenh(DateTime? fromDate, DateTime? toDate, int? ObjectType, int? Gioitinh, int? IdNhanVien, int? status, string sThamso)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_thongke_khamchuabenh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Gioitinh", Gioitinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdNhanVien", IdNhanVien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@status", status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@sThamso", sThamso, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x000E1810 File Offset: 0x000DFA10
		public static StoredProcedure BaocaoThongkeNhapvienChitiet(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, int? IdKhoaNhap)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_nhapvien_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNhap", IdKhoaNhap, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x000E18E0 File Offset: 0x000DFAE0
		public static StoredProcedure BaocaoThongkeNhapvienTonghop(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, int? IdKhoaNhap)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_nhapvien_tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNhap", IdKhoaNhap, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x000E19B0 File Offset: 0x000DFBB0
		public static StoredProcedure BaocaoThongkeSobenhan(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, string loaibenhan, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_sobenhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loaibenhan", loaibenhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x000E1AF4 File Offset: 0x000DFCF4
		public static StoredProcedure BaocaoThongkeSodinhduong(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? IdBacSyKetThuc, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_sodinhduong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdBacSyKetThuc", IdBacSyKetThuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x000E1C38 File Offset: 0x000DFE38
		public static StoredProcedure BaocaoThongkeSoketqua(DateTime? FromDate, DateTime? ToDate, string TestType, int? iddoituongkcb, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_soketqua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TestType", TestType, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x000E1D2C File Offset: 0x000DFF2C
		public static StoredProcedure BaocaoThongkeSokhambenh(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? IdBacSyKetThuc, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_sokhambenh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdBacSyKetThuc", IdBacSyKetThuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x000E1E70 File Offset: 0x000E0070
		public static StoredProcedure BaocaoThongkeSonoitru(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? IdBacSyKetThuc, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_sonoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdBacSyKetThuc", IdBacSyKetThuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x000E1FB4 File Offset: 0x000E01B4
		public static StoredProcedure BaocaoThongkeSotiemchung(DateTime? fromData, DateTime? toDate, int? idNhanvien, string kieutimkiem)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_sotiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromData", fromData, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@idNhanvien", idNhanvien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieutimkiem", kieutimkiem, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x000E2084 File Offset: 0x000E0284
		public static StoredProcedure BaocaoThongkeTheomabenhIcdChitiet(DateTime? FromDate, DateTime? ToDate, string ListICD, string MaDoiTuong, string KhoaThucHien, string TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_theomabenh_ICD_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ListICD", ListICD, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KhoaThucHien", KhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x000E21A0 File Offset: 0x000E03A0
		public static StoredProcedure BaocaoThongkeTheomabenhIcdTonghop(DateTime? FromDate, DateTime? ToDate, string ListICD, string MaDoiTuong, string KhoaThucHien, string TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_theomabenh_ICD_tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ListICD", ListICD, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KhoaThucHien", KhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x000E22BC File Offset: 0x000E04BC
		public static StoredProcedure BaocaoThongKeBNTheoDoTuoiCt(int? ObjectType, DateTime? FromDate, DateTime? ToDate, int? GioiTinh, string DeparmentCODE)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_ThongKeBN_TheoDoTuoi_CT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Object_Type", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@GioiTinh", GioiTinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Deparment_CODE", DeparmentCODE, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x000E23B0 File Offset: 0x000E05B0
		public static StoredProcedure BaocaoThongkedanhsachThuchienchucnang(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, string KhoaPhong, string LoaiBaoCao, int? idchitietdichvu, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongkedanhsach_thuchienchucnang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KhoaPhong", KhoaPhong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiBaoCao", LoaiBaoCao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idchitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x000E24F4 File Offset: 0x000E06F4
		public static StoredProcedure BaocaoThutienkhamChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, short? idLoaithanhtoan, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutienkham_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idLoaithanhtoan", idLoaithanhtoan, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x000E2610 File Offset: 0x000E0810
		public static StoredProcedure BaocaoThutienkhamTonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, short? idLoaithanhtoan, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutienkham_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idLoaithanhtoan", idLoaithanhtoan, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x000E272C File Offset: 0x000E092C
		public static StoredProcedure BaocaoThutientheokhoaChitiet(string maphongthien, DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string nhomdichvu, string CreateBy, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutientheokhoa_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maphongthien", maphongthien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhomdichvu", nhomdichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x000E2870 File Offset: 0x000E0A70
		public static StoredProcedure BaocaoThutientheokhoaTonghop(string maphongthien, DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, string nhomdichvu, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutientheokhoa_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maphongthien", maphongthien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhomdichvu", nhomdichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x000E29B4 File Offset: 0x000E0BB4
		public static StoredProcedure BaocaoThutientiemchungChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, string Kieukham, string Mapttt, string kieutimkiem, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutientiemchung_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Kieukham", Kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Mapttt", Mapttt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieutimkiem", kieutimkiem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x000E2B20 File Offset: 0x000E0D20
		public static StoredProcedure BaocaoThutientiemchungTonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, string Kieukham, short? idLoaithanhtoan, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutientiemchung_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maDoituongKCB", maDoituongKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maTNV", maTNV, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Kieukham", Kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idLoaithanhtoan", idLoaithanhtoan, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x000E2C64 File Offset: 0x000E0E64
		public static StoredProcedure BaocaoThuvienphiChitiet(string makhoaKCB, DateTime? FromDate, DateTime? ToDate, string NGUOITHU, string DOITUONG, int? NTNT, int? Cohoadon, int? TimtheongayThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thuvienphi_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@makhoaKCB", makhoaKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NGUOITHU", NGUOITHU, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DOITUONG", DOITUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cohoadon", Cohoadon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TimtheongayThanhtoan", TimtheongayThanhtoan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x000E2DD0 File Offset: 0x000E0FD0
		public static StoredProcedure BaocaoThuvienphiTonghop(string makhoaKCB, DateTime? FromDate, DateTime? ToDate, string NGUOITHU, string DOITUONG, int? NTNT, int? Cohoadon, int? TimtheongayThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thuvienphi_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@makhoaKCB", makhoaKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NGUOITHU", NGUOITHU, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DOITUONG", DOITUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cohoadon", Cohoadon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TimtheongayThanhtoan", TimtheongayThanhtoan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x000E2F3C File Offset: 0x000E113C
		public static StoredProcedure BaocaoTiepdonDinhduong(DateTime? FromDate, DateTime? ToDate, int? IdDoiTuong, int? IdBacSyKetThuc, string MaKhoaThucHien, string thamso, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_tiepdon_dinhduong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdBacSyKetThuc", IdBacSyKetThuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x000E3080 File Offset: 0x000E1280
		public static StoredProcedure BaocaoTiepdonbenhnhanChitiet(int? ObjectType, DateTime? FromDate, DateTime? ToDate, string nguoitao, string DeparmentCODE, string loaiBN, int? IdPhong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Tiepdonbenhnhan_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Object_Type", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Deparment_CODE", DeparmentCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiBN", loaiBN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdPhong", IdPhong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x000E31C4 File Offset: 0x000E13C4
		public static StoredProcedure BaocaoTiepdonbenhnhanTonghop(DateTime? FromDate, DateTime? ToDate, int? iddoituongkcb, string nguoitao, string DeparmentCODE, string loaiBN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Tiepdonbenhnhan_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@iddoituongkcb", iddoituongkcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Deparment_CODE", DeparmentCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiBN", loaiBN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x000E32E0 File Offset: 0x000E14E0
		public static StoredProcedure BaocaoTonghopchiphiBenhvien(int? IdTnv, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Tonghopchiphi_Benhvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdTnv", IdTnv, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x000E3380 File Offset: 0x000E1580
		public static StoredProcedure Bhyt05aCt(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode, int? Type, int? DungTuyen, string InsClinicCOde, string SurveysCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_05a_Ct", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Type", Type, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DungTuyen", DungTuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@InsClinicCOde", InsClinicCOde, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SurveysCode", SurveysCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x000E34C4 File Offset: 0x000E16C4
		public static StoredProcedure Bhyt05aTh(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode, string Nhom, int? TrangThai, string InsObjectCodeTP, int? ThatAo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_05a_Th", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectTypeCode", ObjectTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@InsObject_CodeTP", InsObjectCodeTP, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ThatAo", ThatAo, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x000E3608 File Offset: 0x000E1808
		public static StoredProcedure Bhyt14a(DateTime? FromDate, DateTime? ToDate, string ObjecTypeCode, string Nhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_14a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjecType_Code", ObjecTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x000E36D8 File Offset: 0x000E18D8
		public static StoredProcedure Bhyt19a(string fromdate, string todate, string objecttypecode, int? ntnt, int? idthuoc, short? idloaithuoc, string nhom, int? tuyen, string inscliniccode, string insobjectcodetp, string madkkcb, string trangthai, int? bacsycd)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_19a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromdate", fromdate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@todate", todate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@objecttype_code", objecttypecode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ntnt", ntnt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaithuoc", idloaithuoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nhom", nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tuyen", tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ins_cliniccode", inscliniccode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ins_objectcodetp", insobjectcodetp, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madkkcb", madkkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsycd", bacsycd, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x000E38FC File Offset: 0x000E1AFC
		public static StoredProcedure Bhyt19aPhantuyen(string fromdate, string todate, string objecttypecode, int? ntnt, int? idthuoc, short? idloaithuoc, string nhom, int? tuyen, string inscliniccode, string insobjectcodetp, string madkkcb, string trangthai, int? bacsycd)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_19a_phantuyen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromdate", fromdate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@todate", todate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@objecttype_code", objecttypecode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ntnt", ntnt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaithuoc", idloaithuoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nhom", nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tuyen", tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ins_cliniccode", inscliniccode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ins_objectcodetp", insobjectcodetp, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madkkcb", madkkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsycd", bacsycd, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x000E3B20 File Offset: 0x000E1D20
		public static StoredProcedure Bhyt20a(string fromdate, string todate, string objecttypecode, int? ntnt, int? idthuoc, short? idloaithuoc, string nhom, int? tuyen, string inscliniccode, string insobjectcodetp, string madkkcb, string trangthai, int? bacsycd)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_20a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromdate", fromdate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@todate", todate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@objecttype_code", objecttypecode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ntnt", ntnt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaithuoc", idloaithuoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nhom", nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tuyen", tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ins_cliniccode", inscliniccode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ins_objectcodetp", insobjectcodetp, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madkkcb", madkkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsycd", bacsycd, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x000E3D44 File Offset: 0x000E1F44
		public static StoredProcedure Bhyt20aPhantuyen(string fromdate, string todate, string objecttypecode, int? ntnt, int? idthuoc, short? idloaithuoc, string nhom, int? tuyen, string inscliniccode, string insobjectcodetp, string madkkcb, string trangthai, int? bacsycd)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_20a_phantuyen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromdate", fromdate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@todate", todate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@objecttype_code", objecttypecode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ntnt", ntnt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaithuoc", idloaithuoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nhom", nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tuyen", tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ins_cliniccode", inscliniccode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ins_objectcodetp", insobjectcodetp, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madkkcb", madkkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsycd", bacsycd, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x000E3F68 File Offset: 0x000E2168
		public static StoredProcedure Bhyt21a(DateTime? fromDate, DateTime? toDate, string ObjectTypeCode, int? NTNT, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_21a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tuyen", Tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Ins_ClinicCode", InsClinicCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Ins_ObjectCodeTP", InsObjectCodeTP, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDKKCB", MaDKKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TRANGTHAI", TRANGTHAI, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x000E4120 File Offset: 0x000E2320
		public static StoredProcedure Bhyt21aOld(DateTime? fromDate, DateTime? toDate, string ObjectTypeCode, int? NTNT, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_21a_old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tuyen", Tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Ins_ClinicCode", InsClinicCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Ins_ObjectCodeTP", InsObjectCodeTP, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDKKCB", MaDKKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TRANGTHAI", TRANGTHAI, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x000E42D8 File Offset: 0x000E24D8
		public static StoredProcedure Bhyt21aPhantuyen(DateTime? fromDate, DateTime? toDate, string ObjectTypeCode, int? NTNT, string Nhom, int? Tuyen, string InsClinicCode, string InsObjectCodeTP, string MaDKKCB, string TRANGTHAI)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_21a_phantuyen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@fromDate", fromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@toDate", toDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tuyen", Tuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Ins_ClinicCode", InsClinicCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Ins_ObjectCodeTP", InsObjectCodeTP, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDKKCB", MaDKKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TRANGTHAI", TRANGTHAI, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x000E4490 File Offset: 0x000E2690
		public static StoredProcedure Bhyt25aCt(DateTime? FromDate, DateTime? ToDate, string madoituongkcb, int? Type, int? DungTuyen, string NgoaiTuyen, string InsObjectTP, int? NTNT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_25a_Ct", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Type", Type, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DungTuyen", DungTuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NgoaiTuyen", NgoaiTuyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@InsObjectTP", InsObjectTP, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x000E45FC File Offset: 0x000E27FC
		public static StoredProcedure Bhyt25aTh(DateTime? FromDate, DateTime? ToDate, string DoiTuong, int? LoaiBHYT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_25a_Th", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiBHYT", LoaiBHYT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x000E46CC File Offset: 0x000E28CC
		public static StoredProcedure Bhyt79a(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_79a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x000E4774 File Offset: 0x000E2974
		public static StoredProcedure Bhyt80a(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_80a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x000E481C File Offset: 0x000E2A1C
		public static StoredProcedure BhytBaocaoDongchitra(DateTime? FromDate, DateTime? ToDate, string MaKhoaThucHien, int? IdNhanVien, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_baocao_dongchitra", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdNhanVien", IdNhanVien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x000E4910 File Offset: 0x000E2B10
		public static StoredProcedure BhytKiemtratruockhiHuyinphoiBHYT(long? idbenhnhan, string maluotkham, int? Ketqua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Kiemtratruockhi_HuyinphoiBHYT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@Ketqua", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x000E49AC File Offset: 0x000E2BAC
		public static StoredProcedure BhytLaydulieuinphieudct(string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laydulieuinphieudct", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x000E4A28 File Offset: 0x000E2C28
		public static StoredProcedure BhytLaythongtinInphieubhyt(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphieubhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x000E4AC8 File Offset: 0x000E2CC8
		public static StoredProcedure BhytLaythongtinInphieubhytChobenhnhan(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphieubhyt_Chobenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x000E4B68 File Offset: 0x000E2D68
		public static StoredProcedure BhytLaythongtinInphoi(int? idthanhtoan, string maluotkham, int? idbenhnhan, int? IsPayment)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsPayment", IsPayment, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x000E4C2C File Offset: 0x000E2E2C
		public static StoredProcedure BhytLaythongtinInphoiOld(int? idthanhtoan, string maluotkham, int? idbenhnhan, int? IsPayment)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphoi_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsPayment", IsPayment, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x000E4CF0 File Offset: 0x000E2EF0
		public static StoredProcedure ChidinhclsLaydanhsachclsChidinh(string madoituongkcb, byte? Noitru, byte? cogiayBHYT, int? IDGOIDV, int? Dungtuyen, string MAKHOATHIEN, string Nhomchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Laydanhsachcls_Chidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@cogiayBHYT", cogiayBHYT, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ID_GOIDV", IDGOIDV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Nhomchidinh", Nhomchidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x000E4E28 File Offset: 0x000E3028
		public static StoredProcedure ChidinhclsLaydanhsachclsChidinhOld(string MaGoiTuong, int? IDGOIDV, int? Dungtuyen, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Laydanhsachcls_Chidinh_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MaGoiTuong", MaGoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_GOIDV", IDGOIDV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C5C RID: 15452 RVA: 0x000E4EF0 File Offset: 0x000E30F0
		public static StoredProcedure ChidinhclsLaythongtinChidinhclsTheoid(int? ID, string ClsThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Laythongtin_Chidinhcls_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID", ID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cls_Thuoc", ClsThuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x000E4F6C File Offset: 0x000E316C
		public static StoredProcedure ChidinhclsXoaChitiet(long? AssignDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Xoa_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@AssignDetailId", AssignDetailId, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x000E4FC0 File Offset: 0x000E31C0
		public static StoredProcedure ClsTimkiemClsthuocXetnghiem(string maluotkham, string mabenhpham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Cls_timkiemClsthuocXetnghiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenhpham", mabenhpham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C5F RID: 15455 RVA: 0x000E503C File Offset: 0x000E323C
		public static StoredProcedure ClsTimkiemketquaXNChitiet(string maluotkham, string machidinh, string mabenhpham, int? idchidinh, int? cochitiet, int? iddichvu, int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Cls_TimkiemketquaXN_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@machidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenhpham", mabenhpham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@co_chitiet", cochitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C60 RID: 15456 RVA: 0x000E5178 File Offset: 0x000E3378
		public static StoredProcedure ClsTimkiemthongsoXNNhapketqua(string maluotkham, string machidinh, string mabenhpham, int? idchidinh, int? cochitiet, int? iddichvu, int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Cls_timkiemthongsoXN_nhapketqua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@machidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenhpham", mabenhpham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@co_chitiet", cochitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C61 RID: 15457 RVA: 0x000E52B4 File Offset: 0x000E34B4
		public static StoredProcedure CommonLaythongtinbenhnhantheoIdMaluotkham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Common_Laythongtinbenhnhantheo_Id_Maluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C62 RID: 15458 RVA: 0x000E5330 File Offset: 0x000E3530
		public static StoredProcedure CommonSinhmaBenhAn(string MABENHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("common_sinhma_benh_an", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@MABENHAN", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C63 RID: 15459 RVA: 0x000E5384 File Offset: 0x000E3584
		public static StoredProcedure DanhmucLaydanhsachbaocaohethong()
		{
			return new StoredProcedure("Danhmuc_Laydanhsachbaocaohethong", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003C64 RID: 15460 RVA: 0x000E53B4 File Offset: 0x000E35B4
		public static StoredProcedure DanhmucXoadanhsachbaocaohethong(string lstID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Danhmuc_Xoadanhsachbaocaohethong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstID", lstID, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C65 RID: 15461 RVA: 0x000E5408 File Offset: 0x000E3608
		public static StoredProcedure DmucKiemtraUID(string UID, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_KiemtraUID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UID", UID, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C66 RID: 15462 RVA: 0x000E547C File Offset: 0x000E367C
		public static StoredProcedure DmucLaychitietDonthuocmau(int? Iddon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laychitiet_donthuocmau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Iddon", Iddon, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C67 RID: 15463 RVA: 0x000E54D0 File Offset: 0x000E36D0
		public static StoredProcedure DmucLaychitietNhomchidinhCls(int? IdNhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laychitiet_nhomchidinhCls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdNhom", IdNhom, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C68 RID: 15464 RVA: 0x000E5524 File Offset: 0x000E3724
		public static StoredProcedure DmucLaychitietCLSTheonhomchidinhCls(int? IdNhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_LaychitietCLS_theonhomchidinhCls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdNhom", IdNhom, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C69 RID: 15465 RVA: 0x000E5578 File Offset: 0x000E3778
		public static StoredProcedure DmucLaydanhmucDichvucls(string LOAI)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LOAI", LOAI, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C6A RID: 15466 RVA: 0x000E55CC File Offset: 0x000E37CC
		public static StoredProcedure DmucLaydanhmucDichvuclsChitiet(int? All, int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C6B RID: 15467 RVA: 0x000E5648 File Offset: 0x000E3848
		public static StoredProcedure DmucLaydanhmucDichvuclsChitietTheoID(short? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls_Chitiet_TheoID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003C6C RID: 15468 RVA: 0x000E569C File Offset: 0x000E389C
		public static StoredProcedure DmucLaydanhmucGiabuonggiuong(string Nhombaocao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Giabuonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhombaocao", Nhombaocao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C6D RID: 15469 RVA: 0x000E56F0 File Offset: 0x000E38F0
		public static StoredProcedure DmucLaydanhmucclsTaonhomchidinh(string Nhomchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dmuc_Laydanhmuccls_taonhomchidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhomchidinh", Nhomchidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C6E RID: 15470 RVA: 0x000E5744 File Offset: 0x000E3944
		public static StoredProcedure DmucLaydanhmuckieukham(string Nhombaocao, string madoituongkcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuckieukham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhombaocao", Nhombaocao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C6F RID: 15471 RVA: 0x000E57C0 File Offset: 0x000E39C0
		public static StoredProcedure DmucLaydanhmucthuocXuatexcel(int? All)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmucthuoc_Xuatexcel", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C70 RID: 15472 RVA: 0x000E5814 File Offset: 0x000E3A14
		public static StoredProcedure DmucLaydanhsachBacsi(int? DepartmentID, int? NoitruNgoaitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Bacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DepartmentID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NoitruNgoaitru", NoitruNgoaitru, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C71 RID: 15473 RVA: 0x000E5890 File Offset: 0x000E3A90
		public static StoredProcedure DmucLaydanhsachCackhoaKCBtheoBacsi(string UserName, byte? IsAdmin, byte? Noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_CackhoaKCBtheo_Bacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003C72 RID: 15474 RVA: 0x000E592C File Offset: 0x000E3B2C
		public static StoredProcedure DmucLaydanhsachCacphongkhamTheoBacsi(string UserName, short? Idkhoa, byte? IsAdmin, byte? Noitru, string madkkb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Cacphongkham_TheoBacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idkhoa", Idkhoa, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_dkkb", madkkb, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C73 RID: 15475 RVA: 0x000E5A14 File Offset: 0x000E3C14
		public static StoredProcedure DmucLaydanhsachChidinhclsChitiet(int? All, int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Chidinhcls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C74 RID: 15476 RVA: 0x000E5A90 File Offset: 0x000E3C90
		public static StoredProcedure DmucLaydanhsachChidinhclsChitietTheoID(int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Chidinhcls_Chitiet_TheoID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C75 RID: 15477 RVA: 0x000E5AE4 File Offset: 0x000E3CE4
		public static StoredProcedure DmucLaydanhsachLoaithuoc(string manhomthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Loaithuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@manhomthuoc", manhomthuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C76 RID: 15478 RVA: 0x000E5B38 File Offset: 0x000E3D38
		public static StoredProcedure DmucLaydanhsachNhanvien(string maloainhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Nhanvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maloainhanvien", maloainhanvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C77 RID: 15479 RVA: 0x000E5B8C File Offset: 0x000E3D8C
		public static StoredProcedure DmucLaydanhsachNhanvienTiepdon()
		{
			return new StoredProcedure("Dmuc_Laydanhsach_Nhanvien_Tiepdon", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003C78 RID: 15480 RVA: 0x000E5BBC File Offset: 0x000E3DBC
		public static StoredProcedure DmucLaydanhsachNoikcbbd(string ClinicCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Noikcbbd", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ClinicCode", ClinicCode, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C79 RID: 15481 RVA: 0x000E5C10 File Offset: 0x000E3E10
		public static StoredProcedure DmucLaydanhsachThuocTheoquyennhanvien(int? idnhanvien, int? idloaithuoc, string kieuthuocvt, byte? trangthai, byte? coquanhe)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Thuoc_Theoquyennhanvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idnhanvien", idnhanvien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idloaithuoc", idloaithuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthuocvt", kieuthuocvt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@coquanhe", coquanhe, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003C7A RID: 15482 RVA: 0x000E5CF8 File Offset: 0x000E3EF8
		public static StoredProcedure DmucLaydanhsachTnv()
		{
			return new StoredProcedure("Dmuc_Laydanhsach_Tnv", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003C7B RID: 15483 RVA: 0x000E5D28 File Offset: 0x000E3F28
		public static StoredProcedure DmucLaydanhsachVungkhaosat(int? iddichvu, int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Vungkhaosat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x000E5DA4 File Offset: 0x000E3FA4
		public static StoredProcedure DmucLaydanhsachbenhvien(string mabenhvien, string tenbenhvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsachbenhvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@mabenhvien", mabenhvien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tenbenhvien", tenbenhvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x000E5E20 File Offset: 0x000E4020
		public static StoredProcedure DmucLaydanhsachthuoctrongkho(int? idkho, string KieuThuocVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsachthuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C7E RID: 15486 RVA: 0x000E5E9C File Offset: 0x000E409C
		public static StoredProcedure DmucLaydmucDangbaochethuoc()
		{
			return new StoredProcedure("Dmuc_Laydmuc_Dangbaochethuoc", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003C7F RID: 15487 RVA: 0x000E5ECC File Offset: 0x000E40CC
		public static StoredProcedure DmucLaydsachKieukham(string MADTUONG, int? DepartmentID, decimal? Dongia)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydsach_Kieukham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_DTUONG", MADTUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Dongia", Dongia, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003C80 RID: 15488 RVA: 0x000E5F6C File Offset: 0x000E416C
		public static StoredProcedure DmucLaydsachPhongkham(string MADTUONG, int? DepartmentID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydsach_Phongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_DTUONG", MADTUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C81 RID: 15489 RVA: 0x000E5FE8 File Offset: 0x000E41E8
		public static StoredProcedure DmucLaydulieuQhedichvuclsIn(int? type)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydulieu_Qhedichvucls_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@type", type, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C82 RID: 15490 RVA: 0x000E603C File Offset: 0x000E423C
		public static StoredProcedure DmucLaydulieudanhmuchung(string LOAI, string nhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydulieudanhmuchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LOAI", LOAI, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhanvien", nhanvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C83 RID: 15491 RVA: 0x000E60B8 File Offset: 0x000E42B8
		public static StoredProcedure DmucLaythongtinDvuKcb(string MaDtuong, string MAKHOATHIEN, string MaDVKCB, decimal? Dongia)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laythongtin_Dvu_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MaDtuong", MaDtuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDV_KCB", MaDVKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Dongia", Dongia, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003C84 RID: 15492 RVA: 0x000E617C File Offset: 0x000E437C
		public static StoredProcedure DmucTimkiemChidinhclsChitiet(string lstIdDichvu, string lstDIChitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Timkiem_Chidinhcls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdDichvu", lstIdDichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lstDIChitiet", lstDIChitiet, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C85 RID: 15493 RVA: 0x000E61F8 File Offset: 0x000E43F8
		public static StoredProcedure DmucTimkiemDonthuocmau(int? Iddon, string Madon, string Tendon, string maloaidon, byte? loaidon, int? Idthuoc, string username)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dmuc_timkiem_donthuocmau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Iddon", Iddon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Madon", Madon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tendon", Tendon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maloaidon", maloaidon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_don", loaidon, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Idthuoc", Idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@username", username, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C86 RID: 15494 RVA: 0x000E6330 File Offset: 0x000E4530
		public static StoredProcedure DmucTimkiemNhomchidinhCls(int? IdNhom, string Manhom, string TenNhom, string maloainhom, byte? loainhom, int? IdDichvuChitiet, string username)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Timkiem_nhomchidinhCls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdNhom", IdNhom, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Manhom", Manhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TenNhom", TenNhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maloainhom", maloainhom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_nhom", loainhom, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@IdDichvuChitiet", IdDichvuChitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@username", username, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C87 RID: 15495 RVA: 0x000E6468 File Offset: 0x000E4668
		public static StoredProcedure DmucXoadanhmucDichvuclsChitiet(int? IdChitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Xoadanhmuc_Dichvucls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdChitietdichvu", IdChitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C88 RID: 15496 RVA: 0x000E64BC File Offset: 0x000E46BC
		public static StoredProcedure DonthuocKiemtraxacnhanthuocTrongdon(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Kiemtraxacnhanthuoc_Trongdon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003C89 RID: 15497 RVA: 0x000E6510 File Offset: 0x000E4710
		public static StoredProcedure DonthuocLaychitietCapphat(int? PresID, int? IDKHO, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laychitiet_Capphat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Pres_ID", PresID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C8A RID: 15498 RVA: 0x000E65B0 File Offset: 0x000E47B0
		public static StoredProcedure DonthuocLaythongtinDein(int? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dein", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresID", PresID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C8B RID: 15499 RVA: 0x000E6604 File Offset: 0x000E4804
		public static StoredProcedure DonthuocLaythongtinDeinOld(int? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dein_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresID", PresID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C8C RID: 15500 RVA: 0x000E6658 File Offset: 0x000E4858
		public static StoredProcedure DonthuocLaythongtinDeingop(string Maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Deingop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C8D RID: 15501 RVA: 0x000E66AC File Offset: 0x000E48AC
		public static StoredProcedure DonthuocLaythongtinDeSaoChep(long? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_DeSaoChep", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Pres_ID", PresID, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003C8E RID: 15502 RVA: 0x000E6700 File Offset: 0x000E4900
		public static StoredProcedure DonthuocLaythongtinDexem(long? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dexem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Pres_ID", PresID, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003C8F RID: 15503 RVA: 0x000E6754 File Offset: 0x000E4954
		public static StoredProcedure DonthuocLaythongtinThuoctrongkhoKedon(int? IdKho, string KieuThuocVT, string madoituongkcb, int? Dungtuyen, int? Noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Thuoctrongkho_Kedon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdKho", IdKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C90 RID: 15504 RVA: 0x000E6868 File Offset: 0x000E4A68
		public static StoredProcedure DonthuocLaythongtinThuoctrongkhoKedonOld(int? IdKho, string KieuThuocVT, string madoituongkcb, int? Dungtuyen, int? Noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Thuoctrongkho_Kedon_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdKho", IdKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C91 RID: 15505 RVA: 0x000E697C File Offset: 0x000E4B7C
		public static StoredProcedure DonthuocLaythongtinThuoctrongkhoKedonV2(int? IdKho, string KieuThuocVT, string madoituongkcb, int? Dungtuyen, int? Noitru, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Thuoctrongkho_Kedon_v2", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdKho", IdKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C92 RID: 15506 RVA: 0x000E6A90 File Offset: 0x000E4C90
		public static StoredProcedure DonthuocXoaChitiet(int? PresDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Xoa_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresDetailId", PresDetailId, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C93 RID: 15507 RVA: 0x000E6AE4 File Offset: 0x000E4CE4
		public static StoredProcedure DonthuocXoaChitietNew(string PresDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Xoa_Chitiet_New", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresDetailId", PresDetailId, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C94 RID: 15508 RVA: 0x000E6B38 File Offset: 0x000E4D38
		public static StoredProcedure DtAddtosourcecontrol(string vchSourceSafeINI, string vchProjectName, string vchComment, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_addtosourcecontrol", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchSourceSafeINI", vchSourceSafeINI, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchProjectName", vchProjectName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C95 RID: 15509 RVA: 0x000E6C20 File Offset: 0x000E4E20
		public static StoredProcedure DtAddtosourcecontrolU(string vchSourceSafeINI, string vchProjectName, string vchComment, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_addtosourcecontrol_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchSourceSafeINI", vchSourceSafeINI, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchProjectName", vchProjectName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C96 RID: 15510 RVA: 0x000E6D0C File Offset: 0x000E4F0C
		public static StoredProcedure DtAdduserobject()
		{
			return new StoredProcedure("dt_adduserobject", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003C97 RID: 15511 RVA: 0x000E6D3C File Offset: 0x000E4F3C
		public static StoredProcedure DtAdduserobjectVcs(string vchProperty)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_adduserobject_vcs", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchProperty", vchProperty, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C98 RID: 15512 RVA: 0x000E6D90 File Offset: 0x000E4F90
		public static StoredProcedure DtCheckinobject(string chObjectType, string vchObjectName, string vchComment, string vchLoginName, string vchPassword, int? iVCSFlags, int? iActionFlag, string txStream1, string txStream2, string txStream3)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_checkinobject", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@iVCSFlags", iVCSFlags, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iActionFlag", iActionFlag, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@txStream1", txStream1, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@txStream2", txStream2, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@txStream3", txStream3, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C99 RID: 15513 RVA: 0x000E6F38 File Offset: 0x000E5138
		public static StoredProcedure DtCheckinobjectU(string chObjectType, string vchObjectName, string vchComment, string vchLoginName, string vchPassword, int? iVCSFlags, int? iActionFlag, string txStream1, string txStream2, string txStream3)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_checkinobject_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@iVCSFlags", iVCSFlags, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iActionFlag", iActionFlag, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@txStream1", txStream1, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@txStream2", txStream2, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@txStream3", txStream3, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C9A RID: 15514 RVA: 0x000E70E4 File Offset: 0x000E52E4
		public static StoredProcedure DtCheckoutobject(string chObjectType, string vchObjectName, string vchComment, string vchLoginName, string vchPassword, int? iVCSFlags, int? iActionFlag)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_checkoutobject", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@iVCSFlags", iVCSFlags, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iActionFlag", iActionFlag, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C9B RID: 15515 RVA: 0x000E721C File Offset: 0x000E541C
		public static StoredProcedure DtCheckoutobjectU(string chObjectType, string vchObjectName, string vchComment, string vchLoginName, string vchPassword, int? iVCSFlags, int? iActionFlag)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_checkoutobject_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchComment", vchComment, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@iVCSFlags", iVCSFlags, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iActionFlag", iActionFlag, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C9C RID: 15516 RVA: 0x000E7358 File Offset: 0x000E5558
		public static StoredProcedure DtDisplayoaerror(int? iObject, int? iresult)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_displayoaerror", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@iObject", iObject, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iresult", iresult, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C9D RID: 15517 RVA: 0x000E73D4 File Offset: 0x000E55D4
		public static StoredProcedure DtDisplayoaerrorU(int? iObject, int? iresult)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_displayoaerror_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@iObject", iObject, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iresult", iresult, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003C9E RID: 15518 RVA: 0x000E7450 File Offset: 0x000E5650
		public static StoredProcedure DtDroppropertiesbyid(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_droppropertiesbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003C9F RID: 15519 RVA: 0x000E74C8 File Offset: 0x000E56C8
		public static StoredProcedure DtDropuserobjectbyid(int? id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_dropuserobjectbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CA0 RID: 15520 RVA: 0x000E751C File Offset: 0x000E571C
		public static StoredProcedure DtGenerateansiname(string name)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_generateansiname", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@name", DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA1 RID: 15521 RVA: 0x000E7570 File Offset: 0x000E5770
		public static StoredProcedure DtGetobjwithprop(string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getobjwithprop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@value", valueX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA2 RID: 15522 RVA: 0x000E75E8 File Offset: 0x000E57E8
		public static StoredProcedure DtGetobjwithpropU(string propertyX, string uvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getobjwithprop_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@uvalue", uvalue, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA3 RID: 15523 RVA: 0x000E7660 File Offset: 0x000E5860
		public static StoredProcedure DtGetpropertiesbyid(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA4 RID: 15524 RVA: 0x000E76D8 File Offset: 0x000E58D8
		public static StoredProcedure DtGetpropertiesbyidU(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA5 RID: 15525 RVA: 0x000E7750 File Offset: 0x000E5950
		public static StoredProcedure DtGetpropertiesbyidVcs(int? id, string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_vcs", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddOutputParameter("@value", DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA6 RID: 15526 RVA: 0x000E77EC File Offset: 0x000E59EC
		public static StoredProcedure DtGetpropertiesbyidVcsU(int? id, string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_vcs_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddOutputParameter("@value", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CA7 RID: 15527 RVA: 0x000E788C File Offset: 0x000E5A8C
		public static StoredProcedure DtIsundersourcecontrol(string vchLoginName, string vchPassword, int? iWhoToo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_isundersourcecontrol", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@iWhoToo", iWhoToo, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CA8 RID: 15528 RVA: 0x000E792C File Offset: 0x000E5B2C
		public static StoredProcedure DtIsundersourcecontrolU(string vchLoginName, string vchPassword, int? iWhoToo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_isundersourcecontrol_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@iWhoToo", iWhoToo, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CA9 RID: 15529 RVA: 0x000E79CC File Offset: 0x000E5BCC
		public static StoredProcedure DtRemovefromsourcecontrol()
		{
			return new StoredProcedure("dt_removefromsourcecontrol", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003CAA RID: 15530 RVA: 0x000E79FC File Offset: 0x000E5BFC
		public static StoredProcedure DtSetpropertybyid(int? id, string propertyX, string valueX, byte[] lvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_setpropertybyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@value", valueX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@lvalue", lvalue, DbType.Binary, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CAB RID: 15531 RVA: 0x000E7AC0 File Offset: 0x000E5CC0
		public static StoredProcedure DtSetpropertybyidU(int? id, string propertyX, string uvalue, byte[] lvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_setpropertybyid_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@uvalue", uvalue, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lvalue", lvalue, DbType.Binary, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CAC RID: 15532 RVA: 0x000E7B84 File Offset: 0x000E5D84
		public static StoredProcedure DtValidateloginparams(string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_validateloginparams", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CAD RID: 15533 RVA: 0x000E7BFC File Offset: 0x000E5DFC
		public static StoredProcedure DtValidateloginparamsU(string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_validateloginparams_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CAE RID: 15534 RVA: 0x000E7C78 File Offset: 0x000E5E78
		public static StoredProcedure DtVcsenabled()
		{
			return new StoredProcedure("dt_vcsenabled", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003CAF RID: 15535 RVA: 0x000E7CA8 File Offset: 0x000E5EA8
		public static StoredProcedure DtVerstamp006()
		{
			return new StoredProcedure("dt_verstamp006", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003CB0 RID: 15536 RVA: 0x000E7CD8 File Offset: 0x000E5ED8
		public static StoredProcedure DtWhocheckedout(string chObjectType, string vchObjectName, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_whocheckedout", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CB1 RID: 15537 RVA: 0x000E7D9C File Offset: 0x000E5F9C
		public static StoredProcedure DtWhocheckedoutU(string chObjectType, string vchObjectName, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_whocheckedout_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CB2 RID: 15538 RVA: 0x000E7E64 File Offset: 0x000E6064
		public static StoredProcedure GetViewDataInDepartment(int? deparmentid)
		{
			StoredProcedure storedProcedure = new StoredProcedure("GetViewDataInDepartment", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@deparmentid", deparmentid, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CB3 RID: 15539 RVA: 0x000E7EB8 File Offset: 0x000E60B8
		public static StoredProcedure HinhanhGetDynamicFieldsValues(int? IdChitietdichvu, string MaFileDoc, string bodypart, string viewposition, long? ImageId, long? idchitietchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_getDynamicFieldsValues", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdChitietdichvu", IdChitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaFileDoc", MaFileDoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bodypart", bodypart, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@viewposition", viewposition, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ImageId", ImageId, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chitietchidinh", idchitietchidinh, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CB4 RID: 15540 RVA: 0x000E7FCC File Offset: 0x000E61CC
		public static StoredProcedure HinhanhLaydanhsachDichvucls(int? All)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_Laydanhsach_Dichvucls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CB5 RID: 15541 RVA: 0x000E8020 File Offset: 0x000E6220
		public static StoredProcedure HinhanhLaydanhsachMauKQtheoDichvuCLS(int? IdChitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_LaydanhsachMauKQtheoDichvuCLS", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdChitietdichvu", IdChitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CB6 RID: 15542 RVA: 0x000E8074 File Offset: 0x000E6274
		public static StoredProcedure HinhanhTimkiemVungkhaosat(int? iddichvuchitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_Timkiem_Vungkhaosat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvuchitiet", iddichvuchitiet, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CB7 RID: 15543 RVA: 0x000E80C8 File Offset: 0x000E62C8
		public static StoredProcedure HinhanhTimkiembnhan(int? idbenhnhan, string maluotkham, string tenbenhnhan, byte? trangthaixacnhan, string tungay, string denngay, int? iddoituongkcb, int? idgioitinh, string madichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_Timkiembnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_xacnhan", trangthaixacnhan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tu_ngay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@den_ngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@madichvu", madichvu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CB8 RID: 15544 RVA: 0x000E8250 File Offset: 0x000E6450
		public static StoredProcedure HisLisCapnhatdulieuchuyensangLis(string lstIdchidinhchitiet, byte? tthaimoi, byte? tthaicu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_CapnhatdulieuchuyensangLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchidinhchitiet", lstIdchidinhchitiet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tthai_moi", tthaimoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_cu", tthaicu, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003CB9 RID: 15545 RVA: 0x000E82EC File Offset: 0x000E64EC
		public static StoredProcedure HislisChuyendulieusanglis(string lstIdchidinhchitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HISLIS_CHUYENDULIEUSANGLIS", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchidinhchitiet", lstIdchidinhchitiet, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CBA RID: 15546 RVA: 0x000E8340 File Offset: 0x000E6540
		public static StoredProcedure HisLisLaydulieuCapnhatketquatuLis(string maluotkham, string machidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_LaydulieuCapnhatketquatuLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CBB RID: 15547 RVA: 0x000E83BC File Offset: 0x000E65BC
		public static StoredProcedure HisLisLaydulieuchuyensangLis(string Ngaychidinh, long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_LaydulieuchuyensangLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaychidinh", Ngaychidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CBC RID: 15548 RVA: 0x000E845C File Offset: 0x000E665C
		public static StoredProcedure HisLisLaydulieuchuyensangLisKsk(string Ngaychidinh, long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_LaydulieuchuyensangLis_ksk", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaychidinh", Ngaychidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CBD RID: 15549 RVA: 0x000E84FC File Offset: 0x000E66FC
		public static StoredProcedure HislisNhanketqua(string maluotkham, string machidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HISLIS_NHANKETQUA", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CBE RID: 15550 RVA: 0x000E8578 File Offset: 0x000E6778
		public static StoredProcedure HoadonLaydanhsachHoadonCapphat(string SerieDau, string SerieCuoi, bool? DateX, DateTime? FromDate, DateTime? ToDate, string UserName, short? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadon_Laydanhsach_Hoadon_Capphat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Serie_Dau", SerieDau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Serie_Cuoi", SerieCuoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Date", DateX, DbType.Boolean, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Trang_Thai", TrangThai, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003CBF RID: 15551 RVA: 0x000E86C0 File Offset: 0x000E68C0
		public static StoredProcedure HoadonLaydanhsachquyenhoadon()
		{
			return new StoredProcedure("Hoadon_Laydanhsachquyenhoadon", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003CC0 RID: 15552 RVA: 0x000E86F0 File Offset: 0x000E68F0
		public static StoredProcedure HoadonLaythongtinDanhsachhoadonDasudung(DateTime? tungay, DateTime? denngay, int? dagui, byte? ingop, string maluotkham, string seria)
		{
			StoredProcedure storedProcedure = new StoredProcedure("hoadon_laythongtin_danhsachhoadon_dasudung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@dagui", dagui, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ingop", ingop, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@seria", seria, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CC1 RID: 15553 RVA: 0x000E880C File Offset: 0x000E6A0C
		public static StoredProcedure HoadonLaythongtinlogs(string SerieDau, string SerieCuoi, bool? DateX, DateTime? FromDate, DateTime? ToDate, string UserName, string LyDo, short? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadon_Laythongtinlogs", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Serie_Dau", SerieDau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Serie_Cuoi", SerieCuoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Date", DateX, DbType.Boolean, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Ly_Do", LyDo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Trang_Thai", TrangThai, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003CC2 RID: 15554 RVA: 0x000E8978 File Offset: 0x000E6B78
		public static StoredProcedure HoaDonTimKiemHoaDonIngop(DateTime? TuNgay, DateTime? DenNgay, string maluotkham, string tenbenhnhan, int? trangthai, int? NTNT, string thamso)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HoaDon_TimKiemHoaDon_ingop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@TuNgay", TuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DenNgay", DenNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NTNT", NTNT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CC3 RID: 15555 RVA: 0x000E8ABC File Offset: 0x000E6CBC
		public static StoredProcedure HoadondoLaydanhsachHoadonDacapphatTheouser(string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadondo_Laydanhsach_Hoadon_Dacapphat_Theouser", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CC4 RID: 15556 RVA: 0x000E8B10 File Offset: 0x000E6D10
		public static StoredProcedure HoadondoLaythongtinhoadonTheothanhtoan(decimal? PaymentID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadondo_Laythongtinhoadon_Theothanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Payment_ID", PaymentID, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003CC5 RID: 15557 RVA: 0x000E8B64 File Offset: 0x000E6D64
		public static StoredProcedure HoahonLaythongtinGuilencong(string sohoadon, int? ingop)
		{
			StoredProcedure storedProcedure = new StoredProcedure("hoahon_laythongtin_guilencong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sohoadon", sohoadon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ingop", ingop, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CC6 RID: 15558 RVA: 0x000E8BE0 File Offset: 0x000E6DE0
		public static StoredProcedure KcbBaocaomiengiam(int? idnhanvienthanhtoan, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_baocaomiengiam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_nhanvien_thanhtoan", idnhanvienthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CC7 RID: 15559 RVA: 0x000E8C80 File Offset: 0x000E6E80
		public static StoredProcedure KcbBenhanThongbao(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_benhan_thongbao", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CC8 RID: 15560 RVA: 0x000E8CD4 File Offset: 0x000E6ED4
		public static StoredProcedure KcbChandoanKetluanGetbyIdkham(long? idkham, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_chandoan_ketluan_getby_idkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CC9 RID: 15561 RVA: 0x000E8D74 File Offset: 0x000E6F74
		public static StoredProcedure KcbGetthongtinLuotkham(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_getthongtin_luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CCA RID: 15562 RVA: 0x000E8DF0 File Offset: 0x000E6FF0
		public static StoredProcedure KcbGetthongtinNgaykham(string malk)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_getthongtin_ngaykham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lk", malk, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CCB RID: 15563 RVA: 0x000E8E44 File Offset: 0x000E7044
		public static StoredProcedure KcbGoidichvuXoachitiet(long? AssignDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Goidichvu_Xoachitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@AssignDetailId", AssignDetailId, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CCC RID: 15564 RVA: 0x000E8E98 File Offset: 0x000E7098
		public static StoredProcedure KcbKedonLayDanhSachBenhNhan()
		{
			return new StoredProcedure("Kcb_Kedon_LayDanhSachBenhNhan", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003CCD RID: 15565 RVA: 0x000E8EC8 File Offset: 0x000E70C8
		public static StoredProcedure KcbKiemtraMalankhamNhaptay(string usedby, byte? Loai, string OldCode, string NewCode, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Kiemtra_Malankham_Nhaptay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@used_by", usedby, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Loai", Loai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@OldCode", OldCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NewCode", NewCode, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CCE RID: 15566 RVA: 0x000E8FAC File Offset: 0x000E71AC
		public static StoredProcedure KcbKiemtrathanhtoanhetDoituongDVTruockhinhapvien(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_KiemtrathanhtoanhetDoituongDV_Truockhinhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CCF RID: 15567 RVA: 0x000E9028 File Offset: 0x000E7228
		public static StoredProcedure KcbLaydanhsachDonthuocOld(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_laydanhsach_donthuoc_old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CD0 RID: 15568 RVA: 0x000E907C File Offset: 0x000E727C
		public static StoredProcedure KcbLaydanhsachdangkyphongkhamTheoIdCode(string PatientCode, long? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laydanhsachdangkyphongkham_Theo_Id_Code", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CD1 RID: 15569 RVA: 0x000E90F4 File Offset: 0x000E72F4
		public static StoredProcedure KcbLayIdDoituongKCBHientai(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_LayId_DoituongKCB_hientai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CD2 RID: 15570 RVA: 0x000E9170 File Offset: 0x000E7370
		public static StoredProcedure KcbLaythongtinBenhnhan(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CD3 RID: 15571 RVA: 0x000E91C4 File Offset: 0x000E73C4
		public static StoredProcedure KcbLaythongtinChitietChidinh(long? idchitietchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_laythongtin_chitiet_chidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitiet_chidinh", idchitietchidinh, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CD4 RID: 15572 RVA: 0x000E9218 File Offset: 0x000E7418
		public static StoredProcedure KcbLaythongtinLichsuDoituongKcb(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Lichsu_Doituong_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CD5 RID: 15573 RVA: 0x000E9294 File Offset: 0x000E7494
		public static StoredProcedure KcbLaythongtinNoikcbbd(string ClinicCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Noikcbbd", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ClinicCode", ClinicCode, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CD6 RID: 15574 RVA: 0x000E92E8 File Offset: 0x000E74E8
		public static StoredProcedure KcbLaythongtinPhieuPtt(long? idchidinhchitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_laythongtin_phieu_ptt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chidinh_chitiet", idchidinhchitiet, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CD7 RID: 15575 RVA: 0x000E933C File Offset: 0x000E753C
		public static StoredProcedure KcbLaythongtinchidinhTheosophieu(string sophieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_laythongtinchidinh_theosophieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sophieu", sophieu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CD8 RID: 15576 RVA: 0x000E9390 File Offset: 0x000E7590
		public static StoredProcedure KcbLaythongtinthuocKetquacls(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtinthuoc_Ketquacls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CD9 RID: 15577 RVA: 0x000E940C File Offset: 0x000E760C
		public static StoredProcedure KcbLichsukcbLaythongtinnoitrugannhat(string Maluotkham, long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Laythongtinnoitrugannhat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idkham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CDA RID: 15578 RVA: 0x000E9488 File Offset: 0x000E7688
		public static StoredProcedure KcbLichsukcbLuotkham(int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CDB RID: 15579 RVA: 0x000E94DC File Offset: 0x000E76DC
		public static StoredProcedure KcbLichsukcbTimkiembenhnhan(DateTime? tungay, DateTime? denngay, string maluotkham, long? idbenhnhan, string tenBenhnhan, string matheBHYT, int? idBacsikham, string thamso)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Timkiembenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@tenBenhnhan", tenBenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@matheBHYT", matheBHYT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBacsikham", idBacsikham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@thamso", thamso, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CDC RID: 15580 RVA: 0x000E9648 File Offset: 0x000E7848
		public static StoredProcedure KcbLichsukcbTimkiemphongkham(string Maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Timkiemphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CDD RID: 15581 RVA: 0x000E969C File Offset: 0x000E789C
		public static StoredProcedure KcbLockObject(string Maluotkham, string fullname, string UserName, string functioncode, string FunctionName, string sDesc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lock_Object", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@fullname", fullname, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@functioncode", functioncode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FunctionName", FunctionName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@sDesc", sDesc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CDE RID: 15582 RVA: 0x000E97B0 File Offset: 0x000E79B0
		public static StoredProcedure KcbLuotkhamTrangthaiketthuckham(long? idbenhnhan, string maluotkham, int? trangthaingoaitru, int? noitrungoaitru, string mabenhchinh, string mabenhphu, string ketluan, string huongdieutri, string cdchinh, string cdphu, int? lockX, int? songaydtri, string trieuchung, string username, DateTime? dateX, string ipmaysua, string tenmaysua, int? idbacssykham, int? trangthaikham, long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_luotkham_trangthaiketthuckham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthaingoaitru", trangthaingoaitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitrungoaitru", noitrungoaitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mabenhchinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenhphu", mabenhphu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketluan", ketluan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huongdieutri", huongdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cdchinh", cdchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cdphu", cdphu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lock", lockX, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@songaydtri", songaydtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trieuchung", trieuchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@username", username, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@date", dateX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ipmaysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tenmaysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idbacssykham", idbacssykham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthaikham", trangthaikham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idkham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CDF RID: 15583 RVA: 0x000E9AEC File Offset: 0x000E7CEC
		public static StoredProcedure KcbNgoaitruKiemtraCapphatthuoc(long? iddonthuoc, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_ngoaitru_kiemtra_capphatthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE0 RID: 15584 RVA: 0x000E9B68 File Offset: 0x000E7D68
		public static StoredProcedure KcbPhieuPtttInsert(long? Id, long? Idchidinhchitiet, long? Idchitietdichvu, string maluotkham, DateTime? ngayphauthuat, string chandoantruocpt, string chandoansaupt, string phuongphappt, string loaipt, string ppvocam, string bacsypt, string yta1, string yta2, string yta3, string yta4, string bacsygayme, string luocdodanluu, string luocdobac, DateTime? luocdongayrut, DateTime? luocdongaycatchi, string luocdokhac, DateTime? ngaytao, string nguoitao, string ipmaytao, string nguoisua, DateTime? ngaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_phieu_pttt_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@Id", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_chidinh_chitiet", Idchidinhchitiet, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_chitiet_dichvu", Idchitietdichvu, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_phauthuat", ngayphauthuat, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@chandoan_truocpt", chandoantruocpt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_saupt", chandoansaupt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phuongphap_pt", phuongphappt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_pt", loaipt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@pp_vocam", ppvocam, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsy_pt", bacsypt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_1", yta1, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_2", yta2, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_3", yta3, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_4", yta4, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsy_gayme", bacsygayme, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_danluu", luocdodanluu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_bac", luocdobac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_ngayrut", luocdongayrut, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luocdo_ngaycatchi", luocdongaycatchi, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luocdo_khac", luocdokhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaytao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoitao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE1 RID: 15585 RVA: 0x000E9F98 File Offset: 0x000E8198
		public static StoredProcedure KcbPhieuPtttUpdate(long? Id, long? Idchidinhchitiet, long? Idchitietdichvu, string maluotkham, DateTime? ngayphauthuat, string chandoantruocpt, string chandoansaupt, string phuongphappt, string loaipt, string ppvocam, string bacsypt, string yta1, string yta2, string yta3, string yta4, string bacsygayme, string luocdodanluu, string luocdobac, DateTime? luocdongayrut, DateTime? luocdongaycatchi, string luocdokhac, DateTime? ngaytao, string nguoitao, string ipmaytao, string nguoisua, DateTime? ngaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_phieu_pttt_update", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_chidinh_chitiet", Idchidinhchitiet, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_chitiet_dichvu", Idchitietdichvu, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_phauthuat", ngayphauthuat, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@chandoan_truocpt", chandoantruocpt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_saupt", chandoansaupt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phuongphap_pt", phuongphappt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_pt", loaipt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@pp_vocam", ppvocam, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsy_pt", bacsypt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_1", yta1, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_2", yta2, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_3", yta3, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@yta_4", yta4, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bacsy_gayme", bacsygayme, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_danluu", luocdodanluu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_bac", luocdobac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luocdo_ngayrut", luocdongayrut, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luocdo_ngaycatchi", luocdongaycatchi, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luocdo_khac", luocdokhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaytao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoitao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE2 RID: 15586 RVA: 0x000EA3CC File Offset: 0x000E85CC
		public static StoredProcedure KcbSinhMalankham(string usedby, int? GeneratedNumber, int? GeneratedNumWhenCountLessthanOrEqualto, byte? Loai, string PatientCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Sinh_Malankham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@used_by", usedby, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@GeneratedNumber", GeneratedNumber, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@GeneratedNumWhenCountLessthanOrEqualto", GeneratedNumWhenCountLessthanOrEqualto, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Loai", Loai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddOutputParameter("@PatientCode", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE3 RID: 15587 RVA: 0x000EA4B4 File Offset: 0x000E86B4
		public static StoredProcedure KcbSinhmaBenhanBacninh(string loaibenhan, string MABENHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_sinhma_benhan_bacninh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@loaibenhan", loaibenhan, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@MABENHAN", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x000EA52C File Offset: 0x000E872C
		public static StoredProcedure KcbSinhmaBenhanSankhoa(string loaibenhan, string MABENHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_sinhma_benhan_sankhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@loaibenhan", loaibenhan, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@MABENHAN", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x000EA5A4 File Offset: 0x000E87A4
		public static StoredProcedure KcbTblKedonthuocTemptInsert(long? idchitietdonthuoc, long? iddonthuoc, int? idkho, int? idthuoc, long? idthuockho, byte? trangthai, DateTime? ngaykedon, decimal? soluong, short? loaiphieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_tbl_kedonthuoc_tempt_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_kedon", ngaykedon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(3), new int?(10));
			storedProcedure.Command.AddParameter("@loai_phieu", loaiphieu, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x000EA72C File Offset: 0x000E892C
		public static StoredProcedure KcbThamkhamCappnhatBsyKham(int? ExamID, string PatientCode, int? PatientID, int? IDBsyCD)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Cappnhat_Bsy_Kham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Exam_ID", ExamID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Bsy_CD", IDBsyCD, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CE7 RID: 15591 RVA: 0x000EA7F4 File Offset: 0x000E89F4
		public static StoredProcedure KcbThamkhamDulieuTiemchungTheoBenhnhan(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Dulieu_Tiemchung_TheoBenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CE8 RID: 15592 RVA: 0x000EA848 File Offset: 0x000E8A48
		public static StoredProcedure KcbThamkhamGetchidinh(long? idbenhnhan, string maluotkham, long? idchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_getchidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CE9 RID: 15593 RVA: 0x000EA8E8 File Offset: 0x000E8AE8
		public static StoredProcedure KcbThamkhamInphieuhenBenhnhan(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_Inphieuhen_benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CEA RID: 15594 RVA: 0x000EA964 File Offset: 0x000E8B64
		public static StoredProcedure KcbThamkhamKiemtraluotkham(DateTime? Ngaykham, int? idbacsikham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_kiemtraluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaykham", Ngaykham, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_bacsikham", idbacsikham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CEB RID: 15595 RVA: 0x000EA9E4 File Offset: 0x000E8BE4
		public static StoredProcedure KcbThamkhamLaydanhsachBnhanChokham(DateTime? regFrom, DateTime? regTo, string patientName, int? Status, int? SoPhieu, string DepartmentID, string KieuKham, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydanhsach_Bnhan_Chokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@regFrom", regFrom, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@regTo", regTo, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@patientName", patientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@SoPhieu", SoPhieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KieuKham", KieuKham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CEC RID: 15596 RVA: 0x000EAB50 File Offset: 0x000E8D50
		public static StoredProcedure KcbThamkhamLaydanhsachBnhanTiemchungChokham(DateTime? regFrom, DateTime? regTo, string patientName, int? Status, int? SoPhieu, int? DepartmentID, string KieuKham, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydanhsach_Bnhan_Tiemchung_Chokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@regFrom", regFrom, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@regTo", regTo, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@patientName", patientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@SoPhieu", SoPhieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuKham", KieuKham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CED RID: 15597 RVA: 0x000EACBC File Offset: 0x000E8EBC
		public static StoredProcedure KcbThamkhamLaydanhsachcacphongkham(string MAKHOATHIEN, string MAPHONGTHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydanhsachcacphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_PHONG_THIEN", MAPHONGTHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CEE RID: 15598 RVA: 0x000EAD38 File Offset: 0x000E8F38
		public static StoredProcedure KcbThamkhamLaydulieuInphieuCls(string machidinh, string NhomInCls, string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydulieu_Inphieu_Cls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomInCls", NhomInCls, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CEF RID: 15599 RVA: 0x000EAE00 File Offset: 0x000E9000
		public static StoredProcedure KcbThamkhamLaydulieuInphieuTtatDtriNgoaitru(long? idkham, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydulieu_Inphieu_Ttat_Dtri_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF0 RID: 15600 RVA: 0x000EAE7C File Offset: 0x000E907C
		public static StoredProcedure KcbThamkhamLayketquacls(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Layketquacls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF1 RID: 15601 RVA: 0x000EAED0 File Offset: 0x000E90D0
		public static StoredProcedure KcbThamkhamLaythongtinBenhanCaytranhthai(long? idbenhan, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_benhan_caytranhthai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhan", idbenhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF2 RID: 15602 RVA: 0x000EAF70 File Offset: 0x000E9170
		public static StoredProcedure KcbThamkhamLaythongtinBenhanDatdungcu(long? idbenhan, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_benhan_datdungcu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhan", idbenhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF3 RID: 15603 RVA: 0x000EB010 File Offset: 0x000E9210
		public static StoredProcedure KcbThamkhamLaythongtinBenhanNgoaitru(string MABENHNHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtin_Benhan_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_BENH_NHAN", MABENHNHAN, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF4 RID: 15604 RVA: 0x000EB064 File Offset: 0x000E9264
		public static StoredProcedure KcbThamkhamLaythongtinBenhanThaoquecay(long? idbenhan, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_benhan_thaoquecay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhan", idbenhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF5 RID: 15605 RVA: 0x000EB104 File Offset: 0x000E9304
		public static StoredProcedure KcbThamkhamLaythongtinBenhanThaovong(long? idbenhan, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_benhan_thaovong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhan", idbenhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CF6 RID: 15606 RVA: 0x000EB1A4 File Offset: 0x000E93A4
		public static StoredProcedure KcbThamkhamLaythongtinBenhnhankcb(string maluotkham, int? PatientID, int? RegID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtin_Benhnhankcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Reg_ID", RegID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CF7 RID: 15607 RVA: 0x000EB244 File Offset: 0x000E9444
		public static StoredProcedure KcbThamkhamLaythongtinInphieutomtat(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_inphieutomtat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003CF8 RID: 15608 RVA: 0x000EB298 File Offset: 0x000E9498
		public static StoredProcedure KcbThamkhamLaythongtinclsInphieuChung(int? idchidinh, int? ServicePrintType)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Inphieu_Chung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ServicePrintType", ServicePrintType, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CF9 RID: 15609 RVA: 0x000EB314 File Offset: 0x000E9514
		public static StoredProcedure KcbThamkhamLaythongtinclsInphieuTach(string machidinh, string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Inphieu_Tach", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CFA RID: 15610 RVA: 0x000EB3B4 File Offset: 0x000E95B4
		public static StoredProcedure KcbThamkhamLaythongtinclsThuocTheolankham(int? IdBenhnhan, string Maluotkham, int? IdKham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Thuoc_Theolankham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdKham", IdKham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CFB RID: 15611 RVA: 0x000EB454 File Offset: 0x000E9654
		public static StoredProcedure KcbThamkhamPhieuchuyenvien(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Phieuchuyenvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003CFC RID: 15612 RVA: 0x000EB4A8 File Offset: 0x000E96A8
		public static StoredProcedure KcbThamkhamSinhlaimachidinhcls(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Sinhlaimachidinhcls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CFD RID: 15613 RVA: 0x000EB574 File Offset: 0x000E9774
		public static StoredProcedure KcbThamkhamSinhmachidinhcls(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Sinhmachidinhcls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CFE RID: 15614 RVA: 0x000EB640 File Offset: 0x000E9840
		public static StoredProcedure KcbThamkhamSinhmachidinhclsKsk(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Sinhmachidinhcls_ksk", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003CFF RID: 15615 RVA: 0x000EB70C File Offset: 0x000E990C
		public static StoredProcedure KcbThamkhamTimkiemBnhanSaukhinhapmabn(string PatientCODE, int? DepartmentId, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Timkiem_Bnhan_Saukhinhapmabn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCODE", PatientCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DepartmentId", DepartmentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D00 RID: 15616 RVA: 0x000EB7AC File Offset: 0x000E99AC
		public static StoredProcedure KcbThamkhamTimkiembenhnhan(string PatientCode, int? DepartmentId, byte? Noitru, int? Locked)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Timkiembenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DepartmentId", DepartmentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Locked", Locked, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D01 RID: 15617 RVA: 0x000EB870 File Offset: 0x000E9A70
		public static StoredProcedure KcbThamkhamUpdatetrangthaiHuyxacnhanchidinh(long? idbenhnhan, string maluotkham, long? idchidinh, DateTime? ngaysua, string nguoisua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_updatetrangthai_huyxacnhanchidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D02 RID: 15618 RVA: 0x000EB960 File Offset: 0x000E9B60
		public static StoredProcedure KcbThamkhamUpdatetrangthaiXacnhanchidinh(long? idbenhnhan, string maluotkham, long? idchidinh, DateTime? ngaysua, string nguoisua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_updatetrangthai_xacnhanchidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D03 RID: 15619 RVA: 0x000EBA50 File Offset: 0x000E9C50
		public static StoredProcedure KcbThanhtoanChot(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Chot", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D04 RID: 15620 RVA: 0x000EBAF0 File Offset: 0x000E9CF0
		public static StoredProcedure KcbThanhtoanChotvet(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Chotvet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D05 RID: 15621 RVA: 0x000EBB90 File Offset: 0x000E9D90
		public static StoredProcedure KcbThanhtoanChuyencls(string Ngaychidinh, long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_thanhtoan_chuyencls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaychidinh", Ngaychidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D06 RID: 15622 RVA: 0x000EBC30 File Offset: 0x000E9E30
		public static StoredProcedure KcbThanhtoanHuychot(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Huychot", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D07 RID: 15623 RVA: 0x000EBCD0 File Offset: 0x000E9ED0
		public static StoredProcedure KcbThanhtoanHuychotvet(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Huychotvet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D08 RID: 15624 RVA: 0x000EBD70 File Offset: 0x000E9F70
		public static StoredProcedure KcbThanhtoanKiemtraTrangthaiketthuc(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thanhtoan_kiemtra_trangthaiketthuc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D09 RID: 15625 RVA: 0x000EBDEC File Offset: 0x000E9FEC
		public static StoredProcedure KcbThanhtoanKiemtraHuyThanhtoan(long? IdThanhtoan, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_KiemtraHuyThanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D0A RID: 15626 RVA: 0x000EBE60 File Offset: 0x000EA060
		public static StoredProcedure KcbThanhtoanLaydanhsachBenhnhanThanhtoan(int? idbenhnhan, string Maluotkham, string patientName, DateTime? Tungay, DateTime? Denngay, string Madoituongkcb, int? BHYT, byte? noitru, string KieuTimKiem, string MAKHOATHIEN, string loaiBN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydanhsach_Benhnhan_Thanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@patientName", patientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tungay", Tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@Denngay", Denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@Madoituongkcb", Madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@BHYT", BHYT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KieuTimKiem", KieuTimKiem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiBN", loaiBN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D0B RID: 15627 RVA: 0x000EC03C File Offset: 0x000EA23C
		public static StoredProcedure KcbThanhtoanLaydanhsachCaclanthanhtoanTheobenhnhan(string PatientCode, int? PatientId, int? KieuThanhToan, byte? noitru, byte? Loaithanhtoan, string MaKTHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydanhsach_Caclanthanhtoan_Theobenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PatientId", PatientId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThanhToan", KieuThanhToan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Loaithanhtoan", Loaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Ma_KTHIEN", MaKTHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D0C RID: 15628 RVA: 0x000EC14C File Offset: 0x000EA34C
		public static StoredProcedure KcbThanhtoanLaydichvukcbChuathanhtoan(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydichvukcb_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D0D RID: 15629 RVA: 0x000EC1C8 File Offset: 0x000EA3C8
		public static StoredProcedure KcbThanhtoanLaydulieuphanbothanhtoanTheoPTTT(int? idthanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydulieuphanbothanhtoan_theoPTTT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D0E RID: 15630 RVA: 0x000EC21C File Offset: 0x000EA41C
		public static StoredProcedure KcbThanhtoanLaydulieuthanhtoanChitiet(int? idthanhtoan, string maluotkham, int? idbenhnhan, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydulieuthanhtoan_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D0F RID: 15631 RVA: 0x000EC2E0 File Offset: 0x000EA4E0
		public static StoredProcedure KcbThanhtoanLaythanhtienChuathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythanhtien_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D10 RID: 15632 RVA: 0x000EC380 File Offset: 0x000EA580
		public static StoredProcedure KcbThanhtoanLaythongtinBenhnhanThanhtoanTheomalankham(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Benhnhan_Thanhtoan_Theomalankham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D11 RID: 15633 RVA: 0x000EC3FC File Offset: 0x000EA5FC
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiBhyt(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Bhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D12 RID: 15634 RVA: 0x000EC49C File Offset: 0x000EA69C
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiDv(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Dv", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D13 RID: 15635 RVA: 0x000EC53C File Offset: 0x000EA73C
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiDvOld(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Dv_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D14 RID: 15636 RVA: 0x000EC5DC File Offset: 0x000EA7DC
		public static StoredProcedure KcbThanhtoanLaythongtinInphieuDichvu(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inphieu_Dichvu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D15 RID: 15637 RVA: 0x000EC67C File Offset: 0x000EA87C
		public static StoredProcedure KcbThanhtoanLaythongtinInphieuchi(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D16 RID: 15638 RVA: 0x000EC6D0 File Offset: 0x000EA8D0
		public static StoredProcedure KcbThanhtoanLaythongtinchitietTheoid(int? PaymentId, byte? kieuthanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtinchitiet_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Payment_Id", PaymentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthanhtoan", kieuthanhtoan, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D17 RID: 15639 RVA: 0x000EC748 File Offset: 0x000EA948
		public static StoredProcedure KcbThanhtoanLaythongtindvuChuathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus, string MAKHOATHIEN, string MADOITUONG, string kieukham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtindvu_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_DOI_TUONG", MADOITUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieukham", kieukham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D18 RID: 15640 RVA: 0x000EC85C File Offset: 0x000EAA5C
		public static StoredProcedure KcbThanhtoanLaythongtindvuDathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtindvu_Dathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D19 RID: 15641 RVA: 0x000EC8FC File Offset: 0x000EAAFC
		public static StoredProcedure KcbThanhtoanLaythongtinphieuchi(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtinphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D1A RID: 15642 RVA: 0x000EC950 File Offset: 0x000EAB50
		public static StoredProcedure KcbThanhtoanLayTongTienChuathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_LayTongTien_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D1B RID: 15643 RVA: 0x000EC9F0 File Offset: 0x000EABF0
		public static StoredProcedure KcbThanhtoanThemmoiPhieuthu(string MaPthu, long? PaymentId, DateTime? NgayThien, string NguoiNop, string LdoNop, decimal? SoTien, decimal? SoTienGoc, decimal? TienChietkhau, decimal? TienChietkhauchitiet, decimal? TienChietkhauhoadon, short? SluongCtuGoc, string TkhoanNo, string TkhoanCo, byte? LoaiPhieu, string NGUOITAO, DateTime? NGAYTAO, int? IDNHANVIEN, int? IDKHOA, string NGUOISUA, DateTime? NGAYSUA)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Themmoi_Phieuthu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MaPthu", MaPthu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PaymentId", PaymentId, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@NgayThien", NgayThien, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NguoiNop", NguoiNop, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LdoNop", LdoNop, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SoTien", SoTien, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@SoTienGoc", SoTienGoc, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@TienChietkhau", TienChietkhau, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@TienChietkhauchitiet", TienChietkhauchitiet, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@TienChietkhauhoadon", TienChietkhauhoadon, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@SluongCtuGoc", SluongCtuGoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@TkhoanNo", TkhoanNo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TkhoanCo", TkhoanCo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NGUOI_TAO", NGUOITAO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NGAY_TAO", NGAYTAO, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_NHAN_VIEN", IDNHANVIEN, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHOA", IDKHOA, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NGUOI_SUA", NGUOISUA, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NGAY_SUA", NGAYSUA, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D1C RID: 15644 RVA: 0x000ECD2C File Offset: 0x000EAF2C
		public static StoredProcedure KcbTiemchungInbangketruocTiemchung(long? IdBenhnhan, string maluotkham, long? Idkham, long? Iddonthuoc, int? Idthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiemchung_InbangketruocTiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_kham", Idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_donthuoc", Iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_thuoc", Idthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D1D RID: 15645 RVA: 0x000ECE18 File Offset: 0x000EB018
		public static StoredProcedure KcbTiemchungPhieuhen(long? idBenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiemchung_Phieuhen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D1E RID: 15646 RVA: 0x000ECE94 File Offset: 0x000EB094
		public static StoredProcedure KcbTiepdonInphieukcb(int? RegID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Inphieukcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Reg_ID", RegID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D1F RID: 15647 RVA: 0x000ECEE8 File Offset: 0x000EB0E8
		public static StoredProcedure KcbTiepdonLaychidinhclsKhongquaphongkham(string PatientCode, int? PatientID, int? ExamID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laychidinhcls_Khongquaphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Exam_ID", ExamID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D20 RID: 15648 RVA: 0x000ECF88 File Offset: 0x000EB188
		public static StoredProcedure KcbTiepdonLaydsachBnhanchokham(DateTime? sDatetime, string makhoathien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laydsach_Bnhanchokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sDatetime", sDatetime, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@makhoathien", makhoathien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D21 RID: 15649 RVA: 0x000ED008 File Offset: 0x000EB208
		public static StoredProcedure KcbTiepdonLaysothutuKcb(int? DepartmentID, DateTime? InputDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laysothutu_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Input_Date", InputDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D22 RID: 15650 RVA: 0x000ED088 File Offset: 0x000EB288
		public static StoredProcedure KcbTiepDonThongTinLichSuKham(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_TiepDon_ThongTinLichSuKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D23 RID: 15651 RVA: 0x000ED0DC File Offset: 0x000EB2DC
		public static StoredProcedure KcbTiepdonTimkiemBenhnhan(DateTime? FromDate, DateTime? ToDate, int? ObjectTypeID, int? HosStatus, string PatientName, int? PatientID, string PatientCode, string CMT, string PHONE, string MAKHOATHIEN, byte? cachtao, byte? trangthainoitru, string loaiBN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Timkiem_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_ID", ObjectTypeID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Patient_Name", PatientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PHONE", PHONE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cachtao", cachtao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_noitru", trangthainoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loaiBN", loaiBN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D24 RID: 15652 RVA: 0x000ED304 File Offset: 0x000EB504
		public static StoredProcedure KcbTimkiemBenhnhan(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiem_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D25 RID: 15653 RVA: 0x000ED358 File Offset: 0x000EB558
		public static StoredProcedure KcbTimkiembenhnhantheomathebhyt(string MATHEBHYT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiembenhnhantheomathebhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MATHEBHYT", MATHEBHYT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D26 RID: 15654 RVA: 0x000ED3AC File Offset: 0x000EB5AC
		public static StoredProcedure KcbTimkiembenhnhantheosocmt(string CMT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiembenhnhantheosocmt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D27 RID: 15655 RVA: 0x000ED400 File Offset: 0x000EB600
		public static StoredProcedure KcbUnLockObject(string Maluotkham, string lockedby)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_UnLock_Object", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@locked_by", lockedby, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D28 RID: 15656 RVA: 0x000ED47C File Offset: 0x000EB67C
		public static StoredProcedure KetnoiCapnhatKetquaTulis(long? idbenhnhan, string maluotkham, string machidinh, string mabenhpham, long? idchidinh, long? idchitietchidinh, int? iddichvu, int? iddichvuchitiet, long? idlab, long? idchitietlab, string barcode, int? sttin, string ketqua, string btnu, string btnam, string tendonvitinh, string tenthongso, string tenkq, int? loaikq, int? chophephienthi, int? chophepin, string motathem, string nguoitao, DateTime? ngaytao, int? trangthai, string nguoixacnhan, DateTime? ngayxacnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("KETNOI_CAPNHAT_KETQUA_TULIS", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_benhpham", mabenhpham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chitietchidinh", idchitietchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvuchitiet", iddichvuchitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_lab", idlab, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chitiet_lab", idchitietlab, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@barcode", barcode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@stt_in", sttin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ket_qua", ketqua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bt_nu", btnu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@bt_nam", btnam, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_donvitinh", tendonvitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_thongso", tenthongso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_kq", tenkq, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_kq", loaikq, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chophep_hienthi", chophephienthi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chophep_in", chophepin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@nguoi_xacnhan", nguoixacnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_xacnhan", ngayxacnhan, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D29 RID: 15657 RVA: 0x000ED8CC File Offset: 0x000EBACC
		public static StoredProcedure KetnoiLayChiDinhXetNgiemNew(string IdChiDinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("KETNOI_LayChiDinhXetNgiem_new", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_ChiDinh", IdChiDinh, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D2A RID: 15658 RVA: 0x000ED920 File Offset: 0x000EBB20
		public static StoredProcedure KetnoiLaydanhmucxetnghiem()
		{
			return new StoredProcedure("KETNOI_LAYDANHMUCXETNGHIEM", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D2B RID: 15659 RVA: 0x000ED950 File Offset: 0x000EBB50
		public static StoredProcedure KiemtraCongkham30Lan1()
		{
			return new StoredProcedure("kiemtra_congkham_30_lan1", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D2C RID: 15660 RVA: 0x000ED980 File Offset: 0x000EBB80
		public static StoredProcedure KnLaydanhsachChidinhTheokhachhang(string PatientCode, int? PatientID, int? trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_laydanhsach_chidinh_theokhachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D2D RID: 15661 RVA: 0x000EDA20 File Offset: 0x000EBC20
		public static StoredProcedure KnLaythongtinChidinhclsTheoid(int? ID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_Laythongtin_Chidinhcls_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID", ID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D2E RID: 15662 RVA: 0x000EDA74 File Offset: 0x000EBC74
		public static StoredProcedure KnMaukiemnghiemTimkiemchitieu(long? idchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_maukiemnghiem_timkiemchitieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D2F RID: 15663 RVA: 0x000EDAC8 File Offset: 0x000EBCC8
		public static StoredProcedure KnSinhMadangky(string usedby, int? GeneratedNumber, int? GeneratedNumWhenCountLessthanOrEqualto, byte? Loai, string PatientCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_Sinh_Madangky", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@used_by", usedby, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@GeneratedNumber", GeneratedNumber, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@GeneratedNumWhenCountLessthanOrEqualto", GeneratedNumWhenCountLessthanOrEqualto, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Loai", Loai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddOutputParameter("@PatientCode", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D30 RID: 15664 RVA: 0x000EDBB0 File Offset: 0x000EBDB0
		public static StoredProcedure KnSinhmachidinhcls(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kn_Sinhmachidinhcls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D31 RID: 15665 RVA: 0x000EDC7C File Offset: 0x000EBE7C
		public static StoredProcedure KnThemmoiChitietChidinh(long? idchitietchidinh, long? idchidinh, string machidinh, short? iddichvu, int? idchitietdichvu, decimal? dongia, decimal? phuthu, decimal? soluong, string donvi, string ppkiemnghiem, string qcvn, decimal? thanhtien, DateTime? ngaynhapmau, string ketqua, DateTime? ngaynhapketqua, string nguoinhapkq, byte? trangthaithanhtoan, byte? trangthai, string chitieuphantich, string mahoamau, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua, string ipmaytao, string ipmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_themmoi_chitiet_chidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chitietchidinh", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@donvi", donvi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@pp_kiemnghiem", ppkiemnghiem, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@qcvn", qcvn, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thanh_tien", thanhtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ngay_nhapmau", ngaynhapmau, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ketqua", ketqua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaynhap_ketqua", ngaynhapketqua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoinhap_kq", nguoinhapkq, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@chitieu_phantich", chitieuphantich, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@mahoa_mau", DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D32 RID: 15666 RVA: 0x000EE09C File Offset: 0x000EC29C
		public static StoredProcedure KnTiepdonLaydanhsachKhachhang(DateTime? tungay, DateTime? denngay, long? idkhachhang, string madangky, string tenkhachhang, int? trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kn_tiepdon_laydanhsach_khachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_khachhang", idkhachhang, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_dangky", madangky, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ten_khachhang", tenkhachhang, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D33 RID: 15667 RVA: 0x000EE1B8 File Offset: 0x000EC3B8
		public static StoredProcedure KskLayThongTinBenhNhanTheoSoLo(string SoLo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("KSK_LayThongTinBenhNhan_TheoSoLo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@SoLo", SoLo, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D34 RID: 15668 RVA: 0x000EE20C File Offset: 0x000EC40C
		public static StoredProcedure LaySTTKham(DateTime? DateTimeX, int? ObjectTypeID, string Thamso)
		{
			StoredProcedure storedProcedure = new StoredProcedure("LaySTTKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DateTime", DateTimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_ID", ObjectTypeID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Thamso", Thamso, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D35 RID: 15669 RVA: 0x000EE2B0 File Offset: 0x000EC4B0
		public static StoredProcedure MauInbienbanTuchoi(long? id, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("mau_inbienban_tuchoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D36 RID: 15670 RVA: 0x000EE350 File Offset: 0x000EC550
		public static StoredProcedure MethaDanhsachBenhnhanInsert(long? idbenhnhan, string malienket, string mabenhnhan, string tenbenhnhan, string ttmatinh, string ttmaquan, string ttmaxa, string ttthonap, string diachithuongtru, string tamtrumatinh, string tamtrumaquan, string tamtrumaxa, string tamtruthonap, string diachitamtru, DateTime? ngaysinh, int? namsinh, string gioitinh, string idgioitinh, string sodienthoai, string nghenghiep, string dantoc, string tongiao, string email, byte[] imagebenhnhan, string tthonnhan, string tthocvan, string tttaichinh, string ttdieutri, string noigioithieu, int? cosodtri, byte? lacosogiamgiu, string loaigiayto, string sogiayto, DateTime? ngaycap, string noicap, string nguoithanhovaten, string nguoithanmoiquanhe, string nguoithandiachi, string nguoithansdt, DateTime? ngaybatdaudtri, string nguoitiepdon, DateTime? ngaytiepdon, string motathem, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua, string ipmaytao, string ipmaysua, string lastaction)
		{
			StoredProcedure storedProcedure = new StoredProcedure("metha_danhsach_benhnhan_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_benhnhan", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_lienket", malienket, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_benhnhan", mabenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_matinh", ttmatinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_maquan", ttmaquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_maxa", ttmaxa, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_thonap", ttthonap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_thuongtru", diachithuongtru, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_matinh", tamtrumatinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_maquan", tamtrumaquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_maxa", tamtrumaxa, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_thonap", tamtruthonap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_tamtru", diachitamtru, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sinh", ngaysinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nam_sinh", namsinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@gioi_tinh", gioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_dienthoai", sodienthoai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nghe_nghiep", nghenghiep, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dan_toc", dantoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ton_giao", tongiao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@image_benhnhan", imagebenhnhan, DbType.Binary, null, null);
			storedProcedure.Command.AddParameter("@tt_honnhan", tthonnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_hocvan", tthocvan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_taichinh", tttaichinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_dieutri", ttdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@coso_dtri", cosodtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@lacoso_giamgiu", lacosogiamgiu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loai_giayto", loaigiayto, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_giayto", sogiayto, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaycap", ngaycap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap", noicap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_hovaten", nguoithanhovaten, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_moiquanhe", nguoithanmoiquanhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_diachi", nguoithandiachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_sdt", nguoithansdt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_batdaudtri", ngaybatdaudtri, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoitao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaytao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ipmaytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ipmaysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@last_action", lastaction, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D37 RID: 15671 RVA: 0x000EEB28 File Offset: 0x000ECD28
		public static StoredProcedure MethaDanhsachBenhnhanUpdate(long? idbenhnhan, string malienket, string mabenhnhan, string tenbenhnhan, string ttmatinh, string ttmaquan, string ttmaxa, string ttthonap, string diachithuongtru, string tamtrumatinh, string tamtrumaquan, string tamtrumaxa, string tamtruthonap, string diachitamtru, DateTime? ngaysinh, int? namsinh, string gioitinh, string idgioitinh, string sodienthoai, string nghenghiep, string dantoc, string tongiao, string email, byte[] imagebenhnhan, string tthonnhan, string tthocvan, string tttaichinh, string ttdieutri, string noigioithieu, int? cosodtri, byte? lacosogiamgiu, string loaigiayto, string sogiayto, DateTime? ngaycap, string noicap, string nguoithanhovaten, string nguoithanmoiquanhe, string nguoithandiachi, string nguoithansdt, DateTime? ngaybatdaudtri, string nguoitiepdon, DateTime? ngaytiepdon, string motathem, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua, string ipmaytao, string ipmaysua, string lastaction)
		{
			StoredProcedure storedProcedure = new StoredProcedure("metha_danhsach_benhnhan_update", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_lienket", malienket, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_benhnhan", mabenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_matinh", ttmatinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_maquan", ttmaquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_maxa", ttmaxa, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_thonap", ttthonap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_thuongtru", diachithuongtru, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_matinh", tamtrumatinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_maquan", tamtrumaquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_maxa", tamtrumaxa, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tamtru_thonap", tamtruthonap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_tamtru", diachitamtru, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sinh", ngaysinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nam_sinh", namsinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@gioi_tinh", gioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_dienthoai", sodienthoai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nghe_nghiep", nghenghiep, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dan_toc", dantoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ton_giao", tongiao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@image_benhnhan", imagebenhnhan, DbType.Binary, null, null);
			storedProcedure.Command.AddParameter("@tt_honnhan", tthonnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_hocvan", tthocvan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_taichinh", tttaichinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_dieutri", ttdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@coso_dtri", cosodtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@lacoso_giamgiu", lacosogiamgiu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loai_giayto", loaigiayto, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_giayto", sogiayto, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaycap", ngaycap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap", noicap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_hovaten", nguoithanhovaten, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_moiquanhe", nguoithanmoiquanhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_diachi", nguoithandiachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoithan_sdt", nguoithansdt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_batdaudtri", ngaybatdaudtri, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoitao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaytao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoisua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaysua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ipmaytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ipmaysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@last_action", lastaction, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D38 RID: 15672 RVA: 0x000EF304 File Offset: 0x000ED504
		public static StoredProcedure MethaLaydanhsachbenhnhan(DateTime? tungay, DateTime? denngay, string madieutri, string hovaten, string cosodieutri, string trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("metha_laydanhsachbenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@madieutri", madieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@hovaten", hovaten, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cosodieutri", cosodieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D39 RID: 15673 RVA: 0x000EF420 File Offset: 0x000ED620
		public static StoredProcedure MethaLuotdieutriInsert(string madieutri, long? idbenhnhan, DateTime? ngaydieutri, int? tuoi, byte? loaituoi, byte? iddoituong, string madoituong, byte? idloaidoituong, string mathebhyt, decimal? ptramgoc, decimal? ptramhuong, long? idthe, byte? dungtuyen, DateTime? ngaythanhtoan, decimal? luongcoban, string trieuchung, string chandoan, string huongdtri, int? songaydtri, byte? dakedon, int? songaykedon, DateTime? ngaybatdaudon, string sobenhan, int? solandtri, short? idbacsydtri, string nguoitiepdon, int? cosodtri, int? cosochuyen, byte? trangthaidieutri, DateTime? ngayketthuc, DateTime? ngaybatdau, string motathem, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua, string ipmaytao, string ipmaysua, string ipmactao, string ipmacsua, string lastAction)
		{
			StoredProcedure storedProcedure = new StoredProcedure("metha_luotdieutri_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_dieutri", madieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_dieutri", ngaydieutri, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tuoi", tuoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_tuoi", loaituoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituong", madoituong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong", idloaidoituong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_goc", ptramgoc, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_huong", ptramhuong, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_the", idthe, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luong_coban", luongcoban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@trieu_chung", trieuchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chan_doan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huong_dtri", huongdtri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dtri", songaydtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@da_kedon", dakedon, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@songay_kedon", songaykedon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_batdaudon", ngaybatdaudon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_benhan", sobenhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solan_dtri", solandtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_bacsy_dtri", idbacsydtri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@coso_dtri", cosodtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@coso_chuyen", cosochuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_dieutri", trangthaidieutri, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_ketthuc", ngayketthuc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_batdau", ngaybatdau, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_mac_tao", ipmactao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_mac_sua", ipmacsua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@last_Action", lastAction, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D3A RID: 15674 RVA: 0x000EFA94 File Offset: 0x000EDC94
		public static StoredProcedure MethaLuotdieutriUpdate(string madieutri, long? idbenhnhan, DateTime? ngaydieutri, int? tuoi, byte? loaituoi, byte? iddoituong, string madoituong, byte? idloaidoituong, string mathebhyt, decimal? ptramgoc, decimal? ptramhuong, long? idthe, byte? dungtuyen, DateTime? ngaythanhtoan, decimal? luongcoban, string trieuchung, string chandoan, string huongdtri, int? songaydtri, byte? dakedon, int? songaykedon, DateTime? ngaybatdaudon, string sobenhan, int? solandtri, short? idbacsydtri, string nguoitiepdon, int? cosodtri, int? cosochuyen, byte? trangthaidieutri, DateTime? ngayketthuc, DateTime? ngaybatdau, string motathem, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua, string ipmaytao, string ipmaysua, string ipmactao, string ipmacsua, string lastAction)
		{
			StoredProcedure storedProcedure = new StoredProcedure("metha_luotdieutri_update", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_dieutri", madieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_dieutri", ngaydieutri, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tuoi", tuoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_tuoi", loaituoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituong", madoituong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong", idloaidoituong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_goc", ptramgoc, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_huong", ptramhuong, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_the", idthe, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@luong_coban", luongcoban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@trieu_chung", trieuchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chan_doan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huong_dtri", huongdtri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dtri", songaydtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@da_kedon", dakedon, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@songay_kedon", songaykedon, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_batdaudon", ngaybatdaudon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_benhan", sobenhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solan_dtri", solandtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_bacsy_dtri", idbacsydtri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@coso_dtri", cosodtri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@coso_chuyen", cosochuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_dieutri", trangthaidieutri, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_ketthuc", ngayketthuc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_batdau", ngaybatdau, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_mac_tao", ipmactao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_mac_sua", ipmacsua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@last_Action", lastAction, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D3B RID: 15675 RVA: 0x000F0108 File Offset: 0x000EE308
		public static StoredProcedure NghiomLaydanhsachNghiomDacapphatTheouser(string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Nghiom_Laydanhsach_nghiom_Dacapphat_Theouser", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D3C RID: 15676 RVA: 0x000F015C File Offset: 0x000EE35C
		public static StoredProcedure NghiomLaythongtinInphieuchungnhan(string maluotkham, long? idbenhnhan, string nguoiin)
		{
			StoredProcedure storedProcedure = new StoredProcedure("nghiom_laythongtin_inphieuchungnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@nguoiin", nguoiin, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D3D RID: 15677 RVA: 0x000F01FC File Offset: 0x000EE3FC
		public static StoredProcedure NghiomLogsGetthongtin(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("nghiom_logs_getthongtin", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D3E RID: 15678 RVA: 0x000F0278 File Offset: 0x000EE478
		public static StoredProcedure NghiomLogsInsert(long? idnghiomlog, long? idcapphat, string maunghiom, string kihieu, string maquyen, string serie, long? idbenhnhan, string maluotkham, string donvilamviec, string chandoanppdt, DateTime? nghitungay, DateTime? nghidenngay, decimal? nghisongay, string hotencha, string hotenme, short? idnhanvien, short? bacsykhambenh, short? trangthai, string malydo, string ghichu, DateTime? ngaycapphat, DateTime? ngaytao, string nguoitao, string ipmaytao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("nghiom_logs_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_nghiom_log", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mau_nghiom", maunghiom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ki_hieu", kihieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@serie", serie, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@donvi_lamviec", donvilamviec, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_ppdt", chandoanppdt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nghi_tungay", nghitungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nghi_denngay", nghidenngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nghi_songay", nghisongay, DbType.Decimal, new int?(2), new int?(5));
			storedProcedure.Command.AddParameter("@hoten_cha", hotencha, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@hoten_me", hotenme, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@bacsy_khambenh", bacsykhambenh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_lydo", malydo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ghi_chu", ghichu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_capphat", ngaycapphat, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D3F RID: 15679 RVA: 0x000F0650 File Offset: 0x000EE850
		public static StoredProcedure NghiomLogsUpdate(long? idnghiomlog, long? idcapphat, string maunghiom, string kihieu, string maquyen, string serie, long? idbenhnhan, string maluotkham, string donvilamviec, string chandoanppdt, DateTime? nghitungay, DateTime? nghidenngay, decimal? nghisongay, string hotencha, string hotenme, short? idnhanvien, short? bacsykhambenh, short? trangthai, string malydo, string ghichu, DateTime? ngaycapphat, DateTime? ngaysua, string nguoisua, string ipmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("nghiom_logs_update", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_nghiom_log", idnghiomlog, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mau_nghiom", maunghiom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ki_hieu", kihieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@serie", serie, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@donvi_lamviec", donvilamviec, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_ppdt", chandoanppdt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nghi_tungay", nghitungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nghi_denngay", nghidenngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nghi_songay", nghisongay, DbType.Decimal, new int?(2), new int?(5));
			storedProcedure.Command.AddParameter("@hoten_cha", hotencha, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@hoten_me", hotenme, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@bacsy_khambenh", bacsykhambenh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_lydo", malydo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ghi_chu", ghichu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_capphat", ngaycapphat, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D40 RID: 15680 RVA: 0x000F0A2C File Offset: 0x000EEC2C
		public static StoredProcedure NoiTruBhytLaythongtinInphoi(int? idthanhtoan, string maluotkham, int? idbenhnhan, int? IsPayment)
		{
			StoredProcedure storedProcedure = new StoredProcedure("NoiTru_Bhyt_Laythongtin_Inphoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsPayment", IsPayment, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D41 RID: 15681 RVA: 0x000F0AF0 File Offset: 0x000EECF0
		public static StoredProcedure NoitruChotdulieuravien(string maluotkham, long? idBenhnhan, short? idkhoanoitru, byte? Khoanoitrutonghop, byte? ChothuyChot)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Chotdulieuravien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@Khoanoitru_tonghop", Khoanoitrutonghop, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Chot_huyChot", ChothuyChot, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D42 RID: 15682 RVA: 0x000F0BD8 File Offset: 0x000EEDD8
		public static StoredProcedure NoitruHoanung(string Maluotkham, long? Idbenhnhan, DateTime? ngayhoanung, int? idtnv, string nguoitao, int? idkhoanoitru, long? idbuonggiuong, int? idbuong, int? idgiuong, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_hoanung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idbenhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngayhoanung", ngayhoanung, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@idtnv", idtnv, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@nguoitao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_buonggiuong", idbuonggiuong, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong", idbuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D43 RID: 15683 RVA: 0x000F0D8C File Offset: 0x000EEF8C
		public static StoredProcedure NoitruHuyhoanung(string Maluotkham, long? Idbenhnhan, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Huyhoanung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idbenhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D44 RID: 15684 RVA: 0x000F0E2C File Offset: 0x000EF02C
		public static StoredProcedure NoitruHuynhapvien(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Huynhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D45 RID: 15685 RVA: 0x000F0EA8 File Offset: 0x000EF0A8
		public static StoredProcedure NoitruInBienbanHoichan(string maluotkham, int? id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("noitru_In_bienban_hoichan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D46 RID: 15686 RVA: 0x000F0F24 File Offset: 0x000EF124
		public static StoredProcedure NoitruInphieuravien(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("noitru_Inphieuravien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D47 RID: 15687 RVA: 0x000F0F78 File Offset: 0x000EF178
		public static StoredProcedure NoitruInphieutamung(long? IdTamung)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Inphieutamung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdTamung", IdTamung, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D48 RID: 15688 RVA: 0x000F0FCC File Offset: 0x000EF1CC
		public static StoredProcedure NoitruKcbThanhtoanLaythongtindvuChuathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus, string MAKHOATHIEN, string MADOITUONG)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Kcb_Thanhtoan_Laythongtindvu_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_DOI_TUONG", MADOITUONG, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D49 RID: 15689 RVA: 0x000F10B8 File Offset: 0x000EF2B8
		public static StoredProcedure NoitruKiemtraBuongGiuong(int? idkhoanoitru, int? idBuong, int? idgiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Kiemtra_Buong_Giuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_Buong", idBuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D4A RID: 15690 RVA: 0x000F1158 File Offset: 0x000EF358
		public static StoredProcedure NoitruKiemtratrangthaiDonthuocTruockhitonghop(string Maluotkham, long? Idbenhnhan, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Kiemtratrangthai_Donthuoc_Truockhitonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idbenhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D4B RID: 15691 RVA: 0x000F11F4 File Offset: 0x000EF3F4
		public static StoredProcedure NoitruKiemtraXoaphieudieutri(int? IdPhieudieutri, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_KiemtraXoaphieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D4C RID: 15692 RVA: 0x000F1268 File Offset: 0x000EF468
		public static StoredProcedure NoitruLaydanhsachVtthGoidichvu(int? IdBenhnhan, string Maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydanhsach_Vtth_Goidichvu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D4D RID: 15693 RVA: 0x000F12E4 File Offset: 0x000EF4E4
		public static StoredProcedure NoitruLaydanhsachdonthuocTheophieudieutri(string KieuthuocVT, int? Idphieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydanhsachdonthuoc_Theophieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuthuocVT", KieuthuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idphieudieutri", Idphieudieutri, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D4E RID: 15694 RVA: 0x000F1360 File Offset: 0x000EF560
		public static StoredProcedure NoitruLaydulieuclsThuocVtthSaochep(int? IdPhieudieutri, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydulieucls_Thuoc_Vtth_Saochep", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D4F RID: 15695 RVA: 0x000F1400 File Offset: 0x000EF600
		public static StoredProcedure NoitruLaydulieuqheDoituongBuonggiuong(int? idgiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydulieuqhe_Doituong_Buonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D50 RID: 15696 RVA: 0x000F1454 File Offset: 0x000EF654
		public static StoredProcedure NoitruLaythongtinInphieunhapvien(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtin_Inphieunhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D51 RID: 15697 RVA: 0x000F14D0 File Offset: 0x000EF6D0
		public static StoredProcedure NoitruLaythongtinbenhnhan(string maluotkham, int? IDBenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinbenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IDBenhnhan", IDBenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D52 RID: 15698 RVA: 0x000F154C File Offset: 0x000EF74C
		public static StoredProcedure NoitruLaythongtinclsThuocTheophieudieutri(int? IdBenhnhan, string Maluotkham, int? Idphieudieutri, byte? laycadulieungoaitruchuathanhtoan, string idKhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtincls_Thuoc_Theophieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idphieudieutri", Idphieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@layca_dulieu_ngoaitru_chuathanhtoan", laycadulieungoaitruchuathanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D53 RID: 15699 RVA: 0x000F1638 File Offset: 0x000EF838
		public static StoredProcedure NoitruLaythongtinphieudieutriIn(string lstIdPhieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinphieudieutri_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdPhieudieutri", lstIdPhieudieutri, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D54 RID: 15700 RVA: 0x000F168C File Offset: 0x000EF88C
		public static StoredProcedure NoitruLaythongtinvtthTrongoi(int? IdBenhnhan, string Maluotkham, int? Idphieudieutri, int? Idgoi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinvtth_Trongoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idphieudieutri", Idphieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Idgoi", Idgoi, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D55 RID: 15701 RVA: 0x000F1754 File Offset: 0x000EF954
		public static StoredProcedure NoitruTamungGetsotien(string malankham, long? idbenhnhan, byte? kieutamung)
		{
			StoredProcedure storedProcedure = new StoredProcedure("noitru_tamung_getsotien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@kieu_tamung", kieutamung, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D56 RID: 15702 RVA: 0x000F17F4 File Offset: 0x000EF9F4
		public static StoredProcedure NoitruTaosoravien()
		{
			return new StoredProcedure("Noitru_Taosoravien", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D57 RID: 15703 RVA: 0x000F1824 File Offset: 0x000EFA24
		public static StoredProcedure NoitruThuocLaydanhsachphieucapphatthuoc(string sophieu, string tungay, string denngay, short? loaiphieu, string kieuthuocvt, short? trangthai, int? idkhoa, int? idkho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Thuoc_Laydanhsachphieucapphatthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sophieu", sophieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiphieu", loaiphieu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@idkhoa", idkhoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idkho", idkho, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D58 RID: 15704 RVA: 0x000F1984 File Offset: 0x000EFB84
		public static StoredProcedure NoitruTimkiemBnhanSaukhinhapmabn(string PatientCODE, int? DepartmentId, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiem_Bnhan_Saukhinhapmabn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCODE", PatientCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DepartmentId", DepartmentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D59 RID: 15705 RVA: 0x000F1A24 File Offset: 0x000EFC24
		public static StoredProcedure NoitruTimkiemGiuong(int? DepartmentID, int? RoomID, string BedCode, string BedName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiem_Giuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Room_ID", RoomID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Bed_Code", BedCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Bed_Name", BedName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D5A RID: 15706 RVA: 0x000F1AEC File Offset: 0x000EFCEC
		public static StoredProcedure NoitruTimkiembenhnhan(int? DepartmentID, string SOHSBA, int? TongHop, string FromDate, string ToDate, string TenBN, short? trangthaicapcuu, int? tthaiBuongiuong, int? chuyenkhoa)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiembenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@SO_HSBA", SOHSBA, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TongHop", TongHop, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TenBN", TenBN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthaicapcuu", trangthaicapcuu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tthaiBuongiuong", tthaiBuongiuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chuyenkhoa", chuyenkhoa, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D5B RID: 15707 RVA: 0x000F1C74 File Offset: 0x000EFE74
		public static StoredProcedure NoitruTimkiembenhnhanTheoid(int? idbuonggiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiembenhnhan_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_buonggiuong", idbuonggiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D5C RID: 15708 RVA: 0x000F1CC8 File Offset: 0x000EFEC8
		public static StoredProcedure NoitruTimkiembuongTheokhoa(int? idkhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiembuong_Theokhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idkhoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D5D RID: 15709 RVA: 0x000F1D1C File Offset: 0x000EFF1C
		public static StoredProcedure NoitruTimkiemgiuongTheobuong(int? idkhoanoitru, int? idbuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemgiuong_Theobuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idkhoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idbuong", idbuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D5E RID: 15710 RVA: 0x000F1D98 File Offset: 0x000EFF98
		public static StoredProcedure NoitruTimkiemlichsuBuonggiuong(string maluotkham, int? idBenhnhan, string idKhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemlichsu_Buonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D5F RID: 15711 RVA: 0x000F1E38 File Offset: 0x000F0038
		public static StoredProcedure NoitruTimkiemlichsuNoptientamung(string maluotkham, int? idBenhnhan, short? kieutamung, int? idkhoanoitru, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemlichsu_Noptientamung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieutamung", kieutamung, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@idkhoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D60 RID: 15712 RVA: 0x000F1F24 File Offset: 0x000F0124
		public static StoredProcedure NoitruTimkiemphieudieutriTheoluotkham(string UserName, byte? IsAdmin, string Ngaydieutri, string maluotkham, int? idBenhnhan, string idKhoanoitru, int? Songayhienthi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemphieudieutri_Theoluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Ngaydieutri", Ngaydieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Songayhienthi", Songayhienthi, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D61 RID: 15713 RVA: 0x000F205C File Offset: 0x000F025C
		public static StoredProcedure NoitruTinhsongayGiuong(string malankham, long? idbenhnhan, decimal? songay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("noitru_tinhsongay_giuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@songay", DbType.Decimal, new int?(2), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D62 RID: 15714 RVA: 0x000F20F4 File Offset: 0x000F02F4
		public static StoredProcedure NoitruTongchiphi(string maluotkham, int? idBenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Tongchiphi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x000F2170 File Offset: 0x000F0370
		public static StoredProcedure NoitruTonghopChiphiRavien(string maluotkham, int? idbenhnhan, byte? laycadulieungoaitruchuathanhtoan, string idKhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Tonghop_Chiphi_Ravien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@layca_dulieu_ngoaitru_chuathanhtoan", laycadulieungoaitruchuathanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D64 RID: 15716 RVA: 0x000F2234 File Offset: 0x000F0434
		public static StoredProcedure NoitruXoachandoan(string lstIdchandoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Xoachandoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchandoan", lstIdchandoan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D65 RID: 15717 RVA: 0x000F2288 File Offset: 0x000F0488
		public static StoredProcedure NoitruXoaDinhduong(string lstIdDinhduong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_XoaDinhduong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdDinhduong", lstIdDinhduong, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x000F22DC File Offset: 0x000F04DC
		public static StoredProcedure NoitruXoaphieudieutri(int? IdPhieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Xoaphieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x000F2330 File Offset: 0x000F0530
		public static StoredProcedure QheXoaqhedoituongbhytMaquyenloi(string madoituongbhyt, string maquyenloi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qhe_Xoaqhedoituongbhyt_Maquyenloi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@madoituongbhyt", madoituongbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maquyenloi", maquyenloi, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x000F23AC File Offset: 0x000F05AC
		public static StoredProcedure QmsCapnhat(string maquay, int? soqms, string makhoakcb, string madoituongKcb, string malankham, int? idbenhnhan, int? trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_Capnhat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maquay", maquay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@soqms", soqms, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongKcb", madoituongKcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_lankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x000F24E8 File Offset: 0x000F06E8
		public static StoredProcedure QmsGetQMSCount(string makhoakcb, string madoituongKcb, int? QMSCount, int? loaiqms, byte? uutien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_GetQMSCount", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongKcb", madoituongKcb, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@QMSCount", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loaiqms", loaiqms, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@uutien", uutien, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x000F25CC File Offset: 0x000F07CC
		public static StoredProcedure QmsLaydanhsachbenhnhanchokham(string DepartmentCode, string MaKhoaThucHien, int? SoLuongBanGhi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_Laydanhsachbenhnhanchokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_Code", DepartmentCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SoLuongBanGhi", SoLuongBanGhi, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x000F266C File Offset: 0x000F086C
		public static StoredProcedure QmsLayDanhsachbuongkham(int? idKhoaKcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LayDanhsachbuongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idKhoaKcb", idKhoaKcb, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x000F26C0 File Offset: 0x000F08C0
		public static StoredProcedure QmsLaydulieu()
		{
			return new StoredProcedure("Qms_Laydulieu", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x000F26F0 File Offset: 0x000F08F0
		public static StoredProcedure QmsLayMaxSTTKham(int? idkhoaphong, int? idphongkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LayMaxSTT_Kham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoaphong", idkhoaphong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x000F276C File Offset: 0x000F096C
		public static StoredProcedure QmsLayso(string maquay, string makhoakcb, string madoituongKcb, int? soqms, int? iddichvukcb, int? idQMS, byte? Uutien, int? loaiqms, string loaiqmsbo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_Layso", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maquay", maquay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongKcb", madoituongKcb, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@soqms", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@id_dichvukcb", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@idQMS", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Uutien", Uutien, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loaiqms", loaiqms, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loaiqms_bo", loaiqmsbo, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x000F28E0 File Offset: 0x000F0AE0
		public static StoredProcedure QmsLaysoQMSGoilai(string maquay, string makhoakcb, int? loaiqms)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LaysoQMS_Goilai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maquay", maquay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiqms", loaiqms, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x000F2980 File Offset: 0x000F0B80
		public static StoredProcedure QmsTaoso(int? trangthai, string maquay, string makhoakcb, int? Idkhoakcb, string madoituongKcb, int? soqms, int? Sttkham, bool? trangthaiin, byte? uutien, int? loaiqms, int? idkieukham, int? idphongkham, int? iddichvukcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_Taoso", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@maquay", maquay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idkhoakcb", Idkhoakcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@madoituongKcb", madoituongKcb, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@soqms", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@Stt_kham", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthaiin", trangthaiin, DbType.Boolean, null, null);
			storedProcedure.Command.AddParameter("@uutien", uutien, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loaiqms", loaiqms, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kieukham", idkieukham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvukcb", iddichvukcb, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D71 RID: 15729 RVA: 0x000F2B98 File Offset: 0x000F0D98
		public static StoredProcedure QuaythuocBanthuocChitiet(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? Kieuthongke, string Kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_banthuoc_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieuthongke", Kieuthongke, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieuthuoc_vt", Kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D72 RID: 15730 RVA: 0x000F2CB4 File Offset: 0x000F0EB4
		public static StoredProcedure QuaythuocBaocaoDoanhthu(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? idthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_baocao_doanhthu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D73 RID: 15731 RVA: 0x000F2DA8 File Offset: 0x000F0FA8
		public static StoredProcedure QuaythuocHuythanhtoanTaiquay(long? idthanhtoan, byte? lockX, DateTime? ngaytao, string nguoitao, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_huythanhtoan_taiquay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@lock", lockX, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D74 RID: 15732 RVA: 0x000F2EC0 File Offset: 0x000F10C0
		public static StoredProcedure QuaythuocLaydanhsachkhachhang(int? idbenhnhan, string patientName, DateTime? Tungay, DateTime? Denngay, int? idkho, int? kieutimkiem)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Quaythuoc_Laydanhsachkhachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@patientName", patientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tungay", Tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@Denngay", Denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieutimkiem", kieutimkiem, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D75 RID: 15733 RVA: 0x000F2FDC File Offset: 0x000F11DC
		public static StoredProcedure QuaythuocLaydonthuockhachhang(int? iddonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Quaythuoc_Laydonthuockhachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D76 RID: 15734 RVA: 0x000F3030 File Offset: 0x000F1230
		public static StoredProcedure QuaythuocLaythongtinDein(int? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_Laythongtin_Dein", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresID", PresID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x000F3084 File Offset: 0x000F1284
		public static StoredProcedure QuaythuocLaythongtinDonthuocDathanhtoan(long? iddonthuoc, int? idKho, int? NoiTru, long? idthanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_laythongtin_donthuoc_dathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_Kho", idKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NoiTru", NoiTru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D78 RID: 15736 RVA: 0x000F314C File Offset: 0x000F134C
		public static StoredProcedure QuaythuocThanhtoanLaythongtinInbienlaiDv(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("quaythuoc_Thanhtoan_Laythongtin_Inbienlai_Dv", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D79 RID: 15737 RVA: 0x000F31EC File Offset: 0x000F13EC
		public static StoredProcedure ResetDuoc()
		{
			return new StoredProcedure("reset_duoc", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x000F321C File Offset: 0x000F141C
		public static StoredProcedure ResetDuocAll()
		{
			return new StoredProcedure("reset_duoc_all", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x000F324C File Offset: 0x000F144C
		public static StoredProcedure ResetKcb()
		{
			return new StoredProcedure("reset_kcb", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000F327C File Offset: 0x000F147C
		public static StoredProcedure ResetKiemnghiem()
		{
			return new StoredProcedure("reset_kiemnghiem", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x000F32AC File Offset: 0x000F14AC
		public static StoredProcedure ResetView()
		{
			return new StoredProcedure("reset_View", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x000F32DC File Offset: 0x000F14DC
		public static StoredProcedure SinhSysHoadonMau(int? idhoadonmau, string mauhoadon, string kihieu, string maquyen, string macoso, int? Status)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sinh_sys_hoadon_mau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_hoadon_mau", idhoadonmau, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mau_hoadon", mauhoadon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ki_hieu", kihieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_coso", macoso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x000F33F0 File Offset: 0x000F15F0
		public static StoredProcedure SinhSysNghiomMau(int? idmau, string maunghiom, string kihieu, string maquyen, string macoso, int? Status)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sinh_sys_nghiom_mau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_mau", idmau, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mau_nghiom", maunghiom, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ki_hieu", kihieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_coso", macoso, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x000F3504 File Offset: 0x000F1704
		public static StoredProcedure SpBaoCaoThongKeThoiGianKham(DateTime? TuNgay, DateTime? DenNgay, int? IdDoiTuong, int? IDPhong, string kieukham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_BaoCao_ThongKeThoiGianKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@TuNgay", TuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DenNgay", DenNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@IdDoiTuong", IdDoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IDPhong", IDPhong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieukham", kieukham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x000F35F8 File Offset: 0x000F17F8
		public static StoredProcedure SpDmucBenhVienSelectAll()
		{
			return new StoredProcedure("sp_Dmuc_BenhVien_SelectAll", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003D82 RID: 15746 RVA: 0x000F3628 File Offset: 0x000F1828
		public static StoredProcedure SpDmucGetDmucPhikemtheo(short? idkhoakcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_Dmuc_GetDmuc_Phikemtheo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003D83 RID: 15747 RVA: 0x000F367C File Offset: 0x000F187C
		public static StoredProcedure SpKcbCapnhatBacsiKham(long? idkham, short? IdBacsikham, byte? loai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_BacsiKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_Bacsikham", IdBacsikham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@loai", loai, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D84 RID: 15748 RVA: 0x000F3718 File Offset: 0x000F1918
		public static StoredProcedure SpKcbCapnhatBenhnhan(long? idbenhnhan, string tenbenhnhan, DateTime? ngaysinh, short? namsinh, byte? idgioitinh, string gioitinh, string diachi, string diachibhyt, short? maquocgia, string matinhthanhpho, string maquanhuyen, string nghenghiep, string coquan, string CMT, string dantoc, string tongiao, string email, string nguoilienhe, string diachilienhe, string dienthoailienhe, string dienthoai, string fax, string sotiemchungQG, DateTime? ngaytiepdon, string nguoitiepdon, DateTime? ngaysua, string nguoisua, string ipmaysua, string tenmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sinh", ngaysinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nam_sinh", namsinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@gioi_tinh", gioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dia_chi", diachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quocgia", maquocgia, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_tinh_thanhpho", matinhthanhpho, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_quanhuyen", maquanhuyen, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nghe_nghiep", nghenghiep, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@co_quan", coquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dan_toc", dantoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ton_giao", tongiao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_lienhe", nguoilienhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_lienhe", diachilienhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dienthoai_lienhe", dienthoailienhe, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@dien_thoai", dienthoai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@fax", fax, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_tiemchung_QG", sotiemchungQG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D85 RID: 15749 RVA: 0x000F3BB4 File Offset: 0x000F1DB4
		public static StoredProcedure SpKcbCapnhatChandoanKetluan(long? idchandoan, short? idbacsikham, DateTime? ngaychandoan, string nguoisua, DateTime? ngaysua, long? idphieudieutri, byte? noitru, int? idphongkham, string tenphongkham, string mach, string nhietdo, string huyetap, string nhiptim, string nhiptho, string cannang, string chieucao, string nhommau, string ketluan, string lydosangloc, string ketquahbsag, string chedodinhduong, string huongdieutri, short? songaydieutri, string trieuchungbandau, string chandoan, string chandoankemtheo, string mabenhchinh, string mabenhphu, string motabenhchinh, string ipmaysua, string tenmaysua, string phanungsautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KPL9, byte? KPL10, byte? KPL11, byte? KL1, byte? KL2, byte? KL3, string ketluannguyennhan, string nhanxet, string chongchidinhkhac, short? songayhen, decimal? chisoibm, string thilucmp, string thilucmt, string nhanapmp, string nhanapmt, long? idkham, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_ChandoanKetluan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chandoan", idchandoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_bacsikham", idbacsikham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngay_chandoan", ngaychandoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_phieudieutri", idphieudieutri, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ten_phongkham", tenphongkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mach", mach, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhietdo", nhietdo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huyetap", huyetap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhiptim", nhiptim, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhiptho", nhiptho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cannang", cannang, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chieucao", chieucao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhommau", nhommau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketluan", ketluan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_sangloc", lydosangloc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketqua_hbsag", ketquahbsag, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chedo_dinhduong", chedodinhduong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huong_dieutri", huongdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dieutri", songaydieutri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trieuchung_bandau", trieuchungbandau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_kemtheo", chandoankemtheo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_phu", mabenhphu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_benhchinh", motabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phanung_sautiemchung", phanungsautiemchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KPL1", KPL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL2", KPL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL3", KPL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL4", KPL4, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL5", KPL5, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL6", KPL6, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL7", KPL7, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL8", KPL8, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL9", KPL9, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL10", KPL10, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL11", KPL11, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL1", KL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL2", KL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL3", KL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ketluan_nguyennhan", ketluannguyennhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhan_xet", nhanxet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chongchidinh_khac", chongchidinhkhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_ngayhen", songayhen, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@chiso_ibm", chisoibm, DbType.Decimal, new int?(4), new int?(10));
			storedProcedure.Command.AddParameter("@thiluc_mp", thilucmp, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@thiluc_mt", thilucmt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nhanap_mp", nhanapmp, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nhanap_mt", nhanapmt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D86 RID: 15750 RVA: 0x000F4494 File Offset: 0x000F2694
		public static StoredProcedure SpKcbCapnhatChidinh(long? idchidinh, DateTime? ngaychidinh, short? idbacsichidinh, short? idphongchidinh, string nguoisua, DateTime? ngaysua, string machidinh, string ipmaysua, string tenmaysua, string nguoigiaomau, string nguoinhanmau, DateTime? ngaythanhly, string motathem, string LastActionName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Chidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_chidinh", ngaychidinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_bacsi_chidinh", idbacsichidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phong_chidinh", idphongchidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoigiao_mau", nguoigiaomau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoinhan_mau", nguoinhanmau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhly", ngaythanhly, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D87 RID: 15751 RVA: 0x000F46E8 File Offset: 0x000F28E8
		public static StoredProcedure SpKcbCapnhatChitietChidinh(long? idchitietchidinh, long? idkham, long? idchidinh, long? idchidinhchuyengoi, short? iddichvu, int? idchitietdichvu, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? giadanhmuc, string madoituonggia, decimal? dongia, decimal? tylett, decimal? phuthu, string nguoitao, byte? idloaichidinh, DateTime? ngaytao, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, byte? trangthaihuy, byte? tutuc, byte? loaichietkhau, short? iddoituongkcb, long? idbenhnhan, string maluotkham, decimal? soluong, byte? trangthai, byte? trangthaibhyt, byte? hienthibaocao, decimal? bhytchitra, decimal? bnhanchitra, long? idthanhtoan, short? idkhoathuchien, short? idphongthuchien, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, short? idbacsithuchien, string nguoithuchien, DateTime? ngaythuchien, string imgPath1, string imgPath2, string imgPath3, string imgPath4, byte? FTPImage, string ketqua, byte? chidinhgoidichvu, byte? nguonthanhtoan, string ipmaytao, string tenmaytao, string mahoamau, byte? mauuutien, DateTime? ngayhentrakq)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_ChitietChidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietchidinh", idchitietchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chidinh_chuyengoi", idchidinhchuyengoi, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@gia_danhmuc", giadanhmuc, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@tyle_tt", tylett, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_loaichidinh", idloaichidinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loai_chietkhau", loaichietkhau, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_bhyt", trangthaibhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@hienthi_baocao", hienthibaocao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoa_thuchien", idkhoathuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phong_thuchien", idphongthuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_bacsi_thuchien", idbacsithuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_thuchien", nguoithuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thuchien", ngaythuchien, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@imgPath1", imgPath1, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath2", imgPath2, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath3", imgPath3, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath4", imgPath4, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FTPImage", FTPImage, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ket_qua", ketqua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chidinh_goidichvu", chidinhgoidichvu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@mahoa_mau", DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mau_uutien", mauuutien, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngayhen_trakq", ngayhentrakq, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D88 RID: 15752 RVA: 0x000F4F30 File Offset: 0x000F3130
		public static StoredProcedure SpKcbCapnhatChitietDonthuoc(long? idchitietdonthuoc, decimal? soluong, DateTime? ngaysua, string nguoisua, string ipmaysua, string tenmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D89 RID: 15753 RVA: 0x000F5048 File Offset: 0x000F3248
		public static StoredProcedure SpKcbCapnhatDangkySokham(long? idsokcb, string masokcb, decimal? dongia, decimal? bhytchitra, decimal? bnhanchitra, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? phuthu, byte? tutuc, string madoituongkcb, short? iddoituongkcb, byte? idloaidoituongkcb, short? idkhoakcb, short? idnhanvien, int? idgoi, byte? tronggoi, byte? nguonthanhtoan, byte? noitru, long? idlichsudoituongKcb, string mathebhyt, DateTime? ngaysua, string nguoisua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_DangkySokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_sokcb", idsokcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_sokcb", masokcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituongkcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaidoituongkcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D8A RID: 15754 RVA: 0x000F53BC File Offset: 0x000F35BC
		public static StoredProcedure SpKcbCapnhatDmucLuotkham(string maluotkham, byte? Loai, byte? TrangthaiCu, byte? TrangthaiMoi, string usedby)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_DmucLuotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Loai", Loai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Trangthai_Cu", TrangthaiCu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Trangthai_Moi", TrangthaiMoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@used_by", usedby, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D8B RID: 15755 RVA: 0x000F54A4 File Offset: 0x000F36A4
		public static StoredProcedure SpKcbCapnhatDonthuoc(long? iddonthuoc, string nguoisua, DateTime? ngaysua, string loidanbacsi, DateTime? ngaytaikham, string taikham, string ipmaysua, string tenmaysua, DateTime? ngaykedon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Donthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@loidan_bacsi", loidanbacsi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_taikham", ngaytaikham, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tai_kham", taikham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_kedon", ngaykedon, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D8C RID: 15756 RVA: 0x000F5638 File Offset: 0x000F3838
		public static StoredProcedure SpKcbCapnhatLichsuDoituongKCB(long? idlichsudoituongKcb, long? idbenhnhan, string maluotkham, DateTime? ngayhieuluc, DateTime? ngayhethieuluc, short? iddoituongkcb, string madoituongkcb, byte? idloaidoituongkcb, string mathebhyt, decimal? ptrambhyt, decimal? ptrambhytgoc, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? trangthainoitru, byte? dungtuyen, string CMT, long? idravien, short? idbuong, short? idgiuong, short? idkhoanoitru, byte? giaybhyt, string madtuongsinhsong, string diachibhyt, byte? trangthaicapcuu, string nguoisua, DateTime? ngaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_LichsuDoituongKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_lichsu_doituong_Kcb", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_hieuluc", ngayhieuluc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_hethieuluc", ngayhethieuluc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngaybatdau_bhyt", ngaybatdaubhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngayketthuc_bhyt", ngayketthucbhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap_bhyt", noicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_noicap_bhyt", manoicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_bhyt", madoituongbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyenloi", maquyenloi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_dongtruso_kcbbd", noidongtrusokcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_kcbbd", makcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_noitru", trangthainoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_ravien", idravien, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong", idbuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_capcuu", trangthaicapcuu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D8D RID: 15757 RVA: 0x000F5B40 File Offset: 0x000F3D40
		public static StoredProcedure SpKcbCapnhatLuotkham(string maluotkham, long? idbenhnhan, DateTime? ngaytiepdon, string nguoitiepdon, int? tuoi, byte? loaituoi, short? iddoituongkcb, string madoituonggia, string madoituongkcb, byte? idloaidoituongkcb, decimal? ptrambhytgoc, decimal? ptrambhyt, string mathebhyt, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? dungtuyen, string CMT, decimal? luongcoban, int? trangthaicapcuu, string trieuchung, short? solankham, string makhoathuchien, string diachi, string diachibhyt, short? idbenhvienden, byte? tthaichuyenden, string chandoanchuyenden, string noigioithieu, string email, string nhombenhnhan, byte? giaybhyt, DateTime? ngaydu5nam, string madtuongsinhsong, string ipmaysua, string tenmaysua, long? idlichsudoituongKcb, string kieukham, string motathem, DateTime? ngaysua, string nguoisua, string sobenhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@tuoi", tuoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_tuoi", loaituoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaybatdau_bhyt", ngaybatdaubhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngayketthuc_bhyt", ngayketthucbhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap_bhyt", noicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_noicap_bhyt", manoicapbhyt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_bhyt", madoituongbhyt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_quyenloi", maquyenloi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_dongtruso_kcbbd", noidongtrusokcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_kcbbd", makcbbd, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luong_coban", luongcoban, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@trangthai_capcuu", trangthaicapcuu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trieu_chung", trieuchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solan_kham", solankham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dia_chi", diachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhvien_den", idbenhvienden, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tthai_chuyenden", tthaichuyenden, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@chandoan_chuyenden", chandoanchuyenden, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhom_benhnhan", nhombenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngaydu5nam", ngaydu5nam, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@kieu_kham", kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_benh_an", sobenhan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D8E RID: 15758 RVA: 0x000F6290 File Offset: 0x000F4490
		public static StoredProcedure SpKcbCapnhatLuotkhamMaluotkham(string maluotkhamMoi, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Luotkham_Maluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkhamMoi", maluotkhamMoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x000F6330 File Offset: 0x000F4530
		public static StoredProcedure SpKcbCapnhatMabenhChoLuotkham(long? idbenhnhan, string maluotkham, string mabenhchinh, string mabenhphu, string chandoan, DateTime? ngaysua, string nguoisua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Mabenh_ChoLuotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_phu", mabenhphu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chan_doan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x000F6470 File Offset: 0x000F4670
		public static StoredProcedure SpKcbCapnhatMaluotkhamLichsudoituongKcb(string maluotkhamMoi, long? idlichsudoituongKcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Maluotkham_Lichsudoituong_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkhamMoi", maluotkhamMoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x000F64EC File Offset: 0x000F46EC
		public static StoredProcedure SpKcbDeleteLuotkham(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Delete_Luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x000F6568 File Offset: 0x000F4768
		public static StoredProcedure SpKcbDeleteRegExam(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Delete_RegExam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x000F65BC File Offset: 0x000F47BC
		public static StoredProcedure SpKcbHuythanhtoan(long? idthanhtoan, byte? lockX, DateTime? ngaytao, string nguoitao, long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_huythanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@lock", lockX, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D94 RID: 15764 RVA: 0x000F66D4 File Offset: 0x000F48D4
		public static StoredProcedure SpKcbKiemtraDangkySoKCB(long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_DangkySoKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D95 RID: 15765 RVA: 0x000F6750 File Offset: 0x000F4950
		public static StoredProcedure SpKcbKiemtraThanhtoanChitietDonthuoc(string idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_Thanhtoan_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D96 RID: 15766 RVA: 0x000F67A4 File Offset: 0x000F49A4
		public static StoredProcedure SpKcbKiemtraTrungMaLuotkham(long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_TrungMaLuotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D97 RID: 15767 RVA: 0x000F6820 File Offset: 0x000F4A20
		public static StoredProcedure SpKcbLaydoituongChitietDonthuoc(long? idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D98 RID: 15768 RVA: 0x000F6874 File Offset: 0x000F4A74
		public static StoredProcedure SpKcbLaydoituongDangkyKCB(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_DangkyKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D99 RID: 15769 RVA: 0x000F68C8 File Offset: 0x000F4AC8
		public static StoredProcedure SpKcbLaydoituongDichvuChitiet(int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_DichvuChitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003D9A RID: 15770 RVA: 0x000F691C File Offset: 0x000F4B1C
		public static StoredProcedure SpKcbLayDsachPhikemtheoTheoIdKham(long? idbenhnhan, string maluotkham, long? Idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_LayDsachPhikemtheo_theoIdKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_kham", Idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D9B RID: 15771 RVA: 0x000F69BC File Offset: 0x000F4BBC
		public static StoredProcedure SpKcbLaydulieuChandoanKetluanTheoluotkham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydulieu_ChandoanKetluan_Theoluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D9C RID: 15772 RVA: 0x000F6A38 File Offset: 0x000F4C38
		public static StoredProcedure SpKcbLaydulieuChitietDonthuoc(long? idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydulieu_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003D9D RID: 15773 RVA: 0x000F6A8C File Offset: 0x000F4C8C
		public static StoredProcedure SpKcbLuotkhamTrangthaithanhtoan(long? idbenhnhan, string maluotkham, int? trangthanoitru, int? noitrungoaitru, DateTime? ngaythanhtoan, string madoituongkcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_luotkham_trangthaithanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthanoitru", trangthanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitrungoaitru", noitrungoaitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngaythanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003D9E RID: 15774 RVA: 0x000F6BA4 File Offset: 0x000F4DA4
		public static StoredProcedure SpKcbPhieudctInsert(string maphieudct, string maluotkham, long? idbenhnhan, decimal? tongtien, decimal? bhytchitra, decimal? bnhanchitra, string nguoitao, DateTime? ngaytao, DateTime? ngaysua, string nguoisua, byte? loaithanhtoan, string makhoathuchien, string tenloaithanhtoan, long? idlichsudoituongKcb, string mathebhyt, string ipmaytao, string ipmaysua, string tenmaytao, string tenmaysua, byte? trangthaixml)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_phieudct_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_phieu_dct", maphieudct, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@tong_tien", tongtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_thanhtoan", loaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_loaithanhtoan", tenloaithanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_xml", trangthaixml, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003D9F RID: 15775 RVA: 0x000F6EDC File Offset: 0x000F50DC
		public static StoredProcedure SpKcbPhieudctUpdate(string maluotkham, long? idbenhnhan, decimal? tongtien, decimal? bhytchitra, decimal? bnhanchitra, DateTime? ngaysua, string nguoisua, byte? loaithanhtoan, string ipmaysua, string tenmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_phieudct_update", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@tong_tien", tongtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_thanhtoan", loaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA0 RID: 15776 RVA: 0x000F708C File Offset: 0x000F528C
		public static StoredProcedure SpKcbThanhtoanChitietInsert(long? idchitiet, long? idthanhtoan, string madoituonggia, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? soluong, decimal? dongia, decimal? tylett, decimal? bnhanchitra, decimal? bhytchitra, decimal? phuthu, byte? tutuc, int? idphieu, int? idphieuchitiet, int? iddichvu, int? idchitietdichvu, string tenchitietdichvu, string tenbhyt, string donvitinh, int? sttin, int? idkhoakcb, short? idphongkham, short? idbacsichidinh, byte? idloaithanhtoan, string tenloaithanhtoan, string madoituongkcb, string kieuchietkhau, decimal? tilechietkhau, decimal? tienchietkhau, byte? trangthaihuy, byte? trangthaibhyt, byte? trangthaichuyen, byte? tinhchiphi, byte? noitru, int? idgoi, byte? tronggoi, long? idkham, byte? nguongoc, long? idthanhtoanhuy, long? idlichsudoituongKcb, string mathebhyt, DateTime? ngaytao, string nguoitao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_thanhtoan_chitiet_Insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chitiet", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tyle_tt", tylett, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phieu_chitiet", idphieuchitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ten_chitietdichvu", tenchitietdichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_bhyt", tenbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@donvi_tinh", donvitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@stt_in", sttin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_bacsi_chidinh", idbacsichidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaithanhtoan", idloaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ten_loaithanhtoan", tenloaithanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(0), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_bhyt", trangthaibhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_chuyen", trangthaichuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tinh_chiphi", tinhchiphi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@nguon_goc", nguongoc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_thanhtoanhuy", idthanhtoanhuy, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA1 RID: 15777 RVA: 0x000F7720 File Offset: 0x000F5920
		public static StoredProcedure SpKcbThanhtoanInsert(long? idthanhtoan, string maluotkham, long? idbenhnhan, string madoituongkcb, short? iddoituongkcb, short? idloaidoituongkcb, DateTime? ngaythanhtoan, int? idnhanvienthanhtoan, string mathanhtoan, byte? kieuthanhtoan, int? trangthaiin, DateTime? ngayin, string nguoiin, DateTime? ngaytonghop, string nguoitonghop, string makhoathuchien, DateTime? ngaychot, byte? trangthaichot, decimal? tongtien, decimal? bhytchitra, decimal? bnhanchitra, short? ptrambhyt, decimal? tilechietkhau, string kieuchietkhau, decimal? tongtienchietkhau, decimal? tongtienchietkhauhoadon, decimal? tongtienchietkhauchitiet, string malydochietkhau, string nguoitao, DateTime? ngaytao, DateTime? nguoisua, string ngaysua, int? idcapphat, string mauhoadon, string kihieu, string maquyen, string serie, byte? trangthaiseri, long? idhdonlog, byte? noitru, string mapttt, string ipmaytao, string ipmaysua, string tenmaytao, string tenmaysua, DateTime? ngayravien, decimal? phuthu, decimal? tutuc, string malydohuy)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_thanhtoan_Insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_thanhtoan", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_nhanvien_thanhtoan", idnhanvienthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_thanhtoan", mathanhtoan, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@kieu_thanhtoan", kieuthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_in", trangthaiin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_in", ngayin, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_in", nguoiin, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tonghop", ngaytonghop, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tonghop", nguoitonghop, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_chot", trangthaichot, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tong_tien", tongtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tongtien_chietkhau", tongtienchietkhau, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tongtien_chietkhau_hoadon", tongtienchietkhauhoadon, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tongtien_chietkhau_chitiet", tongtienchietkhauchitiet, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ma_lydo_chietkhau", malydochietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mau_hoadon", mauhoadon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ki_hieu", kihieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyen", maquyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@serie", serie, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_seri", trangthaiseri, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_hdon_log", idhdonlog, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_pttt", mapttt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_ravien", ngayravien, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ma_lydo_huy", malydohuy, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA2 RID: 15778 RVA: 0x000F7EC4 File Offset: 0x000F60C4
		public static StoredProcedure SpKcbThanhtoanPhanbotheoPTTTInsert(long? idthanhtoan, string mapttt, long? idbenhnhan, string maluotkham, byte? noitru, decimal? tongtien, decimal? sotien, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcb_thanhtoan_phanbotheoPTTT_Insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_pttt", mapttt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tong_tien", tongtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@so_tien", sotien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA3 RID: 15779 RVA: 0x000F80A0 File Offset: 0x000F62A0
		public static StoredProcedure SpKcbThemmoiBenhnhan(long? idbenhnhan, string tenbenhnhan, DateTime? ngaysinh, short? namsinh, byte? idgioitinh, string gioitinh, string diachi, string diachibhyt, short? maquocgia, string matinhthanhpho, string maquanhuyen, string nghenghiep, string coquan, string CMT, string dantoc, string tongiao, string nguongoc, byte? kieubenhnhan, byte? macdinh, string email, string nguoilienhe, string diachilienhe, string dienthoailienhe, string dienthoai, string fax, string sotiemchungQG, string LastActionName, DateTime? ngaytiepdon, string nguoitiepdon, DateTime? ngaytao, string nguoitao, string ipmaytao, string tenmaytao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_benhnhan", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sinh", ngaysinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nam_sinh", namsinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@gioi_tinh", gioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dia_chi", diachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quocgia", maquocgia, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_tinh_thanhpho", matinhthanhpho, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_quanhuyen", maquanhuyen, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nghe_nghiep", nghenghiep, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@co_quan", coquan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dan_toc", dantoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ton_giao", tongiao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguon_goc", nguongoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieu_benhnhan", kieubenhnhan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mac_dinh", macdinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_lienhe", nguoilienhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_lienhe", diachilienhe, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dienthoai_lienhe", dienthoailienhe, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@dien_thoai", dienthoai, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@fax", fax, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_tiemchung_QG", sotiemchungQG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA4 RID: 15780 RVA: 0x000F85CC File Offset: 0x000F67CC
		public static StoredProcedure SpKcbThemmoiChandoanKetluan(long? idchandoan, long? idkham, long? idbenhnhan, string maluotkham, short? idbacsikham, DateTime? ngaychandoan, string nguoitao, DateTime? ngaytao, int? idkhoanoitru, long? idbuonggiuong, short? idbuong, short? idgiuong, long? idphieudieutri, byte? noitru, int? idphongkham, string tenphongkham, string mach, string nhietdo, string huyetap, string nhiptim, string nhiptho, string cannang, string chieucao, string nhommau, string ketluan, string lydosangloc, string ketquahbsag, string chedodinhduong, string huongdieutri, short? songaydieutri, string trieuchungbandau, string chandoan, string chandoankemtheo, string mabenhchinh, string mabenhphu, string motabenhchinh, string ipmaytao, string tenmaytao, string phanungsautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KPL9, byte? KPL10, byte? KPL11, byte? KL1, byte? KL2, byte? KL3, string ketluannguyennhan, string nhanxet, string chongchidinhkhac, short? songayhen, decimal? chisoibm, string thilucmp, string thilucmt, string nhanapmp, string nhanapmt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_ChandoanKetluan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chandoan", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_bacsikham", idbacsikham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngay_chandoan", ngaychandoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_buonggiuong", idbuonggiuong, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong", idbuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phieudieutri", idphieudieutri, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ten_phongkham", tenphongkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mach", mach, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhietdo", nhietdo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huyetap", huyetap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhiptim", nhiptim, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhiptho", nhiptho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cannang", cannang, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chieucao", chieucao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhommau", nhommau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketluan", ketluan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_sangloc", lydosangloc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketqua_hbsag", ketquahbsag, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chedo_dinhduong", chedodinhduong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@huong_dieutri", huongdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dieutri", songaydieutri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trieuchung_bandau", trieuchungbandau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_kemtheo", chandoankemtheo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_phu", mabenhphu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_benhchinh", motabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phanung_sautiemchung", phanungsautiemchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KPL1", KPL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL2", KPL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL3", KPL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL4", KPL4, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL5", KPL5, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL6", KPL6, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL7", KPL7, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL8", KPL8, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL9", KPL9, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL10", KPL10, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KPL11", KPL11, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL1", KL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL2", KL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL3", KL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ketluan_nguyennhan", ketluannguyennhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhan_xet", nhanxet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chongchidinh_khac", chongchidinhkhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_ngayhen", songayhen, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@chiso_ibm", chisoibm, DbType.Decimal, new int?(4), new int?(10));
			storedProcedure.Command.AddParameter("@thiluc_mp", thilucmp, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@thiluc_mt", thilucmt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nhanap_mp", nhanapmp, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@nhanap_mt", nhanapmt, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA5 RID: 15781 RVA: 0x000F8F40 File Offset: 0x000F7140
		public static StoredProcedure SpKcbThemmoiChidinh(long? idchidinh, long? idkham, long? idbuonggiuong, long? iddieutri, int? idkhoadieutri, string maluotkham, long? idbenhnhan, DateTime? ngaychidinh, short? idbacsichidinh, short? idphongchidinh, DateTime? ngaythanhtoan, byte? trangthaithanhtoan, byte? trangthai, string nguoitao, DateTime? ngaytao, byte? tinhtrangin, string barcode, byte? noitru, short? idkhoachidinh, string makhoachidinh, string machidinh, string mabenhpham, short? iddoituongkcb, byte? idloaidoituongkcb, string madoituongkcb, byte? kieuchidinh, long? idlichsudoituongKcb, string mathebhyt, string ipmaytao, string tenmaytao, string nguoigiaomau, string nguoinhanmau, string motathem, byte? dabangiaomau, int? luongmauhoaly, int? luongmauvisinh, int? luongmaugui, byte? luumau, string dieukienluumau, byte? thanhlymau, DateTime? ngaythanhly, string nguoithanhly, string LastActionName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_Chidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chidinh", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong_giuong", idbuonggiuong, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_dieutri", iddieutri, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoadieutri", idkhoadieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_chidinh", ngaychidinh, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_bacsi_chidinh", idbacsichidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phong_chidinh", idphongchidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tinhtrang_in", tinhtrangin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@barcode", barcode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoa_chidinh", idkhoachidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_khoa_chidinh", makhoachidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_benhpham", mabenhpham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieu_chidinh", kieuchidinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoigiao_mau", nguoigiaomau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoinhan_mau", nguoinhanmau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@da_bangiaomau", dabangiaomau, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@luongmau_hoaly", luongmauhoaly, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@luongmau_visinh", luongmauvisinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@luongmau_gui", luongmaugui, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@luu_mau", luumau, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@dieukien_luumau", dieukienluumau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thanhly_mau", thanhlymau, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhly", ngaythanhly, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_thanhly", nguoithanhly, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA6 RID: 15782 RVA: 0x000F95E8 File Offset: 0x000F77E8
		public static StoredProcedure SpKcbThemmoiChitietChidinh(long? idchitietchidinh, long? idkham, long? idchidinh, long? idchidinhchuyengoi, short? iddichvu, int? idchitietdichvu, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? giadanhmuc, string madoituonggia, decimal? dongia, decimal? tylett, decimal? phuthu, string nguoitao, byte? idloaichidinh, DateTime? ngaytao, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, byte? trangthaihuy, byte? tutuc, byte? loaichietkhau, short? iddoituongkcb, long? idbenhnhan, string maluotkham, decimal? soluong, byte? trangthai, byte? trangthaibhyt, byte? hienthibaocao, decimal? bhytchitra, decimal? bnhanchitra, long? idthanhtoan, short? idkhoathuchien, short? idphongthuchien, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, short? idbacsithuchien, string nguoithuchien, DateTime? ngaythuchien, string imgPath1, string imgPath2, string imgPath3, string imgPath4, byte? FTPImage, string ketqua, byte? chidinhgoidichvu, byte? nguonthanhtoan, string ipmaytao, string tenmaytao, string mahoamau, byte? mauuutien, DateTime? ngayhentrakq)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_ChitietChidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chitietchidinh", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chidinh_chuyengoi", idchidinhchuyengoi, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@gia_danhmuc", giadanhmuc, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@tyle_tt", tylett, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_loaichidinh", idloaichidinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@loai_chietkhau", loaichietkhau, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_bhyt", trangthaibhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@hienthi_baocao", hienthibaocao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoa_thuchien", idkhoathuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phong_thuchien", idphongthuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_bacsi_thuchien", idbacsithuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_thuchien", nguoithuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thuchien", ngaythuchien, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@imgPath1", imgPath1, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath2", imgPath2, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath3", imgPath3, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@imgPath4", imgPath4, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FTPImage", FTPImage, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ket_qua", ketqua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chidinh_goidichvu", chidinhgoidichvu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@mahoa_mau", DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mau_uutien", mauuutien, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngayhen_trakq", ngayhentrakq, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA7 RID: 15783 RVA: 0x000F9E28 File Offset: 0x000F8028
		public static StoredProcedure SpKcbThemmoiChitietDonthuoc(long? idchitietdonthuoc, long? iddonthuoc, long? iddonthuocchuyengoi, long? idbenhnhan, string maluotkham, long? idkham, int? idkho, int? idthuoc, DateTime? ngayhethan, decimal? soluong, decimal? sluongmua, decimal? sluonglinh, decimal? dongia, long? idthuockho, DateTime? ngaynhap, decimal? gianhap, decimal? giaban, decimal? giabhyt, string solo, decimal? vat, string manhacungcap, decimal? phuthu, decimal? phuthudungtuyen, decimal? phuthutraituyen, string motathem, int? soluonghuy, byte? trangthaihuy, string nguoihuy, DateTime? ngayhuy, byte? tutuc, byte? trangthai, byte? trangthaitonghop, DateTime? ngayxacnhan, byte? trangthaibhyt, short? sttin, string madoituonggia, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? bhytchitra, decimal? bnhanchitra, string madoituongkcb, int? idthanhtoan, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, string cachdung, string chidanthem, string donvitinh, string solandung, string soluongdung, byte? trangthaichuyen, DateTime? ngaytao, string nguoitao, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, string kieubiendong, byte? nguonthanhtoan, string ipmaytao, string tenmaytao, byte? dadung, string lydotiemchung, short? nguoitiem, string vitritiem, byte? muithu, DateTime? ngayhenmuiketiep, string phanungsautiem, string xutri, string ketluannguyennhan, string ketqua, DateTime? ngaysudung, string sodky, string soqdinhthau, DateTime? ngaykedon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_chitietdonthuoc", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc_chuyengoi", iddonthuocchuyengoi, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_hethan", ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@sluong_mua", sluongmua, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@sluong_linh", sluonglinh, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_nhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@gia_nhap", gianhap, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@gia_ban", giaban, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_dungtuyen", phuthudungtuyen, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_traituyen", phuthutraituyen, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@soluong_huy", soluonghuy, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_huy", nguoihuy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_huy", ngayhuy, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_tonghop", trangthaitonghop, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_xacnhan", ngayxacnhan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_bhyt", trangthaibhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@stt_in", sttin, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@cach_dung", cachdung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chidan_them", chidanthem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@donvi_tinh", donvitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solan_dung", solandung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@soluong_dung", soluongdung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_chuyen", trangthaichuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_biendong", kieubiendong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@da_dung", dadung, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@lydo_tiemchung", lydotiemchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiem", nguoitiem, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@vitri_tiem", vitritiem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mui_thu", muithu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngayhen_muiketiep", ngayhenmuiketiep, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@phanung_sautiem", phanungsautiem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@xutri", xutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ketluan_nguyennhan", ketluannguyennhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ket_qua", ketqua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sudung", ngaysudung, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_dky", sodky, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_qdinhthau", soqdinhthau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_kedon", ngaykedon, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DA8 RID: 15784 RVA: 0x000FA9B0 File Offset: 0x000F8BB0
		public static StoredProcedure SpKcbThemmoiDangkyKCB(long? idkham, long? idbenhnhan, string maluotkham, string madoituonggia, decimal? dongia, decimal? tylett, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? bhytchitra, decimal? bnhanchitra, DateTime? ngaydangky, DateTime? ngaytiepdon, decimal? phuthu, short? idphongkham, short? idbacsikham, byte? trangthaithanhtoan, long? idthanhtoan, DateTime? ngaythanhtoan, string nguoithanhtoan, byte? trangthaiin, byte? trangthai, byte? trangthaihuy, short? sttkham, short? iddichvukcb, string tendichvukcb, byte? noitru, string makhoathuchien, byte? tutuc, byte? khamngoaigio, string maphongstt, long? idcha, byte? laphidichvukemtheo, string madoituongkcb, short? iddoituongkcb, byte? idloaidoituongkcb, short? idkhoakcb, string nhombaocao, string nguoichuyen, DateTime? ngaychuyen, string lydochuyen, byte? trangthaichuyen, int? idkieukham, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, byte? nguonthanhtoan, string nguoitao, long? idlichsudoituongKcb, string mathebhyt, string ipmaytao, string tenmaytao, byte? dachidinhcls, byte? dakedonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_DangkyKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_kham", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@tyle_tt", tylett, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ngay_dangky", ngaydangky, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_bacsikham", idbacsikham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_thanhtoan", nguoithanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_in", trangthaiin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@stt_kham", sttkham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_dichvu_kcb", iddichvukcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ten_dichvu_kcb", tendichvukcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kham_ngoaigio", khamngoaigio, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_phong_stt", maphongstt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_cha", idcha, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@la_phidichvukemtheo", laphidichvukemtheo, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituongkcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaidoituongkcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nhom_baocao", nhombaocao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_chuyen", nguoichuyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_chuyen", ngaychuyen, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@lydo_chuyen", lydochuyen, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_chuyen", trangthaichuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_kieukham", idkieukham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dachidinh_cls", dachidinhcls, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@dake_donthuoc", dakedonthuoc, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DA9 RID: 15785 RVA: 0x000FB218 File Offset: 0x000F9418
		public static StoredProcedure SpKcbThemmoiDangkySokham(long? idsokcb, long? idbenhnhan, string maluotkham, string masokcb, decimal? dongia, decimal? bhytchitra, decimal? bnhanchitra, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? phuthu, byte? trangthaithanhtoan, long? idthanhtoan, DateTime? ngaythanhtoan, string nguoithanhtoan, byte? tutuc, string madoituongkcb, short? iddoituongkcb, byte? idloaidoituongkcb, short? idkhoakcb, short? idnhanvien, int? idgoi, byte? tronggoi, byte? nguonthanhtoan, byte? noitru, long? idlichsudoituongKcb, string mathebhyt, DateTime? ngaytao, string nguoitao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_DangkySokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_sokcb", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_sokcb", masokcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_thanhtoan", nguoithanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_doituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituongkcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_loaidoituongkcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAA RID: 15786 RVA: 0x000FB670 File Offset: 0x000F9870
		public static StoredProcedure SpKcbThemmoiDonthuoc(long? iddonthuoc, long? idphieudieutri, int? idkhoadieutri, long? iddonthuocthaythe, long? idkham, long? idbenhnhan, string maluotkham, DateTime? ngaykedon, short? idbacsichidinh, byte? trangthai, byte? tthaitonghop, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, int? idgoi, byte? tronggoi, string nguoitao, DateTime? ngaytao, string motathem, string tendonthuoc, string madoituongkcb, byte? noitru, byte? kieudonthuoc, short? idphongkham, long? idbuonggiuong, short? idbuongnoitru, short? idgiuongnoitru, string loidanbacsi, DateTime? ngaytaikham, string taikham, string makhoathuchien, DateTime? ngaycapphat, string kieuthuocvattu, DateTime? ngaychot, int? idchot, DateTime? ngayhuychot, string nguoihuychot, string lydohuychot, DateTime? ngayhuyxacnhan, string nguoihuyxacnhan, string lydohuyxacnhan, DateTime? ngayxacnhan, string nguoixacnhan, long? idlichsudoituongKcb, string mathebhyt, string ipmaytao, string tenmaytao, string LastActionName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_Donthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_donthuoc", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_phieudieutri", idphieudieutri, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoadieutri", idkhoadieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_donthuocthaythe", iddonthuocthaythe, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_kedon", ngaykedon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_bacsi_chidinh", idbacsichidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_tonghop", tthaitonghop, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_donthuoc", tendonthuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_donthuoc", kieudonthuoc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_buong_giuong", idbuonggiuong, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong_noitru", idbuongnoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_giuong_noitru", idgiuongnoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@loidan_bacsi", loidanbacsi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_taikham", ngaytaikham, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@tai_kham", taikham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_capphat", ngaycapphat, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_chot", idchot, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_huychot", ngayhuychot, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_huychot", nguoihuychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_huychot", lydohuychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_huyxacnhan", ngayhuyxacnhan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_huyxacnhan", nguoihuyxacnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_huyxacnhan", lydohuyxacnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_xacnhan", ngayxacnhan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_xacnhan", nguoixacnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAB RID: 15787 RVA: 0x000FBDD0 File Offset: 0x000F9FD0
		public static StoredProcedure SpKcbThemmoiLuotkham(string maluotkham, long? idbenhnhan, DateTime? ngaytiepdon, string nguoitiepdon, int? tuoi, byte? loaituoi, short? iddoituongkcb, string madoituonggia, string madoituongkcb, byte? idloaidoituongkcb, decimal? ptrambhytgoc, decimal? ptrambhyt, string mathebhyt, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? dungtuyen, string CMT, decimal? luongcoban, int? trangthaicapcuu, string trieuchung, byte? hienthibaocao, short? idkhoatiepnhan, short? solankham, int? sttkham, byte? noitru, string makhoathuchien, string diachi, string diachibhyt, short? idbenhvienden, byte? tthaichuyenden, string chandoanchuyenden, byte? trangthaingoaitru, byte? trangthainoitru, byte? Locked, byte? tthaithopnoitru, byte? tthaithanhtoannoitru, string noigioithieu, string email, string nhombenhnhan, byte? giaybhyt, DateTime? ngaydu5nam, string madtuongsinhsong, string ipmaytao, string tenmaytao, long? idlichsudoituongKcb, byte? cachtao, string kieukham, string motathem, DateTime? ngaytao, string nguoitao, string LastActionName, string sobenhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_Luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_tiepdon", ngaytiepdon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tiepdon", nguoitiepdon, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@tuoi", tuoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_tuoi", loaituoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngaybatdau_bhyt", ngaybatdaubhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngayketthuc_bhyt", ngayketthucbhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap_bhyt", noicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_noicap_bhyt", manoicapbhyt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_bhyt", madoituongbhyt, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ma_quyenloi", maquyenloi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_dongtruso_kcbbd", noidongtrusokcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_kcbbd", makcbbd, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@luong_coban", luongcoban, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@trangthai_capcuu", trangthaicapcuu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trieu_chung", trieuchung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@hienthi_baocao", hienthibaocao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoatiepnhan", idkhoatiepnhan, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@solan_kham", solankham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@stt_kham", sttkham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ma_khoa_thuchien", makhoathuchien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dia_chi", diachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhvien_den", idbenhvienden, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tthai_chuyenden", tthaichuyenden, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@chandoan_chuyenden", chandoanchuyenden, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_ngoaitru", trangthaingoaitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_noitru", trangthainoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Locked", Locked, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_thop_noitru", tthaithopnoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_thanhtoannoitru", tthaithanhtoannoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhom_benhnhan", nhombenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngaydu5nam", ngaydu5nam, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@cach_tao", cachtao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_kham", kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_benh_an", sobenhan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAC RID: 15788 RVA: 0x000FC6BC File Offset: 0x000FA8BC
		public static StoredProcedure SpKcbThemmoiNoitruPhanbuonggiuong(long? id, long? idbenhnhan, int? idkhoachuyen, short? trangthaichuyen, short? idkhoanoitru, string maluotkham, short? idbuong, short? idgiuong, byte? kieugiuong, byte? trangthai, DateTime? ngayvaokhoa, DateTime? ngayketthuc, short? idbacsichidinh, byte? nguonthanhtoan, string nguoitao, DateTime? ngaytao, int? trangthaihuy, DateTime? ngaythanhtoan, int? trangthaithanhtoan, int? duyetbhyt, int? noitru, decimal? soluong, int? idgia, decimal? dongia, int? tutuc, int? idthanhtoan, int? idkhoaravien, int? trangthairavien, decimal? bhytchitra, decimal? bnhanchitra, int? idgoi, int? tronggoi, int? idnhanvienphangiuong, DateTime? ngayphangiuong, string nguoiphangiuong, decimal? phuthu, int? trangthaixacnhan, string tenhienthi, decimal? giagoc, int? idkham, int? IDBENHLY, int? IDLOAIBG, string KIEUTHUE, decimal? PHUTHUNGOAIGOI, int? idchuyen, int? STT, byte? cachtinhsoluong, byte? cachtinhgia, int? soluonggio, byte? trangthaichotkhoa, byte? khoatonghopchot, long? idlichsudoituongKcb, string mathebhyt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_Noitru_phanbuonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_khoachuyen", idkhoachuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_chuyen", trangthaichuyen, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_buong", idbuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@kieu_giuong", kieugiuong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_vaokhoa", ngayvaokhoa, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_ketthuc", ngayketthuc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_bacsi_chidinh", idbacsichidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguon_thanhtoan", nguonthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_huy", trangthaihuy, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai_thanhtoan", trangthaithanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@duyet_bhyt", duyetbhyt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_gia", idgia, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tu_tuc", tutuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_khoa_ravien", idkhoaravien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_ravien", trangthairavien, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_goi", idgoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trong_goi", tronggoi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_nhanvien_phangiuong", idnhanvienphangiuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_phangiuong", ngayphangiuong, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_phangiuong", nguoiphangiuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@trangthai_xacnhan", trangthaixacnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ten_hienthi", tenhienthi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@gia_goc", giagoc, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_BENH_LY", IDBENHLY, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_LOAI_BG", IDLOAIBG, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUE", KIEUTHUE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PHU_THU_NGOAIGOI", PHUTHUNGOAIGOI, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_chuyen", idchuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@STT", STT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@cachtinh_soluong", cachtinhsoluong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@cachtinh_gia", cachtinhgia, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@soluong_gio", soluonggio, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai_chotkhoa", trangthaichotkhoa, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@khoatonghop_chot", khoatonghopchot, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAD RID: 15789 RVA: 0x000FCEEC File Offset: 0x000FB0EC
		public static StoredProcedure SpKcbXoaDangkySokham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Xoa_DangkySokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAE RID: 15790 RVA: 0x000FCF68 File Offset: 0x000FB168
		public static StoredProcedure SpKcbPhieuThuInsert(string maphieuthu, long? idthanhtoan, long? idbenhnhan, string maluotkham, DateTime? ngaythuchien, string nguoinop, string lydonop, decimal? sotien, decimal? sotiengoc, string malydochietkhau, decimal? tienchietkhauchitiet, decimal? tienchietkhau, decimal? tienchietkhauhoadon, short? soluongchungtugoc, string taikhoanno, string taikhoanco, byte? loaiphieuthu, short? idnhanvien, short? idkhoathuchien, byte? noitru, string noidung, string nguoitao, DateTime? ngaytao, string nguoisua, DateTime? ngaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_kcbPhieuThu_Insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_phieuthu", maphieuthu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thuchien", ngaythuchien, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_nop", nguoinop, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_nop", lydonop, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_tien", sotien, DbType.Currency, new int?(4), new int?(19));
			storedProcedure.Command.AddParameter("@sotien_goc", sotiengoc, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@ma_lydo_chietkhau", malydochietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tien_chietkhauchitiet", tienchietkhauchitiet, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhauhoadon", tienchietkhauhoadon, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@soluong_chungtugoc", soluongchungtugoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@taikhoan_no", taikhoanno, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@taikhoan_co", taikhoanco, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loai_phieuthu", loaiphieuthu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_khoa_thuchien", idkhoathuchien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@noi_tru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noi_dung", noidung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DAF RID: 15791 RVA: 0x000FD360 File Offset: 0x000FB560
		public static StoredProcedure SpKCBThemmoiLichsuDoituongKCB(long? idlichsudoituongKcb, long? idbenhnhan, string maluotkham, DateTime? ngayhieuluc, DateTime? ngayhethieuluc, short? iddoituongkcb, string madoituongkcb, byte? idloaidoituongkcb, string mathebhyt, decimal? ptrambhyt, decimal? ptrambhytgoc, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? trangthainoitru, byte? dungtuyen, string CMT, long? idravien, short? idbuong, short? idgiuong, short? idkhoanoitru, byte? giaybhyt, string madtuongsinhsong, string diachibhyt, byte? trangthaicapcuu, string nguoitao, DateTime? ngaytao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCBThemmoiLichsuDoituongKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_lichsu_doituong_Kcb", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_hieuluc", ngayhieuluc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_hethieuluc", ngayhethieuluc, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ptram_bhyt_goc", ptrambhytgoc, DbType.Decimal, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ngaybatdau_bhyt", ngaybatdaubhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngayketthuc_bhyt", ngayketthucbhyt, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@noicap_bhyt", noicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_noicap_bhyt", manoicapbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_bhyt", madoituongbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_quyenloi", maquyenloi, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noi_dongtruso_kcbbd", noidongtrusokcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_kcbbd", makcbbd, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_noitru", trangthainoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@dung_tuyen", dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_ravien", idravien, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_buong", idbuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@diachi_bhyt", diachibhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_capcuu", trangthaicapcuu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB0 RID: 15792 RVA: 0x000FD868 File Offset: 0x000FBA68
		public static StoredProcedure SpKnDeleteDangKy(string maluotkham, long? idkhachhang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KN_Delete_DangKy", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_khachhang", idkhachhang, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003DB1 RID: 15793 RVA: 0x000FD8E4 File Offset: 0x000FBAE4
		public static StoredProcedure SpLayThongTinChiDinhTheoSoLo(string SoLo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_LayThongTinChiDinhTheoSoLo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@SoLo", SoLo, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB2 RID: 15794 RVA: 0x000FD938 File Offset: 0x000FBB38
		public static StoredProcedure SpLaythongtinkhamTheosolo(string SoLo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_Laythongtinkham_theosolo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@SoLo", SoLo, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB3 RID: 15795 RVA: 0x000FD98C File Offset: 0x000FBB8C
		public static StoredProcedure SpMaukiemnghiemCapnhattrangthai(string idchitiet, byte? trangthaicu, byte? trangthaimoi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_maukiemnghiem_capnhattrangthai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitiet", idchitiet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai_cu", trangthaicu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_moi", trangthaimoi, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DB4 RID: 15796 RVA: 0x000FDA28 File Offset: 0x000FBC28
		public static StoredProcedure SpMaukiemnghiemLayChitietDangkyKiemnghiem(string FromDate, string ToDate, string PatientName, int? PatientID, string PatientCode, int? idDichvu, int? idDichvuChitiet, byte? trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_maukiemnghiem_LayChitietDangky_Kiemnghiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_Name", PatientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idDichvu", idDichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idDichvuChitiet", idDichvuChitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DB5 RID: 15797 RVA: 0x000FDB88 File Offset: 0x000FBD88
		public static StoredProcedure SpMaukiemnghiemLaydanhsachdvukiemnghiem(int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_maukiemnghiem_Laydanhsachdvukiemnghiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DB6 RID: 15798 RVA: 0x000FDBDC File Offset: 0x000FBDDC
		public static StoredProcedure SpMaukiemnghiemTimkiemchitieu(string mahoamau)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_maukiemnghiem_timkiemchitieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@mahoamau", mahoamau, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB7 RID: 15799 RVA: 0x000FDC30 File Offset: 0x000FBE30
		public static StoredProcedure SpTBiendongThuocInsert(long? idbiendong, string maphieu, short? idkho, int? idthuoc, DateTime? ngayhethan, decimal? soluong, decimal? sluongchia, decimal? dongia, decimal? thanhtien, decimal? phuthu, int? idphieuchitiet, int? idphieu, int? vat, string sohoadon, string manhacungcap, byte? maloaiphieu, string tenloaiphieu, DateTime? ngayhoadon, DateTime? ngaybiendong, short? idnhanvien, string nguoitao, DateTime? ngaytao, short? idkhoalinh, decimal? giaban, decimal? gianhap, string solo, long? idthuockho, long? idchuyen, string kieuthuocvattu, string motathem, string sochungtukemtheo, byte? noitru, byte? quaythuoc, decimal? giabhyt, decimal? giabhytcu, decimal? giaphuthudungtuyen, decimal? giaphuthutraituyen, byte? dutru, DateTime? ngaynhap, string kieubiendong, byte? thuocvay, long? idbenhnhan, short? iddoituongkcb, string maluotkham, string sodky, string soqdinhthau)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_t_biendong_thuoc_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_biendong", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_phieu", maphieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_hethan", ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@sluong_chia", sluongchia, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@thanh_tien", thanhtien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_phieu_chitiet", idphieuchitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_hoadon", sohoadon, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_loaiphieu", maloaiphieu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ten_loaiphieu", tenloaiphieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_hoadon", ngayhoadon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_biendong", ngaybiendong, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_khoa_linh", idkhoalinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@gia_ban", giaban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_nhap", gianhap, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_chuyen", idchuyen, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_chungtu_kemtheo", sochungtukemtheo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@quay_thuoc", quaythuoc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_bhyt_cu", giabhytcu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_phuthu_dungtuyen", giaphuthudungtuyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_phuthu_traituyen", giaphuthutraituyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@du_tru", dutru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngay_nhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@kieu_biendong", kieubiendong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@thuoc_vay", thuocvay, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_dky", sodky, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_qdinhthau", soqdinhthau, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB8 RID: 15800 RVA: 0x000FE350 File Offset: 0x000FC550
		public static StoredProcedure SpTPhieuXuatthuocBenhnhanChitietInsert(long? idphieuchitiet, long? idphieu, short? idkho, int? idthuoc, decimal? soluong, decimal? dongia, decimal? gianhap, decimal? giaban, decimal? giabhyt, decimal? phuthudungtuyen, decimal? phuthutraituyen, string solo, int? vat, DateTime? ngayhethan, long? idchitietdonthuoc, long? iddonthuoc, string chidan, long? idthuockho, string manhacungcap, DateTime? ngaynhap, string sodky, string soqdinhthau)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_t_phieu_xuatthuoc_benhnhan_chitiet_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_phieu_chitiet", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_nhap", gianhap, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_ban", giaban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_dungtuyen", phuthudungtuyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_traituyen", phuthutraituyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_hethan", ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@chi_dan", chidan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_nhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@so_dky", sodky, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_qdinhthau", soqdinhthau, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DB9 RID: 15801 RVA: 0x000FE6D0 File Offset: 0x000FC8D0
		public static StoredProcedure SpTPhieuXuatthuocBenhnhanInsert(long? idphieu, long? iddonthuoc, long? idbenhnhan, string maluotkham, string maphieu, DateTime? ngayxacnhan, DateTime? ngaychot, long? idchot, DateTime? ngayhuychot, string nguoihuychot, string lydohuychot, DateTime? ngaykedon, string tenbenhnhan, string tenkhongdau, string gioitinh, string chandoan, string mabenhchinh, string diachi, int? namsinh, string mathebhyt, short? iddoituongkcb, string madoituongkcb, int? idcapphat, short? idnhanvien, short? idkhoachidinh, short? idphongchidinh, short? idbacsikedon, short? idkho, byte? noitru, string nguoiphatthuoc, string nguoitao, DateTime? ngaytao, byte? loaiphieu, string tenloaiphieu, byte? quaythuoc, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_t_phieu_xuatthuoc_benhnhan_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_phieu", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_phieu", maphieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_xacnhan", ngayxacnhan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@id_chot", idchot, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_huychot", ngayhuychot, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_huychot", nguoihuychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lydo_huychot", lydohuychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_kedon", ngaykedon, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_khongdau", tenkhongdau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@gioi_tinh", gioitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chan_doan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@dia_chi", diachi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nam_sinh", namsinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@mathe_bhyt", mathebhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_doituong_kcb", iddoituongkcb, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_nhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_khoa_chidinh", idkhoachidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_phong_chidinh", idphongchidinh, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_bacsi_kedon", idbacsikedon, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@nguoi_phatthuoc", nguoiphatthuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@loai_phieu", loaiphieu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ten_loaiphieu", tenloaiphieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@quay_thuoc", quaythuoc, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DBA RID: 15802 RVA: 0x000FEC78 File Offset: 0x000FCE78
		public static StoredProcedure SpTXuatthuocTheodonInsert(int? idphieuxuat, int? idthuoc, decimal? soluong, decimal? dongia, decimal? phuthu, decimal? bnhanchitra, decimal? bhytchitra, int? ptrambhyt, string chidan, string cachdung, string chidanthem, string solandung, string soluongdung, DateTime? ngaytao, string nguoitao, int? idchitietdonthuoc, int? iddonthuoc, DateTime? ngaythuchien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_t_xuatthuoc_theodon_insert", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_phieu_xuat", idphieuxuat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phu_thu", phuthu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bnhan_chitra", bnhanchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@bhyt_chitra", bhytchitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@ptram_bhyt", ptrambhyt, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chi_dan", chidan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@cach_dung", cachdung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chidan_them", chidanthem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solan_dung", solandung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@soluong_dung", soluongdung, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngaythuchien", ngaythuchien, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DBB RID: 15803 RVA: 0x000FEF64 File Offset: 0x000FD164
		public static StoredProcedure SpUpdateNgaythanhtoan(long? idthanhtoan, DateTime? ngaythanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_update_ngaythanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DBC RID: 15804 RVA: 0x000FEFE4 File Offset: 0x000FD1E4
		public static StoredProcedure SpUpdateTrangthaithanhtoan(byte? idloaithanhtoan, long? idthanhtoan, DateTime? ngaythanhtoan, byte? kieuthanhtoan, string kieuchietkhau, decimal? tilechietkhau, decimal? tienchietkhau, int? idphieu, int? idphieuchitiet, DateTime? ngaytao, string nguoitao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_update_trangthaithanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_loaithanhtoan", idloaithanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@kieu_thanhtoan", kieuthanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_chietkhau", kieuchietkhau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tile_chietkhau", tilechietkhau, DbType.Decimal, new int?(0), new int?(18));
			storedProcedure.Command.AddParameter("@tien_chietkhau", tienchietkhau, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phieu_chitiet", idphieuchitiet, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DBD RID: 15805 RVA: 0x000FF1BC File Offset: 0x000FD3BC
		public static StoredProcedure SpXmlThongTuBHYT917(string malankham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_XML_ThongTuBHYT_917", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003DBE RID: 15806 RVA: 0x000FF238 File Offset: 0x000FD438
		public static StoredProcedure SpXmlThongTuBHYT917GetData(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_XML_ThongTuBHYT_917_GetData", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DBF RID: 15807 RVA: 0x000FF28C File Offset: 0x000FD48C
		public static StoredProcedure SpXmlThongTuBHYT917Reset(string malk)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_XML_ThongTuBHYT_917_Reset", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lk", malk, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x000FF2E0 File Offset: 0x000FD4E0
		public static StoredProcedure SpXmlThongTuBHYT917Search()
		{
			return new StoredProcedure("sp_XML_ThongTuBHYT_917_Search", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003DC1 RID: 15809 RVA: 0x000FF310 File Offset: 0x000FD510
		public static StoredProcedure SpGetHoaDonCapPhat(string UserName, string MaCoSo, string MABENHVIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spGetHoaDonCapPhat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Ma_CoSo", MaCoSo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_BENHVIEN", MABENHVIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC2 RID: 15810 RVA: 0x000FF3B0 File Offset: 0x000FD5B0
		public static StoredProcedure SpGetTLogInfomation(DateTime? FromDate, DateTime? ToDate, int? LogAction, string LogUser)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spGetTLogInfomation", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@LogAction", LogAction, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@LogUser", LogUser, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC3 RID: 15811 RVA: 0x000FF480 File Offset: 0x000FD680
		public static StoredProcedure Sprecompileall()
		{
			return new StoredProcedure("sprecompileall", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003DC4 RID: 15812 RVA: 0x000FF4B0 File Offset: 0x000FD6B0
		public static StoredProcedure SpThuocUpdateByIdThuockho(long? idthuockho, DateTime? ngayhethan, DateTime? ngaynhap, decimal? gianhap, decimal? giadv, decimal? giabhyt, string solo, decimal? phuthudt, decimal? phuthutt, string sodangky, string ttthau)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spThuoc_UpdateByIdThuockho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngayhethan", ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ngaynhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@gianhap", gianhap, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@giadv", giadv, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@giabhyt", giabhyt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@solo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phuthu_dt", phuthudt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_tt", phuthutt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@sodangky", sodangky, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tt_thau", ttthau, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC5 RID: 15813 RVA: 0x000FF68C File Offset: 0x000FD88C
		public static StoredProcedure SpUpdateLaiTienThanhToan(decimal? TongTien, decimal? BnhanChitra, decimal? BhytChitra, decimal? PhuThu, decimal? TuTuc, string MaDoituongKcb, int? IdDoituongKcb, decimal? PtramBhyt, long? IdHdonLog, long? IdThanhtoan, decimal? SoTien, decimal? SotienGoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spUpdateLaiTienThanhToan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@TongTien", TongTien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@BnhanChitra", BnhanChitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@BhytChitra", BhytChitra, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@PhuThu", PhuThu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@TuTuc", TuTuc, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@MaDoituongKcb", MaDoituongKcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdDoituongKcb", IdDoituongKcb, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@PtramBhyt", PtramBhyt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@IdHdonLog", IdHdonLog, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@SoTien", SoTien, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@SotienGoc", SotienGoc, DbType.Decimal, new int?(3), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003DC6 RID: 15814 RVA: 0x000FF884 File Offset: 0x000FDA84
		public static StoredProcedure SpUpdateMaBenhAn(string maluotkham, string sobenhanmoi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spUpdateMaBenhAn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@sobenhanmoi", sobenhanmoi, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC7 RID: 15815 RVA: 0x000FF900 File Offset: 0x000FDB00
		public static StoredProcedure SpUpdateMaBenhNhan(string idbenhnhannew, string idbenhnhanold)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spUpdateMaBenhNhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan_new", idbenhnhannew, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan_old", idbenhnhanold, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC8 RID: 15816 RVA: 0x000FF97C File Offset: 0x000FDB7C
		public static StoredProcedure SpUpdateMaLuotKham(string maluotkhamnew, string maluotkhamold)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spUpdateMaLuotKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham_new", maluotkhamnew, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maluotkham_old", maluotkhamold, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DC9 RID: 15817 RVA: 0x000FF9F8 File Offset: 0x000FDBF8
		public static StoredProcedure SysGetReport(string reportfilename)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sys_GetReport", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@reportfilename", reportfilename, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DCA RID: 15818 RVA: 0x000FFA4C File Offset: 0x000FDC4C
		public static StoredProcedure SysGetReportByReportCode(string reportCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sys_GetReportByReportCode", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@reportCode", reportCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DCB RID: 15819 RVA: 0x000FFAA0 File Offset: 0x000FDCA0
		public static StoredProcedure SysGetroles(string UID, int? IsAdmin, string MaDonvi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sys_Getroles", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UID", UID, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaDonvi", MaDonvi, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DCC RID: 15820 RVA: 0x000FFB40 File Offset: 0x000FDD40
		public static StoredProcedure SysGetversions()
		{
			return new StoredProcedure("Sys_Getversions", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003DCD RID: 15821 RVA: 0x000FFB70 File Offset: 0x000FDD70
		public static StoredProcedure TaoBenhAn(DateTime? Year)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoBenhAn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Year", Year, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DCE RID: 15822 RVA: 0x000FFBC8 File Offset: 0x000FDDC8
		public static StoredProcedure TaoMadongchitra(DateTime? PrintDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMadongchitra", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PrintDate", PrintDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DCF RID: 15823 RVA: 0x000FFC20 File Offset: 0x000FDE20
		public static StoredProcedure TaoMaPhieuthu(DateTime? DatetimeX, int? LoaiPhieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMaPhieuthu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DD0 RID: 15824 RVA: 0x000FFCA0 File Offset: 0x000FDEA0
		public static StoredProcedure TaoMaphieuTraKhoLeVeKhoChan()
		{
			return new StoredProcedure("TaoMaphieuTraKhoLeVeKhoChan", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003DD1 RID: 15825 RVA: 0x000FFCD0 File Offset: 0x000FDED0
		public static StoredProcedure TaoMaphieuXuatthuocBN()
		{
			return new StoredProcedure("TaoMaphieuXuatthuocBN", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003DD2 RID: 15826 RVA: 0x000FFD00 File Offset: 0x000FDF00
		public static StoredProcedure TaoMathanhtoan(DateTime? PaymentDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PaymentDate", PaymentDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DD3 RID: 15827 RVA: 0x000FFD58 File Offset: 0x000FDF58
		public static StoredProcedure TaoTenDonthuoc(string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoTenDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DD4 RID: 15828 RVA: 0x000FFDD0 File Offset: 0x000FDFD0
		public static StoredProcedure ThamkhamInmauphieuChuyenkhoa(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thamkham_inmauphieu_chuyenkhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003DD5 RID: 15829 RVA: 0x000FFE4C File Offset: 0x000FE04C
		public static StoredProcedure ThanhtoanDanhsachInphoiBhyt(DateTime? FromDate, DateTime? ToDate, string maluotkham, int? trangthai, int? tinhtrang, string ghichu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thanhtoan_danhsach_inphoi_BHYT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tinhtrang", tinhtrang, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ghichu", ghichu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DD6 RID: 15830 RVA: 0x000FFF68 File Offset: 0x000FE168
		public static StoredProcedure ThanhtoanLaythongtinInphieuchi(decimal? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thanhtoan_Laythongtin_Inphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003DD7 RID: 15831 RVA: 0x000FFFBC File Offset: 0x000FE1BC
		public static StoredProcedure ThuocBaocaoBiendongthuocTrongkhole(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Biendongthuoc_Trongkhole", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DD8 RID: 15832 RVA: 0x001000D0 File Offset: 0x000FE2D0
		public static StoredProcedure ThuocBaocaoBiendongthuocTrongkhotong(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Biendongthuoc_Trongkhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DD9 RID: 15833 RVA: 0x001001E4 File Offset: 0x000FE3E4
		public static StoredProcedure ThuocBaocaoInTonKhoThuoc(int? IDKHO, int? IDTHUOC, int? IDLOAITHUOC, short? HETHAN, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_InTonKhoThuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_LOAITHUOC", IDLOAITHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@HET_HAN", HETHAN, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DDA RID: 15834 RVA: 0x001002D0 File Offset: 0x000FE4D0
		public static StoredProcedure ThuocBaocaoSoluongtonthuoctheokho(string IDKHOLIST, int? IDTHUOC, int? IDLOAITHUOC, short? HETHAN, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Soluongtonthuoctheokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO_LIST", IDKHOLIST, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_LOAITHUOC", IDLOAITHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@HET_HAN", HETHAN, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DDB RID: 15835 RVA: 0x001003BC File Offset: 0x000FE5BC
		public static StoredProcedure ThuocBaocaoThuochethan(int? IDThuoc, int? IDKHO, int? CanhBaoTruoc, int? NhomThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Thuochethan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@CanhBaoTruoc", CanhBaoTruoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DDC RID: 15836 RVA: 0x00100484 File Offset: 0x000FE684
		public static StoredProcedure ThuocBaocaoThuoctheonhacungcap(DateTime? FromDate, DateTime? ToDate, int? IDKHO, string manhacungcap, string kieuthuocvattu, byte? phieuvay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Thuoctheonhacungcap", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@phieuvay", phieuvay, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DDD RID: 15837 RVA: 0x001005A0 File Offset: 0x000FE7A0
		public static StoredProcedure ThuocBaocaoTinhhinhBenhnhanlinhthuoc(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? idthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinh_Benhnhanlinhthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DDE RID: 15838 RVA: 0x00100694 File Offset: 0x000FE894
		public static StoredProcedure ThuocBaocaoTinhhinhPhatthuocbenhnhan(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? Kieuthongke, string Kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinh_Phatthuocbenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieuthongke", Kieuthongke, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieuthuoc_vt", Kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DDF RID: 15839 RVA: 0x001007B0 File Offset: 0x000FE9B0
		public static StoredProcedure ThuocBaocaoTinhhinhXuatvacxinTuyenhuyen(string FromDate, string ToDate, int? TrangThai, int? IDKho, int? IDThuoc, byte? loaiphieu, int? kieungaytimkiem, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinh_xuatvacxin_tuyenhuyen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_phieu", loaiphieu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieungaytimkiem", kieungaytimkiem, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DE0 RID: 15840 RVA: 0x00100910 File Offset: 0x000FEB10
		public static StoredProcedure ThuocBaocaoTinhhinhkedonthuocTheobacsy(int? IDKHOXUAT, int? iddoituong, string mabschidinh, int? idThuoc, DateTime? FromDate, DateTime? ToDate, short? trangthai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinhkedonthuoc_Theobacsy", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_bs_chidinh", mabschidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_Thuoc", idThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003DE1 RID: 15841 RVA: 0x00100A54 File Offset: 0x000FEC54
		public static StoredProcedure ThuocBaocaoTinhhinhnhapkhothuoc(string FromDate, string ToDate, int? TrangThai, int? IDKho, int? IDThuoc, byte? loaiphieu, int? kieungaytimkiem, string lydohuy, string manhacungcap, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinhnhapkhothuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loai_phieu", loaiphieu, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieungaytimkiem", kieungaytimkiem, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@lydohuy", lydohuy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DE2 RID: 15842 RVA: 0x00100C04 File Offset: 0x000FEE04
		public static StoredProcedure ThuocBaocaohuychot(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, byte? huychothuyxacnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaohuychot", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@huychot_huyxacnhan", huychothuyxacnhan, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DE3 RID: 15843 RVA: 0x00100D18 File Offset: 0x000FEF18
		public static StoredProcedure ThuocBaocaonhapxuatthuoc(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE4 RID: 15844 RVA: 0x00100E2C File Offset: 0x000FF02C
		public static StoredProcedure ThuocBaocaonhapxuatton(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatton", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE5 RID: 15845 RVA: 0x00100F40 File Offset: 0x000FF140
		public static StoredProcedure ThuocBaocaonhapxuattonCokhotong(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatton_cokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE6 RID: 15846 RVA: 0x00101054 File Offset: 0x000FF254
		public static StoredProcedure ThuocBaocaonhapxuattonKhongcokhotong(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatton_khongcokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE7 RID: 15847 RVA: 0x00101168 File Offset: 0x000FF368
		public static StoredProcedure ThuocBaocaonhapxuattonNew(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatton_New", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE8 RID: 15848 RVA: 0x0010127C File Offset: 0x000FF47C
		public static StoredProcedure ThuocBaocaonhapxuattonTheokho(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaonhapxuatton_theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DE9 RID: 15849 RVA: 0x00101390 File Offset: 0x000FF590
		public static StoredProcedure ThuocBaocaophatsinhChitiet(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, byte? kieubiendong, int? idkhonhan, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaophatsinh_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieubiendong", kieubiendong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khonhan", idkhonhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DEA RID: 15850 RVA: 0x001014F0 File Offset: 0x000FF6F0
		public static StoredProcedure ThuocBaocaophatsinhTonghop(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, byte? kieubiendong, int? idkhonhan, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaophatsinh_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieubiendong", kieubiendong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khonhan", idkhonhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DEB RID: 15851 RVA: 0x00101650 File Offset: 0x000FF850
		public static StoredProcedure ThuocBaocaotinhinhsudungVacxin(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaotinhinhsudung_Vacxin", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DEC RID: 15852 RVA: 0x00101764 File Offset: 0x000FF964
		public static StoredProcedure ThuocBaocaoXuatthuockhoaNoitru(string FromDate, string ToDate, string IDKHO, string IDKHOA, string NhomThuoc, int? IDThuoc, byte? tonghoptheokhoa)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_BaocaoXuatthuockhoaNoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHOA", IDKHOA, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tonghoptheokhoa", tonghoptheokhoa, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DED RID: 15853 RVA: 0x0010189C File Offset: 0x000FFA9C
		public static StoredProcedure ThuocBaocaoXuatthuockhoaNoitruTonghop(string FromDate, string ToDate, string IDKHO, string IDKHOA, string NhomThuoc, int? IDThuoc, byte? tonghoptheokhoa)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_BaocaoXuatthuockhoaNoitru_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHOA", IDKHOA, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tonghoptheokhoa", tonghoptheokhoa, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DEE RID: 15854 RVA: 0x001019D4 File Offset: 0x000FFBD4
		public static StoredProcedure ThuocCapnhattrangthaikedon(int? idthuockho, int? idkho, byte? chophepkedon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Capnhattrangthaikedon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idthuockho", idthuockho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idkho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chophep_kedon", chophepkedon, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003DEF RID: 15855 RVA: 0x00101A74 File Offset: 0x000FFC74
		public static StoredProcedure ThuocInphieuDutruthuoc(short? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Inphieu_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHO", IDKHO, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DF0 RID: 15856 RVA: 0x00101AEC File Offset: 0x000FFCEC
		public static StoredProcedure ThuocInphieunhapTutruc(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Inphieunhap_Tutruc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF1 RID: 15857 RVA: 0x00101B40 File Offset: 0x000FFD40
		public static StoredProcedure ThuocKhochuathuoc(int? idthuoc, string KIEUTHUOCVT, short? idnhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Khochuathuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idthuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idnhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003DF2 RID: 15858 RVA: 0x00101BE0 File Offset: 0x000FFDE0
		public static StoredProcedure ThuocKiemtrasoluongTonkho(long? iddonthuoc, int? IDThuoc, long? IDKho, long? idthuockho, int? KiemtraChoXacNhan, byte? Noitru, int? SoLuongTon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Kiemtrasoluong_Tonkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@KiemtraChoXacNhan", KiemtraChoXacNhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddOutputParameter("@SoLuongTon", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF3 RID: 15859 RVA: 0x00101D14 File Offset: 0x000FFF14
		public static StoredProcedure ThuocKiemtrasoluongTonkhoNoid(long? iddonthuoc, int? IDThuoc, long? IDKho, int? KiemtraChoXacNhan, int? SoLuongTon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Kiemtrasoluong_Tonkho_Noid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@KiemtraChoXacNhan", KiemtraChoXacNhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@SoLuongTon", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF4 RID: 15860 RVA: 0x00101DFC File Offset: 0x000FFFFC
		public static StoredProcedure ThuocLapphieudutru(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Lapphieudutru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DF5 RID: 15861 RVA: 0x00101E78 File Offset: 0x00100078
		public static StoredProcedure ThuocLaychitietcapphatNgoaitru(int? idphieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietcapphat_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF6 RID: 15862 RVA: 0x00101ECC File Offset: 0x001000CC
		public static StoredProcedure ThuocLaychitietphieunhaptrakholevekhochan(int? IDPHIEUNHAPTRA)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietphieunhaptrakholevekhochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEU_NHAPTRA", IDPHIEUNHAPTRA, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF7 RID: 15863 RVA: 0x00101F20 File Offset: 0x00100120
		public static StoredProcedure ThuocLaychitietphieunhapxuat(int? IDPHIEUNHAP)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietphieunhapxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEUNHAP", IDPHIEUNHAP, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DF8 RID: 15864 RVA: 0x00101F74 File Offset: 0x00100174
		public static StoredProcedure ThuocLaydanhmucVaQuanhedoituong(string Mathuoc, string DrugName, short? Idloaithuoc, string madonvitinh, short? trangthai, short? stockID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhmuc_Va_Quanhedoituong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Mathuoc", Mathuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DrugName", DrugName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idloaithuoc", Idloaithuoc, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@madonvitinh", madonvitinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@trang_thai", trangthai, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@stock_ID", stockID, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003DF9 RID: 15865 RVA: 0x00102084 File Offset: 0x00100284
		public static StoredProcedure ThuocLayDanhmucLoaiThuocTheoDanhmucKho(string lstIdKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucLoaiThuoc_TheoDanhmucKho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdKho", lstIdKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DFA RID: 15866 RVA: 0x001020D8 File Offset: 0x001002D8
		public static StoredProcedure ThuocLayDanhmucLoaiThuocTheokho(int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucLoaiThuoc_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DFB RID: 15867 RVA: 0x0010212C File Offset: 0x0010032C
		public static StoredProcedure ThuocLaydanhmucthuocIn(string KieuThuocVT, int? loaithuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhmucthuoc_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaithuoc", loaithuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DFC RID: 15868 RVA: 0x001021A8 File Offset: 0x001003A8
		public static StoredProcedure ThuocLayDanhmucThuocTheoDanhmucKho(string lstIdKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucThuoc_TheoDanhmucKho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdKho", lstIdKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DFD RID: 15869 RVA: 0x001021FC File Offset: 0x001003FC
		public static StoredProcedure ThuocLayDanhmucThuocTheokho(int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucThuoc_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x00102250 File Offset: 0x00100450
		public static StoredProcedure ThuocLaydanhsachPhieutraNhacungcap(DateTime? FromDate, DateTime? ToDate, int? IDKHONHAP, int? IDKHOXUAT, int? IDNHANVIEN, string manhacungcap, string SOPHIEU, int? TRANGTHAI, int? LoaiPhieu, string MaKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhsach_Phieutra_Nhacungcap", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_NHAP", IDKHONHAP, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_NHAN_VIEN", IDNHANVIEN, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SO_PHIEU", SOPHIEU, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TRANG_THAI", TRANGTHAI, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKho", MaKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x00102408 File Offset: 0x00100608
		public static StoredProcedure ThuocLaydanhsachThuocchoxacnhan(int? IDTHUOCKHO, int? IDTHUOC, int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thuoc_laydanhsach_thuocchoxacnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_THUOC_KHO", IDTHUOCKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E00 RID: 15872 RVA: 0x001024A8 File Offset: 0x001006A8
		public static StoredProcedure ThuocLaydanhsachphieunhapxuat(string FromDate, string ToDate, int? IDTHUOC, int? IDKHONHAP, int? IDKHOANHAP, int? IDKHOXUAT, int? IDNHANVIEN, int? IDNHANCCAP, string manhacungcap, string SOPHIEU, int? TRANGTHAI, int? LoaiPhieu, string MaKho, byte? noitru, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhsachphieunhapxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO_NHAP", IDKHONHAP, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHOA_NHAP", IDKHOANHAP, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_NHAN_VIEN", IDNHANVIEN, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_NHAN_CCAP", IDNHANCCAP, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SO_PHIEU", SOPHIEU, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TRANG_THAI", TRANGTHAI, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKho", MaKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E01 RID: 15873 RVA: 0x00102718 File Offset: 0x00100918
		public static StoredProcedure ThuocLaydanhsachphieutrathuockholevekhochan(string FromDate, string ToDate, int? Status, int? IDKhoTra, int? IDKhoLinh, int? IDKHOATRA, string SoPhieu, int? LoaiPhieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhsachphieutrathuockholevekhochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho_Tra", IDKhoTra, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho_Linh", IDKhoLinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHOA_TRA", IDKHOATRA, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@SoPhieu", SoPhieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E02 RID: 15874 RVA: 0x0010287C File Offset: 0x00100A7C
		public static StoredProcedure ThuocLayDanhsachthuoctrongkho(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhsachthuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E03 RID: 15875 RVA: 0x001028F8 File Offset: 0x00100AF8
		public static StoredProcedure ThuocLaydonthuocTrongphieucapphatNoitru(int? IDCAPPHAT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydonthuoc_Trongphieucapphat_Noitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E04 RID: 15876 RVA: 0x0010294C File Offset: 0x00100B4C
		public static StoredProcedure ThuocLaydulieuDanhmucloaithuoc(string Kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Danhmucloaithuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Kieuthuocvattu", Kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E05 RID: 15877 RVA: 0x001029A0 File Offset: 0x00100BA0
		public static StoredProcedure ThuocLaydulieuQhedoituongThuoc(int? DrugID, string ObjectTypeCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Qhedoituong_Thuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Drug_ID", DrugID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ObjectTypeCode", ObjectTypeCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E06 RID: 15878 RVA: 0x00102A1C File Offset: 0x00100C1C
		public static StoredProcedure ThuocLaydulieuQhedoituongThuocIngia(string KieuThuocVT, string MakhoaThien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Qhedoituong_Thuoc_Ingia", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MakhoaThien", MakhoaThien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E07 RID: 15879 RVA: 0x00102A98 File Offset: 0x00100C98
		public static StoredProcedure ThuocLaydulieuinphieuchuyenkho2lien(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieuinphieuchuyenkho_2lien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E08 RID: 15880 RVA: 0x00102AEC File Offset: 0x00100CEC
		public static StoredProcedure ThuocLaydulieuinphieunhapxuat(int? IDPHIEUNHAP)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieuinphieunhapxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEU_NHAP", IDPHIEUNHAP, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E09 RID: 15881 RVA: 0x00102B40 File Offset: 0x00100D40
		public static StoredProcedure ThuocLayquanheDoituongThuoc(int? DrugID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Layquanhe_Doituong_Thuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Drug_ID", DrugID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E0A RID: 15882 RVA: 0x00102B94 File Offset: 0x00100D94
		public static StoredProcedure ThuocLaythongtinDutruthuoc(short? IDKHOXuat, string KIEUTHUOCVT, short? idKhonhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtin_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHOXuat", IDKHOXuat, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idKhonhan", idKhonhan, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003E0B RID: 15883 RVA: 0x00102C34 File Offset: 0x00100E34
		public static StoredProcedure ThuocLaythongtinInphieuDutruthuoc(short? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtin_Inphieu_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHO", IDKHO, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E0C RID: 15884 RVA: 0x00102CAC File Offset: 0x00100EAC
		public static StoredProcedure ThuocLaythongtinTonkhoThuocthaythe(int? idkho, int? IdThuoc, int? IdThuocKho, decimal? DonGia, decimal? PhuThu, decimal? SoLuongke, int? HieuLuc, int? Status)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thuoc_laythongtin_tonkho_thuocthaythe", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Id_Thuoc", IdThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Id_ThuocKho", IdThuocKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DonGia", DonGia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@PhuThu", PhuThu, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@SoLuongke", SoLuongke, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@HieuLuc", HieuLuc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E0D RID: 15885 RVA: 0x00102E0C File Offset: 0x0010100C
		public static StoredProcedure ThuocLaythongtininphieuXuatkhothuoc(int? IDPhieuXuat)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtininphieu_Xuatkhothuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PhieuXuat", IDPhieuXuat, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E0E RID: 15886 RVA: 0x00102E60 File Offset: 0x00101060
		public static StoredProcedure ThuocLaythongtininphieutrakholevekhochan(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtininphieutrakholevekhochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E0F RID: 15887 RVA: 0x00102EB4 File Offset: 0x001010B4
		public static StoredProcedure ThuocLaythongtinthuoctontrongkhoTheokho(int? idkho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtinthuoctontrongkho_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E10 RID: 15888 RVA: 0x00102F08 File Offset: 0x00101108
		public static StoredProcedure ThuocLaythongtinthuoctontrongkhoTheothuoc(int? idthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtinthuoctontrongkho_Theothuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E11 RID: 15889 RVA: 0x00102F5C File Offset: 0x0010115C
		public static StoredProcedure ThuocLaythuocKedontrongngayChuaxacnhan(int? idkho, int? idthuoc, decimal? soluong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoc_Kedontrongngay_Chuaxacnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Decimal, new int?(2), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E12 RID: 15890 RVA: 0x00102FFC File Offset: 0x001011FC
		public static StoredProcedure ThuocLaythuocTrongkhoKedon(int? idkho, int? idthuoc, int? idthuockho, byte? idloaidoituongkcb, byte? Dungtuyen, byte? Noitru, byte? tutuc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoc_Trongkho_Kedon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tutuc", tutuc, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003E13 RID: 15891 RVA: 0x00103130 File Offset: 0x00101330
		public static StoredProcedure ThuocLaythuoctrongkhoxuat(int? IDKHO, int? IsHetHan, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoctrongkhoxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsHetHan", IsHetHan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E14 RID: 15892 RVA: 0x001031D0 File Offset: 0x001013D0
		public static StoredProcedure ThuocLaythuoctrongkhoxuatAutocomplete(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoctrongkhoxuat_Autocomplete", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E15 RID: 15893 RVA: 0x0010324C File Offset: 0x0010144C
		public static StoredProcedure ThuocNhapkhoOutput(DateTime? Ngayhethan, decimal? dongia, decimal? Giaban, decimal? soluong, decimal? vat, int? idthuoc, int? idkho, string manhacungcap, string solo, string sodky, string soqdinhthau, long? idthuockho, long? idthuockhoout, DateTime? ngaynhap, decimal? giabhyt, decimal? phuthudungtuyen, decimal? phuthutraituyen, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Nhapkho_Output", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngay_hethan", Ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@soluong", soluong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_dky", sodky, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_qdinhthau", soqdinhthau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idthuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@idthuockho_out", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ngay_nhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_dungtuyen", phuthudungtuyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_traituyen", phuthutraituyen, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E16 RID: 15894 RVA: 0x00103530 File Offset: 0x00101730
		public static StoredProcedure ThuocNhapkhoTambo(DateTime? Ngayhethan, decimal? dongia, decimal? Giaban, int? soluong, decimal? vat, int? idthuoc, int? idkho, string manhacungcap, string solo, DateTime? ngaynhap, decimal? giabhyt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Nhapkho_tambo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngay_hethan", Ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@soluong", soluong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_nhap", ngaynhap, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(2), new int?(18));
			return storedProcedure;
		}

		// Token: 0x06003E17 RID: 15895 RVA: 0x0010370C File Offset: 0x0010190C
		public static StoredProcedure ThuocNoitruBaocaonhapxuattonTheokhoa(string FromDate, string ToDate, int? IDKhoa, string NhomThuoc, int? IDThuoc, string KieuThuocVattu, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Baocaonhapxuatton_Theokhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Khoa", IDKhoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVattu", KieuThuocVattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E18 RID: 15896 RVA: 0x00103848 File Offset: 0x00101A48
		public static StoredProcedure ThuocNoitruInChitietPhieutrathuocthua(long? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_In_Chitiet_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003E19 RID: 15897 RVA: 0x0010389C File Offset: 0x00101A9C
		public static StoredProcedure ThuocNoitruInTonghopPhieutrathuocthua(long? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_In_Tonghop_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003E1A RID: 15898 RVA: 0x001038F0 File Offset: 0x00101AF0
		public static StoredProcedure ThuocNoitruInsotamtra(int? IDCAPPHAT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Insotamtra", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E1B RID: 15899 RVA: 0x00103944 File Offset: 0x00101B44
		public static StoredProcedure ThuocNoitruKiemtraThuoctralai(long? idcapphat, long? iddonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_KiemtraThuoctralai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003E1C RID: 15900 RVA: 0x001039C0 File Offset: 0x00101BC0
		public static StoredProcedure ThuocNoitruLayChitietPhieutrathuocthua(int? Id, byte? tonghoplai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Lay_Chitiet_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tonghoplai", tonghoplai, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06003E1D RID: 15901 RVA: 0x00103A38 File Offset: 0x00101C38
		public static StoredProcedure ThuocNoitruLaychitietPhieutonghopThuocnoitru(int? DeliveryId, int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laychitiet_Phieutonghop_Thuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DeliveryId", DeliveryId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E1E RID: 15902 RVA: 0x00103AB4 File Offset: 0x00101CB4
		public static StoredProcedure ThuocNoitruLaychitietdonthuocTheophieulinhthuocnoitru(int? IDCAPPHAT, int? IDdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laychitietdonthuoc_theophieulinhthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_donthuoc", IDdonthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E1F RID: 15903 RVA: 0x00103B30 File Offset: 0x00101D30
		public static StoredProcedure ThuocNoitruLaydanhsachdonthuocTonghoplinhthuocnoitru(int? idkhoa, int? idkho, int? Kieudonthuoc, string KieuthuocVT, int? UMLstatus, int? idcapphat, string FromDate, string ToDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laydanhsachdonthuoc_Tonghoplinhthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoa", idkhoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieudonthuoc", Kieudonthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuthuocVT", KieuthuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UML_status", UMLstatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E20 RID: 15904 RVA: 0x00103C94 File Offset: 0x00101E94
		public static StoredProcedure ThuocNoitruLaydanhsachdonthuocTonghoplinhthuocnoitruOld(int? idkhoa, int? idkho, int? Kieudonthuoc, string KieuthuocVT, int? UMLstatus, int? idcapphat, string FromDate, string ToDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laydanhsachdonthuoc_Tonghoplinhthuocnoitru_old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoa", idkhoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Kieudonthuoc", Kieudonthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuthuocVT", KieuthuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UML_status", UMLstatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E21 RID: 15905 RVA: 0x00103DF8 File Offset: 0x00101FF8
		public static StoredProcedure ThuocNoitruLaydulieuinphieulinhthuocnoitru(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laydulieuinphieulinhthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E22 RID: 15906 RVA: 0x00103E4C File Offset: 0x0010204C
		public static StoredProcedure ThuocNoitruTimkiemDonthuocTheophieutonghopthuocnoitru(int? IDCAPPHAT, string kieuthuocvt, short? ISDALINH)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiem_Donthuoc_Theophieutonghopthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IS_DA_LINH", ISDALINH, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003E23 RID: 15907 RVA: 0x00103EEC File Offset: 0x001020EC
		public static StoredProcedure ThuocNoitruTimkiemPhieutrathuocthua(int? Id, string tungay, string denngay, byte? kieungay, int? idkhoatra, int? idkhonhan, int? nguoitra, int? nguoinhan, byte? trangthai, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiem_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieungay", kieungay, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@id_khoatra", idkhoatra, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_khonhan", idkhonhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@nguoi_tra", nguoitra, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@nguoi_nhan", nguoinhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@trangthai", trangthai, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E24 RID: 15908 RVA: 0x00104098 File Offset: 0x00102298
		public static StoredProcedure ThuocNoitruTimkiemThuocthuatralai(int? idkhoanoitru, int? idkholinh, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiem_thuocthuatralai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho_linh", idkholinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E25 RID: 15909 RVA: 0x00104138 File Offset: 0x00102338
		public static StoredProcedure ThuocNoitruTimkiemphieutonghopthuocnoitru(int? idcapphat, short? loaiphieu, string FromDate, string ToDate, int? NguoiTao, int? Khoa, int? StockID, int? Status)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiemphieutonghopthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@loaiphieu", loaiphieu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NguoiTao", NguoiTao, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Khoa", Khoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Stock_ID", StockID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E26 RID: 15910 RVA: 0x00104298 File Offset: 0x00102498
		public static StoredProcedure ThuocSotonghopthuocHangngay(DateTime? Tungay, DateTime? denngay, int? idkho, int? iddoituong, int? tinhtrang, string ghichu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thuoc_sotonghopthuoc_hangngay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Tungay", Tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@idkho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tinhtrang", tinhtrang, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ghichu", ghichu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E27 RID: 15911 RVA: 0x001043B4 File Offset: 0x001025B4
		public static StoredProcedure ThuocSovatlieuchitiet(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Sovatlieuchitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E28 RID: 15912 RVA: 0x001044C8 File Offset: 0x001026C8
		public static StoredProcedure ThuocTaomaphieu(int? LoaiPhieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Taomaphieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E29 RID: 15913 RVA: 0x0010451C File Offset: 0x0010271C
		public static StoredProcedure ThuocTaomathuoc(string FirstLetter)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Taomathuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FirstLetter", FirstLetter, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E2A RID: 15914 RVA: 0x00104570 File Offset: 0x00102770
		public static StoredProcedure ThuocThethuoc(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E2B RID: 15915 RVA: 0x00104684 File Offset: 0x00102884
		public static StoredProcedure ThuocThethuocChitiet(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E2C RID: 15916 RVA: 0x00104798 File Offset: 0x00102998
		public static StoredProcedure ThuocThethuocKhochan(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Khochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E2D RID: 15917 RVA: 0x001048AC File Offset: 0x00102AAC
		public static StoredProcedure ThuocThethuocKhole(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Khole", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E2E RID: 15918 RVA: 0x001049C0 File Offset: 0x00102BC0
		public static StoredProcedure ThuocThethuocNgay(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_ngay", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E2F RID: 15919 RVA: 0x00104AD4 File Offset: 0x00102CD4
		public static StoredProcedure ThuocThethuocThang(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Thang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E30 RID: 15920 RVA: 0x00104BE8 File Offset: 0x00102DE8
		public static StoredProcedure ThuocThethuocTutruc(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Tutruc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_THUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E31 RID: 15921 RVA: 0x00104CFC File Offset: 0x00102EFC
		public static StoredProcedure ThuocThethuocTutrucChitiet(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Thethuoc_Tutruc_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E32 RID: 15922 RVA: 0x00104E10 File Offset: 0x00103010
		public static StoredProcedure ThuocThongke15ngaySudungthuoc(DateTime? TuNgay, DateTime? DenNgay, int? Kho, int? Khoa, int? DoiTuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_thongke_15ngay_sudungthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@TuNgay", TuNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DenNgay", DenNgay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@Kho", Kho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Khoa", Khoa, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E33 RID: 15923 RVA: 0x00104F04 File Offset: 0x00103104
		public static StoredProcedure ThuocTimkiemThuoctrongkho(int? IdKho, int? drugtype, string KieuKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Timkiem_Thuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdKho", IdKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@drugtype", drugtype, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuKho", KieuKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E34 RID: 15924 RVA: 0x00104FA4 File Offset: 0x001031A4
		public static StoredProcedure ThuocTimkiemdonthuocCapphatngoaitru(int? iddonthuoc, string maluotkham, string tenbenhnhan, string madoituongkcb, string FromDate, string ToDate, int? Status, int? IDKho, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Timkiemdonthuoc_Capphatngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_benhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_doituong_kcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E35 RID: 15925 RVA: 0x0010512C File Offset: 0x0010332C
		public static StoredProcedure ThuocTimkiemdonthuocChotcapphat(string FromDate, string ToDate, int? NoiTru, string madoituongkcb, string MaKho, int? TTHAICHOT, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Timkiemdonthuoc_Chotcapphat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NoiTru", NoiTru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKho", MaKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TTHAI_CHOT", TTHAICHOT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E36 RID: 15926 RVA: 0x00105268 File Offset: 0x00103468
		public static StoredProcedure ThuocTinhsoluongHientaiKhochan(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Hientai_Khochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E37 RID: 15927 RVA: 0x00105310 File Offset: 0x00103510
		public static StoredProcedure ThuocTinhsoluongHientaiKhole(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Hientai_Khole", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E38 RID: 15928 RVA: 0x001053B8 File Offset: 0x001035B8
		public static StoredProcedure ThuocTinhsoluongTondau(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E39 RID: 15929 RVA: 0x00105460 File Offset: 0x00103660
		public static StoredProcedure ThuocTinhsoluongTondauCokhotong(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_cokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3A RID: 15930 RVA: 0x00105508 File Offset: 0x00103708
		public static StoredProcedure ThuocTinhsoluongTondauKhongcokhotong(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_khongcokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3B RID: 15931 RVA: 0x001055B0 File Offset: 0x001037B0
		public static StoredProcedure ThuocTinhsoluongTondauNhapxuatthuoc(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_nhapxuatthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3C RID: 15932 RVA: 0x00105658 File Offset: 0x00103858
		public static StoredProcedure ThuocTinhsoluongTondauTheokho(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3D RID: 15933 RVA: 0x00105700 File Offset: 0x00103900
		public static StoredProcedure ThuocTinhsoluongTondauTheokhoa(byte? IDKhoa, DateTime? NgayThang, string KieuThuocVattu, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_theokhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Khoa", IDKhoa, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@KieuThuocVattu", KieuThuocVattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3E RID: 15934 RVA: 0x001057CC File Offset: 0x001039CC
		public static StoredProcedure ThuocTinhsoluongTondauThethuoc(byte? IDKho, int? IDTHUOC, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_Thethuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@IDTHUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E3F RID: 15935 RVA: 0x00105898 File Offset: 0x00103A98
		public static StoredProcedure ThuocTinhsoluongTondauVacxin(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_vacxin", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E40 RID: 15936 RVA: 0x00105940 File Offset: 0x00103B40
		public static StoredProcedure ThuocTonghopdonthuocTaophieucapphatnoitru(int? IDKHO, string KIEUTHUOCVT, short? Loaiphieu, string tungay, string denngay, int? idcapphat, short? Status)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tonghopdonthuoc_Taophieucapphatnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Loaiphieu", Loaiphieu, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idcapphat", idcapphat, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06003E41 RID: 15937 RVA: 0x00105A78 File Offset: 0x00103C78
		public static StoredProcedure ThuocTongnhapngoaiTrongNam(int? Nam, int? Idthuoc, int? Soluong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_TongnhapngoaiTrongNam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nam", Nam, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Idthuoc", Idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@Soluong", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E42 RID: 15938 RVA: 0x00105B14 File Offset: 0x00103D14
		public static StoredProcedure ThuocTracuuDanhsachsudung(int? idthuoc, int? iddoituong, DateTime? tungay, DateTime? denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thuoc_tracuu_danhsachsudung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E43 RID: 15939 RVA: 0x00105BE4 File Offset: 0x00103DE4
		public static StoredProcedure ThuocXuatkho(int? IDKho, int? IDthuoc, DateTime? NgayHetHan, decimal? DonGia, decimal? Giaban, decimal? VAT, decimal? SoLuong, long? idthuockho, string manhacungcap, string solo, int? XoaRecordKhiHetThuoc, string ErrorMessage)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Xuatkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_thuoc", IDthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NgayHetHan", NgayHetHan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DonGia", DonGia, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@VAT", VAT, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@SoLuong", SoLuong, DbType.Decimal, new int?(2), new int?(10));
			storedProcedure.Command.AddParameter("@idthuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@manhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@XoaRecordKhiHetThuoc", XoaRecordKhiHetThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@ErrorMessage", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E44 RID: 15940 RVA: 0x00105DE0 File Offset: 0x00103FE0
		public static StoredProcedure ThuocXuatkhoOldCandelete(DateTime? Ngayhethan, decimal? dongia, decimal? Giaban, int? soluong, decimal? vat, int? idthuoc, int? idkho, string manhacungcap, string solo, long? idthuockho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Xuatkho_Old_Candelete", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngay_hethan", Ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@soluong", soluong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@vat", vat, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_nhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_lo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003E45 RID: 15941 RVA: 0x00105F90 File Offset: 0x00104190
		public static StoredProcedure VacxinBaocaoPhanungnangSautiemchung(string FromDate, string ToDate, string tenbenhnhan, byte? idgioitinh, string NhomThuoc, int? IDThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Vacxin_Baocao_Phanungnang_Sautiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tenbenhnhan", tenbenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_gioitinh", idgioitinh, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E46 RID: 15942 RVA: 0x001060A4 File Offset: 0x001042A4
		public static StoredProcedure VacxinBaocaoPhanungthongthuongSautiemchung(string FromDate, string ToDate, string NhomThuoc, int? IDThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Vacxin_Baocao_Phanungthongthuong_Sautiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E47 RID: 15943 RVA: 0x0010616C File Offset: 0x0010436C
		public static StoredProcedure VacxinBaocaotinhinhsudung(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Vacxin_Baocaotinhinhsudung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06003E48 RID: 15944 RVA: 0x00106280 File Offset: 0x00104480
		public static StoredProcedure VienPhiUpdateHoaDonLog(int? HDONLOGID, int? CAPPHATID, int? PAYMENTID, decimal? TONGTIEN, int? PATIENTID, string PATIENTCODE, string MAUHDON, string KIHIEU, string MAQUYEN, string SERIE, string MANVIEN, string MALDO, DateTime? NGAYIN, short? TRANGTHAI, short? lanin, byte? ingop, byte? dagui, string qrdatacode, int? Status, string ipmaytao, string ipmactao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("VienPhi_UpdateHoaDonLog", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@HDON_LOG_ID", DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@CAPPHAT_ID", CAPPHATID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@PAYMENT_ID", PAYMENTID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TONG_TIEN", TONGTIEN, DbType.Decimal, new int?(3), new int?(18));
			storedProcedure.Command.AddParameter("@PATIENT_ID", PATIENTID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@PATIENT_CODE", PATIENTCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MAU_HDON", MAUHDON, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@KI_HIEU", KIHIEU, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_QUYEN", MAQUYEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SERIE", SERIE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_NVIEN", MANVIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_LDO", MALDO, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NGAY_IN", NGAYIN, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TRANG_THAI", TRANGTHAI, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@lan_in", lanin, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@in_gop", ingop, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@da_gui", dagui, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@qr_datacode", qrdatacode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Status", Status, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_mactao", ipmactao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E49 RID: 15945 RVA: 0x001065D4 File Offset: 0x001047D4
		public static StoredProcedure ViettelLaythongtinDuyetbaohiem(string malankham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("viettel_laythongtin_duyetbaohiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@malankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06003E4A RID: 15946 RVA: 0x00106650 File Offset: 0x00104850
		public static StoredProcedure Xml()
		{
			return new StoredProcedure("xml", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06003E4B RID: 15947 RVA: 0x00106680 File Offset: 0x00104880
		public static StoredProcedure XmlCheckData(string malk)
		{
			StoredProcedure storedProcedure = new StoredProcedure("xml_check_Data", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_lk", malk, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06003E4C RID: 15948 RVA: 0x001066D4 File Offset: 0x001048D4
		public static StoredProcedure XoaDulieunoitru(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("xoa_dulieunoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}
	}
}
