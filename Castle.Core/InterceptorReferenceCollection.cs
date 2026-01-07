using System;
using System.Collections;
using Castle.Core.Internal;

namespace Castle.Core
{
	// Token: 0x02000047 RID: 71
	[Serializable]
	public class InterceptorReferenceCollection : ICollection, IEnumerable
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x00003F14 File Offset: 0x00002F14
		public void Add(InterceptorReference interceptor)
		{
			this.list.Add(interceptor);
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x00003F23 File Offset: 0x00002F23
		public void AddFirst(InterceptorReference interceptor)
		{
			this.list.AddFirst(interceptor);
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00003F31 File Offset: 0x00002F31
		public void AddLast(InterceptorReference interceptor)
		{
			this.list.AddLast(interceptor);
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00003F40 File Offset: 0x00002F40
		public void Insert(int index, InterceptorReference interceptor)
		{
			this.list.Insert(index, interceptor);
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00003F4F File Offset: 0x00002F4F
		public bool HasInterceptors
		{
			get
			{
				return this.Count != 0;
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x00003F5D File Offset: 0x00002F5D
		public void CopyTo(Array array, int index)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00003F64 File Offset: 0x00002F64
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001CE RID: 462 RVA: 0x00003F71 File Offset: 0x00002F71
		public object SyncRoot
		{
			get
			{
				return this.list;
			}
		}

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00003F79 File Offset: 0x00002F79
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00003F7C File Offset: 0x00002F7C
		public IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x04000064 RID: 100
		private LinkedList list = new LinkedList();
	}
}
