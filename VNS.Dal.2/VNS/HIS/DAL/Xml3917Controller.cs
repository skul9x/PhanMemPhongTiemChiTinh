using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020002E6 RID: 742
	[DataObject]
	public class Xml3917Controller
	{
		// Token: 0x17002116 RID: 8470
		// (get) Token: 0x06005DE5 RID: 24037 RVA: 0x0017B218 File Offset: 0x00179418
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

		// Token: 0x06005DE6 RID: 24038 RVA: 0x0017B288 File Offset: 0x00179488
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public Xml3917Collection FetchAll()
		{
			Xml3917Collection xml3917Collection = new Xml3917Collection();
			Query query = new Query(Xml3917.Schema);
			xml3917Collection.LoadAndCloseReader(query.ExecuteReader());
			return xml3917Collection;
		}

		// Token: 0x06005DE7 RID: 24039 RVA: 0x0017B2BC File Offset: 0x001794BC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml3917Collection FetchByID(object IdXML3)
		{
			return new Xml3917Collection().Where("ID_XML3", IdXML3).Load();
		}

		// Token: 0x06005DE8 RID: 24040 RVA: 0x0017B2E8 File Offset: 0x001794E8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public Xml3917Collection FetchByQuery(Query qry)
		{
			Xml3917Collection xml3917Collection = new Xml3917Collection();
			xml3917Collection.LoadAndCloseReader(qry.ExecuteReader());
			return xml3917Collection;
		}

		// Token: 0x06005DE9 RID: 24041 RVA: 0x0017B310 File Offset: 0x00179510
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdXML3)
		{
			return ActiveRecord<Xml3917>.Delete(IdXML3) == 1;
		}

		// Token: 0x06005DEA RID: 24042 RVA: 0x0017B32C File Offset: 0x0017952C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdXML3)
		{
			return ActiveRecord<Xml3917>.Destroy(IdXML3) == 1;
		}

		// Token: 0x06005DEB RID: 24043 RVA: 0x0017B348 File Offset: 0x00179548
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLk, int? Stt, string MaDichVu, string MaVatTu, string MaNhom, string TenDichVu, string DonViTinh, decimal? SoLuong, decimal? DonGia, int? TyleTt, decimal? ThanhTien, string MaKhoa, string MaBacSi, string MaBenh, string NgayYl, string NgayKq, int? MaPttt, string GoiVtyt, string TenVatTu, int? PhamVi, string TtThau, decimal? TTrantt, int? MucHuong, decimal? TNguonkhac, decimal? TBntt, decimal? TBhtt, decimal? TBncct, decimal? TNgoaids, string MaGiuong)
		{
			new Xml3917
			{
				MaLk = MaLk,
				Stt = Stt,
				MaDichVu = MaDichVu,
				MaVatTu = MaVatTu,
				MaNhom = MaNhom,
				TenDichVu = TenDichVu,
				DonViTinh = DonViTinh,
				SoLuong = SoLuong,
				DonGia = DonGia,
				TyleTt = TyleTt,
				ThanhTien = ThanhTien,
				MaKhoa = MaKhoa,
				MaBacSi = MaBacSi,
				MaBenh = MaBenh,
				NgayYl = NgayYl,
				NgayKq = NgayKq,
				MaPttt = MaPttt,
				GoiVtyt = GoiVtyt,
				TenVatTu = TenVatTu,
				PhamVi = PhamVi,
				TtThau = TtThau,
				TTrantt = TTrantt,
				MucHuong = MucHuong,
				TNguonkhac = TNguonkhac,
				TBntt = TBntt,
				TBhtt = TBhtt,
				TBncct = TBncct,
				TNgoaids = TNgoaids,
				MaGiuong = MaGiuong
			}.Save(this.UserName);
		}

		// Token: 0x06005DEC RID: 24044 RVA: 0x0017B46C File Offset: 0x0017966C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaLk, int? Stt, string MaDichVu, string MaVatTu, string MaNhom, string TenDichVu, string DonViTinh, decimal? SoLuong, decimal? DonGia, int? TyleTt, decimal? ThanhTien, string MaKhoa, string MaBacSi, string MaBenh, string NgayYl, string NgayKq, int? MaPttt, string GoiVtyt, string TenVatTu, int? PhamVi, string TtThau, decimal? TTrantt, int? MucHuong, decimal? TNguonkhac, decimal? TBntt, decimal? TBhtt, decimal? TBncct, decimal? TNgoaids, string MaGiuong, long IdXML3)
		{
			Xml3917 xml = new Xml3917();
			xml.MarkOld();
			xml.IsLoaded = true;
			xml.MaLk = MaLk;
			xml.Stt = Stt;
			xml.MaDichVu = MaDichVu;
			xml.MaVatTu = MaVatTu;
			xml.MaNhom = MaNhom;
			xml.TenDichVu = TenDichVu;
			xml.DonViTinh = DonViTinh;
			xml.SoLuong = SoLuong;
			xml.DonGia = DonGia;
			xml.TyleTt = TyleTt;
			xml.ThanhTien = ThanhTien;
			xml.MaKhoa = MaKhoa;
			xml.MaBacSi = MaBacSi;
			xml.MaBenh = MaBenh;
			xml.NgayYl = NgayYl;
			xml.NgayKq = NgayKq;
			xml.MaPttt = MaPttt;
			xml.GoiVtyt = GoiVtyt;
			xml.TenVatTu = TenVatTu;
			xml.PhamVi = PhamVi;
			xml.TtThau = TtThau;
			xml.TTrantt = TTrantt;
			xml.MucHuong = MucHuong;
			xml.TNguonkhac = TNguonkhac;
			xml.TBntt = TBntt;
			xml.TBhtt = TBhtt;
			xml.TBncct = TBncct;
			xml.TNgoaids = TNgoaids;
			xml.MaGiuong = MaGiuong;
			xml.IdXML3 = IdXML3;
			xml.Save(this.UserName);
		}

		// Token: 0x040013B6 RID: 5046
		private Xml3917 thisSchemaLoad = new Xml3917();

		// Token: 0x040013B7 RID: 5047
		private string userName = string.Empty;
	}
}
