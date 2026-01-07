using System;
using System.ComponentModel;
using System.Threading;
using System.Web;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200021A RID: 538
	[DataObject]
	public class SysSequenceController
	{
		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x0600444F RID: 17487 RVA: 0x001173A8 File Offset: 0x001155A8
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

		// Token: 0x06004450 RID: 17488 RVA: 0x00117418 File Offset: 0x00115618
		[DataObjectMethod(DataObjectMethodType.Select, true)]
		public SysSequenceCollection FetchAll()
		{
			SysSequenceCollection sysSequenceCollection = new SysSequenceCollection();
			Query query = new Query(SysSequence.Schema);
			sysSequenceCollection.LoadAndCloseReader(query.ExecuteReader());
			return sysSequenceCollection;
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x0011744C File Offset: 0x0011564C
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSequenceCollection FetchByID(object SeqId)
		{
			return new SysSequenceCollection().Where("seq_id", SeqId).Load();
		}

		// Token: 0x06004452 RID: 17490 RVA: 0x00117478 File Offset: 0x00115678
		[DataObjectMethod(DataObjectMethodType.Select, false)]
		public SysSequenceCollection FetchByQuery(Query qry)
		{
			SysSequenceCollection sysSequenceCollection = new SysSequenceCollection();
			sysSequenceCollection.LoadAndCloseReader(qry.ExecuteReader());
			return sysSequenceCollection;
		}

		// Token: 0x06004453 RID: 17491 RVA: 0x001174A0 File Offset: 0x001156A0
		[DataObjectMethod(DataObjectMethodType.Delete, true)]
		public bool Delete(object SeqId)
		{
			return ActiveRecord<SysSequence>.Delete(SeqId) == 1;
		}

		// Token: 0x06004454 RID: 17492 RVA: 0x001174BC File Offset: 0x001156BC
		[DataObjectMethod(DataObjectMethodType.Delete, false)]
		public bool Destroy(object SeqId)
		{
			return ActiveRecord<SysSequence>.Destroy(SeqId) == 1;
		}

		// Token: 0x06004455 RID: 17493 RVA: 0x001174D8 File Offset: 0x001156D8
		[DataObjectMethod(DataObjectMethodType.Insert, true)]
		public void Insert(string Testvalue)
		{
			new SysSequence
			{
				Testvalue = Testvalue
			}.Save(this.UserName);
		}

		// Token: 0x06004456 RID: 17494 RVA: 0x00117504 File Offset: 0x00115704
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

		// Token: 0x04000CCC RID: 3276
		private SysSequence thisSchemaLoad = new SysSequence();

		// Token: 0x04000CCD RID: 3277
		private string userName = string.Empty;
	}
}
