using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000161 RID: 353
	[DataObject]
	public class MethaLuotdieutriController
	{
		// Token: 0x17001313 RID: 4883
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x000B98E4 File Offset: 0x000B7AE4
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

		// Token: 0x06003076 RID: 12406 RVA: 0x000B9954 File Offset: 0x000B7B54
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public MethaLuotdieutriCollection FetchAll()
		{
			MethaLuotdieutriCollection methaLuotdieutriCollection = new MethaLuotdieutriCollection();
			Query query = new Query(MethaLuotdieutri.Schema);
			methaLuotdieutriCollection.LoadAndCloseReader(query.ExecuteReader());
			return methaLuotdieutriCollection;
		}

		// Token: 0x06003077 RID: 12407 RVA: 0x000B9988 File Offset: 0x000B7B88
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaLuotdieutriCollection FetchByID(object MaDieutri)
		{
			return new MethaLuotdieutriCollection().Where("ma_dieutri", MaDieutri).Load();
		}

		// Token: 0x06003078 RID: 12408 RVA: 0x000B99B4 File Offset: 0x000B7BB4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public MethaLuotdieutriCollection FetchByQuery(Query qry)
		{
			MethaLuotdieutriCollection methaLuotdieutriCollection = new MethaLuotdieutriCollection();
			methaLuotdieutriCollection.LoadAndCloseReader(qry.ExecuteReader());
			return methaLuotdieutriCollection;
		}

		// Token: 0x06003079 RID: 12409 RVA: 0x000B99DC File Offset: 0x000B7BDC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDieutri)
		{
			return ActiveRecord<MethaLuotdieutri>.Delete(MaDieutri) == 1;
		}

		// Token: 0x0600307A RID: 12410 RVA: 0x000B99F8 File Offset: 0x000B7BF8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDieutri)
		{
			return ActiveRecord<MethaLuotdieutri>.Destroy(MaDieutri) == 1;
		}

		// Token: 0x0600307B RID: 12411 RVA: 0x000B9A14 File Offset: 0x000B7C14
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDieutri, long IdBenhnhan)
		{
			Query query = new Query(MethaLuotdieutri.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDieutri", MaDieutri).AND("IdBenhnhan", IdBenhnhan);
			query.Execute();
			return true;
		}

		// Token: 0x0600307C RID: 12412 RVA: 0x000B9A60 File Offset: 0x000B7C60
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDieutri, long IdBenhnhan, DateTime NgayDieutri, int? Tuoi, byte? LoaiTuoi, byte? IdDoituong, string MaDoituong, byte? IdLoaidoituong, string MatheBhyt, decimal? PtramGoc, decimal? PtramHuong, long? IdThe, byte? DungTuyen, DateTime? NgayThanhtoan, decimal? LuongCoban, string TrieuChung, string ChanDoan, string HuongDtri, int? SongayDtri, byte? DaKedon, int? SongayKedon, DateTime? NgayBatdaudon, string SoBenhan, byte? SolanDtri, int? IdBacsyDtri, string NguoiTiepdon, int? CosoDtri, int? CosoChuyen, byte? TrangthaiDieutri, DateTime? NgayKetthuc, DateTime? NgayBatdau, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua, string IpMacTao, string IpMacSua, string LastAction)
		{
			new MethaLuotdieutri
			{
				MaDieutri = MaDieutri,
				IdBenhnhan = IdBenhnhan,
				NgayDieutri = NgayDieutri,
				Tuoi = Tuoi,
				LoaiTuoi = LoaiTuoi,
				IdDoituong = IdDoituong,
				MaDoituong = MaDoituong,
				IdLoaidoituong = IdLoaidoituong,
				MatheBhyt = MatheBhyt,
				PtramGoc = PtramGoc,
				PtramHuong = PtramHuong,
				IdThe = IdThe,
				DungTuyen = DungTuyen,
				NgayThanhtoan = NgayThanhtoan,
				LuongCoban = LuongCoban,
				TrieuChung = TrieuChung,
				ChanDoan = ChanDoan,
				HuongDtri = HuongDtri,
				SongayDtri = SongayDtri,
				DaKedon = DaKedon,
				SongayKedon = SongayKedon,
				NgayBatdaudon = NgayBatdaudon,
				SoBenhan = SoBenhan,
				SolanDtri = SolanDtri,
				IdBacsyDtri = IdBacsyDtri,
				NguoiTiepdon = NguoiTiepdon,
				CosoDtri = CosoDtri,
				CosoChuyen = CosoChuyen,
				TrangthaiDieutri = TrangthaiDieutri,
				NgayKetthuc = NgayKetthuc,
				NgayBatdau = NgayBatdau,
				MotaThem = MotaThem,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua,
				IpMaytao = IpMaytao,
				IpMaysua = IpMaysua,
				IpMacTao = IpMacTao,
				IpMacSua = IpMacSua,
				LastAction = LastAction
			}.Save(this.UserName);
		}

		// Token: 0x0600307D RID: 12413 RVA: 0x000B9BF0 File Offset: 0x000B7DF0
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDieutri, long IdBenhnhan, DateTime NgayDieutri, int? Tuoi, byte? LoaiTuoi, byte? IdDoituong, string MaDoituong, byte? IdLoaidoituong, string MatheBhyt, decimal? PtramGoc, decimal? PtramHuong, long? IdThe, byte? DungTuyen, DateTime? NgayThanhtoan, decimal? LuongCoban, string TrieuChung, string ChanDoan, string HuongDtri, int? SongayDtri, byte? DaKedon, int? SongayKedon, DateTime? NgayBatdaudon, string SoBenhan, byte? SolanDtri, int? IdBacsyDtri, string NguoiTiepdon, int? CosoDtri, int? CosoChuyen, byte? TrangthaiDieutri, DateTime? NgayKetthuc, DateTime? NgayBatdau, string MotaThem, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua, string IpMaytao, string IpMaysua, string IpMacTao, string IpMacSua, string LastAction)
		{
			MethaLuotdieutri methaLuotdieutri = new MethaLuotdieutri();
			methaLuotdieutri.MarkOld();
			methaLuotdieutri.IsLoaded = true;
			methaLuotdieutri.MaDieutri = MaDieutri;
			methaLuotdieutri.IdBenhnhan = IdBenhnhan;
			methaLuotdieutri.NgayDieutri = NgayDieutri;
			methaLuotdieutri.Tuoi = Tuoi;
			methaLuotdieutri.LoaiTuoi = LoaiTuoi;
			methaLuotdieutri.IdDoituong = IdDoituong;
			methaLuotdieutri.MaDoituong = MaDoituong;
			methaLuotdieutri.IdLoaidoituong = IdLoaidoituong;
			methaLuotdieutri.MatheBhyt = MatheBhyt;
			methaLuotdieutri.PtramGoc = PtramGoc;
			methaLuotdieutri.PtramHuong = PtramHuong;
			methaLuotdieutri.IdThe = IdThe;
			methaLuotdieutri.DungTuyen = DungTuyen;
			methaLuotdieutri.NgayThanhtoan = NgayThanhtoan;
			methaLuotdieutri.LuongCoban = LuongCoban;
			methaLuotdieutri.TrieuChung = TrieuChung;
			methaLuotdieutri.ChanDoan = ChanDoan;
			methaLuotdieutri.HuongDtri = HuongDtri;
			methaLuotdieutri.SongayDtri = SongayDtri;
			methaLuotdieutri.DaKedon = DaKedon;
			methaLuotdieutri.SongayKedon = SongayKedon;
			methaLuotdieutri.NgayBatdaudon = NgayBatdaudon;
			methaLuotdieutri.SoBenhan = SoBenhan;
			methaLuotdieutri.SolanDtri = SolanDtri;
			methaLuotdieutri.IdBacsyDtri = IdBacsyDtri;
			methaLuotdieutri.NguoiTiepdon = NguoiTiepdon;
			methaLuotdieutri.CosoDtri = CosoDtri;
			methaLuotdieutri.CosoChuyen = CosoChuyen;
			methaLuotdieutri.TrangthaiDieutri = TrangthaiDieutri;
			methaLuotdieutri.NgayKetthuc = NgayKetthuc;
			methaLuotdieutri.NgayBatdau = NgayBatdau;
			methaLuotdieutri.MotaThem = MotaThem;
			methaLuotdieutri.NguoiTao = NguoiTao;
			methaLuotdieutri.NgayTao = NgayTao;
			methaLuotdieutri.NguoiSua = NguoiSua;
			methaLuotdieutri.NgaySua = NgaySua;
			methaLuotdieutri.IpMaytao = IpMaytao;
			methaLuotdieutri.IpMaysua = IpMaysua;
			methaLuotdieutri.IpMacTao = IpMacTao;
			methaLuotdieutri.IpMacSua = IpMacSua;
			methaLuotdieutri.LastAction = LastAction;
			methaLuotdieutri.Save(this.UserName);
		}

		// Token: 0x04000A5B RID: 2651
		private MethaLuotdieutri thisSchemaLoad = new MethaLuotdieutri();

		// Token: 0x04000A5C RID: 2652
		private string userName = string.Empty;
	}
}
