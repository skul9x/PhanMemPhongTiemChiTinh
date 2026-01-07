using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000075 RID: 117
	[DataObject]
	public class DynamicValueController
	{
		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00025DFC File Offset: 0x00023FFC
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

		// Token: 0x06000B52 RID: 2898 RVA: 0x00025E6C File Offset: 0x0002406C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public DynamicValueCollection FetchAll()
		{
			DynamicValueCollection dynamicValueCollection = new DynamicValueCollection();
			Query query = new Query(DynamicValue.Schema);
			dynamicValueCollection.LoadAndCloseReader(query.ExecuteReader());
			return dynamicValueCollection;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x00025EA0 File Offset: 0x000240A0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicValueCollection FetchByID(object Id)
		{
			return new DynamicValueCollection().Where("Id", Id).Load();
		}

		// Token: 0x06000B54 RID: 2900 RVA: 0x00025ECC File Offset: 0x000240CC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public DynamicValueCollection FetchByQuery(Query qry)
		{
			DynamicValueCollection dynamicValueCollection = new DynamicValueCollection();
			dynamicValueCollection.LoadAndCloseReader(qry.ExecuteReader());
			return dynamicValueCollection;
		}

		// Token: 0x06000B55 RID: 2901 RVA: 0x00025EF4 File Offset: 0x000240F4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<DynamicValue>.Delete(Id) == 1;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x00025F10 File Offset: 0x00024110
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<DynamicValue>.Destroy(Id) == 1;
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x00025F2C File Offset: 0x0002412C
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

		// Token: 0x06000B58 RID: 2904 RVA: 0x00025F80 File Offset: 0x00024180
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

		// Token: 0x04000238 RID: 568
		private DynamicValue thisSchemaLoad = new DynamicValue();

		// Token: 0x04000239 RID: 569
		private string userName = string.Empty;
	}
}
