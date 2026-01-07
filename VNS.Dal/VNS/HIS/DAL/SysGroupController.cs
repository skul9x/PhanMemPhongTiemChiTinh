using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015E RID: 350
	[DataObject]
	public class SysGroupController
	{
		// Token: 0x17000EDF RID: 3807
		// (get) Token: 0x06002BBE RID: 11198 RVA: 0x000B2AD8 File Offset: 0x000B0CD8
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

		// Token: 0x06002BBF RID: 11199 RVA: 0x000B2B48 File Offset: 0x000B0D48
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysGroupCollection FetchAll()
		{
			SysGroupCollection sysGroupCollection = new SysGroupCollection();
			Query query = new Query(SysGroup.Schema);
			sysGroupCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysGroupCollection;
		}

		// Token: 0x06002BC0 RID: 11200 RVA: 0x000B2B7C File Offset: 0x000B0D7C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupCollection FetchByID(object BranchID)
		{
			return new SysGroupCollection().Where("BranchID", BranchID).Load();
		}

		// Token: 0x06002BC1 RID: 11201 RVA: 0x000B2BA8 File Offset: 0x000B0DA8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysGroupCollection FetchByQuery(Query qry)
		{
			SysGroupCollection sysGroupCollection = new SysGroupCollection();
			sysGroupCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysGroupCollection;
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x000B2BD0 File Offset: 0x000B0DD0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object BranchID)
		{
			return ActiveRecord<SysGroup>.Delete(BranchID) == 1;
		}

		// Token: 0x06002BC3 RID: 11203 RVA: 0x000B2BEC File Offset: 0x000B0DEC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object BranchID)
		{
			return ActiveRecord<SysGroup>.Destroy(BranchID) == 1;
		}

		// Token: 0x06002BC4 RID: 11204 RVA: 0x000B2C08 File Offset: 0x000B0E08
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(string BranchID, int GroupID)
		{
			Query query = new Query(SysGroup.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("BranchID", BranchID).AND("GroupID", GroupID);
			query.Execute();
			return true;
		}

		// Token: 0x06002BC5 RID: 11205 RVA: 0x000B2C54 File Offset: 0x000B0E54
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string BranchID, string GroupName, short IsAdmin, string Desc)
		{
			new SysGroup
			{
				BranchID = BranchID,
				GroupName = GroupName,
				IsAdmin = IsAdmin,
				Desc = Desc
			}.Save(this.UserName);
		}

		// Token: 0x06002BC6 RID: 11206 RVA: 0x000B2C98 File Offset: 0x000B0E98
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string BranchID, int GroupID, string GroupName, short IsAdmin, string Desc)
		{
			SysGroup sysGroup = new SysGroup();
			sysGroup.MarkOld();
			sysGroup.IsLoaded = true;
			sysGroup.BranchID = BranchID;
			sysGroup.GroupID = GroupID;
			sysGroup.GroupName = GroupName;
			sysGroup.IsAdmin = IsAdmin;
			sysGroup.Desc = Desc;
			sysGroup.Save(this.UserName);
		}

		// Token: 0x04000824 RID: 2084
		private SysGroup thisSchemaLoad = new SysGroup();

		// Token: 0x04000825 RID: 2085
		private string userName = string.Empty;
	}
}
