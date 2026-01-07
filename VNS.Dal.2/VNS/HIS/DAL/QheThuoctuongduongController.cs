using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D1 RID: 465
	[DataObject]
	public class QheThuoctuongduongController
	{
		// Token: 0x17001667 RID: 5735
		// (get) Token: 0x06003C0D RID: 15373 RVA: 0x000DFD88 File Offset: 0x000DDF88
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

		// Token: 0x06003C0E RID: 15374 RVA: 0x000DFDF8 File Offset: 0x000DDFF8
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public QheThuoctuongduongCollection FetchAll()
		{
			QheThuoctuongduongCollection qheThuoctuongduongCollection = new QheThuoctuongduongCollection();
			Query query = new Query(QheThuoctuongduong.Schema);
			qheThuoctuongduongCollection.LoadAndCloseReader(query.ExecuteReader());
			return qheThuoctuongduongCollection;
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x000DFE2C File Offset: 0x000DE02C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheThuoctuongduongCollection FetchByID(object IdThuoc)
		{
			return new QheThuoctuongduongCollection().Where("id_thuoc", IdThuoc).Load();
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x000DFE58 File Offset: 0x000DE058
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public QheThuoctuongduongCollection FetchByQuery(Query qry)
		{
			QheThuoctuongduongCollection qheThuoctuongduongCollection = new QheThuoctuongduongCollection();
			qheThuoctuongduongCollection.LoadAndCloseReader(qry.ExecuteReader());
			return qheThuoctuongduongCollection;
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x000DFE80 File Offset: 0x000DE080
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IdThuoc)
		{
			return ActiveRecord<QheThuoctuongduong>.Delete(IdThuoc) == 1;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x000DFE9C File Offset: 0x000DE09C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IdThuoc)
		{
			return ActiveRecord<QheThuoctuongduong>.Destroy(IdThuoc) == 1;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x000DFEB8 File Offset: 0x000DE0B8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int IdThuoc, int IdThuoctuongduong)
		{
			Query query = new Query(QheThuoctuongduong.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IdThuoc", IdThuoc).AND("IdThuoctuongduong", IdThuoctuongduong);
			query.Execute();
			return true;
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x000DFF08 File Offset: 0x000DE108
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int IdThuoc, int IdThuoctuongduong)
		{
			new QheThuoctuongduong
			{
				IdThuoc = IdThuoc,
				IdThuoctuongduong = IdThuoctuongduong
			}.Save(this.UserName);
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x000DFF3C File Offset: 0x000DE13C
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

		// Token: 0x04000C21 RID: 3105
		private QheThuoctuongduong thisSchemaLoad = new QheThuoctuongduong();

		// Token: 0x04000C22 RID: 3106
		private string userName = string.Empty;
	}
}
