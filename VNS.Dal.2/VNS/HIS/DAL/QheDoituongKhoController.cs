using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001B9 RID: 441
	[DataObject]
	public class QheDoituongKhoController
	{
		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x06003A37 RID: 14903 RVA: 0x000DB264 File Offset: 0x000D9464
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

		// Token: 0x06003A38 RID: 14904 RVA: 0x000DB2D4 File Offset: 0x000D94D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDoituongKhoCollection FetchAll()
		{
			QheDoituongKhoCollection qheDoituongKhoCollection = new QheDoituongKhoCollection();
			Query query = new Query(QheDoituongKho.Schema);
			qheDoituongKhoCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDoituongKhoCollection;
		}

		// Token: 0x06003A39 RID: 14905 RVA: 0x000DB308 File Offset: 0x000D9508
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongKhoCollection FetchByID(object MaDoituongKcb)
		{
			return new QheDoituongKhoCollection().Where("ma_doituong_kcb", MaDoituongKcb).Load();
		}

		// Token: 0x06003A3A RID: 14906 RVA: 0x000DB334 File Offset: 0x000D9534
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDoituongKhoCollection FetchByQuery(Query qry)
		{
			QheDoituongKhoCollection qheDoituongKhoCollection = new QheDoituongKhoCollection();
			qheDoituongKhoCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDoituongKhoCollection;
		}

		// Token: 0x06003A3B RID: 14907 RVA: 0x000DB35C File Offset: 0x000D955C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongKcb)
		{
			return ActiveRecord<QheDoituongKho>.Delete(MaDoituongKcb) == 1;
		}

		// Token: 0x06003A3C RID: 14908 RVA: 0x000DB378 File Offset: 0x000D9578
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongKcb)
		{
			return ActiveRecord<QheDoituongKho>.Destroy(MaDoituongKcb) == 1;
		}

		// Token: 0x06003A3D RID: 14909 RVA: 0x000DB394 File Offset: 0x000D9594
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongKcb, int IdKho)
		{
			Query query = new Query(QheDoituongKho.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongKcb", MaDoituongKcb).AND("IdKho", IdKho);
			query.Execute();
			return true;
		}

		// Token: 0x06003A3E RID: 14910 RVA: 0x000DB3E0 File Offset: 0x000D95E0
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDoituongKcb, int IdKho, int? SttHthi)
		{
			new QheDoituongKho
			{
				MaDoituongKcb = MaDoituongKcb,
				IdKho = IdKho,
				SttHthi = SttHthi
			}.Save(this.UserName);
		}

		// Token: 0x06003A3F RID: 14911 RVA: 0x000DB41C File Offset: 0x000D961C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDoituongKcb, int IdKho, int? SttHthi)
		{
			QheDoituongKho qheDoituongKho = new QheDoituongKho();
			qheDoituongKho.MarkOld();
			qheDoituongKho.IsLoaded = true;
			qheDoituongKho.MaDoituongKcb = MaDoituongKcb;
			qheDoituongKho.IdKho = IdKho;
			qheDoituongKho.SttHthi = SttHthi;
			qheDoituongKho.Save(this.UserName);
		}

		// Token: 0x04000BF8 RID: 3064
		private QheDoituongKho thisSchemaLoad = new QheDoituongKho();

		// Token: 0x04000BF9 RID: 3065
		private string userName = string.Empty;
	}
}
