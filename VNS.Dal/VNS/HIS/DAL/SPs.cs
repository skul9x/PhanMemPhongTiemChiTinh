using System;
using System.Data;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014A RID: 330
	public class SPs
	{
		// Token: 0x06002886 RID: 10374 RVA: 0x00094FD8 File Offset: 0x000931D8
		public static StoredProcedure BaocaoChidinhclsChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string Loaidichvu, string CreateBy, string MAKHOATHIEN, int? hasexam, string KieuBenhNhan)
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
			return storedProcedure;
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x00095144 File Offset: 0x00093344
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

		// Token: 0x06002888 RID: 10376 RVA: 0x000952B0 File Offset: 0x000934B0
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

		// Token: 0x06002889 RID: 10377 RVA: 0x000953CC File Offset: 0x000935CC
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

		// Token: 0x0600288A RID: 10378 RVA: 0x000954E8 File Offset: 0x000936E8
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

		// Token: 0x0600288B RID: 10379 RVA: 0x000956C8 File Offset: 0x000938C8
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

		// Token: 0x0600288C RID: 10380 RVA: 0x000957E4 File Offset: 0x000939E4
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

		// Token: 0x0600288D RID: 10381 RVA: 0x00095900 File Offset: 0x00093B00
		public static StoredProcedure BaocaoHuytien(int? IdTNV, string tungay, string denngay, byte? loaiphieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Huytien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_TNV", IdTNV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiphieu", loaiphieu, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x000959C4 File Offset: 0x00093BC4
		public static StoredProcedure BaocaoMiengiam(int? idnhanvienthanhtoan, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Miengiam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_nhanvien_thanhtoan", idnhanvienthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600288F RID: 10383 RVA: 0x00095A64 File Offset: 0x00093C64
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

		// Token: 0x06002890 RID: 10384 RVA: 0x00095BA4 File Offset: 0x00093DA4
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

		// Token: 0x06002891 RID: 10385 RVA: 0x00095CE4 File Offset: 0x00093EE4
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

		// Token: 0x06002892 RID: 10386 RVA: 0x00095E00 File Offset: 0x00094000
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

		// Token: 0x06002893 RID: 10387 RVA: 0x00095F10 File Offset: 0x00094110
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

		// Token: 0x06002894 RID: 10388 RVA: 0x00096004 File Offset: 0x00094204
		public static StoredProcedure BaocaoThongkeChuyenviendi(DateTime? FromDate, DateTime? ToDate, int? NoiChuyenDen, int? TrangThai, int? DoiTuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_chuyenviendi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@NoiChuyenDen", NoiChuyenDen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002895 RID: 10389 RVA: 0x000960F8 File Offset: 0x000942F8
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

		// Token: 0x06002896 RID: 10390 RVA: 0x0009623C File Offset: 0x0009443C
		public static StoredProcedure BaocaoThongkeNhapvienChitiet(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, int? IdKhoaNhap)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_nhapvien_chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNhap", IdKhoaNhap, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002897 RID: 10391 RVA: 0x0009630C File Offset: 0x0009450C
		public static StoredProcedure BaocaoThongkeNhapvienTonghop(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, int? IdKhoaNhap)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongke_nhapvien_tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IdKhoaNhap", IdKhoaNhap, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002898 RID: 10392 RVA: 0x000963DC File Offset: 0x000945DC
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

		// Token: 0x06002899 RID: 10393 RVA: 0x00096520 File Offset: 0x00094720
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

		// Token: 0x0600289A RID: 10394 RVA: 0x0009663C File Offset: 0x0009483C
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

		// Token: 0x0600289B RID: 10395 RVA: 0x00096758 File Offset: 0x00094958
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

		// Token: 0x0600289C RID: 10396 RVA: 0x0009684C File Offset: 0x00094A4C
		public static StoredProcedure BaocaoThongkedanhsachThuchienchucnang(DateTime? FromDate, DateTime? ToDate, int? DoiTuong, string KhoaPhong, string LoaiBaoCao, int? TrangThai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("baocao_thongkedanhsach_thuchienchucnang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KhoaPhong", KhoaPhong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiBaoCao", LoaiBaoCao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TrangThai", TrangThai, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600289D RID: 10397 RVA: 0x00096968 File Offset: 0x00094B68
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

		// Token: 0x0600289E RID: 10398 RVA: 0x00096A84 File Offset: 0x00094C84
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

		// Token: 0x0600289F RID: 10399 RVA: 0x00096BA0 File Offset: 0x00094DA0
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

		// Token: 0x060028A0 RID: 10400 RVA: 0x00096CE4 File Offset: 0x00094EE4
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

		// Token: 0x060028A1 RID: 10401 RVA: 0x00096E28 File Offset: 0x00095028
		public static StoredProcedure BaocaoThutientiemchungChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, string Kieukham, string Mapttt, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Thutientiemchung_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MaDoiTuong", MaDoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@CreateBy", CreateBy, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Kieukham", Kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Mapttt", Mapttt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x00096F6C File Offset: 0x0009516C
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

		// Token: 0x060028A3 RID: 10403 RVA: 0x000970B0 File Offset: 0x000952B0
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

		// Token: 0x060028A4 RID: 10404 RVA: 0x0009721C File Offset: 0x0009541C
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

		// Token: 0x060028A5 RID: 10405 RVA: 0x00097388 File Offset: 0x00095588
		public static StoredProcedure BaocaoTiepdonbenhnhanChitiet(int? ObjectType, DateTime? FromDate, DateTime? ToDate, string nguoitao, string DeparmentCODE, string loaiBN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Tiepdonbenhnhan_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Object_Type", ObjectType, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Deparment_CODE", DeparmentCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiBN", loaiBN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028A6 RID: 10406 RVA: 0x000974A4 File Offset: 0x000956A4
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

		// Token: 0x060028A7 RID: 10407 RVA: 0x000975C0 File Offset: 0x000957C0
		public static StoredProcedure BaocaoTonghopchiphiBenhvien(int? IdTnv, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Baocao_Tonghopchiphi_Benhvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdTnv", IdTnv, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028A8 RID: 10408 RVA: 0x00097660 File Offset: 0x00095860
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

		// Token: 0x060028A9 RID: 10409 RVA: 0x000977A4 File Offset: 0x000959A4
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

		// Token: 0x060028AA RID: 10410 RVA: 0x000978E8 File Offset: 0x00095AE8
		public static StoredProcedure Bhyt14a(DateTime? FromDate, DateTime? ToDate, string ObjecTypeCode, string Nhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_14a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjecType_Code", ObjecTypeCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Nhom", Nhom, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028AB RID: 10411 RVA: 0x000979B8 File Offset: 0x00095BB8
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

		// Token: 0x060028AC RID: 10412 RVA: 0x00097BDC File Offset: 0x00095DDC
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

		// Token: 0x060028AD RID: 10413 RVA: 0x00097E00 File Offset: 0x00096000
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

		// Token: 0x060028AE RID: 10414 RVA: 0x00097FB8 File Offset: 0x000961B8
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

		// Token: 0x060028AF RID: 10415 RVA: 0x00098124 File Offset: 0x00096324
		public static StoredProcedure Bhyt25aTh(DateTime? FromDate, DateTime? ToDate, string DoiTuong, int? LoaiBHYT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_25a_Th", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DoiTuong", DoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LoaiBHYT", LoaiBHYT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x000981F4 File Offset: 0x000963F4
		public static StoredProcedure Bhyt79a(DateTime? FromDate, DateTime? ToDate, string ObjectTypeCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_79a", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_Code", ObjectTypeCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x0009829C File Offset: 0x0009649C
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

		// Token: 0x060028B2 RID: 10418 RVA: 0x00098390 File Offset: 0x00096590
		public static StoredProcedure BhytKiemtratruockhiHuyinphoiBHYT(long? idbenhnhan, string maluotkham, int? Ketqua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Kiemtratruockhi_HuyinphoiBHYT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@Ketqua", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x0009842C File Offset: 0x0009662C
		public static StoredProcedure BhytLaydulieuinphieudct(string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laydulieuinphieudct", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000984A8 File Offset: 0x000966A8
		public static StoredProcedure BhytLaythongtinInphieubhyt(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphieubhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x00098548 File Offset: 0x00096748
		public static StoredProcedure BhytLaythongtinInphieubhytChobenhnhan(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphieubhyt_Chobenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000985E8 File Offset: 0x000967E8
		public static StoredProcedure BhytLaythongtinInphoi(int? idthanhtoan, string maluotkham, int? idbenhnhan, int? IsPayment)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsPayment", IsPayment, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B7 RID: 10423 RVA: 0x000986AC File Offset: 0x000968AC
		public static StoredProcedure BhytLaythongtinInphoiOld(int? idthanhtoan, string maluotkham, int? idbenhnhan, int? IsPayment)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Bhyt_Laythongtin_Inphoi_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsPayment", IsPayment, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028B8 RID: 10424 RVA: 0x00098770 File Offset: 0x00096970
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

		// Token: 0x060028B9 RID: 10425 RVA: 0x000988A8 File Offset: 0x00096AA8
		public static StoredProcedure ChidinhclsLaydanhsachclsChidinhOld(string MaGoiTuong, int? IDGOIDV, int? Dungtuyen, string MAKHOATHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Laydanhsachcls_Chidinh_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MaGoiTuong", MaGoiTuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_GOIDV", IDGOIDV, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028BA RID: 10426 RVA: 0x00098970 File Offset: 0x00096B70
		public static StoredProcedure ChidinhclsLaythongtinChidinhclsTheoid(int? ID, string ClsThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Laythongtin_Chidinhcls_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID", ID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cls_Thuoc", ClsThuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000989EC File Offset: 0x00096BEC
		public static StoredProcedure ChidinhclsXoaChitiet(long? AssignDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Chidinhcls_Xoa_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@AssignDetailId", AssignDetailId, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x00098A40 File Offset: 0x00096C40
		public static StoredProcedure ClsTimkiemClsthuocXetnghiem(string maluotkham, string mabenhpham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Cls_timkiemClsthuocXetnghiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenhpham", mabenhpham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x00098ABC File Offset: 0x00096CBC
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

		// Token: 0x060028BE RID: 10430 RVA: 0x00098BF8 File Offset: 0x00096DF8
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

		// Token: 0x060028BF RID: 10431 RVA: 0x00098D34 File Offset: 0x00096F34
		public static StoredProcedure CommonLaythongtinbenhnhantheoIdMaluotkham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Common_Laythongtinbenhnhantheo_Id_Maluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028C0 RID: 10432 RVA: 0x00098DB0 File Offset: 0x00096FB0
		public static StoredProcedure CommonSinhmaBenhAn(string MABENHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("common_sinhma_benh_an", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@MABENHAN", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028C1 RID: 10433 RVA: 0x00098E04 File Offset: 0x00097004
		public static StoredProcedure DanhmucLaydanhsachbaocaohethong()
		{
			return new StoredProcedure("Danhmuc_Laydanhsachbaocaohethong", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060028C2 RID: 10434 RVA: 0x00098E34 File Offset: 0x00097034
		public static StoredProcedure DanhmucXoadanhsachbaocaohethong(string lstID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Danhmuc_Xoadanhsachbaocaohethong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstID", lstID, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028C3 RID: 10435 RVA: 0x00098E88 File Offset: 0x00097088
		public static StoredProcedure DmucKiemtraUID(string UID, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_KiemtraUID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UID", UID, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028C4 RID: 10436 RVA: 0x00098EFC File Offset: 0x000970FC
		public static StoredProcedure DmucLaychitietNhomchidinhCls(int? IdNhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laychitiet_nhomchidinhCls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdNhom", IdNhom, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028C5 RID: 10437 RVA: 0x00098F50 File Offset: 0x00097150
		public static StoredProcedure DmucLaychitietCLSTheonhomchidinhCls(int? IdNhom)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_LaychitietCLS_theonhomchidinhCls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdNhom", IdNhom, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028C6 RID: 10438 RVA: 0x00098FA4 File Offset: 0x000971A4
		public static StoredProcedure DmucLaydanhmucDichvucls(string LOAI)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LOAI", LOAI, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028C7 RID: 10439 RVA: 0x00098FF8 File Offset: 0x000971F8
		public static StoredProcedure DmucLaydanhmucDichvuclsChitiet(int? All, int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028C8 RID: 10440 RVA: 0x00099074 File Offset: 0x00097274
		public static StoredProcedure DmucLaydanhmucDichvuclsChitietTheoID(short? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Dichvucls_Chitiet_TheoID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x060028C9 RID: 10441 RVA: 0x000990C8 File Offset: 0x000972C8
		public static StoredProcedure DmucLaydanhmucGiabuonggiuong(string Nhombaocao)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuc_Giabuonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhombaocao", Nhombaocao, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028CA RID: 10442 RVA: 0x0009911C File Offset: 0x0009731C
		public static StoredProcedure DmucLaydanhmucclsTaonhomchidinh(string Nhomchidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dmuc_Laydanhmuccls_taonhomchidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhomchidinh", Nhomchidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028CB RID: 10443 RVA: 0x00099170 File Offset: 0x00097370
		public static StoredProcedure DmucLaydanhmuckieukham(string Nhombaocao, string madoituongkcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmuckieukham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nhombaocao", Nhombaocao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituongkcb", madoituongkcb, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028CC RID: 10444 RVA: 0x000991EC File Offset: 0x000973EC
		public static StoredProcedure DmucLaydanhmucthuocXuatexcel(int? All)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhmucthuoc_Xuatexcel", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028CD RID: 10445 RVA: 0x00099240 File Offset: 0x00097440
		public static StoredProcedure DmucLaydanhsachBacsi(int? DepartmentID, int? NoitruNgoaitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Bacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DepartmentID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NoitruNgoaitru", NoitruNgoaitru, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028CE RID: 10446 RVA: 0x000992BC File Offset: 0x000974BC
		public static StoredProcedure DmucLaydanhsachCackhoaKCBtheoBacsi(string UserName, byte? IsAdmin, byte? Noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_CackhoaKCBtheo_Bacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x060028CF RID: 10447 RVA: 0x00099358 File Offset: 0x00097558
		public static StoredProcedure DmucLaydanhsachCacphongkhamTheoBacsi(string UserName, short? Idkhoa, byte? IsAdmin, byte? Noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Cacphongkham_TheoBacsi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idkhoa", Idkhoa, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x060028D0 RID: 10448 RVA: 0x00099418 File Offset: 0x00097618
		public static StoredProcedure DmucLaydanhsachChidinhclsChitiet(int? All, int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Chidinhcls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028D1 RID: 10449 RVA: 0x00099494 File Offset: 0x00097694
		public static StoredProcedure DmucLaydanhsachChidinhclsChitietTheoID(int? iddichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Chidinhcls_Chitiet_TheoID", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028D2 RID: 10450 RVA: 0x000994E8 File Offset: 0x000976E8
		public static StoredProcedure DmucLaydanhsachLoaithuoc(string manhomthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Loaithuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@manhomthuoc", manhomthuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028D3 RID: 10451 RVA: 0x0009953C File Offset: 0x0009773C
		public static StoredProcedure DmucLaydanhsachNhanvien(string maloainhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Nhanvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maloainhanvien", maloainhanvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028D4 RID: 10452 RVA: 0x00099590 File Offset: 0x00097790
		public static StoredProcedure DmucLaydanhsachNhanvienTiepdon()
		{
			return new StoredProcedure("Dmuc_Laydanhsach_Nhanvien_Tiepdon", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x000995C0 File Offset: 0x000977C0
		public static StoredProcedure DmucLaydanhsachNoikcbbd(string ClinicCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Noikcbbd", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ClinicCode", ClinicCode, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x00099614 File Offset: 0x00097814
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

		// Token: 0x060028D7 RID: 10455 RVA: 0x000996FC File Offset: 0x000978FC
		public static StoredProcedure DmucLaydanhsachTnv()
		{
			return new StoredProcedure("Dmuc_Laydanhsach_Tnv", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x0009972C File Offset: 0x0009792C
		public static StoredProcedure DmucLaydanhsachVungkhaosat(int? iddichvu, int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsach_Vungkhaosat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvu", iddichvu, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x000997A8 File Offset: 0x000979A8
		public static StoredProcedure DmucLaydanhsachbenhvien(string mabenhvien, string tenbenhvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsachbenhvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@mabenhvien", mabenhvien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tenbenhvien", tenbenhvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x00099824 File Offset: 0x00097A24
		public static StoredProcedure DmucLaydanhsachthuoctrongkho(int? idkho, string KieuThuocVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydanhsachthuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x000998A0 File Offset: 0x00097AA0
		public static StoredProcedure DmucLaydmucDangbaochethuoc()
		{
			return new StoredProcedure("Dmuc_Laydmuc_Dangbaochethuoc", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x000998D0 File Offset: 0x00097AD0
		public static StoredProcedure DmucLaydsachKieukham(string MADTUONG, int? DepartmentID, decimal? Dongia)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydsach_Kieukham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_DTUONG", MADTUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Dongia", Dongia, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x060028DD RID: 10461 RVA: 0x00099970 File Offset: 0x00097B70
		public static StoredProcedure DmucLaydsachPhongkham(string MADTUONG, int? DepartmentID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydsach_Phongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_DTUONG", MADTUONG, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028DE RID: 10462 RVA: 0x000999EC File Offset: 0x00097BEC
		public static StoredProcedure DmucLaydulieuQhedichvuclsIn(int? type)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydulieu_Qhedichvucls_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@type", type, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028DF RID: 10463 RVA: 0x00099A40 File Offset: 0x00097C40
		public static StoredProcedure DmucLaydulieudanhmuchung(string LOAI, string nhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laydulieudanhmuchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LOAI", LOAI, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhanvien", nhanvien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028E0 RID: 10464 RVA: 0x00099ABC File Offset: 0x00097CBC
		public static StoredProcedure DmucLaythongtinDvuKcb(string MaDtuong, string MAKHOATHIEN, string MaDVKCB, decimal? Dongia)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Laythongtin_Dvu_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MaDtuong", MaDtuong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaDV_KCB", MaDVKCB, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Dongia", Dongia, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x060028E1 RID: 10465 RVA: 0x00099B80 File Offset: 0x00097D80
		public static StoredProcedure DmucTimkiemChidinhclsChitiet(string lstIdDichvu, string lstDIChitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Timkiem_Chidinhcls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdDichvu", lstIdDichvu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lstDIChitiet", lstDIChitiet, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028E2 RID: 10466 RVA: 0x00099BFC File Offset: 0x00097DFC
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

		// Token: 0x060028E3 RID: 10467 RVA: 0x00099D34 File Offset: 0x00097F34
		public static StoredProcedure DmucXoadanhmucDichvuclsChitiet(int? IdChitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Dmuc_Xoadanhmuc_Dichvucls_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdChitietdichvu", IdChitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028E4 RID: 10468 RVA: 0x00099D88 File Offset: 0x00097F88
		public static StoredProcedure DonthuocKiemtraxacnhanthuocTrongdon(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Kiemtraxacnhanthuoc_Trongdon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060028E5 RID: 10469 RVA: 0x00099DDC File Offset: 0x00097FDC
		public static StoredProcedure DonthuocLaychitietCapphat(int? PresID, int? IDKHO, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laychitiet_Capphat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Pres_ID", PresID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028E6 RID: 10470 RVA: 0x00099E7C File Offset: 0x0009807C
		public static StoredProcedure DonthuocLaythongtinDein(int? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dein", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresID", PresID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028E7 RID: 10471 RVA: 0x00099ED0 File Offset: 0x000980D0
		public static StoredProcedure DonthuocLaythongtinDeinOld(int? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dein_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresID", PresID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028E8 RID: 10472 RVA: 0x00099F24 File Offset: 0x00098124
		public static StoredProcedure DonthuocLaythongtinDexem(long? PresID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Laythongtin_Dexem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Pres_ID", PresID, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060028E9 RID: 10473 RVA: 0x00099F78 File Offset: 0x00098178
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

		// Token: 0x060028EA RID: 10474 RVA: 0x0009A08C File Offset: 0x0009828C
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

		// Token: 0x060028EB RID: 10475 RVA: 0x0009A1A0 File Offset: 0x000983A0
		public static StoredProcedure DonthuocXoaChitiet(int? PresDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Xoa_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresDetailId", PresDetailId, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028EC RID: 10476 RVA: 0x0009A1F4 File Offset: 0x000983F4
		public static StoredProcedure DonthuocXoaChitietNew(string PresDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Donthuoc_Xoa_Chitiet_New", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PresDetailId", PresDetailId, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028ED RID: 10477 RVA: 0x0009A248 File Offset: 0x00098448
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

		// Token: 0x060028EE RID: 10478 RVA: 0x0009A330 File Offset: 0x00098530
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

		// Token: 0x060028EF RID: 10479 RVA: 0x0009A41C File Offset: 0x0009861C
		public static StoredProcedure DtAdduserobject()
		{
			return new StoredProcedure("dt_adduserobject", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060028F0 RID: 10480 RVA: 0x0009A44C File Offset: 0x0009864C
		public static StoredProcedure DtAdduserobjectVcs(string vchProperty)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_adduserobject_vcs", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchProperty", vchProperty, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028F1 RID: 10481 RVA: 0x0009A4A0 File Offset: 0x000986A0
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

		// Token: 0x060028F2 RID: 10482 RVA: 0x0009A648 File Offset: 0x00098848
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

		// Token: 0x060028F3 RID: 10483 RVA: 0x0009A7F4 File Offset: 0x000989F4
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

		// Token: 0x060028F4 RID: 10484 RVA: 0x0009A92C File Offset: 0x00098B2C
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

		// Token: 0x060028F5 RID: 10485 RVA: 0x0009AA68 File Offset: 0x00098C68
		public static StoredProcedure DtDisplayoaerror(int? iObject, int? iresult)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_displayoaerror", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@iObject", iObject, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iresult", iresult, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028F6 RID: 10486 RVA: 0x0009AAE4 File Offset: 0x00098CE4
		public static StoredProcedure DtDisplayoaerrorU(int? iObject, int? iresult)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_displayoaerror_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@iObject", iObject, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@iresult", iresult, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028F7 RID: 10487 RVA: 0x0009AB60 File Offset: 0x00098D60
		public static StoredProcedure DtDroppropertiesbyid(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_droppropertiesbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028F8 RID: 10488 RVA: 0x0009ABD8 File Offset: 0x00098DD8
		public static StoredProcedure DtDropuserobjectbyid(int? id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_dropuserobjectbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060028F9 RID: 10489 RVA: 0x0009AC2C File Offset: 0x00098E2C
		public static StoredProcedure DtGenerateansiname(string name)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_generateansiname", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@name", DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FA RID: 10490 RVA: 0x0009AC80 File Offset: 0x00098E80
		public static StoredProcedure DtGetobjwithprop(string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getobjwithprop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@value", valueX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FB RID: 10491 RVA: 0x0009ACF8 File Offset: 0x00098EF8
		public static StoredProcedure DtGetobjwithpropU(string propertyX, string uvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getobjwithprop_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@uvalue", uvalue, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FC RID: 10492 RVA: 0x0009AD70 File Offset: 0x00098F70
		public static StoredProcedure DtGetpropertiesbyid(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FD RID: 10493 RVA: 0x0009ADE8 File Offset: 0x00098FE8
		public static StoredProcedure DtGetpropertiesbyidU(int? id, string propertyX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0009AE60 File Offset: 0x00099060
		public static StoredProcedure DtGetpropertiesbyidVcs(int? id, string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_vcs", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddOutputParameter("@value", DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x060028FF RID: 10495 RVA: 0x0009AEFC File Offset: 0x000990FC
		public static StoredProcedure DtGetpropertiesbyidVcsU(int? id, string propertyX, string valueX)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_getpropertiesbyid_vcs_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddOutputParameter("@value", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002900 RID: 10496 RVA: 0x0009AF9C File Offset: 0x0009919C
		public static StoredProcedure DtIsundersourcecontrol(string vchLoginName, string vchPassword, int? iWhoToo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_isundersourcecontrol", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@iWhoToo", iWhoToo, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002901 RID: 10497 RVA: 0x0009B03C File Offset: 0x0009923C
		public static StoredProcedure DtIsundersourcecontrolU(string vchLoginName, string vchPassword, int? iWhoToo)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_isundersourcecontrol_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@iWhoToo", iWhoToo, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0009B0DC File Offset: 0x000992DC
		public static StoredProcedure DtRemovefromsourcecontrol()
		{
			return new StoredProcedure("dt_removefromsourcecontrol", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002903 RID: 10499 RVA: 0x0009B10C File Offset: 0x0009930C
		public static StoredProcedure DtSetpropertybyid(int? id, string propertyX, string valueX, byte[] lvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_setpropertybyid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@value", valueX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@lvalue", lvalue, DbType.Binary, null, null);
			return storedProcedure;
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0009B1D0 File Offset: 0x000993D0
		public static StoredProcedure DtSetpropertybyidU(int? id, string propertyX, string uvalue, byte[] lvalue)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_setpropertybyid_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id", id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@property", propertyX, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@uvalue", uvalue, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@lvalue", lvalue, DbType.Binary, null, null);
			return storedProcedure;
		}

		// Token: 0x06002905 RID: 10501 RVA: 0x0009B294 File Offset: 0x00099494
		public static StoredProcedure DtValidateloginparams(string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_validateloginparams", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06002906 RID: 10502 RVA: 0x0009B30C File Offset: 0x0009950C
		public static StoredProcedure DtValidateloginparamsU(string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_validateloginparams_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002907 RID: 10503 RVA: 0x0009B388 File Offset: 0x00099588
		public static StoredProcedure DtVcsenabled()
		{
			return new StoredProcedure("dt_vcsenabled", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002908 RID: 10504 RVA: 0x0009B3B8 File Offset: 0x000995B8
		public static StoredProcedure DtVerstamp006()
		{
			return new StoredProcedure("dt_verstamp006", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002909 RID: 10505 RVA: 0x0009B3E8 File Offset: 0x000995E8
		public static StoredProcedure DtWhocheckedout(string chObjectType, string vchObjectName, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_whocheckedout", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x0600290A RID: 10506 RVA: 0x0009B4AC File Offset: 0x000996AC
		public static StoredProcedure DtWhocheckedoutU(string chObjectType, string vchObjectName, string vchLoginName, string vchPassword)
		{
			StoredProcedure storedProcedure = new StoredProcedure("dt_whocheckedout_u", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@chObjectType", chObjectType, DbType.AnsiStringFixedLength, null, null);
			storedProcedure.Command.AddParameter("@vchObjectName", vchObjectName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchLoginName", vchLoginName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@vchPassword", vchPassword, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600290B RID: 10507 RVA: 0x0009B574 File Offset: 0x00099774
		public static StoredProcedure GetViewDataInDepartment(int? deparmentid)
		{
			StoredProcedure storedProcedure = new StoredProcedure("GetViewDataInDepartment", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@deparmentid", deparmentid, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600290C RID: 10508 RVA: 0x0009B5C8 File Offset: 0x000997C8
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

		// Token: 0x0600290D RID: 10509 RVA: 0x0009B6DC File Offset: 0x000998DC
		public static StoredProcedure HinhanhLaydanhsachDichvucls(int? All)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_Laydanhsach_Dichvucls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@All", All, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600290E RID: 10510 RVA: 0x0009B730 File Offset: 0x00099930
		public static StoredProcedure HinhanhLaydanhsachMauKQtheoDichvuCLS(int? IdChitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_LaydanhsachMauKQtheoDichvuCLS", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdChitietdichvu", IdChitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600290F RID: 10511 RVA: 0x0009B784 File Offset: 0x00099984
		public static StoredProcedure HinhanhTimkiemVungkhaosat(int? iddichvuchitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hinhanh_Timkiem_Vungkhaosat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_dichvuchitiet", iddichvuchitiet, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002910 RID: 10512 RVA: 0x0009B7D8 File Offset: 0x000999D8
		public static StoredProcedure HinhanhTimkiembnhan(int? idbenhnhan, string maluotkham, string tenbenhnhan, byte? trangthaixacnhan, string tungay, string denngay, int? iddoituongkcb, int? idgioitinh)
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
			return storedProcedure;
		}

		// Token: 0x06002911 RID: 10513 RVA: 0x0009B938 File Offset: 0x00099B38
		public static StoredProcedure HisLisCapnhatdulieuchuyensangLis(string lstIdchidinhchitiet, byte? tthaimoi, byte? tthaicu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_CapnhatdulieuchuyensangLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchidinhchitiet", lstIdchidinhchitiet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@tthai_moi", tthaimoi, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_cu", tthaicu, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002912 RID: 10514 RVA: 0x0009B9D4 File Offset: 0x00099BD4
		public static StoredProcedure HislisChuyendulieusanglis(string lstIdchidinhchitiet)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HISLIS_CHUYENDULIEUSANGLIS", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchidinhchitiet", lstIdchidinhchitiet, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002913 RID: 10515 RVA: 0x0009BA28 File Offset: 0x00099C28
		public static StoredProcedure HisLisLaydulieuCapnhatketquatuLis(string maluotkham, string machidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_LaydulieuCapnhatketquatuLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002914 RID: 10516 RVA: 0x0009BAA4 File Offset: 0x00099CA4
		public static StoredProcedure HisLisLaydulieuchuyensangLis(string Ngaychidinh, long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HisLis_LaydulieuchuyensangLis", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaychidinh", Ngaychidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002915 RID: 10517 RVA: 0x0009BB44 File Offset: 0x00099D44
		public static StoredProcedure HislisNhanketqua(string maluotkham, string machidinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("HISLIS_NHANKETQUA", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002916 RID: 10518 RVA: 0x0009BBC0 File Offset: 0x00099DC0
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

		// Token: 0x06002917 RID: 10519 RVA: 0x0009BD08 File Offset: 0x00099F08
		public static StoredProcedure HoadonLaydanhsachquyenhoadon()
		{
			return new StoredProcedure("Hoadon_Laydanhsachquyenhoadon", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002918 RID: 10520 RVA: 0x0009BD38 File Offset: 0x00099F38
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

		// Token: 0x06002919 RID: 10521 RVA: 0x0009BEA4 File Offset: 0x0009A0A4
		public static StoredProcedure HoadondoLaydanhsachHoadonDacapphatTheouser(string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadondo_Laydanhsach_Hoadon_Dacapphat_Theouser", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600291A RID: 10522 RVA: 0x0009BEF8 File Offset: 0x0009A0F8
		public static StoredProcedure HoadondoLaythongtinhoadonTheothanhtoan(decimal? PaymentID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Hoadondo_Laythongtinhoadon_Theothanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Payment_ID", PaymentID, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x0600291B RID: 10523 RVA: 0x0009BF4C File Offset: 0x0009A14C
		public static StoredProcedure KcbBaocaomiengiam(int? idnhanvienthanhtoan, string tungay, string denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_baocaomiengiam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_nhanvien_thanhtoan", idnhanvienthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600291C RID: 10524 RVA: 0x0009BFEC File Offset: 0x0009A1EC
		public static StoredProcedure KcbGoidichvuXoachitiet(long? AssignDetailId)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Goidichvu_Xoachitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@AssignDetailId", AssignDetailId, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600291D RID: 10525 RVA: 0x0009C040 File Offset: 0x0009A240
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

		// Token: 0x0600291E RID: 10526 RVA: 0x0009C124 File Offset: 0x0009A324
		public static StoredProcedure KcbKiemtrathanhtoanhetDoituongDVTruockhinhapvien(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_KiemtrathanhtoanhetDoituongDV_Truockhinhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600291F RID: 10527 RVA: 0x0009C1A0 File Offset: 0x0009A3A0
		public static StoredProcedure KcbLaydanhsachdangkyphongkhamTheoIdCode(string PatientCode, long? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laydanhsachdangkyphongkham_Theo_Id_Code", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002920 RID: 10528 RVA: 0x0009C218 File Offset: 0x0009A418
		public static StoredProcedure KcbLayIdDoituongKCBHientai(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_LayId_DoituongKCB_hientai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002921 RID: 10529 RVA: 0x0009C294 File Offset: 0x0009A494
		public static StoredProcedure KcbLaythongtinBenhnhan(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002922 RID: 10530 RVA: 0x0009C2E8 File Offset: 0x0009A4E8
		public static StoredProcedure KcbLaythongtinLichsuDoituongKcb(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Lichsu_Doituong_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002923 RID: 10531 RVA: 0x0009C364 File Offset: 0x0009A564
		public static StoredProcedure KcbLaythongtinNoikcbbd(string ClinicCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtin_Noikcbbd", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ClinicCode", ClinicCode, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06002924 RID: 10532 RVA: 0x0009C3B8 File Offset: 0x0009A5B8
		public static StoredProcedure KcbLaythongtinthuocKetquacls(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Laythongtinthuoc_Ketquacls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002925 RID: 10533 RVA: 0x0009C434 File Offset: 0x0009A634
		public static StoredProcedure KcbLichsukcbLaythongtinnoitrugannhat(string Maluotkham, long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Laythongtinnoitrugannhat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idkham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002926 RID: 10534 RVA: 0x0009C4B0 File Offset: 0x0009A6B0
		public static StoredProcedure KcbLichsukcbLuotkham(int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Luotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002927 RID: 10535 RVA: 0x0009C504 File Offset: 0x0009A704
		public static StoredProcedure KcbLichsukcbTimkiembenhnhan(string tungay, string denngay, string maluotkham, int? idbenhnhan, string tenBenhnhan, string matheBHYT, int? idBacsikham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Timkiembenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@tungay", tungay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@denngay", denngay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tenBenhnhan", tenBenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@matheBHYT", matheBHYT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBacsikham", idBacsikham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002928 RID: 10536 RVA: 0x0009C640 File Offset: 0x0009A840
		public static StoredProcedure KcbLichsukcbTimkiemphongkham(string Maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Lichsukcb_Timkiemphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002929 RID: 10537 RVA: 0x0009C694 File Offset: 0x0009A894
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

		// Token: 0x0600292A RID: 10538 RVA: 0x0009C7A8 File Offset: 0x0009A9A8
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

		// Token: 0x0600292B RID: 10539 RVA: 0x0009C890 File Offset: 0x0009AA90
		public static StoredProcedure KcbSinhmaBenhanBacninh(string loaibenhan, string MABENHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_sinhma_benhan_bacninh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@loaibenhan", loaibenhan, DbType.String, null, null);
			storedProcedure.Command.AddOutputParameter("@MABENHAN", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600292C RID: 10540 RVA: 0x0009C908 File Offset: 0x0009AB08
		public static StoredProcedure KcbThamkhamCappnhatBsyKham(int? ExamID, string PatientCode, int? PatientID, int? IDBsyCD)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Cappnhat_Bsy_Kham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Exam_ID", ExamID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_Bsy_CD", IDBsyCD, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600292D RID: 10541 RVA: 0x0009C9D0 File Offset: 0x0009ABD0
		public static StoredProcedure KcbThamkhamDulieuTiemchungTheoBenhnhan(long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Dulieu_Tiemchung_TheoBenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600292E RID: 10542 RVA: 0x0009CA24 File Offset: 0x0009AC24
		public static StoredProcedure KcbThamkhamInphieuhenBenhnhan(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_Inphieuhen_benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600292F RID: 10543 RVA: 0x0009CAA0 File Offset: 0x0009ACA0
		public static StoredProcedure KcbThamkhamLaydanhsachBnhanChokham(DateTime? regFrom, DateTime? regTo, string patientName, int? Status, int? SoPhieu, int? DepartmentID, string KieuKham, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydanhsach_Bnhan_Chokham", DataService.GetInstance("ORM"), "dbo");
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

		// Token: 0x06002930 RID: 10544 RVA: 0x0009CC0C File Offset: 0x0009AE0C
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

		// Token: 0x06002931 RID: 10545 RVA: 0x0009CD78 File Offset: 0x0009AF78
		public static StoredProcedure KcbThamkhamLaydanhsachcacphongkham(string MAKHOATHIEN, string MAPHONGTHIEN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydanhsachcacphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_PHONG_THIEN", MAPHONGTHIEN, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002932 RID: 10546 RVA: 0x0009CDF4 File Offset: 0x0009AFF4
		public static StoredProcedure KcbThamkhamLaydulieuInphieuCls(string machidinh, string NhomInCls, string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydulieu_Inphieu_Cls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomInCls", NhomInCls, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002933 RID: 10547 RVA: 0x0009CEBC File Offset: 0x0009B0BC
		public static StoredProcedure KcbThamkhamLaydulieuInphieuTtatDtriNgoaitru(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laydulieu_Inphieu_Ttat_Dtri_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x0009CF10 File Offset: 0x0009B110
		public static StoredProcedure KcbThamkhamLayketquacls(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Layketquacls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002935 RID: 10549 RVA: 0x0009CF64 File Offset: 0x0009B164
		public static StoredProcedure KcbThamkhamLaythongtinBenhanNgoaitru(string MABENHNHAN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtin_Benhan_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MA_BENH_NHAN", MABENHNHAN, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06002936 RID: 10550 RVA: 0x0009CFB8 File Offset: 0x0009B1B8
		public static StoredProcedure KcbThamkhamLaythongtinBenhnhankcb(string maluotkham, int? PatientID, int? RegID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtin_Benhnhankcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Reg_ID", RegID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002937 RID: 10551 RVA: 0x0009D058 File Offset: 0x0009B258
		public static StoredProcedure KcbThamkhamLaythongtinInphieutomtat(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("kcb_thamkham_laythongtin_inphieutomtat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002938 RID: 10552 RVA: 0x0009D0AC File Offset: 0x0009B2AC
		public static StoredProcedure KcbThamkhamLaythongtinclsInphieuChung(int? idchidinh, int? ServicePrintType)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Inphieu_Chung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chidinh", idchidinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ServicePrintType", ServicePrintType, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x0009D128 File Offset: 0x0009B328
		public static StoredProcedure KcbThamkhamLaythongtinclsInphieuTach(string machidinh, string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Inphieu_Tach", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_chidinh", machidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x0009D1C8 File Offset: 0x0009B3C8
		public static StoredProcedure KcbThamkhamLaythongtinclsThuocTheolankham(int? IdBenhnhan, string Maluotkham, int? IdKham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Laythongtincls_Thuoc_Theolankham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IdKham", IdKham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x0009D268 File Offset: 0x0009B468
		public static StoredProcedure KcbThamkhamPhieuchuyenvien(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Phieuchuyenvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x0009D2BC File Offset: 0x0009B4BC
		public static StoredProcedure KcbThamkhamSinhlaimachidinhcls(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Sinhlaimachidinhcls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600293D RID: 10557 RVA: 0x0009D388 File Offset: 0x0009B588
		public static StoredProcedure KcbThamkhamSinhmachidinhcls(DateTime? DatetimeX, string MAKHOATHIEN, int? MINSTT, int? MAXSTT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Sinhmachidinhcls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MIN_STT", MINSTT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MAX_STT", MAXSTT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x0009D454 File Offset: 0x0009B654
		public static StoredProcedure KcbThamkhamTimkiemBnhanSaukhinhapmabn(string PatientCODE, int? DepartmentId, string MaKhoaThucHien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Timkiem_Bnhan_Saukhinhapmabn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCODE", PatientCODE, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DepartmentId", DepartmentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600293F RID: 10559 RVA: 0x0009D4F4 File Offset: 0x0009B6F4
		public static StoredProcedure KcbThamkhamTimkiembenhnhan(string PatientCode, int? DepartmentId, byte? Noitru, int? Locked)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thamkham_Timkiembenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PatientCode", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@DepartmentId", DepartmentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Locked", Locked, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x0009D5B8 File Offset: 0x0009B7B8
		public static StoredProcedure KcbThanhtoanChot(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Chot", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x0009D658 File Offset: 0x0009B858
		public static StoredProcedure KcbThanhtoanChotvet(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Chotvet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002942 RID: 10562 RVA: 0x0009D6F8 File Offset: 0x0009B8F8
		public static StoredProcedure KcbThanhtoanChuyencls(string Ngaychidinh, long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_thanhtoan_chuyencls", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngaychidinh", Ngaychidinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002943 RID: 10563 RVA: 0x0009D798 File Offset: 0x0009B998
		public static StoredProcedure KcbThanhtoanHuychot(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Huychot", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x0009D838 File Offset: 0x0009BA38
		public static StoredProcedure KcbThanhtoanHuychotvet(string ngaychot, string ngaythanhtoan, string UserName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Huychotvet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ngay_chot", ngaychot, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_thanhtoan", ngaythanhtoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@UserName", UserName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002945 RID: 10565 RVA: 0x0009D8D8 File Offset: 0x0009BAD8
		public static StoredProcedure KcbThanhtoanKiemtraHuyThanhtoan(long? IdThanhtoan, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_KiemtraHuyThanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002946 RID: 10566 RVA: 0x0009D94C File Offset: 0x0009BB4C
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

		// Token: 0x06002947 RID: 10567 RVA: 0x0009DB28 File Offset: 0x0009BD28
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

		// Token: 0x06002948 RID: 10568 RVA: 0x0009DC38 File Offset: 0x0009BE38
		public static StoredProcedure KcbThanhtoanLaydichvukcbChuathanhtoan(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydichvukcb_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002949 RID: 10569 RVA: 0x0009DCB4 File Offset: 0x0009BEB4
		public static StoredProcedure KcbThanhtoanLaydulieuphanbothanhtoanTheoPTTT(int? idthanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydulieuphanbothanhtoan_theoPTTT", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600294A RID: 10570 RVA: 0x0009DD08 File Offset: 0x0009BF08
		public static StoredProcedure KcbThanhtoanLaydulieuthanhtoanChitiet(int? idthanhtoan, string maluotkham, int? idbenhnhan, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laydulieuthanhtoan_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x0600294B RID: 10571 RVA: 0x0009DDCC File Offset: 0x0009BFCC
		public static StoredProcedure KcbThanhtoanLaythongtinBenhnhanThanhtoanTheomalankham(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Benhnhan_Thanhtoan_Theomalankham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600294C RID: 10572 RVA: 0x0009DE48 File Offset: 0x0009C048
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiBhyt(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Bhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x0009DEE8 File Offset: 0x0009C0E8
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiDv(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Dv", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x0009DF88 File Offset: 0x0009C188
		public static StoredProcedure KcbThanhtoanLaythongtinInbienlaiDvOld(long? idthanhtoan, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inbienlai_Dv_Old", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600294F RID: 10575 RVA: 0x0009E028 File Offset: 0x0009C228
		public static StoredProcedure KcbThanhtoanLaythongtinInphieuDichvu(int? idthanhtoan, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inphieu_Dichvu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thanhtoan", idthanhtoan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002950 RID: 10576 RVA: 0x0009E0C8 File Offset: 0x0009C2C8
		public static StoredProcedure KcbThanhtoanLaythongtinInphieuchi(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtin_Inphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002951 RID: 10577 RVA: 0x0009E11C File Offset: 0x0009C31C
		public static StoredProcedure KcbThanhtoanLaythongtinchitietTheoid(int? PaymentId, byte? kieuthanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtinchitiet_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Payment_Id", PaymentId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieuthanhtoan", kieuthanhtoan, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002952 RID: 10578 RVA: 0x0009E194 File Offset: 0x0009C394
		public static StoredProcedure KcbThanhtoanLaythongtindvuChuathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus, string MAKHOATHIEN, string MADOITUONG)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtindvu_Chuathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MA_KHOA_THIEN", MAKHOATHIEN, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MA_DOI_TUONG", MADOITUONG, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002953 RID: 10579 RVA: 0x0009E280 File Offset: 0x0009C480
		public static StoredProcedure KcbThanhtoanLaythongtindvuDathanhtoan(string maluotkham, int? idbenhnhan, int? HosStatus)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtindvu_Dathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Hos_Status", HosStatus, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002954 RID: 10580 RVA: 0x0009E320 File Offset: 0x0009C520
		public static StoredProcedure KcbThanhtoanLaythongtinphieuchi(long? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Thanhtoan_Laythongtinphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002955 RID: 10581 RVA: 0x0009E374 File Offset: 0x0009C574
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

		// Token: 0x06002956 RID: 10582 RVA: 0x0009E6B0 File Offset: 0x0009C8B0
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

		// Token: 0x06002957 RID: 10583 RVA: 0x0009E79C File Offset: 0x0009C99C
		public static StoredProcedure KcbTiemchungPhieuhen(long? idBenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiemchung_Phieuhen", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002958 RID: 10584 RVA: 0x0009E818 File Offset: 0x0009CA18
		public static StoredProcedure KcbTiepdonInphieukcb(int? RegID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Inphieukcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Reg_ID", RegID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002959 RID: 10585 RVA: 0x0009E86C File Offset: 0x0009CA6C
		public static StoredProcedure KcbTiepdonLaychidinhclsKhongquaphongkham(string PatientCode, int? PatientID, int? ExamID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laychidinhcls_Khongquaphongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Exam_ID", ExamID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600295A RID: 10586 RVA: 0x0009E90C File Offset: 0x0009CB0C
		public static StoredProcedure KcbTiepdonLaydsachBnhanchokham(DateTime? sDatetime, string makhoathien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laydsach_Bnhanchokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@sDatetime", sDatetime, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@makhoathien", makhoathien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600295B RID: 10587 RVA: 0x0009E98C File Offset: 0x0009CB8C
		public static StoredProcedure KcbTiepdonLaysothutuKcb(int? DepartmentID, DateTime? InputDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Laysothutu_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Input_Date", InputDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x0600295C RID: 10588 RVA: 0x0009EA0C File Offset: 0x0009CC0C
		public static StoredProcedure KcbTiepdonTimkiemBenhnhan(string FromDate, string ToDate, int? ObjectTypeID, int? HosStatus, string PatientName, int? PatientID, string PatientCode, string CMT, string PHONE, string MAKHOATHIEN, byte? cachtao, byte? trangthainoitru, string loaiBN)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Tiepdon_Timkiem_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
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

		// Token: 0x0600295D RID: 10589 RVA: 0x0009EC2C File Offset: 0x0009CE2C
		public static StoredProcedure KcbTimkiemBenhnhan(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiem_Benhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600295E RID: 10590 RVA: 0x0009EC80 File Offset: 0x0009CE80
		public static StoredProcedure KcbTimkiembenhnhantheomathebhyt(string MATHEBHYT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiembenhnhantheomathebhyt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@MATHEBHYT", MATHEBHYT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600295F RID: 10591 RVA: 0x0009ECD4 File Offset: 0x0009CED4
		public static StoredProcedure KcbTimkiembenhnhantheosocmt(string CMT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_Timkiembenhnhantheosocmt", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@CMT", CMT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002960 RID: 10592 RVA: 0x0009ED28 File Offset: 0x0009CF28
		public static StoredProcedure KcbUnLockObject(string Maluotkham, string lockedby)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Kcb_UnLock_Object", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@locked_by", lockedby, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002961 RID: 10593 RVA: 0x0009EDA4 File Offset: 0x0009CFA4
		public static StoredProcedure KetnoiLayChiDinhXetNgiemNew(string IdChiDinh)
		{
			StoredProcedure storedProcedure = new StoredProcedure("KETNOI_LayChiDinhXetNgiem_new", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_ChiDinh", IdChiDinh, DbType.AnsiString, null, null);
			return storedProcedure;
		}

		// Token: 0x06002962 RID: 10594 RVA: 0x0009EDF8 File Offset: 0x0009CFF8
		public static StoredProcedure KetnoiLaydanhmucxetnghiem()
		{
			return new StoredProcedure("KETNOI_LAYDANHMUCXETNGHIEM", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x0009EE28 File Offset: 0x0009D028
		public static StoredProcedure LaySTTKham(DateTime? DateTimeX, int? ObjectTypeID, string Thamso)
		{
			StoredProcedure storedProcedure = new StoredProcedure("LaySTTKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DateTime", DateTimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ObjectType_ID", ObjectTypeID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Thamso", Thamso, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x0009EECC File Offset: 0x0009D0CC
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

		// Token: 0x06002965 RID: 10597 RVA: 0x0009EFB4 File Offset: 0x0009D1B4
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

		// Token: 0x06002966 RID: 10598 RVA: 0x0009F168 File Offset: 0x0009D368
		public static StoredProcedure NoitruHuyhoanung(string Maluotkham, long? Idbenhnhan, byte? noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Huyhoanung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idbenhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@noitru", noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x0009F208 File Offset: 0x0009D408
		public static StoredProcedure NoitruHuynhapvien(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Huynhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0009F284 File Offset: 0x0009D484
		public static StoredProcedure NoitruInphieuravien(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("noitru_Inphieuravien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0009F2D8 File Offset: 0x0009D4D8
		public static StoredProcedure NoitruInphieutamung(long? IdTamung)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Inphieutamung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdTamung", IdTamung, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0009F32C File Offset: 0x0009D52C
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

		// Token: 0x0600296B RID: 10603 RVA: 0x0009F418 File Offset: 0x0009D618
		public static StoredProcedure NoitruKiemtraBuongGiuong(int? idkhoanoitru, int? idBuong, int? idgiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Kiemtra_Buong_Giuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_Buong", idBuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x0009F4B8 File Offset: 0x0009D6B8
		public static StoredProcedure NoitruKiemtratrangthaiDonthuocTruockhitonghop(string Maluotkham, long? Idbenhnhan, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Kiemtratrangthai_Donthuoc_Truockhitonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idbenhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x0009F554 File Offset: 0x0009D754
		public static StoredProcedure NoitruKiemtraXoaphieudieutri(int? IdPhieudieutri, int? reval)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_KiemtraXoaphieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@reval", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600296E RID: 10606 RVA: 0x0009F5C8 File Offset: 0x0009D7C8
		public static StoredProcedure NoitruLaydanhsachVtthGoidichvu(int? IdBenhnhan, string Maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydanhsach_Vtth_Goidichvu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600296F RID: 10607 RVA: 0x0009F644 File Offset: 0x0009D844
		public static StoredProcedure NoitruLaydanhsachdonthuocTheophieudieutri(string KieuthuocVT, int? Idphieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydanhsachdonthuoc_Theophieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuthuocVT", KieuthuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idphieudieutri", Idphieudieutri, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002970 RID: 10608 RVA: 0x0009F6C0 File Offset: 0x0009D8C0
		public static StoredProcedure NoitruLaydulieuclsThuocVtthSaochep(int? IdPhieudieutri, string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydulieucls_Thuoc_Vtth_Saochep", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002971 RID: 10609 RVA: 0x0009F760 File Offset: 0x0009D960
		public static StoredProcedure NoitruLaydulieuqheDoituongBuonggiuong(int? idgiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laydulieuqhe_Doituong_Buonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_giuong", idgiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002972 RID: 10610 RVA: 0x0009F7B4 File Offset: 0x0009D9B4
		public static StoredProcedure NoitruLaythongtinInphieunhapvien(string maluotkham, int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtin_Inphieunhapvien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x0009F830 File Offset: 0x0009DA30
		public static StoredProcedure NoitruLaythongtinbenhnhan(string maluotkham, int? IDBenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinbenhnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IDBenhnhan", IDBenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002974 RID: 10612 RVA: 0x0009F8AC File Offset: 0x0009DAAC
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

		// Token: 0x06002975 RID: 10613 RVA: 0x0009F998 File Offset: 0x0009DB98
		public static StoredProcedure NoitruLaythongtinphieudieutriIn(string lstIdPhieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinphieudieutri_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdPhieudieutri", lstIdPhieudieutri, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002976 RID: 10614 RVA: 0x0009F9EC File Offset: 0x0009DBEC
		public static StoredProcedure NoitruLaythongtinvtthTrongoi(int? IdBenhnhan, string Maluotkham, int? Idphieudieutri, int? Idgoi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Laythongtinvtth_Trongoi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdBenhnhan", IdBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Maluotkham", Maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Idphieudieutri", Idphieudieutri, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Idgoi", Idgoi, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002977 RID: 10615 RVA: 0x0009FAB4 File Offset: 0x0009DCB4
		public static StoredProcedure NoitruTaosoravien()
		{
			return new StoredProcedure("Noitru_Taosoravien", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002978 RID: 10616 RVA: 0x0009FAE4 File Offset: 0x0009DCE4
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

		// Token: 0x06002979 RID: 10617 RVA: 0x0009FC44 File Offset: 0x0009DE44
		public static StoredProcedure NoitruTimkiemGiuong(int? DepartmentID, int? RoomID, string BedCode, string BedName)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiem_Giuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_ID", DepartmentID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Room_ID", RoomID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Bed_Code", BedCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Bed_Name", BedName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600297A RID: 10618 RVA: 0x0009FD0C File Offset: 0x0009DF0C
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

		// Token: 0x0600297B RID: 10619 RVA: 0x0009FE94 File Offset: 0x0009E094
		public static StoredProcedure NoitruTimkiembenhnhanTheoid(int? idbuonggiuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiembenhnhan_Theoid", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_buonggiuong", idbuonggiuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600297C RID: 10620 RVA: 0x0009FEE8 File Offset: 0x0009E0E8
		public static StoredProcedure NoitruTimkiembuongTheokhoa(int? idkhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiembuong_Theokhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idkhoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600297D RID: 10621 RVA: 0x0009FF3C File Offset: 0x0009E13C
		public static StoredProcedure NoitruTimkiemgiuongTheobuong(int? idkhoanoitru, int? idbuong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemgiuong_Theobuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idkhoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idbuong", idbuong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600297E RID: 10622 RVA: 0x0009FFB8 File Offset: 0x0009E1B8
		public static StoredProcedure NoitruTimkiemlichsuBuonggiuong(string maluotkham, int? idBenhnhan, string idKhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Timkiemlichsu_Buonggiuong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600297F RID: 10623 RVA: 0x000A0058 File Offset: 0x0009E258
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

		// Token: 0x06002980 RID: 10624 RVA: 0x000A0144 File Offset: 0x0009E344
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

		// Token: 0x06002981 RID: 10625 RVA: 0x000A027C File Offset: 0x0009E47C
		public static StoredProcedure NoitruTongchiphi(string maluotkham, int? idBenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Tongchiphi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idBenhnhan", idBenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002982 RID: 10626 RVA: 0x000A02F8 File Offset: 0x0009E4F8
		public static StoredProcedure NoitruTonghopChiphiRavien(string maluotkham, int? idbenhnhan, byte? laycadulieungoaitruchuathanhtoan, string idKhoanoitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Tonghop_Chiphi_Ravien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@layca_dulieu_ngoaitru_chuathanhtoan", laycadulieungoaitruchuathanhtoan, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@idKhoanoitru", idKhoanoitru, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002983 RID: 10627 RVA: 0x000A03BC File Offset: 0x0009E5BC
		public static StoredProcedure NoitruXoachandoan(string lstIdchandoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Xoachandoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdchandoan", lstIdchandoan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002984 RID: 10628 RVA: 0x000A0410 File Offset: 0x0009E610
		public static StoredProcedure NoitruXoaDinhduong(string lstIdDinhduong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_XoaDinhduong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdDinhduong", lstIdDinhduong, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002985 RID: 10629 RVA: 0x000A0464 File Offset: 0x0009E664
		public static StoredProcedure NoitruXoaphieudieutri(int? IdPhieudieutri)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Noitru_Xoaphieudieutri", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdPhieudieutri", IdPhieudieutri, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002986 RID: 10630 RVA: 0x000A04B8 File Offset: 0x0009E6B8
		public static StoredProcedure QheXoaqhedoituongbhytMaquyenloi(string madoituongbhyt, string maquyenloi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qhe_Xoaqhedoituongbhyt_Maquyenloi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@madoituongbhyt", madoituongbhyt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maquyenloi", maquyenloi, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002987 RID: 10631 RVA: 0x000A0534 File Offset: 0x0009E734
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

		// Token: 0x06002988 RID: 10632 RVA: 0x000A0670 File Offset: 0x0009E870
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

		// Token: 0x06002989 RID: 10633 RVA: 0x000A0754 File Offset: 0x0009E954
		public static StoredProcedure QmsLaydanhsachbenhnhanchokham(string DepartmentCode, string MaKhoaThucHien, int? SoLuongBanGhi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_Laydanhsachbenhnhanchokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Department_Code", DepartmentCode, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MaKhoaThucHien", MaKhoaThucHien, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@SoLuongBanGhi", SoLuongBanGhi, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600298A RID: 10634 RVA: 0x000A07F4 File Offset: 0x0009E9F4
		public static StoredProcedure QmsLayDanhsachbuongkham(int? idKhoaKcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LayDanhsachbuongkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idKhoaKcb", idKhoaKcb, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600298B RID: 10635 RVA: 0x000A0848 File Offset: 0x0009EA48
		public static StoredProcedure QmsLaydulieu()
		{
			return new StoredProcedure("Qms_Laydulieu", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x000A0878 File Offset: 0x0009EA78
		public static StoredProcedure QmsLayMaxSTTKham(int? idkhoaphong, int? idphongkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LayMaxSTT_Kham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoaphong", idkhoaphong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_phongkham", idphongkham, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x000A08F4 File Offset: 0x0009EAF4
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

		// Token: 0x0600298E RID: 10638 RVA: 0x000A0A68 File Offset: 0x0009EC68
		public static StoredProcedure QmsLaysoQMSGoilai(string maquay, string makhoakcb, int? loaiqms)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Qms_LaysoQMS_Goilai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maquay", maquay, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@makhoakcb", makhoakcb, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaiqms", loaiqms, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x0600298F RID: 10639 RVA: 0x000A0B08 File Offset: 0x0009ED08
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

		// Token: 0x06002990 RID: 10640 RVA: 0x000A0D20 File Offset: 0x0009EF20
		public static StoredProcedure QuaythuocLaydanhsachkhachhang(int? idbenhnhan, string patientName, DateTime? Tungay, DateTime? Denngay)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Quaythuoc_Laydanhsachkhachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@patientName", patientName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Tungay", Tungay, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@Denngay", Denngay, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x06002991 RID: 10641 RVA: 0x000A0DF0 File Offset: 0x0009EFF0
		public static StoredProcedure QuaythuocLaydonthuockhachhang(int? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Quaythuoc_Laydonthuockhachhang", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002992 RID: 10642 RVA: 0x000A0E44 File Offset: 0x0009F044
		public static StoredProcedure ResetDuoc()
		{
			return new StoredProcedure("reset_duoc", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002993 RID: 10643 RVA: 0x000A0E74 File Offset: 0x0009F074
		public static StoredProcedure ResetDuocAll()
		{
			return new StoredProcedure("reset_duoc_all", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002994 RID: 10644 RVA: 0x000A0EA4 File Offset: 0x0009F0A4
		public static StoredProcedure ResetKcb()
		{
			return new StoredProcedure("reset_kcb", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000A0ED4 File Offset: 0x0009F0D4
		public static StoredProcedure ResetView()
		{
			return new StoredProcedure("reset_View", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000A0F04 File Offset: 0x0009F104
		public static StoredProcedure SpDmucGetDmucPhikemtheo(short? idkhoakcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_Dmuc_GetDmuc_Phikemtheo", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoakcb", idkhoakcb, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000A0F58 File Offset: 0x0009F158
		public static StoredProcedure SpKcbCapnhatBacsiKham(long? idkham, short? IdBacsikham, byte? loai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_BacsiKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@Id_Bacsikham", IdBacsikham, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@loai", loai, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000A0FF4 File Offset: 0x0009F1F4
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

		// Token: 0x06002999 RID: 10649 RVA: 0x000A1490 File Offset: 0x0009F690
		public static StoredProcedure SpKcbCapnhatChandoanKetluan(long? idchandoan, short? idbacsikham, DateTime? ngaychandoan, string nguoisua, DateTime? ngaysua, long? idphieudieutri, byte? noitru, int? idphongkham, string tenphongkham, string mach, string nhietdo, string huyetap, string nhiptim, string nhiptho, string cannang, string chieucao, string nhommau, string ketluan, string huongdieutri, short? songaydieutri, string trieuchungbandau, string chandoan, string chandoankemtheo, string mabenhchinh, string mabenhphu, string ipmaysua, string tenmaysua, string phanungsautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KL1, byte? KL2, byte? KL3, string ketluannguyennhan, string nhanxet, string chongchidinhkhac, short? songayhen)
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
			storedProcedure.Command.AddParameter("@huong_dieutri", huongdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dieutri", songaydieutri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trieuchung_bandau", trieuchungbandau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_kemtheo", chandoankemtheo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_phu", mabenhphu, DbType.String, null, null);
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
			storedProcedure.Command.AddParameter("@KL1", KL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL2", KL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL3", KL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ketluan_nguyennhan", ketluannguyennhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhan_xet", nhanxet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chongchidinh_khac", chongchidinhkhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_ngayhen", songayhen, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x0600299A RID: 10650 RVA: 0x000A1B34 File Offset: 0x0009FD34
		public static StoredProcedure SpKcbCapnhatChidinh(long? idchidinh, DateTime? ngaychidinh, short? idbacsichidinh, short? idphongchidinh, string nguoisua, DateTime? ngaysua, string machidinh, string ipmaysua, string tenmaysua, string nguoigiaomau, string nguoinhanmau, string motathem, string LastActionName)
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
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000A1D5C File Offset: 0x0009FF5C
		public static StoredProcedure SpKcbCapnhatChitietChidinh(long? idchitietchidinh, int? soluong, DateTime? ngaysua, string nguoisua, string ipmaysua, string tenmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_ChitietChidinh", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietchidinh", idchitietchidinh, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x000A1E74 File Offset: 0x000A0074
		public static StoredProcedure SpKcbCapnhatChitietDonthuoc(long? idchitietdonthuoc, int? soluong, DateTime? ngaysua, string nguoisua, string ipmaysua, string tenmaysua)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000A1F8C File Offset: 0x000A018C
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

		// Token: 0x0600299E RID: 10654 RVA: 0x000A2300 File Offset: 0x000A0500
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

		// Token: 0x0600299F RID: 10655 RVA: 0x000A23E8 File Offset: 0x000A05E8
		public static StoredProcedure SpKcbCapnhatDonthuoc(long? iddonthuoc, string nguoisua, DateTime? ngaysua, string loidanbacsi, DateTime? ngaytaikham, string taikham, string ipmaysua, string tenmaysua)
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
			return storedProcedure;
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000A2554 File Offset: 0x000A0754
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

		// Token: 0x060029A1 RID: 10657 RVA: 0x000A2A5C File Offset: 0x000A0C5C
		public static StoredProcedure SpKcbCapnhatLuotkham(string maluotkham, long? idbenhnhan, DateTime? ngaytiepdon, string nguoitiepdon, int? tuoi, byte? loaituoi, short? iddoituongkcb, string madoituonggia, string madoituongkcb, byte? idloaidoituongkcb, decimal? ptrambhytgoc, decimal? ptrambhyt, string mathebhyt, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? dungtuyen, string CMT, decimal? luongcoban, int? trangthaicapcuu, string trieuchung, short? solankham, string makhoathuchien, string diachi, string diachibhyt, short? idbenhvienden, byte? tthaichuyenden, string noigioithieu, string email, string nhombenhnhan, byte? giaybhyt, string madtuongsinhsong, string ipmaysua, string tenmaysua, long? idlichsudoituongKcb, string kieukham, byte? traKQPhongchuyenmon, byte? traKQFax, byte? traKQMail, byte? traKQEmail, byte? sosanhQCVN, string motathem, DateTime? ngaysua, string nguoisua, string sobenhan)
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
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhom_benhnhan", nhombenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maysua", ipmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maysua", tenmaysua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@kieu_kham", kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@traKQ_Phongchuyenmon", traKQPhongchuyenmon, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Fax", traKQFax, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Mail", traKQMail, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Email", traKQEmail, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@sosanh_QCVN", sosanhQCVN, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_sua", ngaysua, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_sua", nguoisua, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_benh_an", sobenhan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x000A3214 File Offset: 0x000A1414
		public static StoredProcedure SpKcbCapnhatLuotkhamMaluotkham(string maluotkhamMoi, string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Luotkham_Maluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkhamMoi", maluotkhamMoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x000A32B4 File Offset: 0x000A14B4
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

		// Token: 0x060029A4 RID: 10660 RVA: 0x000A33F4 File Offset: 0x000A15F4
		public static StoredProcedure SpKcbCapnhatMaluotkhamLichsudoituongKcb(string maluotkhamMoi, long? idlichsudoituongKcb)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Capnhat_Maluotkham_Lichsudoituong_Kcb", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ma_luotkhamMoi", maluotkhamMoi, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029A5 RID: 10661 RVA: 0x000A3470 File Offset: 0x000A1670
		public static StoredProcedure SpKcbKiemtraDangkySoKCB(long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_DangkySoKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029A6 RID: 10662 RVA: 0x000A34EC File Offset: 0x000A16EC
		public static StoredProcedure SpKcbKiemtraThanhtoanChitietDonthuoc(string idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_Thanhtoan_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x000A3540 File Offset: 0x000A1740
		public static StoredProcedure SpKcbKiemtraTrungMaLuotkham(long? Idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Kiemtra_TrungMaLuotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id_benhnhan", Idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000A35BC File Offset: 0x000A17BC
		public static StoredProcedure SpKcbLaydoituongChitietDonthuoc(long? idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000A3610 File Offset: 0x000A1810
		public static StoredProcedure SpKcbLaydoituongDangkyKCB(long? idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_DangkyKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kham", idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029AA RID: 10666 RVA: 0x000A3664 File Offset: 0x000A1864
		public static StoredProcedure SpKcbLaydoituongDichvuChitiet(int? idchitietdichvu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydoituong_DichvuChitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdichvu", idchitietdichvu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029AB RID: 10667 RVA: 0x000A36B8 File Offset: 0x000A18B8
		public static StoredProcedure SpKcbLayDsachPhikemtheoTheoIdKham(long? idbenhnhan, string maluotkham, long? Idkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_LayDsachPhikemtheo_theoIdKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@Id_kham", Idkham, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029AC RID: 10668 RVA: 0x000A3758 File Offset: 0x000A1958
		public static StoredProcedure SpKcbLaydulieuChandoanKetluanTheoluotkham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydulieu_ChandoanKetluan_Theoluotkham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029AD RID: 10669 RVA: 0x000A37D4 File Offset: 0x000A19D4
		public static StoredProcedure SpKcbLaydulieuChitietDonthuoc(long? idchitietdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Laydulieu_ChitietDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_chitietdonthuoc", idchitietdonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029AE RID: 10670 RVA: 0x000A3828 File Offset: 0x000A1A28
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

		// Token: 0x060029AF RID: 10671 RVA: 0x000A3D54 File Offset: 0x000A1F54
		public static StoredProcedure SpKcbThemmoiChandoanKetluan(long? idchandoan, long? idkham, long? idbenhnhan, string maluotkham, short? idbacsikham, DateTime? ngaychandoan, string nguoitao, DateTime? ngaytao, int? idkhoanoitru, long? idbuonggiuong, short? idbuong, short? idgiuong, long? idphieudieutri, byte? noitru, int? idphongkham, string tenphongkham, string mach, string nhietdo, string huyetap, string nhiptim, string nhiptho, string cannang, string chieucao, string nhommau, string ketluan, string huongdieutri, short? songaydieutri, string trieuchungbandau, string chandoan, string chandoankemtheo, string mabenhchinh, string mabenhphu, string ipmaytao, string tenmaytao, string phanungsautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KL1, byte? KL2, byte? KL3, string ketluannguyennhan, string nhanxet, string chongchidinhkhac, short? songayhen)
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
			storedProcedure.Command.AddParameter("@huong_dieutri", huongdieutri, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@songay_dieutri", songaydieutri, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@trieuchung_bandau", trieuchungbandau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan", chandoan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chandoan_kemtheo", chandoankemtheo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_chinh", mabenhchinh, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mabenh_phu", mabenhphu, DbType.String, null, null);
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
			storedProcedure.Command.AddParameter("@KL1", KL1, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL2", KL2, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@KL3", KL3, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ketluan_nguyennhan", ketluannguyennhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhan_xet", nhanxet, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@chongchidinh_khac", chongchidinhkhac, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_ngayhen", songayhen, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x060029B0 RID: 10672 RVA: 0x000A4500 File Offset: 0x000A2700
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

		// Token: 0x060029B1 RID: 10673 RVA: 0x000A4BA8 File Offset: 0x000A2DA8
		public static StoredProcedure SpKcbThemmoiChitietChidinh(long? idchitietchidinh, long? idkham, long? idchidinh, long? idchidinhchuyengoi, short? iddichvu, int? idchitietdichvu, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? giadanhmuc, string madoituonggia, decimal? dongia, decimal? phuthu, string nguoitao, byte? idloaichidinh, DateTime? ngaytao, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, byte? trangthaihuy, byte? tutuc, byte? loaichietkhau, short? iddoituongkcb, long? idbenhnhan, string maluotkham, int? soluong, byte? trangthai, byte? trangthaibhyt, byte? hienthibaocao, decimal? bhytchitra, decimal? bnhanchitra, long? idthanhtoan, short? idkhoathuchien, short? idphongthuchien, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, short? idbacsithuchien, string nguoithuchien, DateTime? ngaythuchien, string imgPath1, string imgPath2, string imgPath3, string imgPath4, byte? FTPImage, string ketqua, byte? chidinhgoidichvu, byte? nguonthanhtoan, string ipmaytao, string tenmaytao, short? chitieuphantich, string mahoamau, byte? mauuutien, DateTime? ngayhentrakq, short? thetichkhoiluongmau, string tinhtrangmau)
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
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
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
			storedProcedure.Command.AddParameter("@chitieu_phantich", chitieuphantich, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@mahoa_mau", mahoamau, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@mau_uutien", mauuutien, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ngayhen_trakq", ngayhentrakq, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@thetichkhoiluong_mau", thetichkhoiluongmau, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@tinhtrang_mau", tinhtrangmau, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029B2 RID: 10674 RVA: 0x000A5438 File Offset: 0x000A3638
		public static StoredProcedure SpKcbThemmoiChitietDonthuoc(long? idchitietdonthuoc, long? iddonthuoc, long? iddonthuocchuyengoi, long? idbenhnhan, string maluotkham, long? idkham, int? idkho, int? idthuoc, DateTime? ngayhethan, int? soluong, int? sluongsua, int? sluonglinh, decimal? dongia, long? idthuockho, DateTime? ngaynhap, decimal? gianhap, decimal? giaban, decimal? giabhyt, string solo, decimal? vat, string manhacungcap, decimal? phuthu, decimal? phuthudungtuyen, decimal? phuthutraituyen, string motathem, int? soluonghuy, byte? trangthaihuy, string nguoihuy, DateTime? ngayhuy, byte? tutuc, byte? trangthai, byte? trangthaitonghop, DateTime? ngayxacnhan, byte? trangthaibhyt, short? sttin, string madoituonggia, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? bhytchitra, decimal? bnhanchitra, string madoituongkcb, int? idthanhtoan, byte? trangthaithanhtoan, DateTime? ngaythanhtoan, string cachdung, string chidanthem, string donvitinh, string solandung, string soluongdung, byte? trangthaichuyen, DateTime? ngaytao, string nguoitao, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, string kieubiendong, byte? nguonthanhtoan, string ipmaytao, string tenmaytao, byte? dadung, string lydotiemchung, short? nguoitiem, string vitritiem, byte? muithu, DateTime? ngayhenmuiketiep, string phanungsautiem, string xutri, string ketluannguyennhan, string ketqua, DateTime? ngaysudung, string sodky, string soqdinhthau, DateTime? ngaykedon)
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
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@sluong_sua", sluongsua, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@sluong_linh", sluonglinh, DbType.Int32, new int?(0), new int?(10));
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

		// Token: 0x060029B3 RID: 10675 RVA: 0x000A5FC4 File Offset: 0x000A41C4
		public static StoredProcedure SpKcbThemmoiDangkyKCB(long? idkham, long? idbenhnhan, string maluotkham, string madoituonggia, decimal? dongia, decimal? ptrambhytgoc, decimal? ptrambhyt, decimal? bhytchitra, decimal? bnhanchitra, DateTime? ngaydangky, DateTime? ngaytiepdon, decimal? phuthu, short? idphongkham, short? idbacsikham, byte? trangthaithanhtoan, long? idthanhtoan, DateTime? ngaythanhtoan, string nguoithanhtoan, byte? trangthaiin, byte? trangthai, byte? trangthaihuy, short? sttkham, short? iddichvukcb, string tendichvukcb, byte? noitru, string makhoathuchien, byte? tutuc, byte? khamngoaigio, string maphongstt, long? idcha, byte? laphidichvukemtheo, string madoituongkcb, short? iddoituongkcb, byte? idloaidoituongkcb, short? idkhoakcb, string nhombaocao, string nguoichuyen, DateTime? ngaychuyen, string lydochuyen, byte? trangthaichuyen, int? idkieukham, decimal? tilechietkhau, decimal? tienchietkhau, string kieuchietkhau, int? idgoi, byte? tronggoi, byte? nguonthanhtoan, string nguoitao, long? idlichsudoituongKcb, string mathebhyt, string ipmaytao, string tenmaytao, byte? dachidinhcls, byte? dakedonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Themmoi_DangkyKCB", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddOutputParameter("@id_kham", DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@madoituong_gia", madoituonggia, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Currency, new int?(4), new int?(19));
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

		// Token: 0x060029B4 RID: 10676 RVA: 0x000A6804 File Offset: 0x000A4A04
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

		// Token: 0x060029B5 RID: 10677 RVA: 0x000A6C5C File Offset: 0x000A4E5C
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

		// Token: 0x060029B6 RID: 10678 RVA: 0x000A73BC File Offset: 0x000A55BC
		public static StoredProcedure SpKcbThemmoiLuotkham(string maluotkham, long? idbenhnhan, DateTime? ngaytiepdon, string nguoitiepdon, int? tuoi, byte? loaituoi, short? iddoituongkcb, string madoituonggia, string madoituongkcb, byte? idloaidoituongkcb, decimal? ptrambhytgoc, decimal? ptrambhyt, string mathebhyt, DateTime? ngaybatdaubhyt, DateTime? ngayketthucbhyt, string noicapbhyt, string manoicapbhyt, string madoituongbhyt, int? maquyenloi, string noidongtrusokcbbd, string makcbbd, byte? dungtuyen, string CMT, decimal? luongcoban, int? trangthaicapcuu, string trieuchung, byte? hienthibaocao, short? idkhoatiepnhan, short? solankham, int? sttkham, byte? noitru, string makhoathuchien, string diachi, string diachibhyt, short? idbenhvienden, byte? tthaichuyenden, byte? trangthaingoaitru, byte? trangthainoitru, byte? Locked, byte? tthaithopnoitru, byte? tthaithanhtoannoitru, string noigioithieu, string email, string nhombenhnhan, byte? giaybhyt, string madtuongsinhsong, string ipmaytao, string tenmaytao, long? idlichsudoituongKcb, byte? cachtao, string kieukham, byte? traKQPhongchuyenmon, byte? traKQFax, byte? traKQMail, byte? traKQEmail, byte? sosanhQCVN, string motathem, DateTime? ngaytao, string nguoitao, string LastActionName, string sobenhan)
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
			storedProcedure.Command.AddParameter("@trangthai_ngoaitru", trangthaingoaitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@trangthai_noitru", trangthainoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Locked", Locked, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_thop_noitru", tthaithopnoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@tthai_thanhtoannoitru", tthaithanhtoannoitru, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@noi_gioithieu", noigioithieu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@email", email, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@nhom_benhnhan", nhombenhnhan, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@giay_bhyt", giaybhyt, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@madtuong_sinhsong", madtuongsinhsong, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ip_maytao", ipmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ten_maytao", tenmaytao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_lichsu_doituong_Kcb", idlichsudoituongKcb, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@cach_tao", cachtao, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@kieu_kham", kieukham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@traKQ_Phongchuyenmon", traKQPhongchuyenmon, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Fax", traKQFax, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Mail", traKQMail, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@traKQ_Email", traKQEmail, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@sosanh_QCVN", sosanhQCVN, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@mota_them", motathem, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ngay_tao", ngaytao, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@nguoi_tao", nguoitao, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@LastActionName", LastActionName, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@so_benh_an", sobenhan, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029B7 RID: 10679 RVA: 0x000A7D10 File Offset: 0x000A5F10
		public static StoredProcedure SpKcbThemmoiNoitruPhanbuonggiuong(long? id, long? idbenhnhan, int? idkhoachuyen, short? trangthaichuyen, short? idkhoanoitru, string maluotkham, short? idbuong, short? idgiuong, byte? kieugiuong, byte? trangthai, DateTime? ngayvaokhoa, DateTime? ngayketthuc, short? idbacsichidinh, byte? nguonthanhtoan, string nguoitao, DateTime? ngaytao, int? trangthaihuy, DateTime? ngaythanhtoan, int? trangthaithanhtoan, int? duyetbhyt, int? noitru, int? soluong, int? idgia, decimal? dongia, int? tutuc, int? idthanhtoan, int? idkhoaravien, int? trangthairavien, decimal? bhytchitra, decimal? bnhanchitra, int? idgoi, int? tronggoi, int? idnhanvienphangiuong, DateTime? ngayphangiuong, string nguoiphangiuong, decimal? phuthu, int? trangthaixacnhan, string tenhienthi, decimal? giagoc, int? idkham, int? IDBENHLY, int? IDLOAIBG, string KIEUTHUE, decimal? PHUTHUNGOAIGOI, int? idchuyen, int? STT, byte? cachtinhsoluong, byte? cachtinhgia, int? soluonggio, byte? trangthaichotkhoa, byte? khoatonghopchot, long? idlichsudoituongKcb, string mathebhyt)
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
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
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

		// Token: 0x060029B8 RID: 10680 RVA: 0x000A8540 File Offset: 0x000A6740
		public static StoredProcedure SpKcbXoaDangkySokham(long? idbenhnhan, string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("sp_KCB_Xoa_DangkySokham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@ma_luotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029B9 RID: 10681 RVA: 0x000A85BC File Offset: 0x000A67BC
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

		// Token: 0x060029BA RID: 10682 RVA: 0x000A8AC4 File Offset: 0x000A6CC4
		public static StoredProcedure SpMaukiemnghiemLaydanhsachdvukiemnghiem()
		{
			return new StoredProcedure("sp_maukiemnghiem_Laydanhsachdvukiemnghiem", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060029BB RID: 10683 RVA: 0x000A8AF4 File Offset: 0x000A6CF4
		public static StoredProcedure Sprecompileall()
		{
			return new StoredProcedure("sprecompileall", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060029BC RID: 10684 RVA: 0x000A8B24 File Offset: 0x000A6D24
		public static StoredProcedure SpUpdateMaLuotKham(string maluotkhamnew, string maluotkhamold)
		{
			StoredProcedure storedProcedure = new StoredProcedure("spUpdateMaLuotKham", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham_new", maluotkhamnew, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@maluotkham_old", maluotkhamold, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029BD RID: 10685 RVA: 0x000A8BA0 File Offset: 0x000A6DA0
		public static StoredProcedure SysGetReport(string reportfilename)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sys_GetReport", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@reportfilename", reportfilename, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029BE RID: 10686 RVA: 0x000A8BF4 File Offset: 0x000A6DF4
		public static StoredProcedure SysGetroles(string UID, int? IsAdmin, string MaDonvi)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Sys_Getroles", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@UID", UID, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IsAdmin", IsAdmin, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@MaDonvi", MaDonvi, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029BF RID: 10687 RVA: 0x000A8C94 File Offset: 0x000A6E94
		public static StoredProcedure SysGetversions()
		{
			return new StoredProcedure("Sys_Getversions", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060029C0 RID: 10688 RVA: 0x000A8CC4 File Offset: 0x000A6EC4
		public static StoredProcedure TaoBenhAn(DateTime? Year)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoBenhAn", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Year", Year, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x060029C1 RID: 10689 RVA: 0x000A8D1C File Offset: 0x000A6F1C
		public static StoredProcedure TaoMadongchitra(DateTime? PrintDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMadongchitra", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PrintDate", PrintDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x060029C2 RID: 10690 RVA: 0x000A8D74 File Offset: 0x000A6F74
		public static StoredProcedure TaoMaPhieuthu(DateTime? DatetimeX, int? LoaiPhieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMaPhieuthu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Datetime", DatetimeX, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029C3 RID: 10691 RVA: 0x000A8DF4 File Offset: 0x000A6FF4
		public static StoredProcedure TaoMaphieuTraKhoLeVeKhoChan()
		{
			return new StoredProcedure("TaoMaphieuTraKhoLeVeKhoChan", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060029C4 RID: 10692 RVA: 0x000A8E24 File Offset: 0x000A7024
		public static StoredProcedure TaoMaphieuXuatthuocBN()
		{
			return new StoredProcedure("TaoMaphieuXuatthuocBN", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x060029C5 RID: 10693 RVA: 0x000A8E54 File Offset: 0x000A7054
		public static StoredProcedure TaoMathanhtoan(DateTime? PaymentDate)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoMathanhtoan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@PaymentDate", PaymentDate, DbType.DateTime, null, null);
			return storedProcedure;
		}

		// Token: 0x060029C6 RID: 10694 RVA: 0x000A8EAC File Offset: 0x000A70AC
		public static StoredProcedure TaoTenDonthuoc(string PatientCode, int? PatientID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("TaoTenDonthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Patient_Code", PatientCode, DbType.AnsiString, null, null);
			storedProcedure.Command.AddParameter("@Patient_ID", PatientID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029C7 RID: 10695 RVA: 0x000A8F24 File Offset: 0x000A7124
		public static StoredProcedure ThamkhamInmauphieuChuyenkhoa(string maluotkham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("thamkham_inmauphieu_chuyenkhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@id_benhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x060029C8 RID: 10696 RVA: 0x000A8FA0 File Offset: 0x000A71A0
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

		// Token: 0x060029C9 RID: 10697 RVA: 0x000A90BC File Offset: 0x000A72BC
		public static StoredProcedure ThanhtoanLaythongtinInphieuchi(decimal? IdThanhtoan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thanhtoan_Laythongtin_Inphieuchi", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdThanhtoan", IdThanhtoan, DbType.Decimal, new int?(0), new int?(18));
			return storedProcedure;
		}

		// Token: 0x060029CA RID: 10698 RVA: 0x000A9110 File Offset: 0x000A7310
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

		// Token: 0x060029CB RID: 10699 RVA: 0x000A9224 File Offset: 0x000A7424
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

		// Token: 0x060029CC RID: 10700 RVA: 0x000A9338 File Offset: 0x000A7538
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

		// Token: 0x060029CD RID: 10701 RVA: 0x000A9424 File Offset: 0x000A7624
		public static StoredProcedure ThuocBaocaoThuochethan(int? IDThuoc, int? IDKHO, int? CanhBaoTruoc, int? NhomThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Thuochethan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@CanhBaoTruoc", CanhBaoTruoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029CE RID: 10702 RVA: 0x000A94EC File Offset: 0x000A76EC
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

		// Token: 0x060029CF RID: 10703 RVA: 0x000A9608 File Offset: 0x000A7808
		public static StoredProcedure ThuocBaocaoTinhhinhBenhnhanlinhthuoc(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocao_Tinhhinh_Benhnhanlinhthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO_XUAT", IDKHOXUAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_doituong", iddoituong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029D0 RID: 10704 RVA: 0x000A96D8 File Offset: 0x000A78D8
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

		// Token: 0x060029D1 RID: 10705 RVA: 0x000A97F4 File Offset: 0x000A79F4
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

		// Token: 0x060029D2 RID: 10706 RVA: 0x000A9954 File Offset: 0x000A7B54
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

		// Token: 0x060029D3 RID: 10707 RVA: 0x000A9A98 File Offset: 0x000A7C98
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

		// Token: 0x060029D4 RID: 10708 RVA: 0x000A9C48 File Offset: 0x000A7E48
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

		// Token: 0x060029D5 RID: 10709 RVA: 0x000A9D5C File Offset: 0x000A7F5C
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

		// Token: 0x060029D6 RID: 10710 RVA: 0x000A9E70 File Offset: 0x000A8070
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

		// Token: 0x060029D7 RID: 10711 RVA: 0x000A9F84 File Offset: 0x000A8184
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

		// Token: 0x060029D8 RID: 10712 RVA: 0x000AA098 File Offset: 0x000A8298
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

		// Token: 0x060029D9 RID: 10713 RVA: 0x000AA1AC File Offset: 0x000A83AC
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

		// Token: 0x060029DA RID: 10714 RVA: 0x000AA2C0 File Offset: 0x000A84C0
		public static StoredProcedure ThuocBaocaophatsinhChitiet(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, byte? kieubiendong, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaophatsinh_Chitiet", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieubiendong", kieubiendong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029DB RID: 10715 RVA: 0x000AA3F8 File Offset: 0x000A85F8
		public static StoredProcedure ThuocBaocaophatsinhTonghop(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, byte? kieubiendong, int? IDThuoc, int? Cobiendong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Baocaophatsinh_Tonghop", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@kieubiendong", kieubiendong, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Cobiendong", Cobiendong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029DC RID: 10716 RVA: 0x000AA530 File Offset: 0x000A8730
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

		// Token: 0x060029DD RID: 10717 RVA: 0x000AA644 File Offset: 0x000A8844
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

		// Token: 0x060029DE RID: 10718 RVA: 0x000AA77C File Offset: 0x000A897C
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

		// Token: 0x060029DF RID: 10719 RVA: 0x000AA8B4 File Offset: 0x000A8AB4
		public static StoredProcedure ThuocCapnhattrangthaikedon(int? idthuoc, int? idkho, byte? chophepkedon)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Capnhattrangthaikedon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idthuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idkho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@chophep_kedon", chophepkedon, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x060029E0 RID: 10720 RVA: 0x000AA954 File Offset: 0x000A8B54
		public static StoredProcedure ThuocInphieuDutruthuoc(short? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Inphieu_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHO", IDKHO, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000AA9CC File Offset: 0x000A8BCC
		public static StoredProcedure ThuocInphieunhapTutruc(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Inphieunhap_Tutruc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000AAA20 File Offset: 0x000A8C20
		public static StoredProcedure ThuocKhochuathuoc(int? idthuoc, string KIEUTHUOCVT, short? idnhanvien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Khochuathuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@idthuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idnhanvien", idnhanvien, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000AAAC0 File Offset: 0x000A8CC0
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

		// Token: 0x060029E4 RID: 10724 RVA: 0x000AABF4 File Offset: 0x000A8DF4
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

		// Token: 0x060029E5 RID: 10725 RVA: 0x000AACDC File Offset: 0x000A8EDC
		public static StoredProcedure ThuocLapphieudutru(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Lapphieudutru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000AAD58 File Offset: 0x000A8F58
		public static StoredProcedure ThuocLaychitietcapphatNgoaitru(int? idphieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietcapphat_Ngoaitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_phieu", idphieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000AADAC File Offset: 0x000A8FAC
		public static StoredProcedure ThuocLaychitietphieunhaptrakholevekhochan(int? IDPHIEUNHAPTRA)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietphieunhaptrakholevekhochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEU_NHAPTRA", IDPHIEUNHAPTRA, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000AAE00 File Offset: 0x000A9000
		public static StoredProcedure ThuocLaychitietphieunhapxuat(int? IDPHIEUNHAP)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laychitietphieunhapxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEUNHAP", IDPHIEUNHAP, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029E9 RID: 10729 RVA: 0x000AAE54 File Offset: 0x000A9054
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

		// Token: 0x060029EA RID: 10730 RVA: 0x000AAF64 File Offset: 0x000A9164
		public static StoredProcedure ThuocLayDanhmucLoaiThuocTheoDanhmucKho(string lstIdKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucLoaiThuoc_TheoDanhmucKho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdKho", lstIdKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000AAFB8 File Offset: 0x000A91B8
		public static StoredProcedure ThuocLayDanhmucLoaiThuocTheokho(int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucLoaiThuoc_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000AB00C File Offset: 0x000A920C
		public static StoredProcedure ThuocLaydanhmucthuocIn(string KieuThuocVT, int? loaithuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydanhmucthuoc_In", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@loaithuoc", loaithuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000AB088 File Offset: 0x000A9288
		public static StoredProcedure ThuocLayDanhmucThuocTheoDanhmucKho(string lstIdKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucThuoc_TheoDanhmucKho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@lstIdKho", lstIdKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000AB0DC File Offset: 0x000A92DC
		public static StoredProcedure ThuocLayDanhmucThuocTheokho(int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhmucThuoc_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029EF RID: 10735 RVA: 0x000AB130 File Offset: 0x000A9330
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

		// Token: 0x060029F0 RID: 10736 RVA: 0x000AB2E8 File Offset: 0x000A94E8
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

		// Token: 0x060029F1 RID: 10737 RVA: 0x000AB558 File Offset: 0x000A9758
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

		// Token: 0x060029F2 RID: 10738 RVA: 0x000AB6BC File Offset: 0x000A98BC
		public static StoredProcedure ThuocLayDanhsachthuoctrongkho(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_LayDanhsachthuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000AB738 File Offset: 0x000A9938
		public static StoredProcedure ThuocLaydonthuocTrongphieucapphatNoitru(int? IDCAPPHAT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydonthuoc_Trongphieucapphat_Noitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000AB78C File Offset: 0x000A998C
		public static StoredProcedure ThuocLaydulieuDanhmucloaithuoc(string Kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Danhmucloaithuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Kieuthuocvattu", Kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000AB7E0 File Offset: 0x000A99E0
		public static StoredProcedure ThuocLaydulieuQhedoituongThuoc(int? DrugID, string ObjectTypeCode)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Qhedoituong_Thuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Drug_ID", DrugID, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ObjectTypeCode", ObjectTypeCode, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000AB85C File Offset: 0x000A9A5C
		public static StoredProcedure ThuocLaydulieuQhedoituongThuocIngia(string KieuThuocVT, string MakhoaThien)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieu_Qhedoituong_Thuoc_Ingia", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@KieuThuocVT", KieuThuocVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@MakhoaThien", MakhoaThien, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000AB8D8 File Offset: 0x000A9AD8
		public static StoredProcedure ThuocLaydulieuinphieuchuyenkho2lien(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieuinphieuchuyenkho_2lien", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000AB92C File Offset: 0x000A9B2C
		public static StoredProcedure ThuocLaydulieuinphieunhapxuat(int? IDPHIEUNHAP)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laydulieuinphieunhapxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PHIEU_NHAP", IDPHIEUNHAP, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000AB980 File Offset: 0x000A9B80
		public static StoredProcedure ThuocLayquanheDoituongThuoc(int? DrugID)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Layquanhe_Doituong_Thuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Drug_ID", DrugID, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000AB9D4 File Offset: 0x000A9BD4
		public static StoredProcedure ThuocLaythongtinDutruthuoc(short? IDKHOXuat, string KIEUTHUOCVT, short? idKhonhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtin_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHOXuat", IDKHOXuat, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idKhonhan", idKhonhan, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000ABA74 File Offset: 0x000A9C74
		public static StoredProcedure ThuocLaythongtinInphieuDutruthuoc(short? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtin_Inphieu_Dutruthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKHO", IDKHO, DbType.Int16, new int?(0), new int?(5));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000ABAEC File Offset: 0x000A9CEC
		public static StoredProcedure ThuocLaythongtininphieuXuatkhothuoc(int? IDPhieuXuat)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtininphieu_Xuatkhothuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_PhieuXuat", IDPhieuXuat, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000ABB40 File Offset: 0x000A9D40
		public static StoredProcedure ThuocLaythongtininphieutrakholevekhochan(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtininphieutrakholevekhochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000ABB94 File Offset: 0x000A9D94
		public static StoredProcedure ThuocLaythongtinthuoctontrongkhoTheokho(int? idkho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtinthuoctontrongkho_Theokho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000ABBE8 File Offset: 0x000A9DE8
		public static StoredProcedure ThuocLaythongtinthuoctontrongkhoTheothuoc(int? idthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythongtinthuoctontrongkho_Theothuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000ABC3C File Offset: 0x000A9E3C
		public static StoredProcedure ThuocLaythuocKedontrongngayChuaxacnhan(int? idkho, int? idthuoc, int? soluong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoc_Kedontrongngay_Chuaxacnhan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@so_luong", soluong, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000ABCDC File Offset: 0x000A9EDC
		public static StoredProcedure ThuocLaythuocTrongkhoKedon(int? idkho, int? idthuoc, int? idthuockho, byte? idloaidoituongkcb, byte? Dungtuyen, byte? Noitru)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoc_Trongkho_Kedon", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_kho", idkho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuoc", idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_thuockho", idthuockho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_loaidoituong_kcb", idloaidoituongkcb, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Dungtuyen", Dungtuyen, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@Noitru", Noitru, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000ABDEC File Offset: 0x000A9FEC
		public static StoredProcedure ThuocLaythuoctrongkhoxuat(int? IDKHO, int? IsHetHan, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoctrongkhoxuat", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@IsHetHan", IsHetHan, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000ABE8C File Offset: 0x000AA08C
		public static StoredProcedure ThuocLaythuoctrongkhoxuatAutocomplete(int? IDKHO, string KIEUTHUOCVT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Laythuoctrongkhoxuat_Autocomplete", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KIEU_THUOC_VT", KIEUTHUOCVT, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000ABF08 File Offset: 0x000AA108
		public static StoredProcedure ThuocNhapkhoOutput(DateTime? Ngayhethan, decimal? dongia, decimal? Giaban, int? soluong, decimal? vat, int? idthuoc, int? idkho, string manhacungcap, string solo, string sodky, string soqdinhthau, long? idthuockho, long? idthuockhoout, DateTime? ngaynhap, decimal? giabhyt, decimal? phuthudungtuyen, decimal? phuthutraituyen, string kieuthuocvattu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Nhapkho_Output", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Ngay_hethan", Ngayhethan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@don_gia", dongia, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@soluong", soluong, DbType.Int32, new int?(0), new int?(10));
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
			storedProcedure.Command.AddParameter("@gia_bhyt", giabhyt, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_dungtuyen", phuthudungtuyen, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@phuthu_traituyen", phuthutraituyen, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@kieu_thuocvattu", kieuthuocvattu, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000AC1EC File Offset: 0x000AA3EC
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

		// Token: 0x06002A06 RID: 10758 RVA: 0x000AC3C8 File Offset: 0x000AA5C8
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

		// Token: 0x06002A07 RID: 10759 RVA: 0x000AC504 File Offset: 0x000AA704
		public static StoredProcedure ThuocNoitruInChitietPhieutrathuocthua(long? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_In_Chitiet_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002A08 RID: 10760 RVA: 0x000AC558 File Offset: 0x000AA758
		public static StoredProcedure ThuocNoitruInTonghopPhieutrathuocthua(long? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_In_Tonghop_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x000AC5AC File Offset: 0x000AA7AC
		public static StoredProcedure ThuocNoitruInsotamtra(int? IDCAPPHAT)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Insotamtra", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x000AC600 File Offset: 0x000AA800
		public static StoredProcedure ThuocNoitruKiemtraThuoctralai(long? idcapphat, long? iddonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_KiemtraThuoctralai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_capphat", idcapphat, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@id_donthuoc", iddonthuoc, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x000AC67C File Offset: 0x000AA87C
		public static StoredProcedure ThuocNoitruLayChitietPhieutrathuocthua(int? Id, byte? tonghoplai)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Lay_Chitiet_Phieutrathuocthua", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@tonghoplai", tonghoplai, DbType.Byte, new int?(0), new int?(3));
			return storedProcedure;
		}

		// Token: 0x06002A0C RID: 10764 RVA: 0x000AC6F4 File Offset: 0x000AA8F4
		public static StoredProcedure ThuocNoitruLaychitietPhieutonghopThuocnoitru(int? DeliveryId, int? IDKHO)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laychitiet_Phieutonghop_Thuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@DeliveryId", DeliveryId, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_KHO", IDKHO, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A0D RID: 10765 RVA: 0x000AC770 File Offset: 0x000AA970
		public static StoredProcedure ThuocNoitruLaychitietdonthuocTheophieulinhthuocnoitru(int? IDCAPPHAT, int? IDdonthuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laychitietdonthuoc_theophieulinhthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_donthuoc", IDdonthuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A0E RID: 10766 RVA: 0x000AC7EC File Offset: 0x000AA9EC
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

		// Token: 0x06002A0F RID: 10767 RVA: 0x000AC950 File Offset: 0x000AAB50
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

		// Token: 0x06002A10 RID: 10768 RVA: 0x000ACAB4 File Offset: 0x000AACB4
		public static StoredProcedure ThuocNoitruLaydulieuinphieulinhthuocnoitru(int? Id)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Laydulieuinphieulinhthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Id", Id, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A11 RID: 10769 RVA: 0x000ACB08 File Offset: 0x000AAD08
		public static StoredProcedure ThuocNoitruTimkiemDonthuocTheophieutonghopthuocnoitru(int? IDCAPPHAT, string kieuthuocvt, short? ISDALINH)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiem_Donthuoc_Theophieutonghopthuocnoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_CAPPHAT", IDCAPPHAT, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@IS_DA_LINH", ISDALINH, DbType.Int16, new int?(0), new int?(5));
			return storedProcedure;
		}

		// Token: 0x06002A12 RID: 10770 RVA: 0x000ACBA8 File Offset: 0x000AADA8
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

		// Token: 0x06002A13 RID: 10771 RVA: 0x000ACD54 File Offset: 0x000AAF54
		public static StoredProcedure ThuocNoitruTimkiemThuocthuatralai(int? idkhoanoitru, int? idkholinh, string kieuthuocvt)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Noitru_Timkiem_thuocthuatralai", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@id_khoanoitru", idkhoanoitru, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@id_kho_linh", idkholinh, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@kieu_thuoc_vt", kieuthuocvt, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A14 RID: 10772 RVA: 0x000ACDF4 File Offset: 0x000AAFF4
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

		// Token: 0x06002A15 RID: 10773 RVA: 0x000ACF54 File Offset: 0x000AB154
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

		// Token: 0x06002A16 RID: 10774 RVA: 0x000AD068 File Offset: 0x000AB268
		public static StoredProcedure ThuocTaomaphieu(int? LoaiPhieu)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Taomaphieu", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@LoaiPhieu", LoaiPhieu, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A17 RID: 10775 RVA: 0x000AD0BC File Offset: 0x000AB2BC
		public static StoredProcedure ThuocTaomathuoc(string FirstLetter)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Taomathuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FirstLetter", FirstLetter, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A18 RID: 10776 RVA: 0x000AD110 File Offset: 0x000AB310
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

		// Token: 0x06002A19 RID: 10777 RVA: 0x000AD224 File Offset: 0x000AB424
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

		// Token: 0x06002A1A RID: 10778 RVA: 0x000AD338 File Offset: 0x000AB538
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

		// Token: 0x06002A1B RID: 10779 RVA: 0x000AD44C File Offset: 0x000AB64C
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

		// Token: 0x06002A1C RID: 10780 RVA: 0x000AD560 File Offset: 0x000AB760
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

		// Token: 0x06002A1D RID: 10781 RVA: 0x000AD674 File Offset: 0x000AB874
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

		// Token: 0x06002A1E RID: 10782 RVA: 0x000AD788 File Offset: 0x000AB988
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

		// Token: 0x06002A1F RID: 10783 RVA: 0x000AD87C File Offset: 0x000ABA7C
		public static StoredProcedure ThuocTimkiemThuoctrongkho(int? IdKho, int? drugtype, string KieuKho)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Timkiem_Thuoctrongkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IdKho", IdKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@drugtype", drugtype, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@KieuKho", KieuKho, DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x000AD91C File Offset: 0x000ABB1C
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

		// Token: 0x06002A21 RID: 10785 RVA: 0x000ADAA4 File Offset: 0x000ABCA4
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

		// Token: 0x06002A22 RID: 10786 RVA: 0x000ADBE0 File Offset: 0x000ABDE0
		public static StoredProcedure ThuocTinhsoluongHientaiKhochan(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Hientai_Khochan", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000ADC88 File Offset: 0x000ABE88
		public static StoredProcedure ThuocTinhsoluongHientaiKhole(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Hientai_Khole", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A24 RID: 10788 RVA: 0x000ADD30 File Offset: 0x000ABF30
		public static StoredProcedure ThuocTinhsoluongTondau(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A25 RID: 10789 RVA: 0x000ADDD8 File Offset: 0x000ABFD8
		public static StoredProcedure ThuocTinhsoluongTondauCokhotong(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_cokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000ADE80 File Offset: 0x000AC080
		public static StoredProcedure ThuocTinhsoluongTondauKhongcokhotong(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_khongcokhotong", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A27 RID: 10791 RVA: 0x000ADF28 File Offset: 0x000AC128
		public static StoredProcedure ThuocTinhsoluongTondauNhapxuatthuoc(string IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_nhapxuatthuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A28 RID: 10792 RVA: 0x000ADFD0 File Offset: 0x000AC1D0
		public static StoredProcedure ThuocTinhsoluongTondauTheokhoa(byte? IDKhoa, DateTime? NgayThang, string KieuThuocVattu, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_theokhoa", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Khoa", IDKhoa, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@KieuThuocVattu", KieuThuocVattu, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A29 RID: 10793 RVA: 0x000AE09C File Offset: 0x000AC29C
		public static StoredProcedure ThuocTinhsoluongTondauThethuoc(byte? IDKho, int? IDTHUOC, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_Thethuoc", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@IDTHUOC", IDTHUOC, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A2A RID: 10794 RVA: 0x000AE168 File Offset: 0x000AC368
		public static StoredProcedure ThuocTinhsoluongTondauVacxin(byte? IDKho, DateTime? NgayThang, bool? TinhCaDiemMutCuaNgayThang)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Tinhsoluong_Tondau_vacxin", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@IDKho", IDKho, DbType.Byte, new int?(0), new int?(3));
			storedProcedure.Command.AddParameter("@NgayThang", NgayThang, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@TinhCaDiemMutCuaNgayThang", TinhCaDiemMutCuaNgayThang, DbType.Boolean, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A2B RID: 10795 RVA: 0x000AE210 File Offset: 0x000AC410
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

		// Token: 0x06002A2C RID: 10796 RVA: 0x000AE348 File Offset: 0x000AC548
		public static StoredProcedure ThuocTongnhapngoaiTrongNam(int? Nam, int? Idthuoc, int? Soluong)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_TongnhapngoaiTrongNam", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@Nam", Nam, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@Idthuoc", Idthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@Soluong", DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A2D RID: 10797 RVA: 0x000AE3E4 File Offset: 0x000AC5E4
		public static StoredProcedure ThuocXuatkho(int? IDKho, int? IDthuoc, DateTime? NgayHetHan, decimal? DonGia, decimal? Giaban, decimal? VAT, int? SoLuong, long? idthuockho, string manhacungcap, string solo, int? XoaRecordKhiHetThuoc, string ErrorMessage)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Thuoc_Xuatkho", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@ID_Kho", IDKho, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@ID_thuoc", IDthuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@NgayHetHan", NgayHetHan, DbType.DateTime, null, null);
			storedProcedure.Command.AddParameter("@DonGia", DonGia, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@Gia_ban", Giaban, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@VAT", VAT, DbType.Decimal, new int?(2), new int?(18));
			storedProcedure.Command.AddParameter("@SoLuong", SoLuong, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddParameter("@idthuockho", idthuockho, DbType.Int64, new int?(0), new int?(19));
			storedProcedure.Command.AddParameter("@manhacungcap", manhacungcap, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@solo", solo, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@XoaRecordKhiHetThuoc", XoaRecordKhiHetThuoc, DbType.Int32, new int?(0), new int?(10));
			storedProcedure.Command.AddOutputParameter("@ErrorMessage", DbType.String, null, null);
			return storedProcedure;
		}

		// Token: 0x06002A2E RID: 10798 RVA: 0x000AE5E0 File Offset: 0x000AC7E0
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

		// Token: 0x06002A2F RID: 10799 RVA: 0x000AE790 File Offset: 0x000AC990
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

		// Token: 0x06002A30 RID: 10800 RVA: 0x000AE8A4 File Offset: 0x000ACAA4
		public static StoredProcedure VacxinBaocaoPhanungthongthuongSautiemchung(string FromDate, string ToDate, string NhomThuoc, int? IDThuoc)
		{
			StoredProcedure storedProcedure = new StoredProcedure("Vacxin_Baocao_Phanungthongthuong_Sautiemchung", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@FromDate", FromDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ToDate", ToDate, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@NhomThuoc", NhomThuoc, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@ID_Thuoc", IDThuoc, DbType.Int32, new int?(0), new int?(10));
			return storedProcedure;
		}

		// Token: 0x06002A31 RID: 10801 RVA: 0x000AE96C File Offset: 0x000ACB6C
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

		// Token: 0x06002A32 RID: 10802 RVA: 0x000AEA80 File Offset: 0x000ACC80
		public static StoredProcedure ViettelLaythongtinDuyetbaohiem(string malankham, long? idbenhnhan)
		{
			StoredProcedure storedProcedure = new StoredProcedure("viettel_laythongtin_duyetbaohiem", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@malankham", malankham, DbType.String, null, null);
			storedProcedure.Command.AddParameter("@idbenhnhan", idbenhnhan, DbType.Int64, new int?(0), new int?(19));
			return storedProcedure;
		}

		// Token: 0x06002A33 RID: 10803 RVA: 0x000AEAFC File Offset: 0x000ACCFC
		public static StoredProcedure Xml()
		{
			return new StoredProcedure("xml", DataService.GetInstance("ORM"), "");
		}

		// Token: 0x06002A34 RID: 10804 RVA: 0x000AEB2C File Offset: 0x000ACD2C
		public static StoredProcedure XoaDulieunoitru(string maluotkham)
		{
			StoredProcedure storedProcedure = new StoredProcedure("xoa_dulieunoitru", DataService.GetInstance("ORM"), "dbo");
			storedProcedure.Command.AddParameter("@maluotkham", maluotkham, DbType.String, null, null);
			return storedProcedure;
		}
	}
}
