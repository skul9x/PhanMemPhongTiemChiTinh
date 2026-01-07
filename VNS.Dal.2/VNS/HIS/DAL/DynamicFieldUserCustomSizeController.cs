using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000089 RID: 137
	[DataObject]
	public class DynamicFieldUserCustomSizeController
	{
		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06000D90 RID: 3472 RVA: 0x0002D0C8 File Offset: 0x0002B2C8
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

		// Token: 0x06000D91 RID: 3473 RVA: 0x0002D138 File Offset: 0x0002B338
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicFieldUserCustomSizeCollection FetchAll()
		{
			DynamicFieldUserCustomSizeCollection dynamicFieldUserCustomSizeCollection = new DynamicFieldUserCustomSizeCollection();
			Query query = new Query(DynamicFieldUserCustomSize.Schema);
			dynamicFieldUserCustomSizeCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicFieldUserCustomSizeCollection;
		}

		// Token: 0x06000D92 RID: 3474 RVA: 0x0002D16C File Offset: 0x0002B36C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldUserCustomSizeCollection FetchByID(object Id)
		{
			return new DynamicFieldUserCustomSizeCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000D93 RID: 3475 RVA: 0x0002D198 File Offset: 0x0002B398
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldUserCustomSizeCollection FetchByQuery(Query qry)
		{
			DynamicFieldUserCustomSizeCollection dynamicFieldUserCustomSizeCollection = new DynamicFieldUserCustomSizeCollection();
			dynamicFieldUserCustomSizeCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicFieldUserCustomSizeCollection;
		}

		// Token: 0x06000D94 RID: 3476 RVA: 0x0002D1C0 File Offset: 0x0002B3C0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicFieldUserCustomSize>.Delete(Id) == 1;
		}

		// Token: 0x06000D95 RID: 3477 RVA: 0x0002D1DC File Offset: 0x0002B3DC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicFieldUserCustomSize>.Destroy(Id) == 1;
		}

		// Token: 0x06000D96 RID: 3478 RVA: 0x0002D1F8 File Offset: 0x0002B3F8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int Id, string Uid)
		{
			Query query = new Query(DynamicFieldUserCustomSize.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Id", Id).AND("Uid", Uid);
			query.Execute();
			return true;
		}

		// Token: 0x06000D97 RID: 3479 RVA: 0x0002D244 File Offset: 0x0002B444
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(int Id, string Uid, short? TxtW, short? TxtH, short? LblW, short? LblH, short? W, short? H)
		{
			new DynamicFieldUserCustomSize
			{
				Id = Id,
				Uid = Uid,
				TxtW = TxtW,
				TxtH = TxtH,
				LblW = LblW,
				LblH = LblH,
				W = W,
				H = H
			}.Save(this.UserName);
		}

		// Token: 0x06000D98 RID: 3480 RVA: 0x0002D2AC File Offset: 0x0002B4AC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string Uid, short? TxtW, short? TxtH, short? LblW, short? LblH, short? W, short? H)
		{
			DynamicFieldUserCustomSize dynamicFieldUserCustomSize = new DynamicFieldUserCustomSize();
			dynamicFieldUserCustomSize.MarkOld();
			dynamicFieldUserCustomSize.IsLoaded = true;
			dynamicFieldUserCustomSize.Id = Id;
			dynamicFieldUserCustomSize.Uid = Uid;
			dynamicFieldUserCustomSize.TxtW = TxtW;
			dynamicFieldUserCustomSize.TxtH = TxtH;
			dynamicFieldUserCustomSize.LblW = LblW;
			dynamicFieldUserCustomSize.LblH = LblH;
			dynamicFieldUserCustomSize.W = W;
			dynamicFieldUserCustomSize.H = H;
			dynamicFieldUserCustomSize.Save(this.UserName);
		}

		// Token: 0x040002BF RID: 703
		private DynamicFieldUserCustomSize thisSchemaLoad = new DynamicFieldUserCustomSize();

		// Token: 0x040002C0 RID: 704
		private string userName = string.Empty;
	}
}
