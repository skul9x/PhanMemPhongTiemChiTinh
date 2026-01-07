using System;
using System.Data;
using NLog;
using VNS.HIS.DAL;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000003 RID: 3
	public class BAOCAO_NGOAITRU
	{
		// Token: 0x06000023 RID: 35 RVA: 0x000026F2 File Offset: 0x000008F2
		public BAOCAO_NGOAITRU()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002708 File Offset: 0x00000908
		public static DataTable BaocaoTiepdonbenhnhanTonghop(DateTime? FromDate, DateTime? ToDate, int? iddoituongkcb, string nguoitao, string DeparmentCODE, string loaiBN)
		{
			return SPs.BaocaoTiepdonbenhnhanTonghop(FromDate, ToDate, iddoituongkcb, nguoitao, DeparmentCODE, loaiBN).GetDataSet().Tables[0];
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002738 File Offset: 0x00000938
		public static DataTable BaoCaoThongKeBNTheoDotuoiCT(int? iddoituongkcb, DateTime? FromDate, DateTime? ToDate, int gioitinh, string DeparmentCODE)
		{
			return SPs.BaocaoThongKeBNTheoDoTuoiCt(iddoituongkcb, FromDate, ToDate, new int?(gioitinh), DeparmentCODE).GetDataSet().Tables[0];
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000276C File Offset: 0x0000096C
		public static DataTable BaoCaoThongkeSoluongBenhNhanTheoBacsy(DateTime? FromDate, DateTime? ToDate, int? iddoituongkcb, int? idBsThuchien, int? idKhoaPhong, string DeparmentCODE)
		{
			return SPs.BaocaoSoluongbenhnhanTheobacsy(FromDate, ToDate, iddoituongkcb, idKhoaPhong, idBsThuchien, DeparmentCODE).GetDataSet().Tables[0];
		}

		// Token: 0x06000027 RID: 39 RVA: 0x0000279C File Offset: 0x0000099C
		public static DataSet Baocaohentiemchung(DateTime? FromDate, DateTime? ToDate, string loaitiemchung, string maluotkham)
		{
			return SPs.BaocaoHenTiemchung(FromDate, ToDate, loaitiemchung, maluotkham).GetDataSet();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x000027BC File Offset: 0x000009BC
		public static DataTable BaocaoTiepdonbenhnhanChitiet(int? ObjectType, DateTime? FromDate, DateTime? ToDate, string nguoitao, string DeparmentCODE, string loaiBN, int? IdPhongKham)
		{
			return SPs.BaocaoTiepdonbenhnhanChitiet(ObjectType, FromDate, ToDate, nguoitao, DeparmentCODE, loaiBN, IdPhongKham).GetDataSet().Tables[0];
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000027F0 File Offset: 0x000009F0
		public static DataTable BaocaoMiengiam(int idnhanvienthanhtoan, string tungay, string denngay)
		{
			return SPs.BaocaoMiengiam(new int?(idnhanvienthanhtoan), tungay, denngay).GetDataSet().Tables[0];
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002820 File Offset: 0x00000A20
		public static DataTable BaocaoTamungHoanung(int IdTNV, string tungay, string denngay, short IdKhoanoitru, short IdDoituongKcb, byte kieutamung)
		{
			return SPs.BaocaoTamungHoanung(new int?(IdTNV), tungay, denngay, new short?(IdKhoanoitru), new short?(IdDoituongKcb), new byte?(kieutamung)).GetDataSet().Tables[0];
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002864 File Offset: 0x00000A64
		public static DataTable BaocaoHuytien(int IdTNV, string tungay, string denngay, byte loaiphieuhuy)
		{
			return SPs.BaocaoHuytien(new int?(IdTNV), tungay, denngay, new byte?(loaiphieuhuy)).GetDataSet().Tables[0];
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000289C File Offset: 0x00000A9C
		public static DataTable BaocaoTonghopchiphiBenhvien(int IdTnv, string tungay, string denngay)
		{
			return SPs.BaocaoTonghopchiphiBenhvien(new int?(IdTnv), tungay, denngay).GetDataSet().Tables[0];
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000028CC File Offset: 0x00000ACC
		public static DataTable BaocaoThutientheokhoaChitiet(string maphongthien, DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string nhomdichvu, string CreateBy, string MAKHOATHIEN)
		{
			return SPs.BaocaoThutientheokhoaChitiet(maphongthien, FromDate, ToDate, MaDoiTuong, nhomdichvu, CreateBy, MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002900 File Offset: 0x00000B00
		public static DataTable BaocaoThutientheokhoaTonghop(string maphongthien, DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string nhomdichvu, string CreateBy, string MAKHOATHIEN)
		{
			return SPs.BaocaoThutientheokhoaTonghop(maphongthien, FromDate, ToDate, MaDoiTuong, CreateBy, nhomdichvu, MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002934 File Offset: 0x00000B34
		public static DataTable BaocaoChidinhclsChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string nhomdichvu, string CreateBy, string MAKHOATHIEN, int? NoExam, string KieuBenhNhan, string BacSyChiDinh, int? IdChitietDichVu)
		{
			return SPs.BaocaoChidinhclsChitiet(FromDate, ToDate, MaDoiTuong, nhomdichvu, CreateBy, MAKHOATHIEN, NoExam, KieuBenhNhan, BacSyChiDinh, IdChitietDichVu).GetDataSet().Tables[0];
		}

		// Token: 0x06000030 RID: 48 RVA: 0x0000296C File Offset: 0x00000B6C
		public static DataTable BaocaoChidinhclsTonghop(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string nhomdichvu, string CreateBy, string MAKHOATHIEN, int? NoExam, string KieuBenhNhan)
		{
			return SPs.BaocaoChidinhclsTonghop(FromDate, ToDate, MaDoiTuong, CreateBy, nhomdichvu, MAKHOATHIEN, NoExam, KieuBenhNhan).GetDataSet().Tables[0];
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000029A0 File Offset: 0x00000BA0
		public static DataTable BaocaoThutienkhamTonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, short idLoaithanhtoan, string MAKHOATHIEN)
		{
			return SPs.BaocaoThutienkhamTonghop(FromDate, ToDate, maDoituongKCB, maTNV, new short?(idLoaithanhtoan), MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000032 RID: 50 RVA: 0x000029D4 File Offset: 0x00000BD4
		public static DataTable BaocaoDoanhthuphongkham(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, byte noitru, string MAKHOATHIEN)
		{
			return SPs.BaocaoDoanhthuphongkham(FromDate, ToDate, maDoituongKCB, maTNV, new byte?(noitru), MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000033 RID: 51 RVA: 0x00002A08 File Offset: 0x00000C08
		public static DataTable BaocaoDoanhthuphongkhamTonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, byte noitru, string MAKHOATHIEN)
		{
			return SPs.BaocaoDoanhthuphongkhamTonghop(FromDate, ToDate, maDoituongKCB, maTNV, new byte?(noitru), MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000034 RID: 52 RVA: 0x00002A3C File Offset: 0x00000C3C
		public static DataTable BaocaoThutienkhamChitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, short idLoaithanhtoan, string MAKHOATHIEN)
		{
			return SPs.BaocaoThutienkhamChitiet(FromDate, ToDate, MaDoiTuong, CreateBy, new short?(idLoaithanhtoan), MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002A70 File Offset: 0x00000C70
		public static DataTable BaocaoDanhsachhoadonThuphi(DateTime? TuNgay, DateTime? DenNgay, int? LoaiTimKiem, string DoiTuong, string NguoiThu, int? NTNT, int? cohoadon, string maquyen, int? fromserie, int? toserie, string KhoaThucHien)
		{
			return SPs.BaocaoDanhsachhoadonThuphi(TuNgay, DenNgay, LoaiTimKiem, DoiTuong, NguoiThu, NTNT, cohoadon, maquyen, fromserie, toserie, KhoaThucHien).GetDataSet().Tables[0];
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002AAC File Offset: 0x00000CAC
		public static DataTable BaocaoThuvienphiTonghop(string makhoaKCB, DateTime? FromDate, DateTime? ToDate, string NGUOITHU, string DOITUONG, int? NTNT, int? Cohoadon, int? TTCHOT)
		{
			return SPs.BaocaoThuvienphiTonghop(makhoaKCB, FromDate, ToDate, NGUOITHU, DOITUONG, NTNT, Cohoadon, TTCHOT).GetDataSet().Tables[0];
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002AE0 File Offset: 0x00000CE0
		public static DataTable BaocaoThuvienphiChitiet(string makhoaKCB, DateTime? FromDate, DateTime? ToDate, string NGUOITHU, string DOITUONG, int? NTNT, int? Cohoadon, int? TTCHOT)
		{
			return SPs.BaocaoThuvienphiChitiet(makhoaKCB, FromDate, ToDate, NGUOITHU, DOITUONG, NTNT, Cohoadon, TTCHOT).GetDataSet().Tables[0];
		}

		// Token: 0x06000038 RID: 56 RVA: 0x00002B14 File Offset: 0x00000D14
		public static DataTable BaoCaoThongkeKhamChuaBenh(DateTime? FromDate, DateTime? ToDate, int DoiTuong, int TrangThai, int GioiTinh, int NhanVien, string sThamso)
		{
			return SPs.BaocaoThongkeKhamchuabenh(FromDate, ToDate, new int?(DoiTuong), new int?(GioiTinh), new int?(NhanVien), new int?(TrangThai), sThamso).GetDataSet().Tables[0];
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00002B5C File Offset: 0x00000D5C
		public static DataTable BaoCaoThongkeChuyenVienDi(DateTime? FromDate, DateTime? ToDate, string mabenh, int idbacsy, int DoiTuong, int TrangThai, int NoiChuyenDi)
		{
			return SPs.BaocaoThongkeChuyenviendi(FromDate, ToDate, new int?(NoiChuyenDi), mabenh, new int?(idbacsy), new int?(TrangThai), new int?(DoiTuong)).GetDataSet().Tables[0];
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00002BA4 File Offset: 0x00000DA4
		public static DataTable BaoCaoThongkeChuyenVienDen(DateTime? FromDate, DateTime? ToDate, int DoiTuong, int TrangThai, int NoiChuyenDen)
		{
			return SPs.BaocaoThongkeChuyenvienden(FromDate, ToDate, new int?(NoiChuyenDen), new int?(TrangThai), new int?(DoiTuong)).GetDataSet().Tables[0];
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002BE0 File Offset: 0x00000DE0
		public static DataTable BaoCaoThongkeNhapvienChitiet(DateTime? FromDate, DateTime? ToDate, int DoiTuong, int khoanoitru)
		{
			return SPs.BaocaoThongkeNhapvienChitiet(FromDate, ToDate, new int?(DoiTuong), new int?(khoanoitru)).GetDataSet().Tables[0];
		}

		// Token: 0x0600003C RID: 60 RVA: 0x00002C18 File Offset: 0x00000E18
		public static DataTable BaoCaoThongkeNhapvienTonghop(DateTime? FromDate, DateTime? ToDate, int DoiTuong, int khoanoitru)
		{
			return SPs.BaocaoThongkeNhapvienTonghop(FromDate, ToDate, new int?(DoiTuong), new int?(khoanoitru)).GetDataSet().Tables[0];
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002C50 File Offset: 0x00000E50
		public static DataTable BaoCaoThongkeTheoMaBenhICD10ChiTiet(DateTime? FromDate, DateTime? ToDate, string DoiTuong, string KhoaThucHien, string ListICD)
		{
			return SPs.BaocaoThongkeTheomabenhIcdChitiet(FromDate, ToDate, ListICD, DoiTuong, KhoaThucHien, "").GetDataSet().Tables[0];
		}

		// Token: 0x0600003E RID: 62 RVA: 0x00002C84 File Offset: 0x00000E84
		public static DataTable BaoCaoThongkeTheoMaBenhICD10TongHop(DateTime? FromDate, DateTime? ToDate, string DoiTuong, string KhoaThucHien, string ListICD)
		{
			return null;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00002C98 File Offset: 0x00000E98
		public static DataTable BaocaoThutientiemchungtonghop(DateTime? FromDate, DateTime? ToDate, string maDoituongKCB, string maTNV, short idLoaithanhtoan, string kieukham, string MAKHOATHIEN)
		{
			return SPs.BaocaoThutientiemchungTonghop(FromDate, ToDate, maDoituongKCB, maTNV, kieukham, new short?(idLoaithanhtoan), MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x06000040 RID: 64 RVA: 0x00002CD0 File Offset: 0x00000ED0
		public static DataTable BaocaoThutientiemchungchitiet(DateTime? FromDate, DateTime? ToDate, string MaDoiTuong, string CreateBy, string idLoaithanhtoan, string kieukham, string MAKHOATHIEN, string kieutimkiem)
		{
			return SPs.BaocaoThutientiemchungChitiet(FromDate, ToDate, MaDoiTuong, CreateBy, kieukham, idLoaithanhtoan, kieutimkiem, MAKHOATHIEN).GetDataSet().Tables[0];
		}

		// Token: 0x04000002 RID: 2
		private Logger log;
	}
}
