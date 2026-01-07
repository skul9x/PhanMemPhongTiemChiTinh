using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000202 RID: 514
	[DataObject]
	public class SysMessageController
	{
		// Token: 0x17001733 RID: 5939
		// (get) Token: 0x0600424C RID: 16972 RVA: 0x00111908 File Offset: 0x0010FB08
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

		// Token: 0x0600424D RID: 16973 RVA: 0x00111978 File Offset: 0x0010FB78
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysMessageCollection FetchAll()
		{
			SysMessageCollection sysMessageCollection = new SysMessageCollection();
			Query query = new Query(SysMessage.Schema);
			sysMessageCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysMessageCollection;
		}

		// Token: 0x0600424E RID: 16974 RVA: 0x001119AC File Offset: 0x0010FBAC
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysMessageCollection FetchByID(object MsgCode)
		{
			return new SysMessageCollection().Where("Msg_Code", MsgCode).Load();
		}

		// Token: 0x0600424F RID: 16975 RVA: 0x001119D8 File Offset: 0x0010FBD8
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysMessageCollection FetchByQuery(Query qry)
		{
			SysMessageCollection sysMessageCollection = new SysMessageCollection();
			sysMessageCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysMessageCollection;
		}

		// Token: 0x06004250 RID: 16976 RVA: 0x00111A00 File Offset: 0x0010FC00
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MsgCode)
		{
			return ActiveRecord<SysMessage>.Delete(MsgCode) == 1;
		}

		// Token: 0x06004251 RID: 16977 RVA: 0x00111A1C File Offset: 0x0010FC1C
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MsgCode)
		{
			return ActiveRecord<SysMessage>.Destroy(MsgCode) == 1;
		}

		// Token: 0x06004252 RID: 16978 RVA: 0x00111A38 File Offset: 0x0010FC38
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string MsgCode, string VnMsgContent, string EnMsgContent, string VnMsgTitle, string EnMsgTitle, string MsgType, string ActionType, short SubsystemId, string SDesc)
		{
			new SysMessage
			{
				MsgCode = MsgCode,
				VnMsgContent = VnMsgContent,
				EnMsgContent = EnMsgContent,
				VnMsgTitle = VnMsgTitle,
				EnMsgTitle = EnMsgTitle,
				MsgType = MsgType,
				ActionType = ActionType,
				SubsystemId = SubsystemId,
				SDesc = SDesc
			}.Save(this.UserName);
		}

		// Token: 0x06004253 RID: 16979 RVA: 0x00111AA8 File Offset: 0x0010FCA8
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(string MsgCode, string VnMsgContent, string EnMsgContent, string VnMsgTitle, string EnMsgTitle, string MsgType, string ActionType, short SubsystemId, string SDesc)
		{
			SysMessage sysMessage = new SysMessage();
			sysMessage.MarkOld();
			sysMessage.IsLoaded = true;
			sysMessage.MsgCode = MsgCode;
			sysMessage.VnMsgContent = VnMsgContent;
			sysMessage.EnMsgContent = EnMsgContent;
			sysMessage.VnMsgTitle = VnMsgTitle;
			sysMessage.EnMsgTitle = EnMsgTitle;
			sysMessage.MsgType = MsgType;
			sysMessage.ActionType = ActionType;
			sysMessage.SubsystemId = SubsystemId;
			sysMessage.SDesc = SDesc;
			sysMessage.Save(this.UserName);
		}

		// Token: 0x04000C93 RID: 3219
		private SysMessage thisSchemaLoad = new SysMessage();

		// Token: 0x04000C94 RID: 3220
		private string userName = string.Empty;
	}
}
