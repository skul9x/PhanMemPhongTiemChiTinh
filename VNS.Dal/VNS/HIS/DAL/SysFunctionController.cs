using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015A RID: 346
	[DataObject]
	public class SysFunctionController
	{
		// Token: 0x17000ED3 RID: 3795
		// (get) Token: 0x06002B6F RID: 11119 RVA: 0x000B1E08 File Offset: 0x000B0008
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

		// Token: 0x06002B70 RID: 11120 RVA: 0x000B1E78 File Offset: 0x000B0078
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysFunctionCollection FetchAll()
		{
			SysFunctionCollection sysFunctionCollection = new SysFunctionCollection();
			Query query = new Query(SysFunction.Schema);
			sysFunctionCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysFunctionCollection;
		}

		// Token: 0x06002B71 RID: 11121 RVA: 0x000B1EAC File Offset: 0x000B00AC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysFunctionCollection FetchByID(object PkIid)
		{
			return new SysFunctionCollection().Where("PK_iID", PkIid).Load();
		}

		// Token: 0x06002B72 RID: 11122 RVA: 0x000B1ED8 File Offset: 0x000B00D8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysFunctionCollection FetchByQuery(Query qry)
		{
			SysFunctionCollection sysFunctionCollection = new SysFunctionCollection();
			sysFunctionCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysFunctionCollection;
		}

		// Token: 0x06002B73 RID: 11123 RVA: 0x000B1F00 File Offset: 0x000B0100
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkIid)
		{
			return ActiveRecord<SysFunction>.Delete(PkIid) == 1;
		}

		// Token: 0x06002B74 RID: 11124 RVA: 0x000B1F1C File Offset: 0x000B011C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkIid)
		{
			return ActiveRecord<SysFunction>.Destroy(PkIid) == 1;
		}

		// Token: 0x06002B75 RID: 11125 RVA: 0x000B1F38 File Offset: 0x000B0138
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(long PkIid, string FpSBranchID)
		{
			Query query = new Query(SysFunction.Schema);
			query.QueryType = QueryType.Delete;
			query.AddWhere("PkIid", PkIid).AND("FpSBranchID", FpSBranchID);
			query.Execute();
			return true;
		}

		// Token: 0x06002B76 RID: 11126 RVA: 0x000B1F84 File Offset: 0x000B0184
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string FpSBranchID, string SFunctionName, string SDLLname, string SFormName, string SAssemblyName, bool? BEnable, string SDesc)
		{
			new SysFunction
			{
				FpSBranchID = FpSBranchID,
				SFunctionName = SFunctionName,
				SDLLname = SDLLname,
				SFormName = SFormName,
				SAssemblyName = SAssemblyName,
				BEnable = BEnable,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x06002B77 RID: 11127 RVA: 0x000B1FE4 File Offset: 0x000B01E4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long PkIid, string FpSBranchID, string SFunctionName, string SDLLname, string SFormName, string SAssemblyName, bool? BEnable, string SDesc)
		{
			SysFunction sysFunction = new SysFunction();
			sysFunction.MarkOld();
			sysFunction.IsLoaded = true;
			sysFunction.PkIid = PkIid;
			sysFunction.FpSBranchID = FpSBranchID;
			sysFunction.SFunctionName = SFunctionName;
			sysFunction.SDLLname = SDLLname;
			sysFunction.SFormName = SFormName;
			sysFunction.SAssemblyName = SAssemblyName;
			sysFunction.BEnable = BEnable;
			sysFunction.SDesc = SDesc;
			sysFunction.Save(this.UserName);
		}

		// Token: 0x0400081D RID: 2077
		private SysFunction thisSchemaLoad = new SysFunction();

		// Token: 0x0400081E RID: 2078
		private string userName = string.Empty;
	}
}
