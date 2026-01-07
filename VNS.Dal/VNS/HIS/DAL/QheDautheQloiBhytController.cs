using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000121 RID: 289
	[DataObject]
	public class QheDautheQloiBhytController
	{
		// Token: 0x17000E01 RID: 3585
		// (get) Token: 0x06002533 RID: 9523 RVA: 0x0008BD60 File Offset: 0x00089F60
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

		// Token: 0x06002534 RID: 9524 RVA: 0x0008BDD0 File Offset: 0x00089FD0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheDautheQloiBhytCollection FetchAll()
		{
			QheDautheQloiBhytCollection qheDautheQloiBhytCollection = new QheDautheQloiBhytCollection();
			Query query = new Query(QheDautheQloiBhyt.Schema);
			qheDautheQloiBhytCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheDautheQloiBhytCollection;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x0008BE04 File Offset: 0x0008A004
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDautheQloiBhytCollection FetchByID(object MaDoituongbhyt)
		{
			return new QheDautheQloiBhytCollection().Where("ma_doituongbhyt", MaDoituongbhyt).Load();
		}

		// Token: 0x06002536 RID: 9526 RVA: 0x0008BE30 File Offset: 0x0008A030
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheDautheQloiBhytCollection FetchByQuery(Query qry)
		{
			QheDautheQloiBhytCollection qheDautheQloiBhytCollection = new QheDautheQloiBhytCollection();
			qheDautheQloiBhytCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheDautheQloiBhytCollection;
		}

		// Token: 0x06002537 RID: 9527 RVA: 0x0008BE58 File Offset: 0x0008A058
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaDoituongbhyt)
		{
			return ActiveRecord<QheDautheQloiBhyt>.Delete(MaDoituongbhyt) == 1;
		}

		// Token: 0x06002538 RID: 9528 RVA: 0x0008BE74 File Offset: 0x0008A074
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaDoituongbhyt)
		{
			return ActiveRecord<QheDautheQloiBhyt>.Destroy(MaDoituongbhyt) == 1;
		}

		// Token: 0x06002539 RID: 9529 RVA: 0x0008BE90 File Offset: 0x0008A090
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MaDoituongbhyt, byte MaQloi)
		{
			Query query = new Query(QheDautheQloiBhyt.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MaDoituongbhyt", MaDoituongbhyt).AND("MaQloi", MaQloi);
			query.Execute();
			return true;
		}

		// Token: 0x0600253A RID: 9530 RVA: 0x0008BEDC File Offset: 0x0008A0DC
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

		// Token: 0x0600253B RID: 9531 RVA: 0x0008BF18 File Offset: 0x0008A118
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

		// Token: 0x040007A6 RID: 1958
		private QheDautheQloiBhyt thisSchemaLoad = new QheDautheQloiBhyt();

		// Token: 0x040007A7 RID: 1959
		private string userName = string.Empty;
	}
}
