using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DA RID: 474
	[DataObject]
	public class SysConfigRadioController
	{
		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x06003EE5 RID: 16101 RVA: 0x00107F3C File Offset: 0x0010613C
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

		// Token: 0x06003EE6 RID: 16102 RVA: 0x00107FAC File Offset: 0x001061AC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysConfigRadioCollection FetchAll()
		{
			SysConfigRadioCollection sysConfigRadioCollection = new SysConfigRadioCollection();
			Query query = new Query(SysConfigRadio.Schema);
			sysConfigRadioCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysConfigRadioCollection;
		}

		// Token: 0x06003EE7 RID: 16103 RVA: 0x00107FE0 File Offset: 0x001061E0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysConfigRadioCollection FetchByID(object SysId)
		{
			return new SysConfigRadioCollection().Where("Sys_ID", SysId).Load();
		}

		// Token: 0x06003EE8 RID: 16104 RVA: 0x0010800C File Offset: 0x0010620C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysConfigRadioCollection FetchByQuery(Query qry)
		{
			SysConfigRadioCollection sysConfigRadioCollection = new SysConfigRadioCollection();
			sysConfigRadioCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysConfigRadioCollection;
		}

		// Token: 0x06003EE9 RID: 16105 RVA: 0x00108034 File Offset: 0x00106234
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SysId)
		{
			return ActiveRecord<SysConfigRadio>.Delete(SysId) == 1;
		}

		// Token: 0x06003EEA RID: 16106 RVA: 0x00108050 File Offset: 0x00106250
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SysId)
		{
			return ActiveRecord<SysConfigRadio>.Destroy(SysId) == 1;
		}

		// Token: 0x06003EEB RID: 16107 RVA: 0x0010806C File Offset: 0x0010626C
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string UserName, string PassWord, string Domain, string PathUNC)
		{
			new SysConfigRadio
			{
				UserName = UserName,
				PassWord = PassWord,
				Domain = Domain,
				PathUNC = PathUNC
			}.Save(UserName);
		}

		// Token: 0x06003EEC RID: 16108 RVA: 0x001080AC File Offset: 0x001062AC
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int SysId, string UserName, string PassWord, string Domain, string PathUNC)
		{
			SysConfigRadio sysConfigRadio = new SysConfigRadio();
			sysConfigRadio.MarkOld();
			sysConfigRadio.IsLoaded = true;
			sysConfigRadio.SysId = SysId;
			sysConfigRadio.UserName = UserName;
			sysConfigRadio.PassWord = PassWord;
			sysConfigRadio.Domain = Domain;
			sysConfigRadio.PathUNC = PathUNC;
			sysConfigRadio.Save(UserName);
		}

		// Token: 0x04000C30 RID: 3120
		private SysConfigRadio thisSchemaLoad = new SysConfigRadio();

		// Token: 0x04000C31 RID: 3121
		private string userName = string.Empty;
	}
}
