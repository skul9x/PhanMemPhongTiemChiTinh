using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200009D RID: 157
	[DataObject]
	public class HoadonTrangthaiController
	{
		// Token: 0x170004BA RID: 1210
		// (get) Token: 0x06000F6B RID: 3947 RVA: 0x00032B54 File Offset: 0x00030D54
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

		// Token: 0x06000F6C RID: 3948 RVA: 0x00032BC4 File Offset: 0x00030DC4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public HoadonTrangthaiCollection FetchAll()
		{
			HoadonTrangthaiCollection hoadonTrangthaiCollection = new HoadonTrangthaiCollection();
			Query query = new Query(HoadonTrangthai.Schema);
			hoadonTrangthaiCollection.LoadAndCloseReader(query.ExecuteReader());
			return hoadonTrangthaiCollection;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x00032BF8 File Offset: 0x00030DF8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonTrangthaiCollection FetchByID(object MessageId)
		{
			return new HoadonTrangthaiCollection().Where("Message_ID", MessageId).Load();
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x00032C24 File Offset: 0x00030E24
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public HoadonTrangthaiCollection FetchByQuery(Query qry)
		{
			HoadonTrangthaiCollection hoadonTrangthaiCollection = new HoadonTrangthaiCollection();
			hoadonTrangthaiCollection.LoadAndCloseReader(qry.ExecuteReader());
			return hoadonTrangthaiCollection;
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x00032C4C File Offset: 0x00030E4C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MessageId)
		{
			return ActiveRecord<HoadonTrangthai>.Delete(MessageId) == 1;
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x00032C68 File Offset: 0x00030E68
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MessageId)
		{
			return ActiveRecord<HoadonTrangthai>.Destroy(MessageId) == 1;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x00032C84 File Offset: 0x00030E84
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string MessageId, string MessageType)
		{
			Query query = new Query(HoadonTrangthai.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("MessageId", MessageId).AND("MessageType", MessageType);
			query.Execute();
			return true;
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x00032CCC File Offset: 0x00030ECC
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

		// Token: 0x06000F73 RID: 3955 RVA: 0x00032D10 File Offset: 0x00030F10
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

		// Token: 0x040002FE RID: 766
		private HoadonTrangthai thisSchemaLoad = new HoadonTrangthai();

		// Token: 0x040002FF RID: 767
		private string userName = string.Empty;
	}
}
