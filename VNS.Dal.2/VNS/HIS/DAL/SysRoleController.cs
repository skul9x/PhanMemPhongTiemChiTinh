using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200020E RID: 526
	[DataObject]
	public class SysRoleController
	{
		// Token: 0x1700177F RID: 6015
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x001151E8 File Offset: 0x001133E8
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

		// Token: 0x06004373 RID: 17267 RVA: 0x00115258 File Offset: 0x00113458
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysRoleCollection FetchAll()
		{
			SysRoleCollection sysRoleCollection = new SysRoleCollection();
			Query query = new Query(SysRole.Schema);
			sysRoleCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysRoleCollection;
		}

		// Token: 0x06004374 RID: 17268 RVA: 0x0011528C File Offset: 0x0011348C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRoleCollection FetchByID(object IRole)
		{
			return new SysRoleCollection().Where("iRole", IRole).Load();
		}

		// Token: 0x06004375 RID: 17269 RVA: 0x001152B8 File Offset: 0x001134B8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysRoleCollection FetchByQuery(Query qry)
		{
			SysRoleCollection sysRoleCollection = new SysRoleCollection();
			sysRoleCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysRoleCollection;
		}

		// Token: 0x06004376 RID: 17270 RVA: 0x001152E0 File Offset: 0x001134E0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object IRole)
		{
			return ActiveRecord<SysRole>.Delete(IRole) == 1;
		}

		// Token: 0x06004377 RID: 17271 RVA: 0x001152FC File Offset: 0x001134FC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object IRole)
		{
			return ActiveRecord<SysRole>.Destroy(IRole) == 1;
		}

		// Token: 0x06004378 RID: 17272 RVA: 0x00115318 File Offset: 0x00113518
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long IRole, string FpSBranchID)
		{
			Query query = new Query(SysRole.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("IRole", IRole).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06004379 RID: 17273 RVA: 0x00115364 File Offset: 0x00113564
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

		// Token: 0x0600437A RID: 17274 RVA: 0x0011540C File Offset: 0x0011360C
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

		// Token: 0x04000CBC RID: 3260
		private SysRole thisSchemaLoad = new SysRole();

		// Token: 0x04000CBD RID: 3261
		private string userName = string.Empty;
	}
}
