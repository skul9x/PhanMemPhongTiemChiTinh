using System;
using System.Collections;
using Castle.MicroKernel.Util;

namespace Castle.MicroKernel.Releasers
{
	// Token: 0x0200005E RID: 94
	[Serializable]
	public class AllComponentsReleasePolicy : IReleasePolicy, IDisposable
	{
		// Token: 0x060001AF RID: 431 RVA: 0x00007412 File Offset: 0x00006412
		public virtual void Track(object instance, IHandler handler)
		{
			this.instance2Handler[instance] = handler;
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00007421 File Offset: 0x00006421
		public bool HasTrack(object instance)
		{
			return this.instance2Handler.Contains(instance);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x00007430 File Offset: 0x00006430
		public void Release(object instance)
		{
			IHandler handler = (IHandler)this.instance2Handler[instance];
			if (handler != null)
			{
				this.instance2Handler.Remove(instance);
				handler.Release(instance);
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007468 File Offset: 0x00006468
		public void Dispose()
		{
			foreach (object obj in this.instance2Handler)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				object key = dictionaryEntry.Key;
				IHandler handler = (IHandler)dictionaryEntry.Value;
				handler.Release(key);
			}
			this.instance2Handler.Clear();
		}

		// Token: 0x0400006F RID: 111
		private IDictionary instance2Handler = Hashtable.Synchronized(new Hashtable(new ReferenceEqualityComparer()));
	}
}
