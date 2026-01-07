using System;
using System.Configuration;
using System.Management.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200006B RID: 107
	[ManagementEntity]
	public abstract class ConfigurationSetting
	{
		// Token: 0x060002BA RID: 698 RVA: 0x0000830C File Offset: 0x0000730C
		protected ConfigurationSetting()
		{
		}

		// Token: 0x060002BB RID: 699 RVA: 0x00008314 File Offset: 0x00007314
		protected ConfigurationSetting(ConfigurationElement sourceElement)
		{
			this.SourceElement = sourceElement;
		}

		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00008323 File Offset: 0x00007323
		// (set) Token: 0x060002BD RID: 701 RVA: 0x0000832B File Offset: 0x0000732B
		[ManagementProbe]
		public virtual string ApplicationName
		{
			get
			{
				return this.applicationName;
			}
			set
			{
				this.applicationName = value;
			}
		}

		// Token: 0x170000D5 RID: 213
		// (get) Token: 0x060002BE RID: 702 RVA: 0x00008334 File Offset: 0x00007334
		// (set) Token: 0x060002BF RID: 703 RVA: 0x0000833C File Offset: 0x0000733C
		[ManagementProbe]
		public virtual string SectionName
		{
			get
			{
				return this.sectionName;
			}
			set
			{
				this.sectionName = value;
			}
		}

		// Token: 0x060002C0 RID: 704
		public abstract void Publish();

		// Token: 0x060002C1 RID: 705
		public abstract void Revoke();

		// Token: 0x060002C2 RID: 706 RVA: 0x00008345 File Offset: 0x00007345
		[ManagementCommit]
		public void Commit()
		{
			if (this.SourceElement != null && this.SaveChanges(this.SourceElement) && this.Changed != null)
			{
				this.Changed(this, new EventArgs());
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x00008376 File Offset: 0x00007376
		protected virtual bool SaveChanges(ConfigurationElement sourceElement)
		{
			return false;
		}

		// Token: 0x170000D6 RID: 214
		// (get) Token: 0x060002C4 RID: 708 RVA: 0x00008379 File Offset: 0x00007379
		// (set) Token: 0x060002C5 RID: 709 RVA: 0x00008381 File Offset: 0x00007381
		public ConfigurationElement SourceElement { get; set; }

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060002C6 RID: 710 RVA: 0x0000838A File Offset: 0x0000738A
		// (remove) Token: 0x060002C7 RID: 711 RVA: 0x000083A3 File Offset: 0x000073A3
		public event EventHandler<EventArgs> Changed;

		// Token: 0x040000C8 RID: 200
		private string applicationName;

		// Token: 0x040000C9 RID: 201
		private string sectionName;
	}
}
