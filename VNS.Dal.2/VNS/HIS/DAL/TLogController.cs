using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200025A RID: 602
	[DataObject]
	public class TLogController
	{
		// Token: 0x1700190D RID: 6413
		// (get) Token: 0x06004A42 RID: 19010 RVA: 0x00129598 File Offset: 0x00127798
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

		// Token: 0x06004A43 RID: 19011 RVA: 0x00129608 File Offset: 0x00127808
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public TLogCollection FetchAll()
		{
			TLogCollection tlogCollection = new TLogCollection();
			Query query = new Query(TLog.Schema);
			tlogCollection.LoadAndCloseReader(query.ExecuteReader());
			return tlogCollection;
		}

		// Token: 0x06004A44 RID: 19012 RVA: 0x0012963C File Offset: 0x0012783C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLogCollection FetchByID(object LogId)
		{
			return new TLogCollection().Where("Log_ID", LogId).Load();
		}

		// Token: 0x06004A45 RID: 19013 RVA: 0x00129668 File Offset: 0x00127868
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public TLogCollection FetchByQuery(Query qry)
		{
			TLogCollection tlogCollection = new TLogCollection();
			tlogCollection.LoadAndCloseReader(qry.ExecuteReader());
			return tlogCollection;
		}

		// Token: 0x06004A46 RID: 19014 RVA: 0x00129690 File Offset: 0x00127890
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object LogId)
		{
			return ActiveRecord<TLog>.Delete(LogId) == 1;
		}

		// Token: 0x06004A47 RID: 19015 RVA: 0x001296AC File Offset: 0x001278AC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object LogId)
		{
			return ActiveRecord<TLog>.Destroy(LogId) == 1;
		}

		// Token: 0x06004A48 RID: 19016 RVA: 0x001296C8 File Offset: 0x001278C8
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

		// Token: 0x06004A49 RID: 19017 RVA: 0x00129730 File Offset: 0x00127930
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

		// Token: 0x04000D96 RID: 3478
		private TLog thisSchemaLoad = new TLog();

		// Token: 0x04000D97 RID: 3479
		private string userName = string.Empty;
	}
}
