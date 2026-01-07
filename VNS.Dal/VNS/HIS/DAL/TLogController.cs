using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001C6 RID: 454
	[DataObject]
	public class TLogController
	{
		// Token: 0x17001113 RID: 4371
		// (get) Token: 0x0600352D RID: 13613 RVA: 0x000CEE8C File Offset: 0x000CD08C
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

		// Token: 0x0600352E RID: 13614 RVA: 0x000CEEFC File Offset: 0x000CD0FC
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLogCollection FetchAll()
		{
			TLogCollection tlogCollection = new TLogCollection();
			Query query = new Query(TLog.Schema);
			tlogCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlogCollection;
		}

		// Token: 0x0600352F RID: 13615 RVA: 0x000CEF30 File Offset: 0x000CD130
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLogCollection FetchByID(object LogId)
		{
			return new TLogCollection().Where("Log_ID", LogId).Load();
		}

		// Token: 0x06003530 RID: 13616 RVA: 0x000CEF5C File Offset: 0x000CD15C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLogCollection FetchByQuery(Query qry)
		{
			TLogCollection tlogCollection = new TLogCollection();
			tlogCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlogCollection;
		}

		// Token: 0x06003531 RID: 13617 RVA: 0x000CEF84 File Offset: 0x000CD184
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object LogId)
		{
			return ActiveRecord<TLog>.Delete(LogId) == 1;
		}

		// Token: 0x06003532 RID: 13618 RVA: 0x000CEFA0 File Offset: 0x000CD1A0
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object LogId)
		{
			return ActiveRecord<TLog>.Destroy(LogId) == 1;
		}

		// Token: 0x06003533 RID: 13619 RVA: 0x000CEFBC File Offset: 0x000CD1BC
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string LogSource, string LogFunctionName, short? LogActionId, string LogUser, string LogInfo, string LogIp, string LogMacAddress, DateTime LogTime)
		{
			new TLog
			{
				LogSource = LogSource,
				LogFunctionName = LogFunctionName,
				LogActionId = LogActionId,
				LogUser = LogUser,
				LogInfo = LogInfo,
				LogIp = LogIp,
				LogMacAddress = LogMacAddress,
				LogTime = LogTime
			}.Save(this.UserName);
		}

		// Token: 0x06003534 RID: 13620 RVA: 0x000CF024 File Offset: 0x000CD224
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(decimal LogId, string LogSource, string LogFunctionName, short? LogActionId, string LogUser, string LogInfo, string LogIp, string LogMacAddress, DateTime LogTime)
		{
			TLog tlog = new TLog();
			tlog.MarkOld();
			tlog.IsLoaded = true;
			tlog.LogId = LogId;
			tlog.LogSource = LogSource;
			tlog.LogFunctionName = LogFunctionName;
			tlog.LogActionId = LogActionId;
			tlog.LogUser = LogUser;
			tlog.LogInfo = LogInfo;
			tlog.LogIp = LogIp;
			tlog.LogMacAddress = LogMacAddress;
			tlog.LogTime = LogTime;
			tlog.Save(this.UserName);
		}

		// Token: 0x04000958 RID: 2392
		private TLog thisSchemaLoad = new TLog();

		// Token: 0x04000959 RID: 2393
		private string userName = string.Empty;
	}
}
