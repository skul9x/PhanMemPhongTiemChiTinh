using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017E RID: 382
	[DataObject]
	public class SysRoleController
	{
		// Token: 0x17000F91 RID: 3985
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000BB780 File Offset: 0x000B9980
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

		// Token: 0x06002EAD RID: 11949 RVA: 0x000BB7F0 File Offset: 0x000B99F0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysRoleCollection FetchAll()
		{
			SysRoleCollection sysRoleCollection = new SysRoleCollection();
			Query query = new Query(SysRole.Schema);
			sysRoleCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysRoleCollection;
		}

		// Token: 0x06002EAE RID: 11950 RVA: 0x000BB824 File Offset: 0x000B9A24
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRoleCollection FetchByID(object IRole)
		{
			return new SysRoleCollection().Where("iRole", IRole).Load();
		}

		// Token: 0x06002EAF RID: 11951 RVA: 0x000BB850 File Offset: 0x000B9A50
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRoleCollection FetchByQuery(Query qry)
		{
			SysRoleCollection sysRoleCollection = new SysRoleCollection();
			sysRoleCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysRoleCollection;
		}

		// Token: 0x06002EB0 RID: 11952 RVA: 0x000BB878 File Offset: 0x000B9A78
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IRole)
		{
			return ActiveRecord<SysRole>.Delete(IRole) == 1;
		}

		// Token: 0x06002EB1 RID: 11953 RVA: 0x000BB894 File Offset: 0x000B9A94
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IRole)
		{
			return ActiveRecord<SysRole>.Destroy(IRole) == 1;
		}

		// Token: 0x06002EB2 RID: 11954 RVA: 0x000BB8B0 File Offset: 0x000B9AB0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IRole, string FpSBranchID)
		{
			Query query = new Query(SysRole.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IRole", IRole).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06002EB3 RID: 11955 RVA: 0x000BB8FC File Offset: 0x000B9AFC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string FpSBranchID, long IParentRole, string SRoleName, string SEngRoleName, int? IOrder, long? FkIFunctionID, DateTime? TDateCreated, string SImgPath, string SDesc, string SIconPath, int? IntShortCutKey, int? IsTabView, string SParameterList, int? IsMultiview, int? BEnabled)
		{
			new SysRole
			{
				FpSBranchID = FpSBranchID,
				IParentRole = IParentRole,
				SRoleName = SRoleName,
				SEngRoleName = SEngRoleName,
				IOrder = IOrder,
				FkIFunctionID = FkIFunctionID,
				TDateCreated = TDateCreated,
				SImgPath = SImgPath,
				SDesc = SDesc,
				SIconPath = SIconPath,
				IntShortCutKey = IntShortCutKey,
				IsTabView = IsTabView,
				SParameterList = SParameterList,
				IsMultiview = IsMultiview,
				BEnabled = BEnabled
			}.Save(this.UserName);
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000BB9A4 File Offset: 0x000B9BA4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long IRole, string FpSBranchID, long IParentRole, string SRoleName, string SEngRoleName, int? IOrder, long? FkIFunctionID, DateTime? TDateCreated, string SImgPath, string SDesc, string SIconPath, int? IntShortCutKey, int? IsTabView, string SParameterList, int? IsMultiview, int? BEnabled)
		{
			SysRole sysRole = new SysRole();
			sysRole.MarkOld();
			sysRole.IsLoaded = true;
			sysRole.IRole = IRole;
			sysRole.FpSBranchID = FpSBranchID;
			sysRole.IParentRole = IParentRole;
			sysRole.SRoleName = SRoleName;
			sysRole.SEngRoleName = SEngRoleName;
			sysRole.IOrder = IOrder;
			sysRole.FkIFunctionID = FkIFunctionID;
			sysRole.TDateCreated = TDateCreated;
			sysRole.SImgPath = SImgPath;
			sysRole.SDesc = SDesc;
			sysRole.SIconPath = SIconPath;
			sysRole.IntShortCutKey = IntShortCutKey;
			sysRole.IsTabView = IsTabView;
			sysRole.SParameterList = SParameterList;
			sysRole.IsMultiview = IsMultiview;
			sysRole.BEnabled = BEnabled;
			sysRole.Save(this.UserName);
		}

		// Token: 0x04000885 RID: 2181
		private SysRole thisSchemaLoad = new SysRole();

		// Token: 0x04000886 RID: 2182
		private string userName = string.Empty;
	}
}
