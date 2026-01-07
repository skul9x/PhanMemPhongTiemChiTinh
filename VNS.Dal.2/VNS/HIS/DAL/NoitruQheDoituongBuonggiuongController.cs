using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000199 RID: 409
	[DataObject]
	public class NoitruQheDoituongBuonggiuongController
	{
		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x0600376C RID: 14188 RVA: 0x000D301C File Offset: 0x000D121C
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

		// Token: 0x0600376D RID: 14189 RVA: 0x000D308C File Offset: 0x000D128C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public NoitruQheDoituongBuonggiuongCollection FetchAll()
		{
			NoitruQheDoituongBuonggiuongCollection noitruQheDoituongBuonggiuongCollection = new NoitruQheDoituongBuonggiuongCollection();
			Query query = new Query(NoitruQheDoituongBuonggiuong.Schema);
			noitruQheDoituongBuonggiuongCollection.LoadAndCloseReader(query.ExecuteReader());
			return noitruQheDoituongBuonggiuongCollection;
		}

		// Token: 0x0600376E RID: 14190 RVA: 0x000D30C0 File Offset: 0x000D12C0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruQheDoituongBuonggiuongCollection FetchByID(object Id)
		{
			return new NoitruQheDoituongBuonggiuongCollection().Where("id", Id).Load();
		}

		// Token: 0x0600376F RID: 14191 RVA: 0x000D30EC File Offset: 0x000D12EC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public NoitruQheDoituongBuonggiuongCollection FetchByQuery(Query qry)
		{
			NoitruQheDoituongBuonggiuongCollection noitruQheDoituongBuonggiuongCollection = new NoitruQheDoituongBuonggiuongCollection();
			noitruQheDoituongBuonggiuongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return noitruQheDoituongBuonggiuongCollection;
		}

		// Token: 0x06003770 RID: 14192 RVA: 0x000D3114 File Offset: 0x000D1314
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<NoitruQheDoituongBuonggiuong>.Delete(Id) == 1;
		}

		// Token: 0x06003771 RID: 14193 RVA: 0x000D3130 File Offset: 0x000D1330
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<NoitruQheDoituongBuonggiuong>.Destroy(Id) == 1;
		}

		// Token: 0x06003772 RID: 14194 RVA: 0x000D314C File Offset: 0x000D134C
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

		// Token: 0x06003773 RID: 14195 RVA: 0x000D31C4 File Offset: 0x000D13C4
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

		// Token: 0x04000BA3 RID: 2979
		private NoitruQheDoituongBuonggiuong thisSchemaLoad = new NoitruQheDoituongBuonggiuong();

		// Token: 0x04000BA4 RID: 2980
		private string userName = string.Empty;
	}
}
