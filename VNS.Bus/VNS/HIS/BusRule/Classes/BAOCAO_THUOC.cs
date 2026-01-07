using System;
using System.Data;
using NLog;
using VNS.HIS.DAL;

namespace VNS.HIS.BusRule.Classes
{
	// Token: 0x02000002 RID: 2
	public class BAOCAO_THUOC
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public BAOCAO_THUOC()
		{
			this.log = LogManager.GetCurrentClassLogger();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x00002068 File Offset: 0x00000268
		public static DataTable ThuocBaocaonhapxuatthuoc(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			return SPs.ThuocBaocaonhapxuatthuoc(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002098 File Offset: 0x00000298
		public static DataTable ThuocBaocaoXuatthuockhoaNoitru(string FromDate, string ToDate, string IDKHO, string IDKHOA, string NhomThuoc, int? IDThuoc, byte? tonghoptheokhoa)
		{
			return SPs.ThuocBaocaoXuatthuockhoaNoitru(FromDate, ToDate, IDKHO, IDKHOA, NhomThuoc, IDThuoc, tonghoptheokhoa).GetDataSet().Tables[0];
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020CC File Offset: 0x000002CC
		public static DataTable ThuocBaocaoXuatthuockhoaNoitruTonghop(string FromDate, string ToDate, string IDKHO, string IDKHOA, string NhomThuoc, int? IDThuoc, byte? tonghoptheokhoa)
		{
			return SPs.ThuocBaocaoXuatthuockhoaNoitruTonghop(FromDate, ToDate, IDKHO, IDKHOA, NhomThuoc, IDThuoc, tonghoptheokhoa).GetDataSet().Tables[0];
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002100 File Offset: 0x00000300
		public static DataTable ThuocBaocaoTinhhinhBenhnhanlinhthuoc(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int id_thuoc)
		{
			return SPs.ThuocBaocaoTinhhinhBenhnhanlinhthuoc(FromDate, ToDate, IDKHOXUAT, iddoituong, new int?(id_thuoc)).GetDataSet().Tables[0];
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002134 File Offset: 0x00000334
		public static DataTable ThuocBaocaoTinhhinhPhatthuocbenhnhan(DateTime? FromDate, DateTime? ToDate, int? IDKHOXUAT, int? iddoituong, int? Kieuthongke, string kieuthuoc_vt)
		{
			return SPs.ThuocBaocaoTinhhinhPhatthuocbenhnhan(FromDate, ToDate, IDKHOXUAT, iddoituong, Kieuthongke, kieuthuoc_vt).GetDataSet().Tables[0];
		}

		// Token: 0x06000007 RID: 7 RVA: 0x00002164 File Offset: 0x00000364
		public static DataTable ThuocBaocaoTinhhinhkedonthuocTheobacsy(int? IDKHOXUAT, int? iddoituong, string mabschidinh, int? idThuoc, DateTime? FromDate, DateTime? ToDate, short trangthai)
		{
			return SPs.ThuocBaocaoTinhhinhkedonthuocTheobacsy(IDKHOXUAT, iddoituong, mabschidinh, idThuoc, FromDate, ToDate, new short?(trangthai)).GetDataSet().Tables[0];
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000219C File Offset: 0x0000039C
		public static DataTable ThuocBaocaoThuochethan(int? IDThuoc, int? IDKHO, int? CanhBaoTruoc, int? NhomThuoc)
		{
			return SPs.ThuocBaocaoThuochethan(IDThuoc, IDKHO, CanhBaoTruoc, NhomThuoc).GetDataSet().Tables[0];
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021C8 File Offset: 0x000003C8
		public static DataTable ThuocLaythongtinInphieuDutruthuoc(short? IDKHO, string KIEUTHUOCVT)
		{
			return SPs.ThuocLaythongtinInphieuDutruthuoc(IDKHO, KIEUTHUOCVT).GetDataSet().Tables[0];
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000021F4 File Offset: 0x000003F4
		public static DataTable ThuocBaocaoSoluongtonthuoctheokho(string IDKHOLIST, int? IDTHUOC, int idloaithuoc, short? HETHAN, string kieu_thuocvattu)
		{
			return SPs.ThuocBaocaoSoluongtonthuoctheokho(IDKHOLIST, IDTHUOC, new int?(idloaithuoc), HETHAN, kieu_thuocvattu).GetDataSet().Tables[0];
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002228 File Offset: 0x00000428
		public static DataTable ThuocBaocaoInTonKhoThuoc(int IDKHO, int? IDTHUOC, int idloaithuoc, short? HETHAN, string kieu_thuocvattu)
		{
			return SPs.ThuocBaocaoInTonKhoThuoc(new int?(IDKHO), IDTHUOC, new int?(idloaithuoc), HETHAN, kieu_thuocvattu).GetDataSet().Tables[0];
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002260 File Offset: 0x00000460
		public static DataTable ThuocBaocaoThuoctheonhacungcap(DateTime? FromDate, DateTime? ToDate, int? IDKHO, string ma_nhacungcap, string kieu_thuocvattu, byte laphieuvay)
		{
			return SPs.ThuocBaocaoThuoctheonhacungcap(FromDate, ToDate, IDKHO, ma_nhacungcap, kieu_thuocvattu, new byte?(laphieuvay)).GetDataSet().Tables[0];
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002294 File Offset: 0x00000494
		public static DataTable ThuocBaocaoBiendongthuocTrongkhotong(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			return SPs.ThuocBaocaoBiendongthuocTrongkhotong(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000022C4 File Offset: 0x000004C4
		public static DataTable ThuocBaocaohuychot(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, byte huychothuyxacnhan)
		{
			return SPs.ThuocBaocaohuychot(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, new byte?(huychothuyxacnhan)).GetDataSet().Tables[0];
		}

		// Token: 0x0600000F RID: 15 RVA: 0x000022F8 File Offset: 0x000004F8
		public static DataTable VacxinBaocaoPhanungnangSautiemchung(string FromDate, string ToDate, string tenbenhnhan, byte? idgioitinh, string NhomThuoc, int? IDThuoc)
		{
			return SPs.VacxinBaocaoPhanungnangSautiemchung(FromDate, ToDate, tenbenhnhan, idgioitinh, NhomThuoc, IDThuoc).GetDataSet().Tables[0];
		}

		// Token: 0x06000010 RID: 16 RVA: 0x00002328 File Offset: 0x00000528
		public static DataTable VacxinBaocaoPhanungthongthuongSautiemchung(string FromDate, string ToDate, string NhomThuoc, int? IDThuoc)
		{
			return SPs.VacxinBaocaoPhanungthongthuongSautiemchung(FromDate, ToDate, NhomThuoc, IDThuoc).GetDataSet().Tables[0];
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002354 File Offset: 0x00000554
		public static DataTable VacxinBaocaotinhinhsudung(string FromDate, string ToDate, int? IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			return SPs.VacxinBaocaotinhinhsudung(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002384 File Offset: 0x00000584
		public static DataTable ThuocBaocaonhapxuatton(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			return SPs.ThuocBaocaonhapxuatton(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000023B4 File Offset: 0x000005B4
		public static DataTable ThuocBaocaonhapxuattontheokho(string FromDate, string ToDate, string IDKHO, string NhomThuoc, int? IDThuoc, int? Cobiendong)
		{
			return SPs.ThuocBaocaonhapxuattonTheokho(FromDate, ToDate, IDKHO, NhomThuoc, IDThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000014 RID: 20 RVA: 0x000023E4 File Offset: 0x000005E4
		public static DataTable ThuocNoitruBaocaonhapxuattonTheokhoa(string FromDate, string ToDate, int? IDKHOA, string NhomThuoc, int? IDThuoc, string kieuthuocvt, int? Cobiendong)
		{
			return SPs.ThuocNoitruBaocaonhapxuattonTheokhoa(FromDate, ToDate, IDKHOA, NhomThuoc, IDThuoc, kieuthuocvt, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002418 File Offset: 0x00000618
		public static DataTable ThuocBaocaoBiendongthuocTrongkhole(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocBaocaoBiendongthuocTrongkhole(FromDate, ToDate, IDKHO, IDTHUOC, NhomThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002448 File Offset: 0x00000648
		public static DataTable ThuocThethuocKhole(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocKhole(FromDate, ToDate, IDKHO, IDTHUOC, NhomThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002478 File Offset: 0x00000678
		public static DataTable ThuocThethuocTutruc(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocTutruc(FromDate, ToDate, IDKHO, IDTHUOC, NhomThuoc, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000024A8 File Offset: 0x000006A8
		public static DataTable ThuocThethuocKhochan(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocKhochan(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000024D8 File Offset: 0x000006D8
		public static DataTable ThuocThethuoc(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuoc(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001A RID: 26 RVA: 0x00002508 File Offset: 0x00000708
		public static DataTable ThuocThethuocThang(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocThang(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001B RID: 27 RVA: 0x00002538 File Offset: 0x00000738
		public static DataTable ThuocThethuocNgay(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocNgay(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002568 File Offset: 0x00000768
		public static DataTable ThuocSovatlieuchitiet(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocSovatlieuchitiet(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001D RID: 29 RVA: 0x00002598 File Offset: 0x00000798
		public static DataTable ThuocBaocaophatsinhTonghop(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, byte kieubiendong, string NhomThuoc, int? Cobiendong, int? id_khonhan)
		{
			return SPs.ThuocBaocaophatsinhTonghop(FromDate, ToDate, IDKHO, NhomThuoc, new byte?(kieubiendong), id_khonhan, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000025D0 File Offset: 0x000007D0
		public static DataTable ThuocBaocaophatsinhChitiet(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, byte kieubiendong, string NhomThuoc, int? Cobiendong, int? id_khonhan)
		{
			return SPs.ThuocBaocaophatsinhChitiet(FromDate, ToDate, IDKHO, NhomThuoc, new byte?(kieubiendong), id_khonhan, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002608 File Offset: 0x00000808
		public static DataTable ThuocThethuocChitiet(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocChitiet(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000020 RID: 32 RVA: 0x00002638 File Offset: 0x00000838
		public static DataTable ThuocThethuocTutrucChitiet(string FromDate, string ToDate, int? IDKHO, int? IDTHUOC, string NhomThuoc, int? Cobiendong)
		{
			return SPs.ThuocThethuocTutrucChitiet(FromDate, ToDate, IDKHO, NhomThuoc, IDTHUOC, Cobiendong).GetDataSet().Tables[0];
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002668 File Offset: 0x00000868
		public static DataTable ThuocBaocaoTinhhinhnhapkhothuoc(string FromDate, string ToDate, int? TrangThai, int? IDKho, int id_thuoc, byte loaiphieu, int kieungaytimkiem, string lydohuy, string manhacungcap, string kieu_thuocvattu)
		{
			return SPs.ThuocBaocaoTinhhinhnhapkhothuoc(FromDate, ToDate, TrangThai, IDKho, new int?(id_thuoc), new byte?(loaiphieu), new int?(kieungaytimkiem), lydohuy, manhacungcap, kieu_thuocvattu).GetDataSet().Tables[0];
		}

		// Token: 0x06000022 RID: 34 RVA: 0x000026B0 File Offset: 0x000008B0
		public static DataTable ThuocBaocaoTinhhinhxuatvacxintuyenhuyen(string FromDate, string ToDate, int? TrangThai, int? IDKho, int id_thuoc, byte loaiphieu, int kieungaytimkiem, string kieu_thuocvattu)
		{
			return SPs.ThuocBaocaoTinhhinhXuatvacxinTuyenhuyen(FromDate, ToDate, TrangThai, IDKho, new int?(id_thuoc), new byte?(loaiphieu), new int?(kieungaytimkiem), kieu_thuocvattu).GetDataSet().Tables[0];
		}

		// Token: 0x04000001 RID: 1
		private Logger log;
	}
}
