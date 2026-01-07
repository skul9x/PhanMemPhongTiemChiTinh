using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000A9 RID: 169
	[DataObject]
	public class KcbBaThaoquecayController
	{
		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600129C RID: 4764 RVA: 0x00040F50 File Offset: 0x0003F150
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

		// Token: 0x0600129D RID: 4765 RVA: 0x00040FC0 File Offset: 0x0003F1C0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbBaThaoquecayCollection FetchAll()
		{
			KcbBaThaoquecayCollection kcbBaThaoquecayCollection = new KcbBaThaoquecayCollection();
			Query query = new Query(KcbBaThaoquecay.Schema);
			kcbBaThaoquecayCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbBaThaoquecayCollection;
		}

		// Token: 0x0600129E RID: 4766 RVA: 0x00040FF4 File Offset: 0x0003F1F4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaThaoquecayCollection FetchByID(object Id)
		{
			return new KcbBaThaoquecayCollection().Where("Id", Id).Load();
		}

		// Token: 0x0600129F RID: 4767 RVA: 0x00041020 File Offset: 0x0003F220
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbBaThaoquecayCollection FetchByQuery(Query qry)
		{
			KcbBaThaoquecayCollection kcbBaThaoquecayCollection = new KcbBaThaoquecayCollection();
			kcbBaThaoquecayCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbBaThaoquecayCollection;
		}

		// Token: 0x060012A0 RID: 4768 RVA: 0x00041048 File Offset: 0x0003F248
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<KcbBaThaoquecay>.Delete(Id) == 1;
		}

		// Token: 0x060012A1 RID: 4769 RVA: 0x00041064 File Offset: 0x0003F264
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<KcbBaThaoquecay>.Destroy(Id) == 1;
		}

		// Token: 0x060012A2 RID: 4770 RVA: 0x00041080 File Offset: 0x0003F280
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long? IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string SkSolanmangthai, string SkSolansaythai, string SkSolannaohut, string SkSolande, string SkSocontrai, string SkSocongai, string SkLancothaigannhat, string PkNgaykkc, string PkTinhtrangkinh, string PkBenhphukhoakhac, string BtBenhphukhoa, string BtThuocdadtribenh, string BtDiungthuoc, string BtThuocdadtridiung, string BtBenhnoikhoa, string KttCannang, string KttHuyetap, string KttTim, string KttPhoi, string KttTieuhoa, string KhBpttdadung, string KhBpttdangdung, string XnSieuam, string XnHuyethoc, string XnSinhhoa, string XnNuoctieu, string LdQuehethan, string LdTacdungphu, string LdKhac, DateTime? QtcNgaycay, string QtcNguoicay, string QtcVitricay, string Quatrinhthao, string Xutri, string TinhtrangSauthao, int? SolanIn, string NguoiIn, DateTime? NgayIn, string KttMach, string KhhBienphapDadung, string KhhBienphapDangdung)
		{
			new KcbBaThaoquecay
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
				KttCannang = KttCannang,
				KttHuyetap = KttHuyetap,
				KttTim = KttTim,
				KttPhoi = KttPhoi,
				KttTieuhoa = KttTieuhoa,
				KhBpttdadung = KhBpttdadung,
				KhBpttdangdung = KhBpttdangdung,
				XnSieuam = XnSieuam,
				XnHuyethoc = XnHuyethoc,
				XnSinhhoa = XnSinhhoa,
				XnNuoctieu = XnNuoctieu,
				LdQuehethan = LdQuehethan,
				LdTacdungphu = LdTacdungphu,
				LdKhac = LdKhac,
				QtcNgaycay = QtcNgaycay,
				QtcNguoicay = QtcNguoicay,
				QtcVitricay = QtcVitricay,
				Quatrinhthao = Quatrinhthao,
				Xutri = Xutri,
				TinhtrangSauthao = TinhtrangSauthao,
				SolanIn = SolanIn,
				NguoiIn = NguoiIn,
				NgayIn = NgayIn,
				KttMach = KttMach,
				KhhBienphapDadung = KhhBienphapDadung,
				KhhBienphapDangdung = KhhBienphapDangdung
			}.Save(this.UserName);
		}

		// Token: 0x060012A3 RID: 4771 RVA: 0x000412D8 File Offset: 0x0003F4D8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, long? IdBenhnhan, string MaLuotkham, string TenBenhnhan, string SoBenhAn, string LoaiBenhAn, int? IdBacsykham, DateTime? NgayThuchien, DateTime? NgayTao, string NguoiTao, DateTime? NgaySua, string NguoiSua, string IpMactao, string IpMacsua, DateTime? NgayKham, string VanHoa, string NgheNghiep, string DienThoai, string DiaChi, string ChongHovaten, string ChongDiachi, string ChongVanhoa, string ChongNghenghiep, string SkSolanmangthai, string SkSolansaythai, string SkSolannaohut, string SkSolande, string SkSocontrai, string SkSocongai, string SkLancothaigannhat, string PkNgaykkc, string PkTinhtrangkinh, string PkBenhphukhoakhac, string BtBenhphukhoa, string BtThuocdadtribenh, string BtDiungthuoc, string BtThuocdadtridiung, string BtBenhnoikhoa, string KttCannang, string KttHuyetap, string KttTim, string KttPhoi, string KttTieuhoa, string KhBpttdadung, string KhBpttdangdung, string XnSieuam, string XnHuyethoc, string XnSinhhoa, string XnNuoctieu, string LdQuehethan, string LdTacdungphu, string LdKhac, DateTime? QtcNgaycay, string QtcNguoicay, string QtcVitricay, string Quatrinhthao, string Xutri, string TinhtrangSauthao, int? SolanIn, string NguoiIn, DateTime? NgayIn, string KttMach, string KhhBienphapDadung, string KhhBienphapDangdung)
		{
			KcbBaThaoquecay kcbBaThaoquecay = new KcbBaThaoquecay();
			kcbBaThaoquecay.MarkOld();
			kcbBaThaoquecay.IsLoaded = true;
			kcbBaThaoquecay.Id = Id;
			kcbBaThaoquecay.IdBenhnhan = IdBenhnhan;
			kcbBaThaoquecay.MaLuotkham = MaLuotkham;
			kcbBaThaoquecay.TenBenhnhan = TenBenhnhan;
			kcbBaThaoquecay.SoBenhAn = SoBenhAn;
			kcbBaThaoquecay.LoaiBenhAn = LoaiBenhAn;
			kcbBaThaoquecay.IdBacsykham = IdBacsykham;
			kcbBaThaoquecay.NgayThuchien = NgayThuchien;
			kcbBaThaoquecay.NgayTao = NgayTao;
			kcbBaThaoquecay.NguoiTao = NguoiTao;
			kcbBaThaoquecay.NgaySua = NgaySua;
			kcbBaThaoquecay.NguoiSua = NguoiSua;
			kcbBaThaoquecay.IpMactao = IpMactao;
			kcbBaThaoquecay.IpMacsua = IpMacsua;
			kcbBaThaoquecay.NgayKham = NgayKham;
			kcbBaThaoquecay.VanHoa = VanHoa;
			kcbBaThaoquecay.NgheNghiep = NgheNghiep;
			kcbBaThaoquecay.DienThoai = DienThoai;
			kcbBaThaoquecay.DiaChi = DiaChi;
			kcbBaThaoquecay.ChongHovaten = ChongHovaten;
			kcbBaThaoquecay.ChongDiachi = ChongDiachi;
			kcbBaThaoquecay.ChongVanhoa = ChongVanhoa;
			kcbBaThaoquecay.ChongNghenghiep = ChongNghenghiep;
			kcbBaThaoquecay.SkSolanmangthai = SkSolanmangthai;
			kcbBaThaoquecay.SkSolansaythai = SkSolansaythai;
			kcbBaThaoquecay.SkSolannaohut = SkSolannaohut;
			kcbBaThaoquecay.SkSolande = SkSolande;
			kcbBaThaoquecay.SkSocontrai = SkSocontrai;
			kcbBaThaoquecay.SkSocongai = SkSocongai;
			kcbBaThaoquecay.SkLancothaigannhat = SkLancothaigannhat;
			kcbBaThaoquecay.PkNgaykkc = PkNgaykkc;
			kcbBaThaoquecay.PkTinhtrangkinh = PkTinhtrangkinh;
			kcbBaThaoquecay.PkBenhphukhoakhac = PkBenhphukhoakhac;
			kcbBaThaoquecay.BtBenhphukhoa = BtBenhphukhoa;
			kcbBaThaoquecay.BtThuocdadtribenh = BtThuocdadtribenh;
			kcbBaThaoquecay.BtDiungthuoc = BtDiungthuoc;
			kcbBaThaoquecay.BtThuocdadtridiung = BtThuocdadtridiung;
			kcbBaThaoquecay.BtBenhnoikhoa = BtBenhnoikhoa;
			kcbBaThaoquecay.KttCannang = KttCannang;
			kcbBaThaoquecay.KttHuyetap = KttHuyetap;
			kcbBaThaoquecay.KttTim = KttTim;
			kcbBaThaoquecay.KttPhoi = KttPhoi;
			kcbBaThaoquecay.KttTieuhoa = KttTieuhoa;
			kcbBaThaoquecay.KhBpttdadung = KhBpttdadung;
			kcbBaThaoquecay.KhBpttdangdung = KhBpttdangdung;
			kcbBaThaoquecay.XnSieuam = XnSieuam;
			kcbBaThaoquecay.XnHuyethoc = XnHuyethoc;
			kcbBaThaoquecay.XnSinhhoa = XnSinhhoa;
			kcbBaThaoquecay.XnNuoctieu = XnNuoctieu;
			kcbBaThaoquecay.LdQuehethan = LdQuehethan;
			kcbBaThaoquecay.LdTacdungphu = LdTacdungphu;
			kcbBaThaoquecay.LdKhac = LdKhac;
			kcbBaThaoquecay.QtcNgaycay = QtcNgaycay;
			kcbBaThaoquecay.QtcNguoicay = QtcNguoicay;
			kcbBaThaoquecay.QtcVitricay = QtcVitricay;
			kcbBaThaoquecay.Quatrinhthao = Quatrinhthao;
			kcbBaThaoquecay.Xutri = Xutri;
			kcbBaThaoquecay.TinhtrangSauthao = TinhtrangSauthao;
			kcbBaThaoquecay.SolanIn = SolanIn;
			kcbBaThaoquecay.NguoiIn = NguoiIn;
			kcbBaThaoquecay.NgayIn = NgayIn;
			kcbBaThaoquecay.KttMach = KttMach;
			kcbBaThaoquecay.KhhBienphapDadung = KhhBienphapDadung;
			kcbBaThaoquecay.KhhBienphapDangdung = KhhBienphapDangdung;
			kcbBaThaoquecay.Save(this.UserName);
		}

		// Token: 0x040003D5 RID: 981
		private KcbBaThaoquecay thisSchemaLoad = new KcbBaThaoquecay();

		// Token: 0x040003D6 RID: 982
		private string userName = string.Empty;
	}
}
