using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000176 RID: 374
	[DataObject]
	public class SysMessageController
	{
		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06002DDD RID: 11741 RVA: 0x000B8E00 File Offset: 0x000B7000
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

		// Token: 0x06002DDE RID: 11742 RVA: 0x000B8E70 File Offset: 0x000B7070
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysMessageCollection FetchAll()
		{
			SysMessageCollection sysMessageCollection = new SysMessageCollection();
			Query query = new Query(SysMessage.Schema);
			sysMessageCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysMessageCollection;
		}

		// Token: 0x06002DDF RID: 11743 RVA: 0x000B8EA4 File Offset: 0x000B70A4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysMessageCollection FetchByID(object MsgCode)
		{
			return new SysMessageCollection().Where("Msg_Code", MsgCode).Load();
		}

		// Token: 0x06002DE0 RID: 11744 RVA: 0x000B8ED0 File Offset: 0x000B70D0
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysMessageCollection FetchByQuery(Query qry)
		{
			SysMessageCollection sysMessageCollection = new SysMessageCollection();
			sysMessageCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysMessageCollection;
		}

		// Token: 0x06002DE1 RID: 11745 RVA: 0x000B8EF8 File Offset: 0x000B70F8
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object MsgCode)
		{
			return ActiveRecord<SysMessage>.Delete(MsgCode) == 1;
		}

		// Token: 0x06002DE2 RID: 11746 RVA: 0x000B8F14 File Offset: 0x000B7114
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object MsgCode)
		{
			return ActiveRecord<SysMessage>.Destroy(MsgCode) == 1;
		}

		// Token: 0x06002DE3 RID: 11747 RVA: 0x000B8F30 File Offset: 0x000B7130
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

		// Token: 0x06002DE4 RID: 11748 RVA: 0x000B8FA0 File Offset: 0x000B71A0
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

		// Token: 0x04000866 RID: 2150
		private SysMessage thisSchemaLoad = new SysMessage();

		// Token: 0x04000867 RID: 2151
		private string userName = string.Empty;
	}
}
