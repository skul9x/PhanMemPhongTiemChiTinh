using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001DE RID: 478
	[DataObject]
	public class SysDelegateUserController
	{
		// Token: 0x1700168B RID: 5771
		// (get) Token: 0x06003F30 RID: 16176 RVA: 0x00108A94 File Offset: 0x00106C94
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

		// Token: 0x06003F31 RID: 16177 RVA: 0x00108B04 File Offset: 0x00106D04
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysDelegateUserCollection FetchAll()
		{
			SysDelegateUserCollection sysDelegateUserCollection = new SysDelegateUserCollection();
			Query query = new Query(SysDelegateUser.Schema);
			sysDelegateUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysDelegateUserCollection;
		}

		// Token: 0x06003F32 RID: 16178 RVA: 0x00108B38 File Offset: 0x00106D38
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysDelegateUserCollection FetchByID(object Id)
		{
			return new SysDelegateUserCollection().Where("ID", Id).Load();
		}

		// Token: 0x06003F33 RID: 16179 RVA: 0x00108B64 File Offset: 0x00106D64
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysDelegateUserCollection FetchByQuery(Query qry)
		{
			SysDelegateUserCollection sysDelegateUserCollection = new SysDelegateUserCollection();
			sysDelegateUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysDelegateUserCollection;
		}

		// Token: 0x06003F34 RID: 16180 RVA: 0x00108B8C File Offset: 0x00106D8C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object Id)
		{
			return ActiveRecord<SysDelegateUser>.Delete(Id) == 1;
		}

		// Token: 0x06003F35 RID: 16181 RVA: 0x00108BA8 File Offset: 0x00106DA8
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object Id)
		{
			return ActiveRecord<SysDelegateUser>.Destroy(Id) == 1;
		}

		// Token: 0x06003F36 RID: 16182 RVA: 0x00108BC4 File Offset: 0x00106DC4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, string MainUser, string DelegateUser)
		{
			new SysDelegateUser
			{
				BranchID = BranchID,
				MainUser = MainUser,
				DelegateUser = DelegateUser
			}.Save(this.UserName);
		}

		// Token: 0x06003F37 RID: 16183 RVA: 0x00108C00 File Offset: 0x00106E00
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int Id, string BranchID, string MainUser, string DelegateUser)
		{
			SysDelegateUser sysDelegateUser = new SysDelegateUser();
			sysDelegateUser.MarkOld();
			sysDelegateUser.IsLoaded = true;
			sysDelegateUser.Id = Id;
			sysDelegateUser.BranchID = BranchID;
			sysDelegateUser.MainUser = MainUser;
			sysDelegateUser.DelegateUser = DelegateUser;
			sysDelegateUser.Save(this.UserName);
		}

		// Token: 0x04000C36 RID: 3126
		private SysDelegateUser thisSchemaLoad = new SysDelegateUser();

		// Token: 0x04000C37 RID: 3127
		private string userName = string.Empty;
	}
}
