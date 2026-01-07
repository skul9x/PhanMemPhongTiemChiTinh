using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000015 RID: 21
	[DataObject]
	public class DmucBhytChitraDacbietController
	{
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000193 RID: 403 RVA: 0x00006438 File Offset: 0x00004638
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

		// Token: 0x06000194 RID: 404 RVA: 0x000064A8 File Offset: 0x000046A8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBhytChitraDacbietCollection FetchAll()
		{
			DmucBhytChitraDacbietCollection dmucBhytChitraDacbietCollection = new DmucBhytChitraDacbietCollection();
			Query query = new Query(DmucBhytChitraDacbiet.Schema);
			dmucBhytChitraDacbietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBhytChitraDacbietCollection;
		}

		// Token: 0x06000195 RID: 405 RVA: 0x000064DC File Offset: 0x000046DC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBhytChitraDacbietCollection FetchByID(object MaDoituongKcb)
		{
			return new DmucBhytChitraDacbietCollection().Where("ma_doituong_kcb", MaDoituongKcb).Load();
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006508 File Offset: 0x00004708
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBhytChitraDacbietCollection FetchByQuery(Query qry)
		{
			DmucBhytChitraDacbietCollection dmucBhytChitraDacbietCollection = new DmucBhytChitraDacbietCollection();
			dmucBhytChitraDacbietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBhytChitraDacbietCollection;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006530 File Offset: 0x00004730
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongKcb)
		{
			return ActiveRecord<DmucBhytChitraDacbiet>.Delete(MaDoituongKcb) == 1;
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000654C File Offset: 0x0000474C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongKcb)
		{
			return ActiveRecord<DmucBhytChitraDacbiet>.Destroy(MaDoituongKcb) == 1;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00006568 File Offset: 0x00004768
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongKcb, int IdDichvu, int IdDichvuChitiet, string DungtuyenTraituyen, int MaLoaithanhtoan)
		{
			Query query = new Query(DmucBhytChitraDacbiet.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongKcb", MaDoituongKcb).AND("IdDichvu", IdDichvu).AND("IdDichvuChitiet", IdDichvuChitiet).AND("DungtuyenTraituyen", DungtuyenTraituyen).AND("MaLoaithanhtoan", MaLoaithanhtoan);
			query.Execute();
			return true;
		}

		// Token: 0x0600019A RID: 410 RVA: 0x000065E0 File Offset: 0x000047E0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDoituongKcb, int IdDichvu, int IdDichvuChitiet, decimal TileGiam, string DungtuyenTraituyen, int MaLoaithanhtoan)
		{
			new DmucBhytChitraDacbiet
			{
				MaDoituongKcb = MaDoituongKcb,
				IdDichvu = IdDichvu,
				IdDichvuChitiet = IdDichvuChitiet,
				TileGiam = TileGiam,
				DungtuyenTraituyen = DungtuyenTraituyen,
				MaLoaithanhtoan = MaLoaithanhtoan
			}.Save(this.UserName);
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00006634 File Offset: 0x00004834
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDoituongKcb, int IdDichvu, int IdDichvuChitiet, decimal TileGiam, string DungtuyenTraituyen, int MaLoaithanhtoan)
		{
			DmucBhytChitraDacbiet dmucBhytChitraDacbiet = new DmucBhytChitraDacbiet();
			dmucBhytChitraDacbiet.MarkOld();
			dmucBhytChitraDacbiet.IsLoaded = true;
			dmucBhytChitraDacbiet.MaDoituongKcb = MaDoituongKcb;
			dmucBhytChitraDacbiet.IdDichvu = IdDichvu;
			dmucBhytChitraDacbiet.IdDichvuChitiet = IdDichvuChitiet;
			dmucBhytChitraDacbiet.TileGiam = TileGiam;
			dmucBhytChitraDacbiet.DungtuyenTraituyen = DungtuyenTraituyen;
			dmucBhytChitraDacbiet.MaLoaithanhtoan = MaLoaithanhtoan;
			dmucBhytChitraDacbiet.Save(this.UserName);
		}

		// Token: 0x040000C2 RID: 194
		private DmucBhytChitraDacbiet thisSchemaLoad = new DmucBhytChitraDacbiet();

		// Token: 0x040000C3 RID: 195
		private string userName = string.Empty;
	}
}
