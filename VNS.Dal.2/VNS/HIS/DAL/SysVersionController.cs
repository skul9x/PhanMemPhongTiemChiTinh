using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000236 RID: 566
	[DataObject]
	public class SysVersionController
	{
		// Token: 0x17001823 RID: 6179
		// (get) Token: 0x060046C4 RID: 18116 RVA: 0x0011E564 File Offset: 0x0011C764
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

		// Token: 0x060046C5 RID: 18117 RVA: 0x0011E5D4 File Offset: 0x0011C7D4
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysVersionCollection FetchAll()
		{
			SysVersionCollection sysVersionCollection = new SysVersionCollection();
			Query query = new Query(SysVersion.Schema);
			sysVersionCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysVersionCollection;
		}

		// Token: 0x060046C6 RID: 18118 RVA: 0x0011E608 File Offset: 0x0011C808
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysVersionCollection FetchByID(object PkIntID)
		{
			return new SysVersionCollection().Where("PK_intID", PkIntID).Load();
		}

		// Token: 0x060046C7 RID: 18119 RVA: 0x0011E634 File Offset: 0x0011C834
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysVersionCollection FetchByQuery(Query qry)
		{
			SysVersionCollection sysVersionCollection = new SysVersionCollection();
			sysVersionCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysVersionCollection;
		}

		// Token: 0x060046C8 RID: 18120 RVA: 0x0011E65C File Offset: 0x0011C85C
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkIntID)
		{
			return ActiveRecord<SysVersion>.Delete(PkIntID) == 1;
		}

		// Token: 0x060046C9 RID: 18121 RVA: 0x0011E678 File Offset: 0x0011C878
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkIntID)
		{
			return ActiveRecord<SysVersion>.Destroy(PkIntID) == 1;
		}

		// Token: 0x060046CA RID: 18122 RVA: 0x0011E694 File Offset: 0x0011C894
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string SFileName, string SRarFileName, byte[] ObjData, string SVersion, short? IntRar, short? IntPatch, DateTime? TUpdatedDate, int? DblCapacity, string SDesc, byte? IsUpdate, string SFolder, byte? BytConfirmed, long? Tick)
		{
			new SysVersion
			{
				SFileName = SFileName,
				SRarFileName = SRarFileName,
				ObjData = ObjData,
				SVersion = SVersion,
				IntRar = IntRar,
				IntPatch = IntPatch,
				TUpdatedDate = TUpdatedDate,
				DblCapacity = DblCapacity,
				SDesc = SDesc,
				IsUpdate = IsUpdate,
				SFolder = SFolder,
				BytConfirmed = BytConfirmed,
				Tick = Tick
			}.Save(this.UserName);
		}

		// Token: 0x060046CB RID: 18123 RVA: 0x0011E728 File Offset: 0x0011C928
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(int PkIntID, string SFileName, string SRarFileName, byte[] ObjData, string SVersion, short? IntRar, short? IntPatch, DateTime? TUpdatedDate, int? DblCapacity, string SDesc, byte? IsUpdate, string SFolder, byte? BytConfirmed, long? Tick)
		{
			SysVersion sysVersion = new SysVersion();
			sysVersion.MarkOld();
			sysVersion.IsLoaded = true;
			sysVersion.PkIntID = PkIntID;
			sysVersion.SFileName = SFileName;
			sysVersion.SRarFileName = SRarFileName;
			sysVersion.ObjData = ObjData;
			sysVersion.SVersion = SVersion;
			sysVersion.IntRar = IntRar;
			sysVersion.IntPatch = IntPatch;
			sysVersion.TUpdatedDate = TUpdatedDate;
			sysVersion.DblCapacity = DblCapacity;
			sysVersion.SDesc = SDesc;
			sysVersion.IsUpdate = IsUpdate;
			sysVersion.SFolder = SFolder;
			sysVersion.BytConfirmed = BytConfirmed;
			sysVersion.Tick = Tick;
			sysVersion.Save(this.UserName);
		}

		// Token: 0x04000D18 RID: 3352
		private SysVersion thisSchemaLoad = new SysVersion();

		// Token: 0x04000D19 RID: 3353
		private string userName = string.Empty;
	}
}
