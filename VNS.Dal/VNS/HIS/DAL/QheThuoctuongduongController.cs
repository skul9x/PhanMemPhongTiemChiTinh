using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000149 RID: 329
	[DataObject]
	public class QheThuoctuongduongController
	{
		// Token: 0x17000E9D RID: 3741
		// (get) Token: 0x0600287C RID: 10364 RVA: 0x00094DC4 File Offset: 0x00092FC4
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

		// Token: 0x0600287D RID: 10365 RVA: 0x00094E34 File Offset: 0x00093034
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheThuoctuongduongCollection FetchAll()
		{
			QheThuoctuongduongCollection qheThuoctuongduongCollection = new QheThuoctuongduongCollection();
			Query query = new Query(QheThuoctuongduong.Schema);
			qheThuoctuongduongCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheThuoctuongduongCollection;
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x00094E68 File Offset: 0x00093068
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheThuoctuongduongCollection FetchByID(object IdThuoc)
		{
			return new QheThuoctuongduongCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x00094E94 File Offset: 0x00093094
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheThuoctuongduongCollection FetchByQuery(Query qry)
		{
			QheThuoctuongduongCollection qheThuoctuongduongCollection = new QheThuoctuongduongCollection();
			qheThuoctuongduongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheThuoctuongduongCollection;
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x00094EBC File Offset: 0x000930BC
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<QheThuoctuongduong>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x00094ED8 File Offset: 0x000930D8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<QheThuoctuongduong>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x00094EF4 File Offset: 0x000930F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdThuoc, int IdThuoctuongduong)
		{
			Query query = new Query(QheThuoctuongduong.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdThuoctuongduong", IdThuoctuongduong);
			query.Execute();
			return true;
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x00094F44 File Offset: 0x00093144
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdThuoc, int IdThuoctuongduong)
		{
			new QheThuoctuongduong
			{
				IdThuoc = IdThuoc,
				IdThuoctuongduong = IdThuoctuongduong
			}.Save(this.UserName);
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x00094F78 File Offset: 0x00093178
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int IdThuoc, int IdThuoctuongduong)
		{
			QheThuoctuongduong qheThuoctuongduong = new QheThuoctuongduong();
			qheThuoctuongduong.MarkOld();
			qheThuoctuongduong.IsLoaded = true;
			qheThuoctuongduong.IdThuoc = IdThuoc;
			qheThuoctuongduong.IdThuoctuongduong = IdThuoctuongduong;
			qheThuoctuongduong.Save(this.UserName);
		}

		// Token: 0x040007FE RID: 2046
		private QheThuoctuongduong thisSchemaLoad = new QheThuoctuongduong();

		// Token: 0x040007FF RID: 2047
		private string userName = string.Empty;
	}
}
