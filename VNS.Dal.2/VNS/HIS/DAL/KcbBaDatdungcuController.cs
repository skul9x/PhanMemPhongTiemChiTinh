using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A5 RID: 165
	[DataObject]
	public class KcbBaDatdungcuController
	{
		// Token: 0x170005E0 RID: 1504
		// (get) Token: 0x0600119D RID: 4509 RVA: 0x0003C7D0 File Offset: 0x0003A9D0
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

		// Token: 0x0600119E RID: 4510 RVA: 0x0003C840 File Offset: 0x0003AA40
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBaDatdungcuCollection FetchAll()
		{
			KcbBaDatdungcuCollection kcbBaDatdungcuCollection = new KcbBaDatdungcuCollection();
			Query query = new Query(KcbBaDatdungcu.Schema);
			kcbBaDatdungcuCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBaDatdungcuCollection;
		}

		// Token: 0x0600119F RID: 4511 RVA: 0x0003C874 File Offset: 0x0003AA74
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaDatdungcuCollection FetchByID(object Id)
		{
			return new KcbBaDatdungcuCollection().Where("Id", Id).Load();
		}

		// Token: 0x060011A0 RID: 4512 RVA: 0x0003C8A0 File Offset: 0x0003AAA0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaDatdungcuCollection FetchByQuery(Query qry)
		{
			KcbBaDatdungcuCollection kcbBaDatdungcuCollection = new KcbBaDatdungcuCollection();
			kcbBaDatdungcuCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBaDatdungcuCollection;
		}

		// Token: 0x060011A1 RID: 4513 RVA: 0x0003C8C8 File Offset: 0x0003AAC8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBaDatdungcu>.Delete(Id) == 1;
		}

		// Token: 0x060011A2 RID: 4514 RVA: 0x0003C8E4 File Offset: 0x0003AAE4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBaDatdungcu>.Destroy(Id) == 1;
		}

		// Token: 0x060011A3 RID: 4515 RVA: 0x0003C900 File Offset: 0x0003AB00
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, long? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string PkChukykinh, string PkChukykhongdeu, string PkLuonghuyet, string PkBenhphukhoa, string PkDtriodau, string PkBpttdadung, string SkTongsocothai, string SkDe, string SkSay, string SkNao, string SkHut, string SkSocontrai, string SkSocongai, string SkTuoiconbenhat, string SkKykinhcuoi, string TtToanthan, string TtMach, string TtCannang, string TtHuyetap, string TtNhietdo, string NkNoikhoa, string KsAmho, string KsAmdao, string KsCotucung, string KsPhanphu, string TtDienbien, string TtLoaivong, string TtNuocsx, string TtThuocsaudatvong, string TtNhanxettoantrang, string KlLan1, string KlLan2, string KlLan3, string KlLan4, string KlNhanxetchung, int? SolanIn, string NguoiIn, DateTime? NgayIn, string KsTucung)
		{
			new KcbBaDatdungcu
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				TenBenhnhan = TenBenhnhan,
				SoBenhAn = SoBenhAn,
				LoaiBenhAn = LoaiBenhAn,
				IdBacsykham = IdBacsykham,
				NgayThuchien = NgayThuchien,
				NgayTao = NgayTao,
				NguoiTao = NguoiTao,
				NgaySua = NgaySua,
				NguoiSua = NguoiSua,
				IpMactao = IpMactao,
				IpMacsua = IpMacsua,
				NgayKham = NgayKham,
				VanHoa = VanHoa,
				NgheNghiep = NgheNghiep,
				DienThoai = DienThoai,
				DiaChi = DiaChi,
				ChongHovaten = ChongHovaten,
				ChongDiachi = ChongDiachi,
				ChongVanhoa = ChongVanhoa,
				ChongNghenghiep = ChongNghenghiep,
				PkChukykinh = PkChukykinh,
				PkChukykhongdeu = PkChukykhongdeu,
				PkLuonghuyet = PkLuonghuyet,
				PkBenhphukhoa = PkBenhphukhoa,
				PkDtriodau = PkDtriodau,
				PkBpttdadung = PkBpttdadung,
				SkTongsocothai = SkTongsocothai,
				SkDe = SkDe,
				SkSay = SkSay,
				SkNao = SkNao,
				SkHut = SkHut,
				SkSocontrai = SkSocontrai,
				SkSocongai = SkSocongai,
				SkTuoiconbenhat = SkTuoiconbenhat,
				SkKykinhcuoi = SkKykinhcuoi,
				TtToanthan = TtToanthan,
				TtMach = TtMach,
				TtCannang = TtCannang,
				TtHuyetap = TtHuyetap,
				TtNhietdo = TtNhietdo,
				NkNoikhoa = NkNoikhoa,
				KsAmho = KsAmho,
				KsAmdao = KsAmdao,
				KsCotucung = KsCotucung,
				KsPhanphu = KsPhanphu,
				TtDienbien = TtDienbien,
				TtLoaivong = TtLoaivong,
				TtNuocsx = TtNuocsx,
				TtThuocsaudatvong = TtThuocsaudatvong,
				TtNhanxettoantrang = TtNhanxettoantrang,
				KlLan1 = KlLan1,
				KlLan2 = KlLan2,
				KlLan3 = KlLan3,
				KlLan4 = KlLan4,
				KlNhanxetchung = KlNhanxetchung,
				SolanIn = SolanIn,
				NguoiIn = NguoiIn,
				NgayIn = NgayIn,
				KsTucung = KsTucung
			}.Save(this.UserName);
		}

		// Token: 0x060011A4 RID: 4516 RVA: 0x0003CB44 File Offset: 0x0003AD44
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, long? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string PkChukykinh, string PkChukykhongdeu, string PkLuonghuyet, string PkBenhphukhoa, string PkDtriodau, string PkBpttdadung, string SkTongsocothai, string SkDe, string SkSay, string SkNao, string SkHut, string SkSocontrai, string SkSocongai, string SkTuoiconbenhat, string SkKykinhcuoi, string TtToanthan, string TtMach, string TtCannang, string TtHuyetap, string TtNhietdo, string NkNoikhoa, string KsAmho, string KsAmdao, string KsCotucung, string KsPhanphu, string TtDienbien, string TtLoaivong, string TtNuocsx, string TtThuocsaudatvong, string TtNhanxettoantrang, string KlLan1, string KlLan2, string KlLan3, string KlLan4, string KlNhanxetchung, int? SolanIn, string NguoiIn, DateTime? NgayIn, string KsTucung)
		{
			KcbBaDatdungcu kcbBaDatdungcu = new KcbBaDatdungcu();
			kcbBaDatdungcu.MarkOld();
			kcbBaDatdungcu.IsLoaded = true;
			kcbBaDatdungcu.Id = Id;
			kcbBaDatdungcu.IdBenhnhan = IdBenhnhan;
			kcbBaDatdungcu.MaLuotkham = MaLuotkham;
			kcbBaDatdungcu.TenBenhnhan = TenBenhnhan;
			kcbBaDatdungcu.SoBenhAn = SoBenhAn;
			kcbBaDatdungcu.LoaiBenhAn = LoaiBenhAn;
			kcbBaDatdungcu.IdBacsykham = IdBacsykham;
			kcbBaDatdungcu.NgayThuchien = NgayThuchien;
			kcbBaDatdungcu.NgayTao = NgayTao;
			kcbBaDatdungcu.NguoiTao = NguoiTao;
			kcbBaDatdungcu.NgaySua = NgaySua;
			kcbBaDatdungcu.NguoiSua = NguoiSua;
			kcbBaDatdungcu.IpMactao = IpMactao;
			kcbBaDatdungcu.IpMacsua = IpMacsua;
			kcbBaDatdungcu.NgayKham = NgayKham;
			kcbBaDatdungcu.VanHoa = VanHoa;
			kcbBaDatdungcu.NgheNghiep = NgheNghiep;
			kcbBaDatdungcu.DienThoai = DienThoai;
			kcbBaDatdungcu.DiaChi = DiaChi;
			kcbBaDatdungcu.ChongHovaten = ChongHovaten;
			kcbBaDatdungcu.ChongDiachi = ChongDiachi;
			kcbBaDatdungcu.ChongVanhoa = ChongVanhoa;
			kcbBaDatdungcu.ChongNghenghiep = ChongNghenghiep;
			kcbBaDatdungcu.PkChukykinh = PkChukykinh;
			kcbBaDatdungcu.PkChukykhongdeu = PkChukykhongdeu;
			kcbBaDatdungcu.PkLuonghuyet = PkLuonghuyet;
			kcbBaDatdungcu.PkBenhphukhoa = PkBenhphukhoa;
			kcbBaDatdungcu.PkDtriodau = PkDtriodau;
			kcbBaDatdungcu.PkBpttdadung = PkBpttdadung;
			kcbBaDatdungcu.SkTongsocothai = SkTongsocothai;
			kcbBaDatdungcu.SkDe = SkDe;
			kcbBaDatdungcu.SkSay = SkSay;
			kcbBaDatdungcu.SkNao = SkNao;
			kcbBaDatdungcu.SkHut = SkHut;
			kcbBaDatdungcu.SkSocontrai = SkSocontrai;
			kcbBaDatdungcu.SkSocongai = SkSocongai;
			kcbBaDatdungcu.SkTuoiconbenhat = SkTuoiconbenhat;
			kcbBaDatdungcu.SkKykinhcuoi = SkKykinhcuoi;
			kcbBaDatdungcu.TtToanthan = TtToanthan;
			kcbBaDatdungcu.TtMach = TtMach;
			kcbBaDatdungcu.TtCannang = TtCannang;
			kcbBaDatdungcu.TtHuyetap = TtHuyetap;
			kcbBaDatdungcu.TtNhietdo = TtNhietdo;
			kcbBaDatdungcu.NkNoikhoa = NkNoikhoa;
			kcbBaDatdungcu.KsAmho = KsAmho;
			kcbBaDatdungcu.KsAmdao = KsAmdao;
			kcbBaDatdungcu.KsCotucung = KsCotucung;
			kcbBaDatdungcu.KsPhanphu = KsPhanphu;
			kcbBaDatdungcu.TtDienbien = TtDienbien;
			kcbBaDatdungcu.TtLoaivong = TtLoaivong;
			kcbBaDatdungcu.TtNuocsx = TtNuocsx;
			kcbBaDatdungcu.TtThuocsaudatvong = TtThuocsaudatvong;
			kcbBaDatdungcu.TtNhanxettoantrang = TtNhanxettoantrang;
			kcbBaDatdungcu.KlLan1 = KlLan1;
			kcbBaDatdungcu.KlLan2 = KlLan2;
			kcbBaDatdungcu.KlLan3 = KlLan3;
			kcbBaDatdungcu.KlLan4 = KlLan4;
			kcbBaDatdungcu.KlNhanxetchung = KlNhanxetchung;
			kcbBaDatdungcu.SolanIn = SolanIn;
			kcbBaDatdungcu.NguoiIn = NguoiIn;
			kcbBaDatdungcu.NgayIn = NgayIn;
			kcbBaDatdungcu.KsTucung = KsTucung;
			kcbBaDatdungcu.Save(this.UserName);
		}

		// Token: 0x04000393 RID: 915
		private KcbBaDatdungcu thisSchemaLoad = new KcbBaDatdungcu();

		// Token: 0x04000394 RID: 916
		private string userName = string.Empty;
	}
}
