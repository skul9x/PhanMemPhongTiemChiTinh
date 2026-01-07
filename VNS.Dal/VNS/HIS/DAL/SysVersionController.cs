using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001A6 RID: 422
	[DataObject]
	public class SysVersionController
	{
		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x060031FE RID: 12798 RVA: 0x000C4AFC File Offset: 0x000C2CFC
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

		// Token: 0x060031FF RID: 12799 RVA: 0x000C4B6C File Offset: 0x000C2D6C
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysVersionCollection FetchAll()
		{
			SysVersionCollection sysVersionCollection = new SysVersionCollection();
			Query query = new Query(SysVersion.Schema);
			sysVersionCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysVersionCollection;
		}

		// Token: 0x06003200 RID: 12800 RVA: 0x000C4BA0 File Offset: 0x000C2DA0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysVersionCollection FetchByID(object PkIntID)
		{
			return new SysVersionCollection().Where("PK_intID", PkIntID).Load();
		}

		// Token: 0x06003201 RID: 12801 RVA: 0x000C4BCC File Offset: 0x000C2DCC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysVersionCollection FetchByQuery(Query qry)
		{
			SysVersionCollection sysVersionCollection = new SysVersionCollection();
			sysVersionCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysVersionCollection;
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000C4BF4 File Offset: 0x000C2DF4
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object PkIntID)
		{
			return ActiveRecord<SysVersion>.Delete(PkIntID) == 1;
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000C4C10 File Offset: 0x000C2E10
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object PkIntID)
		{
			return ActiveRecord<SysVersion>.Destroy(PkIntID) == 1;
		}

		// Token: 0x06003204 RID: 12804 RVA: 0x000C4C2C File Offset: 0x000C2E2C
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

		// Token: 0x06003205 RID: 12805 RVA: 0x000C4CC0 File Offset: 0x000C2EC0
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

		// Token: 0x040008E1 RID: 2273
		private SysVersion thisSchemaLoad = new SysVersion();

		// Token: 0x040008E2 RID: 2274
		private string userName = string.Empty;
	}
}
