using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000039 RID: 57
	[DataObject]
	public class DmucDoituongkcbController
	{
		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x0600057F RID: 1407 RVA: 0x000138C8 File Offset: 0x00011AC8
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

		// Token: 0x06000580 RID: 1408 RVA: 0x00013938 File Offset: 0x00011B38
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DmucDoituongkcbCollection FetchAll()
		{
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbCollection();
			Query query = new Query(DmucDoituongkcb.Schema);
			dmucDoituongkcbCollection.LoadAndCloseReader(query.ExecuteReader());
			return dmucDoituongkcbCollection;
		}

		// Token: 0x06000581 RID: 1409 RVA: 0x0001396C File Offset: 0x00011B6C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongkcbCollection FetchByID(object IdDoituongKcb)
		{
			return new DmucDoituongkcbCollection().Where("id_doituong_kcb", IdDoituongKcb).Load();
		}

		// Token: 0x06000582 RID: 1410 RVA: 0x00013998 File Offset: 0x00011B98
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DmucDoituongkcbCollection FetchByQuery(Query qry)
		{
			DmucDoituongkcbCollection dmucDoituongkcbCollection = new DmucDoituongkcbCollection();
			dmucDoituongkcbCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dmucDoituongkcbCollection;
		}

		// Token: 0x06000583 RID: 1411 RVA: 0x000139C0 File Offset: 0x00011BC0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdDoituongKcb)
		{
			return ActiveRecord<DmucDoituongkcb>.Delete(IdDoituongKcb) == 1;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x000139DC File Offset: 0x00011BDC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdDoituongKcb)
		{
			return ActiveRecord<DmucDoituongkcb>.Destroy(IdDoituongKcb) == 1;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x000139F8 File Offset: 0x00011BF8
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

		// Token: 0x06000586 RID: 1414 RVA: 0x00013A70 File Offset: 0x00011C70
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

		// Token: 0x04000165 RID: 357
		private DmucDoituongkcb thisSchemaLoad = new DmucDoituongkcb();

		// Token: 0x04000166 RID: 358
		private string userName = string.Empty;
	}
}
