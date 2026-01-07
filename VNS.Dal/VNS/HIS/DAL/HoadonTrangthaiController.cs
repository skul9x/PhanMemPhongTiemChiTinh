using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000085 RID: 133
	[DataObject]
	public class HoadonTrangthaiController
	{
		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x06000CCB RID: 3275 RVA: 0x0002A5B0 File Offset: 0x000287B0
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

		// Token: 0x06000CCC RID: 3276 RVA: 0x0002A620 File Offset: 0x00028820
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonTrangthaiCollection FetchAll()
		{
			HoadonTrangthaiCollection hoadonTrangthaiCollection = new HoadonTrangthaiCollection();
			Query query = new Query(HoadonTrangthai.Schema);
			hoadonTrangthaiCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonTrangthaiCollection;
		}

		// Token: 0x06000CCD RID: 3277 RVA: 0x0002A654 File Offset: 0x00028854
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonTrangthaiCollection FetchByID(object MessageId)
		{
			return new HoadonTrangthaiCollection().Where("Message_ID", MessageId).Load();
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0002A680 File Offset: 0x00028880
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonTrangthaiCollection FetchByQuery(Query qry)
		{
			HoadonTrangthaiCollection hoadonTrangthaiCollection = new HoadonTrangthaiCollection();
			hoadonTrangthaiCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonTrangthaiCollection;
		}

		// Token: 0x06000CCF RID: 3279 RVA: 0x0002A6A8 File Offset: 0x000288A8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MessageId)
		{
			return ActiveRecord<HoadonTrangthai>.Delete(MessageId) == 1;
		}

		// Token: 0x06000CD0 RID: 3280 RVA: 0x0002A6C4 File Offset: 0x000288C4
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MessageId)
		{
			return ActiveRecord<HoadonTrangthai>.Destroy(MessageId) == 1;
		}

		// Token: 0x06000CD1 RID: 3281 RVA: 0x0002A6E0 File Offset: 0x000288E0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MessageId, string MessageType)
		{
			Query query = new Query(HoadonTrangthai.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MessageId", MessageId).AND("MessageType", MessageType);
			query.Execute();
			return true;
		}

		// Token: 0x06000CD2 RID: 3282 RVA: 0x0002A728 File Offset: 0x00028928
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MessageId, string MessageType, string MessageName, int? MessageOrder)
		{
			new HoadonTrangthai
			{
				MessageId = MessageId,
				MessageType = MessageType,
				MessageName = MessageName,
				MessageOrder = MessageOrder
			}.Save(this.UserName);
		}

		// Token: 0x06000CD3 RID: 3283 RVA: 0x0002A76C File Offset: 0x0002896C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MessageId, string MessageType, string MessageName, int? MessageOrder)
		{
			HoadonTrangthai hoadonTrangthai = new HoadonTrangthai();
			hoadonTrangthai.MarkOld();
			hoadonTrangthai.IsLoaded = true;
			hoadonTrangthai.MessageId = MessageId;
			hoadonTrangthai.MessageType = MessageType;
			hoadonTrangthai.MessageName = MessageName;
			hoadonTrangthai.MessageOrder = MessageOrder;
			hoadonTrangthai.Save(this.UserName);
		}

		// Token: 0x0400026A RID: 618
		private HoadonTrangthai thisSchemaLoad = new HoadonTrangthai();

		// Token: 0x0400026B RID: 619
		private string userName = string.Empty;
	}
}
