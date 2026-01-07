using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x0200003A RID: 58
	public class LifetimeContainer : ILifetimeContainer, IEnumerable<object>, IEnumerable, IDisposable
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000EC RID: 236 RVA: 0x000042A2 File Offset: 0x000032A2
		public int Count
		{
			get
			{
				return this.items.Count;
			}
		}

		// Token: 0x060000ED RID: 237 RVA: 0x000042AF File Offset: 0x000032AF
		public void Add(object item)
		{
			this.items.Add(item);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x000042BD File Offset: 0x000032BD
		public bool Contains(object item)
		{
			return this.items.Contains(item);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000042CB File Offset: 0x000032CB
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x000042D4 File Offset: 0x000032D4
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				List<object> list = new List<object>(this.items);
				list.Reverse();
				foreach (object obj in list)
				{
					IDisposable disposable = obj as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
				this.items.Clear();
			}
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x0000434C File Offset: 0x0000334C
		public IEnumerator<object> GetEnumerator()
		{
			return this.items.GetEnumerator();
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000435E File Offset: 0x0000335E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00004366 File Offset: 0x00003366
		public void Remove(object item)
		{
			if (!this.items.Contains(item))
			{
				return;
			}
			this.items.Remove(item);
		}

		// Token: 0x04000034 RID: 52
		private readonly List<object> items = new List<object>();
	}
}
