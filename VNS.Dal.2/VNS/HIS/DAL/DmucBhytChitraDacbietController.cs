using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000019 RID: 25
	[DataObject]
	public class DmucBhytChitraDacbietController
	{
		// Token: 0x1700010C RID: 268
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00007EDC File Offset: 0x000060DC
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

		// Token: 0x06000227 RID: 551 RVA: 0x00007F4C File Offset: 0x0000614C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucBhytChitraDacbietCollection FetchAll()
		{
			DmucBhytChitraDacbietCollection dmucBhytChitraDacbietCollection = new DmucBhytChitraDacbietCollection();
			Query query = new Query(DmucBhytChitraDacbiet.Schema);
			dmucBhytChitraDacbietCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucBhytChitraDacbietCollection;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00007F80 File Offset: 0x00006180
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBhytChitraDacbietCollection FetchByID(object MaDoituongKcb)
		{
			return new DmucBhytChitraDacbietCollection().Where("ma_doituong_kcb", MaDoituongKcb).Load();
		}

		// Token: 0x06000229 RID: 553 RVA: 0x00007FAC File Offset: 0x000061AC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucBhytChitraDacbietCollection FetchByQuery(Query qry)
		{
			DmucBhytChitraDacbietCollection dmucBhytChitraDacbietCollection = new DmucBhytChitraDacbietCollection();
			dmucBhytChitraDacbietCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucBhytChitraDacbietCollection;
		}

		// Token: 0x0600022A RID: 554 RVA: 0x00007FD4 File Offset: 0x000061D4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongKcb)
		{
			return ActiveRecord<DmucBhytChitraDacbiet>.Delete(MaDoituongKcb) == 1;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00007FF0 File Offset: 0x000061F0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongKcb)
		{
			return ActiveRecord<DmucBhytChitraDacbiet>.Destroy(MaDoituongKcb) == 1;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000800C File Offset: 0x0000620C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongKcb, int IdDichvu, int IdDichvuChitiet, string DungtuyenTraituyen, int MaLoaithanhtoan)
		{
			Query query = new Query(DmucBhytChitraDacbiet.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongKcb", MaDoituongKcb).AND("IdDichvu", IdDichvu).AND("IdDichvuChitiet", IdDichvuChitiet).AND("DungtuyenTraituyen", DungtuyenTraituyen).AND("MaLoaithanhtoan", MaLoaithanhtoan);
			query.Execute();
			return true;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00008084 File Offset: 0x00006284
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

		// Token: 0x0600022E RID: 558 RVA: 0x000080D8 File Offset: 0x000062D8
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

		// Token: 0x04000106 RID: 262
		private DmucBhytChitraDacbiet thisSchemaLoad = new DmucBhytChitraDacbiet();

		// Token: 0x04000107 RID: 263
		private string userName = string.Empty;
	}
}
