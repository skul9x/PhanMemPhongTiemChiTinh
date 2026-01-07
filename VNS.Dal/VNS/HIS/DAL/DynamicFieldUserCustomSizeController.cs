using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000071 RID: 113
	[DataObject]
	public class DynamicFieldUserCustomSizeController
	{
		// Token: 0x1700036B RID: 875
		// (get) Token: 0x06000AFC RID: 2812 RVA: 0x00024F30 File Offset: 0x00023130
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

		// Token: 0x06000AFD RID: 2813 RVA: 0x00024FA0 File Offset: 0x000231A0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicFieldUserCustomSizeCollection FetchAll()
		{
			DynamicFieldUserCustomSizeCollection dynamicFieldUserCustomSizeCollection = new DynamicFieldUserCustomSizeCollection();
			Query query = new Query(DynamicFieldUserCustomSize.Schema);
			dynamicFieldUserCustomSizeCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicFieldUserCustomSizeCollection;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00024FD4 File Offset: 0x000231D4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldUserCustomSizeCollection FetchByID(object Id)
		{
			return new DynamicFieldUserCustomSizeCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000AFF RID: 2815 RVA: 0x00025000 File Offset: 0x00023200
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicFieldUserCustomSizeCollection FetchByQuery(Query qry)
		{
			DynamicFieldUserCustomSizeCollection dynamicFieldUserCustomSizeCollection = new DynamicFieldUserCustomSizeCollection();
			dynamicFieldUserCustomSizeCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicFieldUserCustomSizeCollection;
		}

		// Token: 0x06000B00 RID: 2816 RVA: 0x00025028 File Offset: 0x00023228
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicFieldUserCustomSize>.Delete(Id) == 1;
		}

		// Token: 0x06000B01 RID: 2817 RVA: 0x00025044 File Offset: 0x00023244
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicFieldUserCustomSize>.Destroy(Id) == 1;
		}

		// Token: 0x06000B02 RID: 2818 RVA: 0x00025060 File Offset: 0x00023260
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(int Id, string Uid)
		{
			Query query = new Query(DynamicFieldUserCustomSize.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("Id", Id).AND("Uid", Uid);
			query.Execute();
			return true;
		}

		// Token: 0x06000B03 RID: 2819 RVA: 0x000250AC File Offset: 0x000232AC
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

		// Token: 0x06000B04 RID: 2820 RVA: 0x00025114 File Offset: 0x00023314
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

		// Token: 0x0400022F RID: 559
		private DynamicFieldUserCustomSize thisSchemaLoad = new DynamicFieldUserCustomSize();

		// Token: 0x04000230 RID: 560
		private string userName = string.Empty;
	}
}
