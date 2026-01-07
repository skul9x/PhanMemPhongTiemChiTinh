using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018A RID: 394
	[DataObject]
	public class SysSequenceController
	{
		// Token: 0x17000FAB RID: 4011
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x000BD940 File Offset: 0x000BBB40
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

		// Token: 0x06002F8A RID: 12170 RVA: 0x000BD9B0 File Offset: 0x000BBBB0
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysSequenceCollection FetchAll()
		{
			SysSequenceCollection sysSequenceCollection = new SysSequenceCollection();
			Query query = new Query(SysSequence.Schema);
			sysSequenceCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysSequenceCollection;
		}

		// Token: 0x06002F8B RID: 12171 RVA: 0x000BD9E4 File Offset: 0x000BBBE4
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSequenceCollection FetchByID(object SeqId)
		{
			return new SysSequenceCollection().Where("seq_id", SeqId).Load();
		}

		// Token: 0x06002F8C RID: 12172 RVA: 0x000BDA10 File Offset: 0x000BBC10
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSequenceCollection FetchByQuery(Query qry)
		{
			SysSequenceCollection sysSequenceCollection = new SysSequenceCollection();
			sysSequenceCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysSequenceCollection;
		}

		// Token: 0x06002F8D RID: 12173 RVA: 0x000BDA38 File Offset: 0x000BBC38
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SeqId)
		{
			return ActiveRecord<SysSequence>.Delete(SeqId) == 1;
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x000BDA54 File Offset: 0x000BBC54
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SeqId)
		{
			return ActiveRecord<SysSequence>.Destroy(SeqId) == 1;
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x000BDA70 File Offset: 0x000BBC70
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string Testvalue)
		{
			new SysSequence
			{
				Testvalue = Testvalue
			}.Save(this.UserName);
		}

		// Token: 0x06002F90 RID: 12176 RVA: 0x000BDA9C File Offset: 0x000BBC9C
		[DataObjectMethod(DataObjectMethodType.Update, true)]
		public void Update(long SeqId, string Testvalue)
		{
			SysSequence sysSequence = new SysSequence();
			sysSequence.MarkOld();
			sysSequence.IsLoaded = true;
			sysSequence.SeqId = SeqId;
			sysSequence.Testvalue = Testvalue;
			sysSequence.Save(this.UserName);
		}

		// Token: 0x04000895 RID: 2197
		private SysSequence thisSchemaLoad = new SysSequence();

		// Token: 0x04000896 RID: 2198
		private string userName = string.Empty;
	}
}
