using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A1 RID: 161
	[DataObject]
	public class KcbBaCaytranhthaiController
	{
		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x060010A4 RID: 4260 RVA: 0x000380C0 File Offset: 0x000362C0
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

		// Token: 0x060010A5 RID: 4261 RVA: 0x00038130 File Offset: 0x00036330
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBaCaytranhthaiCollection FetchAll()
		{
			KcbBaCaytranhthaiCollection kcbBaCaytranhthaiCollection = new KcbBaCaytranhthaiCollection();
			Query query = new Query(KcbBaCaytranhthai.Schema);
			kcbBaCaytranhthaiCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBaCaytranhthaiCollection;
		}

		// Token: 0x060010A6 RID: 4262 RVA: 0x00038164 File Offset: 0x00036364
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaCaytranhthaiCollection FetchByID(object Id)
		{
			return new KcbBaCaytranhthaiCollection().Where("Id", Id).Load();
		}

		// Token: 0x060010A7 RID: 4263 RVA: 0x00038190 File Offset: 0x00036390
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaCaytranhthaiCollection FetchByQuery(Query qry)
		{
			KcbBaCaytranhthaiCollection kcbBaCaytranhthaiCollection = new KcbBaCaytranhthaiCollection();
			kcbBaCaytranhthaiCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBaCaytranhthaiCollection;
		}

		// Token: 0x060010A8 RID: 4264 RVA: 0x000381B8 File Offset: 0x000363B8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBaCaytranhthai>.Delete(Id) == 1;
		}

		// Token: 0x060010A9 RID: 4265 RVA: 0x000381D4 File Offset: 0x000363D4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBaCaytranhthai>.Destroy(Id) == 1;
		}

		// Token: 0x060010AA RID: 4266 RVA: 0x000381F0 File Offset: 0x000363F0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string SkSolanmangthai, string SkSolansaythai, string SkSolannaohut, string SkSolande, string SkSocontrai, string SkSocongai, string SkLancothaigannhat, string PkNgaykkc, string PkTinhtrangkinh, string PkBenhphukhoakhac, string BtBenhphukhoa, string BtThuocdadtribenh, string BtDiungthuoc, string BtThuocdadtridiung, string BtBenhnoikhoa, string KttHuyetap, string KttCannang, string KttTim, string KttPhoi, string KttTieuhoa, string XnHcg, string XnSieuam, string TcAmhobt, string TcAmhoviem, string TcAmhovettrang, string TcAmhosui, string TcAmdaobt, string TcAmdaoviem, string TcAmdaosui, string TcCotucungbt, string TcCotucunglotuyen, string TcCotucungloet, string TcCotucungtrot, string TcTucungbt, string TcTucungto, string TcPptraibt, string TcPptraine, string TcPptraidau, string TcPptraito, string TcPpphaibt, string TcPpphaine, string TcPpphaidau, string TcPpphaito, string SlSaukinh, string SlSauxaythaitunhien, string SlSauphathai, string SlSaude, string SlDangchoconbu, string Ketluan, string QuatrinhCay, string Xutri, string Tinhtrangsaucay, int? IdDienbiencay, string BpDadung, string BpDangdung, string KttMach, string TcCotucungviem, int? SolanIn, string NguoiIn, DateTime? NgayIn)
		{
			new KcbBaCaytranhthai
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
				SkSolanmangthai = SkSolanmangthai,
				SkSolansaythai = SkSolansaythai,
				SkSolannaohut = SkSolannaohut,
				SkSolande = SkSolande,
				SkSocontrai = SkSocontrai,
				SkSocongai = SkSocongai,
				SkLancothaigannhat = SkLancothaigannhat,
				PkNgaykkc = PkNgaykkc,
				PkTinhtrangkinh = PkTinhtrangkinh,
				PkBenhphukhoakhac = PkBenhphukhoakhac,
				BtBenhphukhoa = BtBenhphukhoa,
				BtThuocdadtribenh = BtThuocdadtribenh,
				BtDiungthuoc = BtDiungthuoc,
				BtThuocdadtridiung = BtThuocdadtridiung,
				BtBenhnoikhoa = BtBenhnoikhoa,
				KttHuyetap = KttHuyetap,
				KttCannang = KttCannang,
				KttTim = KttTim,
				KttPhoi = KttPhoi,
				KttTieuhoa = KttTieuhoa,
				XnHcg = XnHcg,
				XnSieuam = XnSieuam,
				TcAmhobt = TcAmhobt,
				TcAmhoviem = TcAmhoviem,
				TcAmhovettrang = TcAmhovettrang,
				TcAmhosui = TcAmhosui,
				TcAmdaobt = TcAmdaobt,
				TcAmdaoviem = TcAmdaoviem,
				TcAmdaosui = TcAmdaosui,
				TcCotucungbt = TcCotucungbt,
				TcCotucunglotuyen = TcCotucunglotuyen,
				TcCotucungloet = TcCotucungloet,
				TcCotucungtrot = TcCotucungtrot,
				TcTucungbt = TcTucungbt,
				TcTucungto = TcTucungto,
				TcPptraibt = TcPptraibt,
				TcPptraine = TcPptraine,
				TcPptraidau = TcPptraidau,
				TcPptraito = TcPptraito,
				TcPpphaibt = TcPpphaibt,
				TcPpphaine = TcPpphaine,
				TcPpphaidau = TcPpphaidau,
				TcPpphaito = TcPpphaito,
				SlSaukinh = SlSaukinh,
				SlSauxaythaitunhien = SlSauxaythaitunhien,
				SlSauphathai = SlSauphathai,
				SlSaude = SlSaude,
				SlDangchoconbu = SlDangchoconbu,
				Ketluan = Ketluan,
				QuatrinhCay = QuatrinhCay,
				Xutri = Xutri,
				Tinhtrangsaucay = Tinhtrangsaucay,
				IdDienbiencay = IdDienbiencay,
				BpDadung = BpDadung,
				BpDangdung = BpDangdung,
				KttMach = KttMach,
				TcCotucungviem = TcCotucungviem,
				SolanIn = SolanIn,
				NguoiIn = NguoiIn,
				NgayIn = NgayIn
			}.Save(this.UserName);
		}

		// Token: 0x060010AB RID: 4267 RVA: 0x000384F0 File Offset: 0x000366F0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string SkSolanmangthai, string SkSolansaythai, string SkSolannaohut, string SkSolande, string SkSocontrai, string SkSocongai, string SkLancothaigannhat, string PkNgaykkc, string PkTinhtrangkinh, string PkBenhphukhoakhac, string BtBenhphukhoa, string BtThuocdadtribenh, string BtDiungthuoc, string BtThuocdadtridiung, string BtBenhnoikhoa, string KttHuyetap, string KttCannang, string KttTim, string KttPhoi, string KttTieuhoa, string XnHcg, string XnSieuam, string TcAmhobt, string TcAmhoviem, string TcAmhovettrang, string TcAmhosui, string TcAmdaobt, string TcAmdaoviem, string TcAmdaosui, string TcCotucungbt, string TcCotucunglotuyen, string TcCotucungloet, string TcCotucungtrot, string TcTucungbt, string TcTucungto, string TcPptraibt, string TcPptraine, string TcPptraidau, string TcPptraito, string TcPpphaibt, string TcPpphaine, string TcPpphaidau, string TcPpphaito, string SlSaukinh, string SlSauxaythaitunhien, string SlSauphathai, string SlSaude, string SlDangchoconbu, string Ketluan, string QuatrinhCay, string Xutri, string Tinhtrangsaucay, int? IdDienbiencay, string BpDadung, string BpDangdung, string KttMach, string TcCotucungviem, int? SolanIn, string NguoiIn, DateTime? NgayIn)
		{
			KcbBaCaytranhthai kcbBaCaytranhthai = new KcbBaCaytranhthai();
			kcbBaCaytranhthai.MarkOld();
			kcbBaCaytranhthai.IsLoaded = true;
			kcbBaCaytranhthai.Id = Id;
			kcbBaCaytranhthai.IdBenhnhan = IdBenhnhan;
			kcbBaCaytranhthai.MaLuotkham = MaLuotkham;
			kcbBaCaytranhthai.TenBenhnhan = TenBenhnhan;
			kcbBaCaytranhthai.SoBenhAn = SoBenhAn;
			kcbBaCaytranhthai.LoaiBenhAn = LoaiBenhAn;
			kcbBaCaytranhthai.IdBacsykham = IdBacsykham;
			kcbBaCaytranhthai.NgayThuchien = NgayThuchien;
			kcbBaCaytranhthai.NgayTao = NgayTao;
			kcbBaCaytranhthai.NguoiTao = NguoiTao;
			kcbBaCaytranhthai.NgaySua = NgaySua;
			kcbBaCaytranhthai.NguoiSua = NguoiSua;
			kcbBaCaytranhthai.IpMactao = IpMactao;
			kcbBaCaytranhthai.IpMacsua = IpMacsua;
			kcbBaCaytranhthai.NgayKham = NgayKham;
			kcbBaCaytranhthai.VanHoa = VanHoa;
			kcbBaCaytranhthai.NgheNghiep = NgheNghiep;
			kcbBaCaytranhthai.DienThoai = DienThoai;
			kcbBaCaytranhthai.DiaChi = DiaChi;
			kcbBaCaytranhthai.ChongHovaten = ChongHovaten;
			kcbBaCaytranhthai.ChongDiachi = ChongDiachi;
			kcbBaCaytranhthai.ChongVanhoa = ChongVanhoa;
			kcbBaCaytranhthai.ChongNghenghiep = ChongNghenghiep;
			kcbBaCaytranhthai.SkSolanmangthai = SkSolanmangthai;
			kcbBaCaytranhthai.SkSolansaythai = SkSolansaythai;
			kcbBaCaytranhthai.SkSolannaohut = SkSolannaohut;
			kcbBaCaytranhthai.SkSolande = SkSolande;
			kcbBaCaytranhthai.SkSocontrai = SkSocontrai;
			kcbBaCaytranhthai.SkSocongai = SkSocongai;
			kcbBaCaytranhthai.SkLancothaigannhat = SkLancothaigannhat;
			kcbBaCaytranhthai.PkNgaykkc = PkNgaykkc;
			kcbBaCaytranhthai.PkTinhtrangkinh = PkTinhtrangkinh;
			kcbBaCaytranhthai.PkBenhphukhoakhac = PkBenhphukhoakhac;
			kcbBaCaytranhthai.BtBenhphukhoa = BtBenhphukhoa;
			kcbBaCaytranhthai.BtThuocdadtribenh = BtThuocdadtribenh;
			kcbBaCaytranhthai.BtDiungthuoc = BtDiungthuoc;
			kcbBaCaytranhthai.BtThuocdadtridiung = BtThuocdadtridiung;
			kcbBaCaytranhthai.BtBenhnoikhoa = BtBenhnoikhoa;
			kcbBaCaytranhthai.KttHuyetap = KttHuyetap;
			kcbBaCaytranhthai.KttCannang = KttCannang;
			kcbBaCaytranhthai.KttTim = KttTim;
			kcbBaCaytranhthai.KttPhoi = KttPhoi;
			kcbBaCaytranhthai.KttTieuhoa = KttTieuhoa;
			kcbBaCaytranhthai.XnHcg = XnHcg;
			kcbBaCaytranhthai.XnSieuam = XnSieuam;
			kcbBaCaytranhthai.TcAmhobt = TcAmhobt;
			kcbBaCaytranhthai.TcAmhoviem = TcAmhoviem;
			kcbBaCaytranhthai.TcAmhovettrang = TcAmhovettrang;
			kcbBaCaytranhthai.TcAmhosui = TcAmhosui;
			kcbBaCaytranhthai.TcAmdaobt = TcAmdaobt;
			kcbBaCaytranhthai.TcAmdaoviem = TcAmdaoviem;
			kcbBaCaytranhthai.TcAmdaosui = TcAmdaosui;
			kcbBaCaytranhthai.TcCotucungbt = TcCotucungbt;
			kcbBaCaytranhthai.TcCotucunglotuyen = TcCotucunglotuyen;
			kcbBaCaytranhthai.TcCotucungloet = TcCotucungloet;
			kcbBaCaytranhthai.TcCotucungtrot = TcCotucungtrot;
			kcbBaCaytranhthai.TcTucungbt = TcTucungbt;
			kcbBaCaytranhthai.TcTucungto = TcTucungto;
			kcbBaCaytranhthai.TcPptraibt = TcPptraibt;
			kcbBaCaytranhthai.TcPptraine = TcPptraine;
			kcbBaCaytranhthai.TcPptraidau = TcPptraidau;
			kcbBaCaytranhthai.TcPptraito = TcPptraito;
			kcbBaCaytranhthai.TcPpphaibt = TcPpphaibt;
			kcbBaCaytranhthai.TcPpphaine = TcPpphaine;
			kcbBaCaytranhthai.TcPpphaidau = TcPpphaidau;
			kcbBaCaytranhthai.TcPpphaito = TcPpphaito;
			kcbBaCaytranhthai.SlSaukinh = SlSaukinh;
			kcbBaCaytranhthai.SlSauxaythaitunhien = SlSauxaythaitunhien;
			kcbBaCaytranhthai.SlSauphathai = SlSauphathai;
			kcbBaCaytranhthai.SlSaude = SlSaude;
			kcbBaCaytranhthai.SlDangchoconbu = SlDangchoconbu;
			kcbBaCaytranhthai.Ketluan = Ketluan;
			kcbBaCaytranhthai.QuatrinhCay = QuatrinhCay;
			kcbBaCaytranhthai.Xutri = Xutri;
			kcbBaCaytranhthai.Tinhtrangsaucay = Tinhtrangsaucay;
			kcbBaCaytranhthai.IdDienbiencay = IdDienbiencay;
			kcbBaCaytranhthai.BpDadung = BpDadung;
			kcbBaCaytranhthai.BpDangdung = BpDangdung;
			kcbBaCaytranhthai.KttMach = KttMach;
			kcbBaCaytranhthai.TcCotucungviem = TcCotucungviem;
			kcbBaCaytranhthai.SolanIn = SolanIn;
			kcbBaCaytranhthai.NguoiIn = NguoiIn;
			kcbBaCaytranhthai.NgayIn = NgayIn;
			kcbBaCaytranhthai.Save(this.UserName);
		}

		// Token: 0x04000353 RID: 851
		private KcbBaCaytranhthai thisSchemaLoad = new KcbBaCaytranhthai();

		// Token: 0x04000354 RID: 852
		private string userName = string.Empty;
	}
}
