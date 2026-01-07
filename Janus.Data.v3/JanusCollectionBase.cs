using System;
using System.Collections;

namespace Janus.Data
{
	// Token: 0x02000002 RID: 2
	public abstract class JanusCollectionBase : IList, ICollection, IEnumerable
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00001050
		protected JanusCollectionBase(ICollectionOwner owner)
		{
			this.owner = owner;
			this.a = new ArrayList();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000206C File Offset: 0x0000106C
		private void a()
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				((JanusCollectionElement)this.a[i]).a(i);
			}
		}

		// Token: 0x06000003 RID: 3 RVA: 0x000020A6 File Offset: 0x000010A6
		internal ICollectionOwner a()
		{
			return this.owner;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000020AE File Offset: 0x000010AE
		internal void b()
		{
			this.owner = null;
			this.Clear();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000005 RID: 5 RVA: 0x000020BD File Offset: 0x000010BD
		protected IList List
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020C0 File Offset: 0x000010C0
		public IEnumerator GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020CD File Offset: 0x000010CD
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000008 RID: 8 RVA: 0x000020DA File Offset: 0x000010DA
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000009 RID: 9 RVA: 0x000020E7 File Offset: 0x000010E7
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000020F4 File Offset: 0x000010F4
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002103 File Offset: 0x00001103
		int IList.IndexOf(object value)
		{
			return this.a.IndexOf(value);
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002111 File Offset: 0x00001111
		bool IList.Contains(object value)
		{
			return this.a.Contains(value);
		}

		// Token: 0x0600000D RID: 13 RVA: 0x0000211F File Offset: 0x0000111F
		void IList.Insert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (!this.OnInsert(index, value))
			{
				return;
			}
			this.a.Insert(index, value);
			this.OnInsertComplete(index, value);
		}

		// Token: 0x0600000E RID: 14 RVA: 0x0000214A File Offset: 0x0000114A
		public void Clear()
		{
			if (this.Count == 0)
			{
				return;
			}
			if (!this.OnClear())
			{
				return;
			}
			this.a.Clear();
			this.OnClearComplete();
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002170 File Offset: 0x00001170
		int IList.Add(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			if (!this.OnInsert(-1, value))
			{
				return -1;
			}
			int num = this.a.Add(value);
			this.OnInsertComplete(num, value);
			return num;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000021A8 File Offset: 0x000011A8
		void IList.Remove(object value)
		{
			int num = this.a.IndexOf(value);
			if (num == -1)
			{
				return;
			}
			((IList)this).RemoveAt(num);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000021D0 File Offset: 0x000011D0
		void IList.RemoveAt(int index)
		{
			if (index < 0 || index >= this.a.Count)
			{
				throw new ArgumentOutOfRangeException();
			}
			object value = this.a[index];
			if (!this.OnRemove(index, value))
			{
				return;
			}
			this.a.RemoveAt(index);
			this.OnRemoveComplete(index, value);
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002224 File Offset: 0x00001224
		protected virtual string GetErrorMessage(int errorCode)
		{
			switch (errorCode)
			{
			case 1:
				return global::a.a("ᒪᓌᓝᓒᓘᓗᒉᓠᓊᓜᒉᓌᓊᓗᓌᓎᓕᓎᓍᒉᓋᓢᒉᓝᓑᓎᒉᓞᓜᓎᓛᒗ");
			case 2:
				return global::a.a("ᒸᓗᓕᓢᒉᓝᓢᓙᓎᓜᒉᓍᓎᓛᓒᓟᓎᓍᒉᓏᓛᓘᓖᒉᒳᓊᓗᓞᓜᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗᒮᓕᓎᓖᓎᓗᓝᒉᓌᓊᓗᒉᓋᓎᒉᓌᓘᓗᓝᓊᓒᓗᓎᓍᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			case 3:
				return global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓊᓍᓍᒉᓗᓞᓕᓕᒉᓟᓊᓕᓞᓎᓜᒉᓝᓘᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ");
			default:
				return global::a.a("");
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x00002274 File Offset: 0x00001274
		protected void BaseReplaceElements(IList objects)
		{
			for (int i = this.Count - 1; i >= 0; i--)
			{
				if (!objects.Contains(this.List[i]))
				{
					this.List.RemoveAt(i);
				}
			}
			this.a = new ArrayList();
			for (int j = 0; j < objects.Count; j++)
			{
				JanusCollectionElement janusCollectionElement = objects[j] as JanusCollectionElement;
				if (janusCollectionElement.a() == this)
				{
					this.a.Add(janusCollectionElement);
				}
			}
			for (int k = 0; k < objects.Count; k++)
			{
				JanusCollectionElement janusCollectionElement2 = objects[k] as JanusCollectionElement;
				if (janusCollectionElement2.a() == null)
				{
					this.List.Insert(k, janusCollectionElement2);
				}
			}
			this.a();
		}

		// Token: 0x06000014 RID: 20 RVA: 0x00002330 File Offset: 0x00001330
		protected virtual bool OnClear()
		{
			if (this.owner != null)
			{
				switch (this.owner.OnCollectionChanging(this, CollectionChangeType.Clear, null))
				{
				case CollectionChangingAction.Cancel:
					throw new Exception(this.GetErrorMessage(1));
				case CollectionChangingAction.CancelNoError:
					return false;
				}
			}
			foreach (object obj in this)
			{
				JanusCollectionElement janusCollectionElement = (JanusCollectionElement)obj;
				janusCollectionElement.a(-1);
				janusCollectionElement.a(null);
			}
			return true;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x000023CC File Offset: 0x000013CC
		protected virtual void OnClearComplete()
		{
			if (this.owner != null)
			{
				this.owner.OnCollectionChanged(this, CollectionChangeType.Clear, null);
			}
		}

		// Token: 0x06000016 RID: 22 RVA: 0x000023E4 File Offset: 0x000013E4
		protected virtual bool OnInsert(int index, object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException(this.GetErrorMessage(3));
			}
			JanusCollectionElement janusCollectionElement = value as JanusCollectionElement;
			if (janusCollectionElement == null)
			{
				throw new ArgumentException(this.GetErrorMessage(2));
			}
			if (janusCollectionElement.a() != null)
			{
				throw new InvalidOperationException(this.GetErrorMessage(4));
			}
			if (this.owner != null)
			{
				switch (this.owner.OnCollectionChanging(this, CollectionChangeType.Insert, value))
				{
				case CollectionChangingAction.Cancel:
					throw new Exception(this.GetErrorMessage(1));
				case CollectionChangingAction.CancelNoError:
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002468 File Offset: 0x00001468
		protected virtual void OnInsertComplete(int index, object value)
		{
			JanusCollectionElement janusCollectionElement = value as JanusCollectionElement;
			janusCollectionElement.a(this);
			this.a();
			if (this.owner != null)
			{
				this.owner.OnCollectionChanged(this, CollectionChangeType.Insert, value);
			}
		}

		// Token: 0x06000018 RID: 24 RVA: 0x000024A0 File Offset: 0x000014A0
		protected virtual bool OnRemove(int index, object value)
		{
			if (this.owner != null)
			{
				switch (this.owner.OnCollectionChanging(this, CollectionChangeType.Remove, value))
				{
				case CollectionChangingAction.Cancel:
					throw new Exception(this.GetErrorMessage(1));
				case CollectionChangingAction.CancelNoError:
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x000024E8 File Offset: 0x000014E8
		protected virtual void OnRemoveComplete(int index, object value)
		{
			JanusCollectionElement janusCollectionElement = value as JanusCollectionElement;
			janusCollectionElement.a(-1);
			janusCollectionElement.a(null);
			this.a();
			if (this.owner != null)
			{
				this.owner.OnCollectionChanged(this, CollectionChangeType.Remove, value);
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001A RID: 26 RVA: 0x00002526 File Offset: 0x00001526
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002529 File Offset: 0x00001529
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000007 RID: 7
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x04000001 RID: 1
		protected const int ErrorCodeActionCanceled = 1;

		// Token: 0x04000002 RID: 2
		protected const int ErrorCodeNotCollectionElement = 2;

		// Token: 0x04000003 RID: 3
		protected const int ErrorCodeAddingNullElement = 3;

		// Token: 0x04000004 RID: 4
		protected const int ErrorCodeItemBelongsToOtherCollection = 4;

		// Token: 0x04000005 RID: 5
		protected const int ErrorCodeCustom = 10;

		// Token: 0x04000006 RID: 6
		private ArrayList a;

		// Token: 0x04000007 RID: 7
		protected ICollectionOwner owner;
	}
}
