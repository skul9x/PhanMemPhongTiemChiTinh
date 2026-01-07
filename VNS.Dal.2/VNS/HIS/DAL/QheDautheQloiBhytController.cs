using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A9 RID: 425
	[DataObject]
	public class QheDautheQloiBhytController
	{
		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x000D6C1C File Offset: 0x000D4E1C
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

		// Token: 0x060038C2 RID: 14530 RVA: 0x000D6C8C File Offset: 0x000D4E8C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDautheQloiBhytCollection FetchAll()
		{
			QheDautheQloiBhytCollection qheDautheQloiBhytCollection = new QheDautheQloiBhytCollection();
			Query query = new Query(QheDautheQloiBhyt.Schema);
			qheDautheQloiBhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDautheQloiBhytCollection;
		}

		// Token: 0x060038C3 RID: 14531 RVA: 0x000D6CC0 File Offset: 0x000D4EC0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDautheQloiBhytCollection FetchByID(object MaDoituongbhyt)
		{
			return new QheDautheQloiBhytCollection().Where("ma_doituongbhyt", MaDoituongbhyt).Load();
		}

		// Token: 0x060038C4 RID: 14532 RVA: 0x000D6CEC File Offset: 0x000D4EEC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDautheQloiBhytCollection FetchByQuery(Query qry)
		{
			QheDautheQloiBhytCollection qheDautheQloiBhytCollection = new QheDautheQloiBhytCollection();
			qheDautheQloiBhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDautheQloiBhytCollection;
		}

		// Token: 0x060038C5 RID: 14533 RVA: 0x000D6D14 File Offset: 0x000D4F14
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongbhyt)
		{
			return ActiveRecord<QheDautheQloiBhyt>.Delete(MaDoituongbhyt) == 1;
		}

		// Token: 0x060038C6 RID: 14534 RVA: 0x000D6D30 File Offset: 0x000D4F30
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongbhyt)
		{
			return ActiveRecord<QheDautheQloiBhyt>.Destroy(MaDoituongbhyt) == 1;
		}

		// Token: 0x060038C7 RID: 14535 RVA: 0x000D6D4C File Offset: 0x000D4F4C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongbhyt, byte MaQloi)
		{
			Query query = new Query(QheDautheQloiBhyt.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongbhyt", MaDoituongbhyt).AND("MaQloi", MaQloi);
			query.Execute();
			return true;
		}

		// Token: 0x060038C8 RID: 14536 RVA: 0x000D6D98 File Offset: 0x000D4F98
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaDoituongbhyt, byte MaQloi, short PhantramBhyt)
		{
			new QheDautheQloiBhyt
			{
				MaDoituongbhyt = MaDoituongbhyt,
				MaQloi = MaQloi,
				PhantramBhyt = PhantramBhyt
			}.Save(this.UserName);
		}

		// Token: 0x060038C9 RID: 14537 RVA: 0x000D6DD4 File Offset: 0x000D4FD4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaDoituongbhyt, byte MaQloi, short PhantramBhyt)
		{
			QheDautheQloiBhyt qheDautheQloiBhyt = new QheDautheQloiBhyt();
			qheDautheQloiBhyt.MarkOld();
			qheDautheQloiBhyt.IsLoaded = true;
			qheDautheQloiBhyt.MaDoituongbhyt = MaDoituongbhyt;
			qheDautheQloiBhyt.MaQloi = MaQloi;
			qheDautheQloiBhyt.PhantramBhyt = PhantramBhyt;
			qheDautheQloiBhyt.Save(this.UserName);
		}

		// Token: 0x04000BC8 RID: 3016
		private QheDautheQloiBhyt thisSchemaLoad = new QheDautheQloiBhyt();

		// Token: 0x04000BC9 RID: 3017
		private string userName = string.Empty;
	}
}
