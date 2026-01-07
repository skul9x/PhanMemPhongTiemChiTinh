using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000166 RID: 358
	[DataObject]
	public class SysGroupUserController
	{
		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x000B416C File Offset: 0x000B236C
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

		// Token: 0x06002C54 RID: 11348 RVA: 0x000B41DC File Offset: 0x000B23DC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupUserCollection FetchAll()
		{
			SysGroupUserCollection sysGroupUserCollection = new SysGroupUserCollection();
			Query query = new Query(SysGroupUser.Schema);
			sysGroupUserCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupUserCollection;
		}

		// Token: 0x06002C55 RID: 11349 RVA: 0x000B4210 File Offset: 0x000B2410
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupUserCollection FetchByID(object BranchID)
		{
			return new SysGroupUserCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x06002C56 RID: 11350 RVA: 0x000B423C File Offset: 0x000B243C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupUserCollection FetchByQuery(Query qry)
		{
			SysGroupUserCollection sysGroupUserCollection = new SysGroupUserCollection();
			sysGroupUserCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupUserCollection;
		}

		// Token: 0x06002C57 RID: 11351 RVA: 0x000B4264 File Offset: 0x000B2464
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroupUser>.Delete(BranchID) == 1;
		}

		// Token: 0x06002C58 RID: 11352 RVA: 0x000B4280 File Offset: 0x000B2480
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroupUser>.Destroy(BranchID) == 1;
		}

		// Token: 0x06002C59 RID: 11353 RVA: 0x000B429C File Offset: 0x000B249C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID, string UserID)
		{
			Query query = new Query(SysGroupUser.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID).AND("UserID", UserID);
			query.Execute();
			return true;
		}

		// Token: 0x06002C5A RID: 11354 RVA: 0x000B42F4 File Offset: 0x000B24F4
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, int GroupID, string UserID)
		{
			new SysGroupUser
			{
				BranchID = BranchID,
				GroupID = GroupID,
				UserID = UserID
			}.Save(this.UserName);
		}

		// Token: 0x06002C5B RID: 11355 RVA: 0x000B4330 File Offset: 0x000B2530
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string BranchID, int GroupID, string UserID)
		{
			SysGroupUser sysGroupUser = new SysGroupUser();
			sysGroupUser.MarkOld();
			sysGroupUser.IsLoaded = true;
			sysGroupUser.BranchID = BranchID;
			sysGroupUser.GroupID = GroupID;
			sysGroupUser.UserID = UserID;
			sysGroupUser.Save(this.UserName);
		}

		// Token: 0x0400082F RID: 2095
		private SysGroupUser thisSchemaLoad = new SysGroupUser();

		// Token: 0x04000830 RID: 2096
		private string userName = string.Empty;
	}
}
