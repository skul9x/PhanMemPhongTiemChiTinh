using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000B5 RID: 181
	[DataObject]
	public class KcbLichsuDoituongKcbController
	{
		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x060017C2 RID: 6082 RVA: 0x0005ACDC File Offset: 0x00058EDC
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

		// Token: 0x060017C3 RID: 6083 RVA: 0x0005AD4C File Offset: 0x00058F4C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public KcbLichsuDoituongKcbCollection FetchAll()
		{
			KcbLichsuDoituongKcbCollection kcbLichsuDoituongKcbCollection = new KcbLichsuDoituongKcbCollection();
			Query query = new Query(KcbLichsuDoituongKcb.Schema);
			kcbLichsuDoituongKcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return kcbLichsuDoituongKcbCollection;
		}

		// Token: 0x060017C4 RID: 6084 RVA: 0x0005AD80 File Offset: 0x00058F80
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuDoituongKcbCollection FetchByID(object IdLichsuDoituongKcb)
		{
			return new KcbLichsuDoituongKcbCollection().Where("id_lichsu_doituong_Kcb", IdLichsuDoituongKcb).Load();
		}

		// Token: 0x060017C5 RID: 6085 RVA: 0x0005ADAC File Offset: 0x00058FAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public KcbLichsuDoituongKcbCollection FetchByQuery(Query qry)
		{
			KcbLichsuDoituongKcbCollection kcbLichsuDoituongKcbCollection = new KcbLichsuDoituongKcbCollection();
			kcbLichsuDoituongKcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return kcbLichsuDoituongKcbCollection;
		}

		// Token: 0x060017C6 RID: 6086 RVA: 0x0005ADD4 File Offset: 0x00058FD4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdLichsuDoituongKcb)
		{
			return ActiveRecord<KcbLichsuDoituongKcb>.Delete(IdLichsuDoituongKcb) == 1;
		}

		// Token: 0x060017C7 RID: 6087 RVA: 0x0005ADF0 File Offset: 0x00058FF0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdLichsuDoituongKcb)
		{
			return ActiveRecord<KcbLichsuDoituongKcb>.Destroy(IdLichsuDoituongKcb) == 1;
		}

		// Token: 0x060017C8 RID: 6088 RVA: 0x0005AE0C File Offset: 0x0005900C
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

		// Token: 0x060017C9 RID: 6089 RVA: 0x0005AF54 File Offset: 0x00059154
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

		// Token: 0x0400052D RID: 1325
		private KcbLichsuDoituongKcb thisSchemaLoad = new KcbLichsuDoituongKcb();

		// Token: 0x0400052E RID: 1326
		private string userName = string.Empty;
	}
}
