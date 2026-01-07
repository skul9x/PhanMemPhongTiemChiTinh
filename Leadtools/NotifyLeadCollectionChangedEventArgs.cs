using System;
using System.Collections.Generic;

namespace Leadtools
{
	// Token: 0x02000291 RID: 657
	public class NotifyLeadCollectionChangedEventArgs : EventArgs
	{
		// Token: 0x06000929 RID: 2345 RVA: 0x00012C28 File Offset: 0x00012028
		public NotifyLeadCollectionChangedEventArgs()
		{
			this.a = new List<object>();
			this.b = new List<object>();
		}

		// Token: 0x0600092A RID: 2346 RVA: 0x00012C54 File Offset: 0x00012054
		public static NotifyLeadCollectionChangedEventArgs Create(NotifyLeadCollectionChangedAction action)
		{
			return new NotifyLeadCollectionChangedEventArgs
			{
				a = action
			};
		}

		// Token: 0x0600092B RID: 2347 RVA: 0x00012C70 File Offset: 0x00012070
		public static NotifyLeadCollectionChangedEventArgs CreateMove(int oldStartingIndex, int newStartingIndex)
		{
			return new NotifyLeadCollectionChangedEventArgs
			{
				a = NotifyLeadCollectionChangedAction.Move,
				b = oldStartingIndex,
				a = newStartingIndex
			};
		}

		// Token: 0x0600092C RID: 2348 RVA: 0x00012C9C File Offset: 0x0001209C
		public static NotifyLeadCollectionChangedEventArgs CreateRemove(int index)
		{
			return new NotifyLeadCollectionChangedEventArgs
			{
				a = NotifyLeadCollectionChangedAction.Remove,
				b = index,
				a = -1
			};
		}

		// Token: 0x0600092D RID: 2349 RVA: 0x00012CC8 File Offset: 0x000120C8
		public static NotifyLeadCollectionChangedEventArgs CreateReplace(int index)
		{
			return new NotifyLeadCollectionChangedEventArgs
			{
				a = NotifyLeadCollectionChangedAction.Replace,
				b = index,
				a = index
			};
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600092E RID: 2350 RVA: 0x00012CF4 File Offset: 0x000120F4
		public NotifyLeadCollectionChangedAction Action
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00012D08 File Offset: 0x00012108
		public IList<object> NewItems
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x00012D1C File Offset: 0x0001211C
		public IList<object> OldItems
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00012D30 File Offset: 0x00012130
		public int NewStartingIndex
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000932 RID: 2354 RVA: 0x00012D44 File Offset: 0x00012144
		public int OldStartingIndex
		{
			get
			{
				return this.b;
			}
		}

		// Token: 0x04000A76 RID: 2678
		private NotifyLeadCollectionChangedAction a;

		// Token: 0x04000A77 RID: 2679
		private List<object> a;

		// Token: 0x04000A78 RID: 2680
		private List<object> b;

		// Token: 0x04000A79 RID: 2681
		private int a;

		// Token: 0x04000A7A RID: 2682
		private int b;
	}
}
