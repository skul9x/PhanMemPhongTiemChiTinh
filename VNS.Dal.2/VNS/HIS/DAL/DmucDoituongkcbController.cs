using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200003D RID: 61
	[DataObject]
	public class DmucDoituongkcbController
	{
		// Token: 0x1700025C RID: 604
		// (get) Token: 0x0600063C RID: 1596 RVA: 0x00016170 File Offset: 0x00014370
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

		// Token: 0x0600063D RID: 1597 RVA: 0x000161E0 File Offset: 0x000143E0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDoituongkcbCollection FetchAll()
		{
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbCollection();
			Query query = new Query(DmucDoituongkcb.Schema);
			dmucDoituongkcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDoituongkcbCollection;
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x00016214 File Offset: 0x00014414
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongkcbCollection FetchByID(object IdDoituongKcb)
		{
			return new DmucDoituongkcbCollection().Where("id_doituong_kcb", IdDoituongKcb).Load();
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x00016240 File Offset: 0x00014440
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongkcbCollection FetchByQuery(Query qry)
		{
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbCollection();
			dmucDoituongkcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDoituongkcbCollection;
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x00016268 File Offset: 0x00014468
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDoituongKcb)
		{
			return ActiveRecord<DmucDoituongkcb>.Delete(IdDoituongKcb) == 1;
		}

		// Token: 0x06000641 RID: 1601 RVA: 0x00016284 File Offset: 0x00014484
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDoituongKcb)
		{
			return ActiveRecord<DmucDoituongkcb>.Destroy(IdDoituongKcb) == 1;
		}

		// Token: 0x06000642 RID: 1602 RVA: 0x000162A0 File Offset: 0x000144A0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string TenDoituongKcb, short SttHthi, decimal PhantramDungtuyen, decimal? PhantramTraituyen, byte IdLoaidoituongKcb, string MaDoituongKcb, byte? GiathuocQuanhe, byte? ThanhtoanTruockhikham, string MotaThem, byte? TudongThanhtoan)
		{
			new DmucDoituongkcb
			{
				TenDoituongKcb = TenDoituongKcb,
				SttHthi = SttHthi,
				PhantramDungtuyen = PhantramDungtuyen,
				PhantramTraituyen = PhantramTraituyen,
				IdLoaidoituongKcb = IdLoaidoituongKcb,
				MaDoituongKcb = MaDoituongKcb,
				GiathuocQuanhe = GiathuocQuanhe,
				ThanhtoanTruockhikham = ThanhtoanTruockhikham,
				MotaThem = MotaThem,
				TudongThanhtoan = TudongThanhtoan
			}.Save(this.UserName);
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x00016318 File Offset: 0x00014518
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(short IdDoituongKcb, string TenDoituongKcb, short SttHthi, decimal PhantramDungtuyen, decimal? PhantramTraituyen, byte IdLoaidoituongKcb, string MaDoituongKcb, byte? GiathuocQuanhe, byte? ThanhtoanTruockhikham, string MotaThem, byte? TudongThanhtoan)
		{
			DmucDoituongkcb dmucDoituongkcb = new DmucDoituongkcb();
			dmucDoituongkcb.MarkOld();
			dmucDoituongkcb.IsLoaded = true;
			dmucDoituongkcb.IdDoituongKcb = IdDoituongKcb;
			dmucDoituongkcb.TenDoituongKcb = TenDoituongKcb;
			dmucDoituongkcb.SttHthi = SttHthi;
			dmucDoituongkcb.PhantramDungtuyen = PhantramDungtuyen;
			dmucDoituongkcb.PhantramTraituyen = PhantramTraituyen;
			dmucDoituongkcb.IdLoaidoituongKcb = IdLoaidoituongKcb;
			dmucDoituongkcb.MaDoituongKcb = MaDoituongKcb;
			dmucDoituongkcb.GiathuocQuanhe = GiathuocQuanhe;
			dmucDoituongkcb.ThanhtoanTruockhikham = ThanhtoanTruockhikham;
			dmucDoituongkcb.MotaThem = MotaThem;
			dmucDoituongkcb.TudongThanhtoan = TudongThanhtoan;
			dmucDoituongkcb.Save(this.UserName);
		}

		// Token: 0x040001B7 RID: 439
		private DmucDoituongkcb thisSchemaLoad = new DmucDoituongkcb();

		// Token: 0x040001B8 RID: 440
		private string userName = string.Empty;
	}
}
