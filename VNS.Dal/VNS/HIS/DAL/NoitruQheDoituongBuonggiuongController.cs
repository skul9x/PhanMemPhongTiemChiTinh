using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000111 RID: 273
	[DataObject]
	public class NoitruQheDoituongBuonggiuongController
	{
		// Token: 0x17000DBF RID: 3519
		// (get) Token: 0x060023DE RID: 9182 RVA: 0x00088160 File Offset: 0x00086360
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

		// Token: 0x060023DF RID: 9183 RVA: 0x000881D0 File Offset: 0x000863D0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruQheDoituongBuonggiuongCollection FetchAll()
		{
			NoitruQheDoituongBuonggiuongCollection noitruQheDoituongBuonggiuongCollection = new NoitruQheDoituongBuonggiuongCollection();
			Query query = new Query(NoitruQheDoituongBuonggiuong.Schema);
			noitruQheDoituongBuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruQheDoituongBuonggiuongCollection;
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x00088204 File Offset: 0x00086404
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruQheDoituongBuonggiuongCollection FetchByID(object Id)
		{
			return new NoitruQheDoituongBuonggiuongCollection().Where("id", Id).Load();
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x00088230 File Offset: 0x00086430
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruQheDoituongBuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruQheDoituongBuonggiuongCollection noitruQheDoituongBuonggiuongCollection = new NoitruQheDoituongBuonggiuongCollection();
			noitruQheDoituongBuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruQheDoituongBuonggiuongCollection;
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x00088258 File Offset: 0x00086458
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruQheDoituongBuonggiuong>.Delete(Id) == 1;
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x00088274 File Offset: 0x00086474
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruQheDoituongBuonggiuong>.Destroy(Id) == 1;
		}

		// Token: 0x060023E4 RID: 9188 RVA: 0x00088290 File Offset: 0x00086490
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdBuong, int IdGiuong, decimal DonGia, decimal PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, string MaDoituongKcb, int? IdLoaidoituongKcb, int? TuTuc, string KieuThue)
		{
			new NoitruQheDoituongBuonggiuong
			{
				IdBuong = IdBuong,
				IdGiuong = IdGiuong,
				DonGia = DonGia,
				PhuthuDungtuyen = PhuthuDungtuyen,
				PhuthuTraituyen = PhuthuTraituyen,
				MotaThem = MotaThem,
				MaDoituongKcb = MaDoituongKcb,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				TuTuc = TuTuc,
				KieuThue = KieuThue
			}.Save(this.UserName);
		}

		// Token: 0x060023E5 RID: 9189 RVA: 0x00088308 File Offset: 0x00086508
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, int IdBuong, int IdGiuong, decimal DonGia, decimal PhuthuDungtuyen, decimal? PhuthuTraituyen, string MotaThem, string MaDoituongKcb, int? IdLoaidoituongKcb, int? TuTuc, string KieuThue)
		{
			NoitruQheDoituongBuonggiuong noitruQheDoituongBuonggiuong = new NoitruQheDoituongBuonggiuong();
			noitruQheDoituongBuonggiuong.MarkOld();
			noitruQheDoituongBuonggiuong.IsLoaded = true;
			noitruQheDoituongBuonggiuong.Id = Id;
			noitruQheDoituongBuonggiuong.IdBuong = IdBuong;
			noitruQheDoituongBuonggiuong.IdGiuong = IdGiuong;
			noitruQheDoituongBuonggiuong.DonGia = DonGia;
			noitruQheDoituongBuonggiuong.PhuthuDungtuyen = PhuthuDungtuyen;
			noitruQheDoituongBuonggiuong.PhuthuTraituyen = PhuthuTraituyen;
			noitruQheDoituongBuonggiuong.MotaThem = MotaThem;
			noitruQheDoituongBuonggiuong.MaDoituongKcb = MaDoituongKcb;
			noitruQheDoituongBuonggiuong.IdLoaidoituongKcb = IdLoaidoituongKcb;
			noitruQheDoituongBuonggiuong.TuTuc = TuTuc;
			noitruQheDoituongBuonggiuong.KieuThue = KieuThue;
			noitruQheDoituongBuonggiuong.Save(this.UserName);
		}

		// Token: 0x04000781 RID: 1921
		private NoitruQheDoituongBuonggiuong thisSchemaLoad = new NoitruQheDoituongBuonggiuong();

		// Token: 0x04000782 RID: 1922
		private string userName = string.Empty;
	}
}
