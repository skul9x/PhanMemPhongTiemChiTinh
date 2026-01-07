using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001FA RID: 506
	[DataObject]
	public class SysLockObjectController
	{
		// Token: 0x170016E7 RID: 5863
		// (get) Token: 0x06004162 RID: 16738 RVA: 0x0010E64C File Offset: 0x0010C84C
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

		// Token: 0x06004163 RID: 16739 RVA: 0x0010E6BC File Offset: 0x0010C8BC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysLockObjectCollection FetchAll()
		{
			SysLockObjectCollection sysLockObjectCollection = new SysLockObjectCollection();
			Query query = new Query(SysLockObject.Schema);
			sysLockObjectCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysLockObjectCollection;
		}

		// Token: 0x06004164 RID: 16740 RVA: 0x0010E6F0 File Offset: 0x0010C8F0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysLockObjectCollection FetchByID(object MaLuotkham)
		{
			return new SysLockObjectCollection().Where("ma_luotkham", MaLuotkham).Load();
		}

		// Token: 0x06004165 RID: 16741 RVA: 0x0010E71C File Offset: 0x0010C91C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysLockObjectCollection FetchByQuery(Query qry)
		{
			SysLockObjectCollection sysLockObjectCollection = new SysLockObjectCollection();
			sysLockObjectCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysLockObjectCollection;
		}

		// Token: 0x06004166 RID: 16742 RVA: 0x0010E744 File Offset: 0x0010C944
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MaLuotkham)
		{
			return ActiveRecord<SysLockObject>.Delete(MaLuotkham) == 1;
		}

		// Token: 0x06004167 RID: 16743 RVA: 0x0010E760 File Offset: 0x0010C960
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MaLuotkham)
		{
			return ActiveRecord<SysLockObject>.Destroy(MaLuotkham) == 1;
		}

		// Token: 0x06004168 RID: 16744 RVA: 0x0010E77C File Offset: 0x0010C97C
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

		// Token: 0x06004169 RID: 16745 RVA: 0x0010E7DC File Offset: 0x0010C9DC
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

		// Token: 0x04000C6B RID: 3179
		private SysLockObject thisSchemaLoad = new SysLockObject();

		// Token: 0x04000C6C RID: 3180
		private string userName = string.Empty;
	}
}
