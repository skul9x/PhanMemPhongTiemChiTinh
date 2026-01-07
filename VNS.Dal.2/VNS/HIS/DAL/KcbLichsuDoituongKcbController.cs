using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000E9 RID: 233
	[DataObject]
	public class KcbLichsuDoituongKcbController
	{
		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x06001FC3 RID: 8131 RVA: 0x00079DC8 File Offset: 0x00077FC8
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

		// Token: 0x06001FC4 RID: 8132 RVA: 0x00079E38 File Offset: 0x00078038
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLichsuDoituongKcbCollection FetchAll()
		{
			KcbLichsuDoituongKcbCollection kcbLichsuDoituongKcbCollection = new KcbLichsuDoituongKcbCollection();
			Query query = new Query(KcbLichsuDoituongKcb.Schema);
			kcbLichsuDoituongKcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLichsuDoituongKcbCollection;
		}

		// Token: 0x06001FC5 RID: 8133 RVA: 0x00079E6C File Offset: 0x0007806C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuDoituongKcbCollection FetchByID(object IdLichsuDoituongKcb)
		{
			return new KcbLichsuDoituongKcbCollection().Where("id_lichsu_doituong_Kcb", IdLichsuDoituongKcb).Load();
		}

		// Token: 0x06001FC6 RID: 8134 RVA: 0x00079E98 File Offset: 0x00078098
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuDoituongKcbCollection FetchByQuery(Query qry)
		{
			KcbLichsuDoituongKcbCollection kcbLichsuDoituongKcbCollection = new KcbLichsuDoituongKcbCollection();
			kcbLichsuDoituongKcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLichsuDoituongKcbCollection;
		}

		// Token: 0x06001FC7 RID: 8135 RVA: 0x00079EC0 File Offset: 0x000780C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdLichsuDoituongKcb)
		{
			return ActiveRecord<KcbLichsuDoituongKcb>.Delete(IdLichsuDoituongKcb) == 1;
		}

		// Token: 0x06001FC8 RID: 8136 RVA: 0x00079EDC File Offset: 0x000780DC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdLichsuDoituongKcb)
		{
			return ActiveRecord<KcbLichsuDoituongKcb>.Destroy(IdLichsuDoituongKcb) == 1;
		}

		// Token: 0x06001FC9 RID: 8137 RVA: 0x00079EF8 File Offset: 0x000780F8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(long IdBenhnhan, string MaLuotkham, DateTime NgayHieuluc, DateTime? NgayHethieuluc, short? IdDoituongKcb, string MaDoituongKcb, byte? IdLoaidoituongKcb, string MatheBhyt, decimal? PtramBhyt, decimal? PtramBhytGoc, DateTime? NgaybatdauBhyt, DateTime? NgayketthucBhyt, string NoicapBhyt, string MaNoicapBhyt, string MaDoituongBhyt, int? MaQuyenloi, string NoiDongtrusoKcbbd, string MaKcbbd, byte? TrangthaiNoitru, byte? DungTuyen, string Cmt, long? IdRavien, short? IdBuong, short? IdGiuong, short? IdKhoanoitru, byte? GiayBhyt, string MadtuongSinhsong, string DiachiBhyt, byte? TrangthaiCapcuu, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			new KcbLichsuDoituongKcb
			{
				IdBenhnhan = IdBenhnhan,
				MaLuotkham = MaLuotkham,
				NgayHieuluc = NgayHieuluc,
				NgayHethieuluc = NgayHethieuluc,
				IdDoituongKcb = IdDoituongKcb,
				MaDoituongKcb = MaDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				MatheBhyt = MatheBhyt,
				PtramBhyt = PtramBhyt,
				PtramBhytGoc = PtramBhytGoc,
				NgaybatdauBhyt = NgaybatdauBhyt,
				NgayketthucBhyt = NgayketthucBhyt,
				NoicapBhyt = NoicapBhyt,
				MaNoicapBhyt = MaNoicapBhyt,
				MaDoituongBhyt = MaDoituongBhyt,
				MaQuyenloi = MaQuyenloi,
				NoiDongtrusoKcbbd = NoiDongtrusoKcbbd,
				MaKcbbd = MaKcbbd,
				TrangthaiNoitru = TrangthaiNoitru,
				DungTuyen = DungTuyen,
				Cmt = Cmt,
				IdRavien = IdRavien,
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				IdKhoanoitru = IdKhoanoitru,
				GiayBhyt = GiayBhyt,
				MadtuongSinhsong = MadtuongSinhsong,
				DiachiBhyt = DiachiBhyt,
				TrangthaiCapcuu = TrangthaiCapcuu,
				NguoiTao = NguoiTao,
				NgayTao = NgayTao,
				NguoiSua = NguoiSua,
				NgaySua = NgaySua
			}.Save(this.UserName);
		}

		// Token: 0x06001FCA RID: 8138 RVA: 0x0007A040 File Offset: 0x00078240
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IdLichsuDoituongKcb, long IdBenhnhan, string MaLuotkham, DateTime NgayHieuluc, DateTime? NgayHethieuluc, short? IdDoituongKcb, string MaDoituongKcb, byte? IdLoaidoituongKcb, string MatheBhyt, decimal? PtramBhyt, decimal? PtramBhytGoc, DateTime? NgaybatdauBhyt, DateTime? NgayketthucBhyt, string NoicapBhyt, string MaNoicapBhyt, string MaDoituongBhyt, int? MaQuyenloi, string NoiDongtrusoKcbbd, string MaKcbbd, byte? TrangthaiNoitru, byte? DungTuyen, string Cmt, long? IdRavien, short? IdBuong, short? IdGiuong, short? IdKhoanoitru, byte? GiayBhyt, string MadtuongSinhsong, string DiachiBhyt, byte? TrangthaiCapcuu, string NguoiTao, DateTime? NgayTao, string NguoiSua, DateTime? NgaySua)
		{
			KcbLichsuDoituongKcb kcbLichsuDoituongKcb = new KcbLichsuDoituongKcb();
			kcbLichsuDoituongKcb.MarkOld();
			kcbLichsuDoituongKcb.IsLoaded = true;
			kcbLichsuDoituongKcb.IdLichsuDoituongKcb = IdLichsuDoituongKcb;
			kcbLichsuDoituongKcb.IdBenhnhan = IdBenhnhan;
			kcbLichsuDoituongKcb.MaLuotkham = MaLuotkham;
			kcbLichsuDoituongKcb.NgayHieuluc = NgayHieuluc;
			kcbLichsuDoituongKcb.NgayHethieuluc = NgayHethieuluc;
			kcbLichsuDoituongKcb.IdDoituongKcb = IdDoituongKcb;
			kcbLichsuDoituongKcb.MaDoituongKcb = MaDoituongKcb;
			kcbLichsuDoituongKcb.IdLoaidoituongKcb = IdLoaidoituongKcb;
			kcbLichsuDoituongKcb.MatheBhyt = MatheBhyt;
			kcbLichsuDoituongKcb.PtramBhyt = PtramBhyt;
			kcbLichsuDoituongKcb.PtramBhytGoc = PtramBhytGoc;
			kcbLichsuDoituongKcb.NgaybatdauBhyt = NgaybatdauBhyt;
			kcbLichsuDoituongKcb.NgayketthucBhyt = NgayketthucBhyt;
			kcbLichsuDoituongKcb.NoicapBhyt = NoicapBhyt;
			kcbLichsuDoituongKcb.MaNoicapBhyt = MaNoicapBhyt;
			kcbLichsuDoituongKcb.MaDoituongBhyt = MaDoituongBhyt;
			kcbLichsuDoituongKcb.MaQuyenloi = MaQuyenloi;
			kcbLichsuDoituongKcb.NoiDongtrusoKcbbd = NoiDongtrusoKcbbd;
			kcbLichsuDoituongKcb.MaKcbbd = MaKcbbd;
			kcbLichsuDoituongKcb.TrangthaiNoitru = TrangthaiNoitru;
			kcbLichsuDoituongKcb.DungTuyen = DungTuyen;
			kcbLichsuDoituongKcb.Cmt = Cmt;
			kcbLichsuDoituongKcb.IdRavien = IdRavien;
			kcbLichsuDoituongKcb.IdBuong = IdBuong;
			kcbLichsuDoituongKcb.IdGiuong = IdGiuong;
			kcbLichsuDoituongKcb.IdKhoanoitru = IdKhoanoitru;
			kcbLichsuDoituongKcb.GiayBhyt = GiayBhyt;
			kcbLichsuDoituongKcb.MadtuongSinhsong = MadtuongSinhsong;
			kcbLichsuDoituongKcb.DiachiBhyt = DiachiBhyt;
			kcbLichsuDoituongKcb.TrangthaiCapcuu = TrangthaiCapcuu;
			kcbLichsuDoituongKcb.NguoiTao = NguoiTao;
			kcbLichsuDoituongKcb.NgayTao = NgayTao;
			kcbLichsuDoituongKcb.NguoiSua = NguoiSua;
			kcbLichsuDoituongKcb.NgaySua = NgaySua;
			kcbLichsuDoituongKcb.Save(this.UserName);
		}

		// Token: 0x04000705 RID: 1797
		private KcbLichsuDoituongKcb thisSchemaLoad = new KcbLichsuDoituongKcb();

		// Token: 0x04000706 RID: 1798
		private string userName = string.Empty;
	}
}
