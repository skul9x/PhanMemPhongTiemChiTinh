using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015D RID: 349
	[DataObject]
	public class MethaKhamDtriController
	{
		// Token: 0x170012BF RID: 4799
		// (get) Token: 0x06002FBB RID: 12219 RVA: 0x000B6858 File Offset: 0x000B4A58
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

		// Token: 0x06002FBC RID: 12220 RVA: 0x000B68C8 File Offset: 0x000B4AC8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public MethaKhamDtriCollection FetchAll()
		{
			MethaKhamDtriCollection methaKhamDtriCollection = new MethaKhamDtriCollection();
			Query query = new Query(MethaKhamDtri.Schema);
			methaKhamDtriCollection.LoadAndCloseReader(query.ExecuteReader());
			return methaKhamDtriCollection;
		}

		// Token: 0x06002FBD RID: 12221 RVA: 0x000B68FC File Offset: 0x000B4AFC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaKhamDtriCollection FetchByID(object IdKham)
		{
			return new MethaKhamDtriCollection().Where("id_kham", IdKham).Load();
		}

		// Token: 0x06002FBE RID: 12222 RVA: 0x000B6928 File Offset: 0x000B4B28
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaKhamDtriCollection FetchByQuery(Query qry)
		{
			MethaKhamDtriCollection methaKhamDtriCollection = new MethaKhamDtriCollection();
			methaKhamDtriCollection.LoadAndCloseReader(qry.ExecuteReader());
			return methaKhamDtriCollection;
		}

		// Token: 0x06002FBF RID: 12223 RVA: 0x000B6950 File Offset: 0x000B4B50
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdKham)
		{
			return ActiveRecord<MethaKhamDtri>.Delete(IdKham) == 1;
		}

		// Token: 0x06002FC0 RID: 12224 RVA: 0x000B696C File Offset: 0x000B4B6C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdKham)
		{
			return ActiveRecord<MethaKhamDtri>.Destroy(IdKham) == 1;
		}

		// Token: 0x06002FC1 RID: 12225 RVA: 0x000B6988 File Offset: 0x000B4B88
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDieutri, long IdBenhnhan, string MaLoaikham, string HuongDexuat, short? SongayKham, DateTime? NgayBatdau, DateTime? NgayKetthuc, short IdBacsyKham, DateTime? NgaykhamGannhat, byte? KThemmatuy, byte? KNgatmuiorhathoi, byte? KChaynuocmat, byte? KDaucoorchuotrut, byte? KCocungbung, byte? KBuonnonornon, byte? KTieuchay, string KKichthuocdongtu, byte? KNoidagaoronlanh, string KNhiptim, string KHuyetap, string KCannang, byte? KNgap, string KNgukhongyen, string KGiouongthuoc, decimal? KLuonguong, string KGhichepkhac, byte? BHiv, byte? BNam, byte? BLao, byte? BTamthan, string BKhac, int? CosoDtri, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMacSua, string IpMacTao, string LastAction)
		{
			new MethaKhamDtri
			{
				MaDieutri = MaDieutri,
				IdBenhnhan = IdBenhnhan,
				MaLoaikham = MaLoaikham,
				HuongDexuat = HuongDexuat,
				SongayKham = SongayKham,
				NgayBatdau = NgayBatdau,
				NgayKetthuc = NgayKetthuc,
				IdBacsyKham = IdBacsyKham,
				NgaykhamGannhat = NgaykhamGannhat,
				KThemmatuy = KThemmatuy,
				KNgatmuiorhathoi = KNgatmuiorhathoi,
				KChaynuocmat = KChaynuocmat,
				KDaucoorchuotrut = KDaucoorchuotrut,
				KCocungbung = KCocungbung,
				KBuonnonornon = KBuonnonornon,
				KTieuchay = KTieuchay,
				KKichthuocdongtu = KKichthuocdongtu,
				KNoidagaoronlanh = KNoidagaoronlanh,
				KNhiptim = KNhiptim,
				KHuyetap = KHuyetap,
				KCannang = KCannang,
				KNgap = KNgap,
				KNgukhongyen = KNgukhongyen,
				KGiouongthuoc = KGiouongthuoc,
				KLuonguong = KLuonguong,
				KGhichepkhac = KGhichepkhac,
				BHiv = BHiv,
				BNam = BNam,
				BLao = BLao,
				BTamthan = BTamthan,
				BKhac = BKhac,
				CosoDtri = CosoDtri,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMacSua = IpMacSua,
				IpMacTao = IpMacTao,
				LastAction = LastAction
			}.Save(this.UserName);
		}

		// Token: 0x06002FC2 RID: 12226 RVA: 0x000B6B08 File Offset: 0x000B4D08
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdKham, string MaDieutri, long IdBenhnhan, string MaLoaikham, string HuongDexuat, short? SongayKham, DateTime? NgayBatdau, DateTime? NgayKetthuc, short IdBacsyKham, DateTime? NgaykhamGannhat, byte? KThemmatuy, byte? KNgatmuiorhathoi, byte? KChaynuocmat, byte? KDaucoorchuotrut, byte? KCocungbung, byte? KBuonnonornon, byte? KTieuchay, string KKichthuocdongtu, byte? KNoidagaoronlanh, string KNhiptim, string KHuyetap, string KCannang, byte? KNgap, string KNgukhongyen, string KGiouongthuoc, decimal? KLuonguong, string KGhichepkhac, byte? BHiv, byte? BNam, byte? BLao, byte? BTamthan, string BKhac, int? CosoDtri, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMacSua, string IpMacTao, string LastAction)
		{
			MethaKhamDtri methaKhamDtri = new MethaKhamDtri();
			methaKhamDtri.MarkOld();
			methaKhamDtri.IsLoaded = true;
			methaKhamDtri.IdKham = IdKham;
			methaKhamDtri.MaDieutri = MaDieutri;
			methaKhamDtri.IdBenhnhan = IdBenhnhan;
			methaKhamDtri.MaLoaikham = MaLoaikham;
			methaKhamDtri.HuongDexuat = HuongDexuat;
			methaKhamDtri.SongayKham = SongayKham;
			methaKhamDtri.NgayBatdau = NgayBatdau;
			methaKhamDtri.NgayKetthuc = NgayKetthuc;
			methaKhamDtri.IdBacsyKham = IdBacsyKham;
			methaKhamDtri.NgaykhamGannhat = NgaykhamGannhat;
			methaKhamDtri.KThemmatuy = KThemmatuy;
			methaKhamDtri.KNgatmuiorhathoi = KNgatmuiorhathoi;
			methaKhamDtri.KChaynuocmat = KChaynuocmat;
			methaKhamDtri.KDaucoorchuotrut = KDaucoorchuotrut;
			methaKhamDtri.KCocungbung = KCocungbung;
			methaKhamDtri.KBuonnonornon = KBuonnonornon;
			methaKhamDtri.KTieuchay = KTieuchay;
			methaKhamDtri.KKichthuocdongtu = KKichthuocdongtu;
			methaKhamDtri.KNoidagaoronlanh = KNoidagaoronlanh;
			methaKhamDtri.KNhiptim = KNhiptim;
			methaKhamDtri.KHuyetap = KHuyetap;
			methaKhamDtri.KCannang = KCannang;
			methaKhamDtri.KNgap = KNgap;
			methaKhamDtri.KNgukhongyen = KNgukhongyen;
			methaKhamDtri.KGiouongthuoc = KGiouongthuoc;
			methaKhamDtri.KLuonguong = KLuonguong;
			methaKhamDtri.KGhichepkhac = KGhichepkhac;
			methaKhamDtri.BHiv = BHiv;
			methaKhamDtri.BNam = BNam;
			methaKhamDtri.BLao = BLao;
			methaKhamDtri.BTamthan = BTamthan;
			methaKhamDtri.BKhac = BKhac;
			methaKhamDtri.CosoDtri = CosoDtri;
			methaKhamDtri.NguoiTao = NguoiTao;
			methaKhamDtri.NgayTao = NgayTao;
			methaKhamDtri.NguoiSua = NguoiSua;
			methaKhamDtri.NgaySua = NgaySua;
			methaKhamDtri.IpMacSua = IpMacSua;
			methaKhamDtri.IpMacTao = IpMacTao;
			methaKhamDtri.LastAction = LastAction;
			methaKhamDtri.Save(this.UserName);
		}

		// Token: 0x04000A30 RID: 2608
		private MethaKhamDtri thisSchemaLoad = new MethaKhamDtri();

		// Token: 0x04000A31 RID: 2609
		private string userName = string.Empty;
	}
}
