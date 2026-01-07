using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002E2 RID: 738
	[DataObject]
	public class Xml2917Controller
	{
		// Token: 0x170020D8 RID: 8408
		// (get) Token: 0x06005D4C RID: 23884 RVA: 0x00178CB4 File Offset: 0x00176EB4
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

		// Token: 0x06005D4D RID: 23885 RVA: 0x00178D24 File Offset: 0x00176F24
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public Xml2917Collection FetchAll()
		{
			Xml2917Collection xml2917Collection = new Xml2917Collection();
			Query query = new Query(Xml2917.Schema);
			xml2917Collection.LoadAndCloseReader(query.ExecuteReader());
			return xml2917Collection;
		}

		// Token: 0x06005D4E RID: 23886 RVA: 0x00178D58 File Offset: 0x00176F58
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml2917Collection FetchByID(object IdXML2)
		{
			return new Xml2917Collection().Where("ID_XML2", IdXML2).Load();
		}

		// Token: 0x06005D4F RID: 23887 RVA: 0x00178D84 File Offset: 0x00176F84
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml2917Collection FetchByQuery(Query qry)
		{
			Xml2917Collection xml2917Collection = new Xml2917Collection();
			xml2917Collection.LoadAndCloseReader(qry.ExecuteReader());
			return xml2917Collection;
		}

		// Token: 0x06005D50 RID: 23888 RVA: 0x00178DAC File Offset: 0x00176FAC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdXML2)
		{
			return ActiveRecord<Xml2917>.Delete(IdXML2) == 1;
		}

		// Token: 0x06005D51 RID: 23889 RVA: 0x00178DC8 File Offset: 0x00176FC8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdXML2)
		{
			return ActiveRecord<Xml2917>.Destroy(IdXML2) == 1;
		}

		// Token: 0x06005D52 RID: 23890 RVA: 0x00178DE4 File Offset: 0x00176FE4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLk, int? Stt, string MaThuoc, string MaNhom, string TenThuoc, string DonViTinh, string HamLuong, string DuongDung, string LieuDung, string SoDangKy, double? SoLuong, decimal? DonGia, int? TyleTt, decimal? ThanhTien, string MaKhoa, string MaBacSi, string MaBenh, string NgayYl, int? MaPttt, string TtThau, int? PhamVi, decimal? MucHuong, decimal? TNguonkhac, decimal? TBntt, decimal? TBhtt, decimal? TBncct, decimal? TNgoaids)
		{
			new Xml2917
			{
				MaLk = MaLk,
				Stt = Stt,
				MaThuoc = MaThuoc,
				MaNhom = MaNhom,
				TenThuoc = TenThuoc,
				DonViTinh = DonViTinh,
				HamLuong = HamLuong,
				DuongDung = DuongDung,
				LieuDung = LieuDung,
				SoDangKy = SoDangKy,
				SoLuong = SoLuong,
				DonGia = DonGia,
				TyleTt = TyleTt,
				ThanhTien = ThanhTien,
				MaKhoa = MaKhoa,
				MaBacSi = MaBacSi,
				MaBenh = MaBenh,
				NgayYl = NgayYl,
				MaPttt = MaPttt,
				TtThau = TtThau,
				PhamVi = PhamVi,
				MucHuong = MucHuong,
				TNguonkhac = TNguonkhac,
				TBntt = TBntt,
				TBhtt = TBhtt,
				TBncct = TBncct,
				TNgoaids = TNgoaids
			}.Save(this.UserName);
		}

		// Token: 0x06005D53 RID: 23891 RVA: 0x00178EF8 File Offset: 0x001770F8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdXML2, string MaLk, int? Stt, string MaThuoc, string MaNhom, string TenThuoc, string DonViTinh, string HamLuong, string DuongDung, string LieuDung, string SoDangKy, double? SoLuong, decimal? DonGia, int? TyleTt, decimal? ThanhTien, string MaKhoa, string MaBacSi, string MaBenh, string NgayYl, int? MaPttt, string TtThau, int? PhamVi, decimal? MucHuong, decimal? TNguonkhac, decimal? TBntt, decimal? TBhtt, decimal? TBncct, decimal? TNgoaids)
		{
			Xml2917 xml = new Xml2917();
			xml.MarkOld();
			xml.IsLoaded = true;
			xml.IdXML2 = IdXML2;
			xml.MaLk = MaLk;
			xml.Stt = Stt;
			xml.MaThuoc = MaThuoc;
			xml.MaNhom = MaNhom;
			xml.TenThuoc = TenThuoc;
			xml.DonViTinh = DonViTinh;
			xml.HamLuong = HamLuong;
			xml.DuongDung = DuongDung;
			xml.LieuDung = LieuDung;
			xml.SoDangKy = SoDangKy;
			xml.SoLuong = SoLuong;
			xml.DonGia = DonGia;
			xml.TyleTt = TyleTt;
			xml.ThanhTien = ThanhTien;
			xml.MaKhoa = MaKhoa;
			xml.MaBacSi = MaBacSi;
			xml.MaBenh = MaBenh;
			xml.NgayYl = NgayYl;
			xml.MaPttt = MaPttt;
			xml.TtThau = TtThau;
			xml.PhamVi = PhamVi;
			xml.MucHuong = MucHuong;
			xml.TNguonkhac = TNguonkhac;
			xml.TBntt = TBntt;
			xml.TBhtt = TBhtt;
			xml.TBncct = TBncct;
			xml.TNgoaids = TNgoaids;
			xml.Save(this.UserName);
		}

		// Token: 0x04001396 RID: 5014
		private Xml2917 thisSchemaLoad = new Xml2917();

		// Token: 0x04001397 RID: 5015
		private string userName = string.Empty;
	}
}
