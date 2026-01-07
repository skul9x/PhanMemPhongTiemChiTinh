using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Leadtools
{
	// Token: 0x02000292 RID: 658
	[DefaultMember("Item")]
	public class LeadCollection<T> : Collection<T>
	{
		// Token: 0x1400000D RID: 13
		// (add) Token: 0x06000933 RID: 2355 RVA: 0x00012FAC File Offset: 0x000123AC
		// (remove) Token: 0x06000934 RID: 2356 RVA: 0x00012FD0 File Offset: 0x000123D0
		private event EventHandler<NotifyLeadCollectionChangedEventArgs> _collectionChanged
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<NotifyLeadCollectionChangedEventArgs>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<NotifyLeadCollectionChangedEventArgs>)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x1400000C RID: 12
		// (add) Token: 0x06000936 RID: 2358 RVA: 0x00013014 File Offset: 0x00012414
		// (remove) Token: 0x06000937 RID: 2359 RVA: 0x00013038 File Offset: 0x00012438
		public event EventHandler<NotifyLeadCollectionChangedEventArgs> CollectionChanged
		{
			add
			{
				this._collectionChanged += value;
				this.a++;
			}
			remove
			{
				this._collectionChanged -= value;
				this.a--;
			}
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00012D58 File Offset: 0x00012158
		public T[] ToArray()
		{
			T[] array = new T[this.Count];
			this.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600093A RID: 2362 RVA: 0x00012D7C File Offset: 0x0001217C
		public LeadCollection(IEnumerable<T> A_1) : base(new List<T>(A_1))
		{
			this.a = 0;
		}

		// Token: 0x0600093B RID: 2363 RVA: 0x00012D9C File Offset: 0x0001219C
		public LeadCollection(List<T> A_1) : base(A_1)
		{
			this.a = 0;
		}

		// Token: 0x0600093C RID: 2364 RVA: 0x00012DB8 File Offset: 0x000121B8
		public LeadCollection()
		{
			this.a = 0;
		}

		// Token: 0x0600093D RID: 2365 RVA: 0x00012DD4 File Offset: 0x000121D4
		protected override void InsertItem(int A_1, T A_2)
		{
			NotifyLeadCollectionChangedEventArgs notifyLeadCollectionChangedEventArgs = NotifyLeadCollectionChangedEventArgs.Create(NotifyLeadCollectionChangedAction.Add);
			notifyLeadCollectionChangedEventArgs.NewItems.Add(A_2);
			base.InsertItem(A_1, A_2);
			if (notifyLeadCollectionChangedEventArgs != null)
			{
				this.OnCollectionChanged(notifyLeadCollectionChangedEventArgs);
			}
		}

		// Token: 0x0600093E RID: 2366 RVA: 0x00012E0C File Offset: 0x0001220C
		public void Move(int A_1, int A_2)
		{
			this.MoveItem(A_1, A_2);
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x00012E24 File Offset: 0x00012224
		protected virtual void MoveItem(int A_1, int A_2)
		{
			T t = base.Items[A_1];
			base.RemoveItem(A_1);
			base.InsertItem(A_2, t);
			NotifyLeadCollectionChangedEventArgs notifyLeadCollectionChangedEventArgs = NotifyLeadCollectionChangedEventArgs.CreateMove(A_1, A_2);
			notifyLeadCollectionChangedEventArgs.NewItems.Add(t);
			notifyLeadCollectionChangedEventArgs.OldItems.Add(t);
			this.OnCollectionChanged(notifyLeadCollectionChangedEventArgs);
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x00012E80 File Offset: 0x00012280
		protected virtual void OnCollectionChanged(NotifyLeadCollectionChangedEventArgs A_1)
		{
			this.raise_CollectionChanged(this, A_1);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x00012E98 File Offset: 0x00012298
		protected override void RemoveItem(int A_1)
		{
			T t = base.Items[A_1];
			NotifyLeadCollectionChangedEventArgs notifyLeadCollectionChangedEventArgs = NotifyLeadCollectionChangedEventArgs.CreateRemove(A_1);
			notifyLeadCollectionChangedEventArgs.NewItems.Add(t);
			base.RemoveItem(A_1);
			if (notifyLeadCollectionChangedEventArgs != null)
			{
				this.OnCollectionChanged(notifyLeadCollectionChangedEventArgs);
			}
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x00012EDC File Offset: 0x000122DC
		protected override void SetItem(int A_1, T A_2)
		{
			T t = base.Items[A_1];
			base.SetItem(A_1, A_2);
			NotifyLeadCollectionChangedEventArgs notifyLeadCollectionChangedEventArgs = NotifyLeadCollectionChangedEventArgs.CreateReplace(A_1);
			notifyLeadCollectionChangedEventArgs.OldItems.Add(t);
			notifyLeadCollectionChangedEventArgs.NewItems.Add(A_2);
			this.OnCollectionChanged(notifyLeadCollectionChangedEventArgs);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x00012F30 File Offset: 0x00012330
		protected override void ClearItems()
		{
			NotifyLeadCollectionChangedEventArgs notifyLeadCollectionChangedEventArgs = NotifyLeadCollectionChangedEventArgs.Create(NotifyLeadCollectionChangedAction.Reset);
			foreach (T t in base.Items)
			{
				notifyLeadCollectionChangedEventArgs.NewItems.Add(t);
			}
			base.ClearItems();
			if (notifyLeadCollectionChangedEventArgs != null)
			{
				this.OnCollectionChanged(notifyLeadCollectionChangedEventArgs);
			}
		}

		// Token: 0x04000A7B RID: 2683
		private int a;

		// Token: 0x04000A7C RID: 2684
		private EventHandler<NotifyLeadCollectionChangedEventArgs> a;
	}
}
