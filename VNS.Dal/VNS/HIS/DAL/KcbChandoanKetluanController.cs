using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008D RID: 141
	[DataObject]
	public class KcbChandoanKetluanController
	{
		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001026 RID: 4134 RVA: 0x0003A7F4 File Offset: 0x000389F4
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

		// Token: 0x06001027 RID: 4135 RVA: 0x0003A864 File Offset: 0x00038A64
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbChandoanKetluanCollection FetchAll()
		{
			KcbChandoanKetluanCollection kcbChandoanKetluanCollection = new KcbChandoanKetluanCollection();
			Query query = new Query(KcbChandoanKetluan.Schema);
			kcbChandoanKetluanCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbChandoanKetluanCollection;
		}

		// Token: 0x06001028 RID: 4136 RVA: 0x0003A898 File Offset: 0x00038A98
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChandoanKetluanCollection FetchByID(object IdChandoan)
		{
			return new KcbChandoanKetluanCollection().Where("id_chandoan", IdChandoan).Load();
		}

		// Token: 0x06001029 RID: 4137 RVA: 0x0003A8C4 File Offset: 0x00038AC4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbChandoanKetluanCollection FetchByQuery(Query qry)
		{
			KcbChandoanKetluanCollection kcbChandoanKetluanCollection = new KcbChandoanKetluanCollection();
			kcbChandoanKetluanCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbChandoanKetluanCollection;
		}

		// Token: 0x0600102A RID: 4138 RVA: 0x0003A8EC File Offset: 0x00038AEC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdChandoan)
		{
			return ActiveRecord<KcbChandoanKetluan>.Delete(IdChandoan) == 1;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x0003A908 File Offset: 0x00038B08
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdChandoan)
		{
			return ActiveRecord<KcbChandoanKetluan>.Destroy(IdChandoan) == 1;
		}

		// Token: 0x0600102C RID: 4140 RVA: 0x0003A924 File Offset: 0x00038B24
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdKham, long IdBenhnhan, string MaLuotkham, short IdBacsikham, DateTime NgayChandoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? IdKhoanoitru, long? IdBuonggiuong, short? IdBuong, short? IdGiuong, long? IdPhieudieutri, byte Noitru, int? IdPhongkham, string TenPhongkham, string Mach, string Nhietdo, string Huyetap, string Nhiptim, string Nhiptho, string Cannang, string Chieucao, string Nhommau, string Ketluan, string HuongDieutri, short? SongayDieutri, short? SoNgayhen, string TrieuchungBandau, string Chandoan, string ChandoanKemtheo, string MabenhChinh, string MabenhPhu, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string PhanungSautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KL1, byte? KL2, byte? KL3, string KetluanNguyennhan, string NhanXet, string ChongchidinhKhac)
		{
			new KcbChandoanKetluan
			{
				IdKham = IdKham,
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				IdBacsikham = IdBacsikham,
				NgayChandoan = NgayChandoan,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IdKhoanoitru = IdKhoanoitru,
				IdBuonggiuong = IdBuonggiuong,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				IdPhieudieutri = IdPhieudieutri,
				Noitru = Noitru,
				IdPhongkham = IdPhongkham,
				TenPhongkham = TenPhongkham,
				Mach = Mach,
				Nhietdo = Nhietdo,
				Huyetap = Huyetap,
				Nhiptim = Nhiptim,
				Nhiptho = Nhiptho,
				Cannang = Cannang,
				Chieucao = Chieucao,
				Nhommau = Nhommau,
				Ketluan = Ketluan,
				HuongDieutri = HuongDieutri,
				SongayDieutri = SongayDieutri,
				SoNgayhen = SoNgayhen,
				TrieuchungBandau = TrieuchungBandau,
				Chandoan = Chandoan,
				ChandoanKemtheo = ChandoanKemtheo,
				MabenhChinh = MabenhChinh,
				MabenhPhu = MabenhPhu,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				TenMaytao = TenMaytao,
				TenMaysua = TenMaysua,
				PhanungSautiemchung = PhanungSautiemchung,
				KPL1 = KPL1,
				KPL2 = KPL2,
				KPL3 = KPL3,
				KPL4 = KPL4,
				KPL5 = KPL5,
				KPL6 = KPL6,
				KPL7 = KPL7,
				KPL8 = KPL8,
				KL1 = KL1,
				KL2 = KL2,
				KL3 = KL3,
				KetluanNguyennhan = KetluanNguyennhan,
				NhanXet = NhanXet,
				ChongchidinhKhac = ChongchidinhKhac
			}.Save(this.UserName);
		}

		// Token: 0x0600102D RID: 4141 RVA: 0x0003AB20 File Offset: 0x00038D20
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdChandoan, long IdKham, long IdBenhnhan, string MaLuotkham, short IdBacsikham, DateTime NgayChandoan, string NguoiTao, DateTime NgayTao, string NguoiSua, DateTime? NgaySua, int? IdKhoanoitru, long? IdBuonggiuong, short? IdBuong, short? IdGiuong, long? IdPhieudieutri, byte Noitru, int? IdPhongkham, string TenPhongkham, string Mach, string Nhietdo, string Huyetap, string Nhiptim, string Nhiptho, string Cannang, string Chieucao, string Nhommau, string Ketluan, string HuongDieutri, short? SongayDieutri, short? SoNgayhen, string TrieuchungBandau, string Chandoan, string ChandoanKemtheo, string MabenhChinh, string MabenhPhu, string IpMaytao, string IpMaysua, string TenMaytao, string TenMaysua, string PhanungSautiemchung, byte? KPL1, byte? KPL2, byte? KPL3, byte? KPL4, byte? KPL5, byte? KPL6, byte? KPL7, byte? KPL8, byte? KL1, byte? KL2, byte? KL3, string KetluanNguyennhan, string NhanXet, string ChongchidinhKhac)
		{
			KcbChandoanKetluan kcbChandoanKetluan = new KcbChandoanKetluan();
			kcbChandoanKetluan.MarkOld();
			kcbChandoanKetluan.IsLoaded = true;
			kcbChandoanKetluan.IdChandoan = IdChandoan;
			kcbChandoanKetluan.IdKham = IdKham;
			kcbChandoanKetluan.IdBenhnhan = IdBenhnhan;
			kcbChandoanKetluan.MaLuotkham = MaLuotkham;
			kcbChandoanKetluan.IdBacsikham = IdBacsikham;
			kcbChandoanKetluan.NgayChandoan = NgayChandoan;
			kcbChandoanKetluan.NguoiTao = NguoiTao;
			kcbChandoanKetluan.NgayTao = NgayTao;
			kcbChandoanKetluan.NguoiSua = NguoiSua;
			kcbChandoanKetluan.NgaySua = NgaySua;
			kcbChandoanKetluan.IdKhoanoitru = IdKhoanoitru;
			kcbChandoanKetluan.IdBuonggiuong = IdBuonggiuong;
			kcbChandoanKetluan.IdBuong = IdBuong;
			kcbChandoanKetluan.IdGiuong = IdGiuong;
			kcbChandoanKetluan.IdPhieudieutri = IdPhieudieutri;
			kcbChandoanKetluan.Noitru = Noitru;
			kcbChandoanKetluan.IdPhongkham = IdPhongkham;
			kcbChandoanKetluan.TenPhongkham = TenPhongkham;
			kcbChandoanKetluan.Mach = Mach;
			kcbChandoanKetluan.Nhietdo = Nhietdo;
			kcbChandoanKetluan.Huyetap = Huyetap;
			kcbChandoanKetluan.Nhiptim = Nhiptim;
			kcbChandoanKetluan.Nhiptho = Nhiptho;
			kcbChandoanKetluan.Cannang = Cannang;
			kcbChandoanKetluan.Chieucao = Chieucao;
			kcbChandoanKetluan.Nhommau = Nhommau;
			kcbChandoanKetluan.Ketluan = Ketluan;
			kcbChandoanKetluan.HuongDieutri = HuongDieutri;
			kcbChandoanKetluan.SongayDieutri = SongayDieutri;
			kcbChandoanKetluan.SoNgayhen = SoNgayhen;
			kcbChandoanKetluan.TrieuchungBandau = TrieuchungBandau;
			kcbChandoanKetluan.Chandoan = Chandoan;
			kcbChandoanKetluan.ChandoanKemtheo = ChandoanKemtheo;
			kcbChandoanKetluan.MabenhChinh = MabenhChinh;
			kcbChandoanKetluan.MabenhPhu = MabenhPhu;
			kcbChandoanKetluan.IpMaytao = IpMaytao;
			kcbChandoanKetluan.IpMaysua = IpMaysua;
			kcbChandoanKetluan.TenMaytao = TenMaytao;
			kcbChandoanKetluan.TenMaysua = TenMaysua;
			kcbChandoanKetluan.PhanungSautiemchung = PhanungSautiemchung;
			kcbChandoanKetluan.KPL1 = KPL1;
			kcbChandoanKetluan.KPL2 = KPL2;
			kcbChandoanKetluan.KPL3 = KPL3;
			kcbChandoanKetluan.KPL4 = KPL4;
			kcbChandoanKetluan.KPL5 = KPL5;
			kcbChandoanKetluan.KPL6 = KPL6;
			kcbChandoanKetluan.KPL7 = KPL7;
			kcbChandoanKetluan.KPL8 = KPL8;
			kcbChandoanKetluan.KL1 = KL1;
			kcbChandoanKetluan.KL2 = KL2;
			kcbChandoanKetluan.KL3 = KL3;
			kcbChandoanKetluan.KetluanNguyennhan = KetluanNguyennhan;
			kcbChandoanKetluan.NhanXet = NhanXet;
			kcbChandoanKetluan.ChongchidinhKhac = ChongchidinhKhac;
			kcbChandoanKetluan.Save(this.UserName);
		}

		// Token: 0x04000362 RID: 866
		private KcbChandoanKetluan thisSchemaLoad = new KcbChandoanKetluan();

		// Token: 0x04000363 RID: 867
		private string userName = string.Empty;
	}
}
