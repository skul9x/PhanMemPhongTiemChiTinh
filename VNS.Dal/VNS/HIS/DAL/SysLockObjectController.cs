using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016E RID: 366
	[DataObject]
	public class SysLockObjectController
	{
		// Token: 0x17000F0B RID: 3851
		// (get) Token: 0x06002CF3 RID: 11507 RVA: 0x000B5B44 File Offset: 0x000B3D44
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

		// Token: 0x06002CF4 RID: 11508 RVA: 0x000B5BB4 File Offset: 0x000B3DB4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysLockObjectCollection FetchAll()
		{
			SysLockObjectCollection sysLockObjectCollection = new SysLockObjectCollection();
			Query query = new Query(SysLockObject.Schema);
			sysLockObjectCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysLockObjectCollection;
		}

		// Token: 0x06002CF5 RID: 11509 RVA: 0x000B5BE8 File Offset: 0x000B3DE8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysLockObjectCollection FetchByID(object MaLuotkham)
		{
			return new SysLockObjectCollection().Where("ma_luotkham", MaLuotkham).Load();
		}

		// Token: 0x06002CF6 RID: 11510 RVA: 0x000B5C14 File Offset: 0x000B3E14
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysLockObjectCollection FetchByQuery(Query qry)
		{
			SysLockObjectCollection sysLockObjectCollection = new SysLockObjectCollection();
			sysLockObjectCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysLockObjectCollection;
		}

		// Token: 0x06002CF7 RID: 11511 RVA: 0x000B5C3C File Offset: 0x000B3E3C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<SysLockObject>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x06002CF8 RID: 11512 RVA: 0x000B5C58 File Offset: 0x000B3E58
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<SysLockObject>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x06002CF9 RID: 11513 RVA: 0x000B5C74 File Offset: 0x000B3E74
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MaLuotkham, string LockedFullname, string LockedBy, DateTime LockedTime, string FunctionCode, string FunctionName, string SDesc)
		{
			new SysLockObject
			{
				MaLuotkham = MaLuotkham,
				LockedFullname = LockedFullname,
				LockedBy = LockedBy,
				LockedTime = LockedTime,
				FunctionCode = FunctionCode,
				FunctionName = FunctionName,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x06002CFA RID: 11514 RVA: 0x000B5CD4 File Offset: 0x000B3ED4
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MaLuotkham, string LockedFullname, string LockedBy, DateTime LockedTime, string FunctionCode, string FunctionName, string SDesc)
		{
			SysLockObject sysLockObject = new SysLockObject();
			sysLockObject.MarkOld();
			sysLockObject.IsLoaded = true;
			sysLockObject.MaLuotkham = MaLuotkham;
			sysLockObject.LockedFullname = LockedFullname;
			sysLockObject.LockedBy = LockedBy;
			sysLockObject.LockedTime = LockedTime;
			sysLockObject.FunctionCode = FunctionCode;
			sysLockObject.FunctionName = FunctionName;
			sysLockObject.SDesc = SDesc;
			sysLockObject.Save(this.UserName);
		}

		// Token: 0x0400083E RID: 2110
		private SysLockObject thisSchemaLoad = new SysLockObject();

		// Token: 0x0400083F RID: 2111
		private string userName = string.Empty;
	}
}
