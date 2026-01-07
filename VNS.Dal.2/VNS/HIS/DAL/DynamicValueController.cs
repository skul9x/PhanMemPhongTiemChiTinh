using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200008D RID: 141
	[DataObject]
	public class DynamicValueController
	{
		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06000DE5 RID: 3557 RVA: 0x0002DF94 File Offset: 0x0002C194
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

		// Token: 0x06000DE6 RID: 3558 RVA: 0x0002E004 File Offset: 0x0002C204
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicValueCollection FetchAll()
		{
			DynamicValueCollection dynamicValueCollection = new DynamicValueCollection();
			Query query = new Query(DynamicValue.Schema);
			dynamicValueCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicValueCollection;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0002E038 File Offset: 0x0002C238
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicValueCollection FetchByID(object Id)
		{
			return new DynamicValueCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000DE8 RID: 3560 RVA: 0x0002E064 File Offset: 0x0002C264
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicValueCollection FetchByQuery(Query qry)
		{
			DynamicValueCollection dynamicValueCollection = new DynamicValueCollection();
			dynamicValueCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicValueCollection;
		}

		// Token: 0x06000DE9 RID: 3561 RVA: 0x0002E08C File Offset: 0x0002C28C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicValue>.Delete(Id) == 1;
		}

		// Token: 0x06000DEA RID: 3562 RVA: 0x0002E0A8 File Offset: 0x0002C2A8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicValue>.Destroy(Id) == 1;
		}

		// Token: 0x06000DEB RID: 3563 RVA: 0x0002E0C4 File Offset: 0x0002C2C4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string Ma, string Giatri, string Rtf, long? IdChidinhchitiet, long? ImageId, string MaDoc)
		{
			new DynamicValue
			{
				Ma = Ma,
				Giatri = Giatri,
				Rtf = Rtf,
				IdChidinhchitiet = IdChidinhchitiet,
				ImageId = ImageId,
				MaDoc = MaDoc
			}.Save(this.UserName);
		}

		// Token: 0x06000DEC RID: 3564 RVA: 0x0002E118 File Offset: 0x0002C318
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long Id, string Ma, string Giatri, string Rtf, long? IdChidinhchitiet, long? ImageId, string MaDoc)
		{
			DynamicValue dynamicValue = new DynamicValue();
			dynamicValue.MarkOld();
			dynamicValue.IsLoaded = true;
			dynamicValue.Id = Id;
			dynamicValue.Ma = Ma;
			dynamicValue.Giatri = Giatri;
			dynamicValue.Rtf = Rtf;
			dynamicValue.IdChidinhchitiet = IdChidinhchitiet;
			dynamicValue.ImageId = ImageId;
			dynamicValue.MaDoc = MaDoc;
			dynamicValue.Save(this.UserName);
		}

		// Token: 0x040002C8 RID: 712
		private DynamicValue thisSchemaLoad = new DynamicValue();

		// Token: 0x040002C9 RID: 713
		private string userName = string.Empty;
	}
}
