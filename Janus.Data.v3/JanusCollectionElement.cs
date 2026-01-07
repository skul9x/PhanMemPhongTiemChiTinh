using System;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x02000004 RID: 4
	public abstract class JanusCollectionElement
	{
		// Token: 0x06000020 RID: 32 RVA: 0x00002541 File Offset: 0x00001541
		protected JanusCollectionElement()
		{
			this.a = -1;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002550 File Offset: 0x00001550
		internal JanusCollectionBase a()
		{
			return this.a;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00002558 File Offset: 0x00001558
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected JanusCollectionBase BaseParentCollection
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000023 RID: 35 RVA: 0x00002560 File Offset: 0x00001560
		protected ICollectionOwner CollectionOwner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002568 File Offset: 0x00001568
		internal void a(JanusCollectionBase A_1)
		{
			this.a = A_1;
			if (A_1 == null)
			{
				this.a = null;
				return;
			}
			this.a = A_1.a();
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002588 File Offset: 0x00001588
		protected void BaseSetParentCollection(JanusCollectionBase parent)
		{
			this.a = parent;
			if (parent == null)
			{
				this.a = null;
				return;
			}
			this.a = parent.a();
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000025A8 File Offset: 0x000015A8
		protected virtual bool OnSettingsChanging()
		{
			if (this.CollectionOwner != null)
			{
				CollectionChangingAction collectionChangingAction = this.CollectionOwner.OnCollectionChanging(this.a, CollectionChangeType.ItemChange, this);
				if (collectionChangingAction == CollectionChangingAction.CancelNoError)
				{
					return false;
				}
				if (collectionChangingAction == CollectionChangingAction.Cancel)
				{
					throw new Exception(this.GetErrorMessage(1));
				}
			}
			return true;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x000025E9 File Offset: 0x000015E9
		protected virtual void OnSettingsChanged()
		{
			if (this.CollectionOwner != null)
			{
				this.CollectionOwner.OnCollectionChanged(this.a, CollectionChangeType.ItemChange, this);
			}
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002608 File Offset: 0x00001608
		protected virtual string GetErrorMessage(int errorCode)
		{
			if (errorCode == 1)
			{
				return global::a.a("ᒸᓙᓎᓛᓊᓝᓒᓘᓗᒉᓌᓊᓗᓌᓎᓕᓕᓎᓍᒗ");
			}
			return global::a.a("ᒮᓛᓛᓘᓛᓜᒉᓘᓌᓞᓛᓛᓎᓍᒗ");
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002630 File Offset: 0x00001630
		internal void a(int A_1)
		{
			this.a = A_1;
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002639 File Offset: 0x00001639
		[Browsable(false)]
		public virtual int Index
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x04000008 RID: 8
		protected const int ErrorCodeCancelChanging = 1;

		// Token: 0x04000009 RID: 9
		protected const int ErrorCodeCustom = 10;

		// Token: 0x0400000A RID: 10
		private JanusCollectionBase a;

		// Token: 0x0400000B RID: 11
		private ICollectionOwner a;

		// Token: 0x0400000C RID: 12
		private int a;
	}
}
