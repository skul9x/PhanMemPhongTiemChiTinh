using System;
using System.Collections;
using System.Runtime.Serialization;
using System.Threading;

namespace Castle.MicroKernel.Lifestyle
{
	// Token: 0x02000043 RID: 67
	[Serializable]
	public class PerThreadLifestyleManager : AbstractLifestyleManager, IDeserializationCallback
	{
		// Token: 0x06000136 RID: 310 RVA: 0x00005CCC File Offset: 0x00004CCC
		public override void Dispose()
		{
			foreach (object instance in this.instances)
			{
				base.Release(instance);
			}
			this.instances.Clear();
			Thread.FreeNamedDataSlot("CastlePerThread");
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00005D38 File Offset: 0x00004D38
		public override object Resolve(CreationContext context)
		{
			object result;
			lock (PerThreadLifestyleManager.slot)
			{
				Hashtable hashtable = (Hashtable)Thread.GetData(PerThreadLifestyleManager.slot);
				if (hashtable == null)
				{
					hashtable = new Hashtable();
					Thread.SetData(PerThreadLifestyleManager.slot, hashtable);
				}
				object obj2 = hashtable[base.ComponentActivator];
				if (obj2 == null)
				{
					obj2 = base.Resolve(context);
					hashtable.Add(base.ComponentActivator, obj2);
					this.instances.Add(obj2);
				}
				result = obj2;
			}
			return result;
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00005DC4 File Offset: 0x00004DC4
		public override void Release(object instance)
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00005DC6 File Offset: 0x00004DC6
		public void OnDeserialization(object sender)
		{
			PerThreadLifestyleManager.slot = Thread.AllocateNamedDataSlot("CastlePerThread");
			this.instances = new ArrayList();
		}

		// Token: 0x04000056 RID: 86
		[NonSerialized]
		private static LocalDataStoreSlot slot = Thread.AllocateNamedDataSlot("CastlePerThread");

		// Token: 0x04000057 RID: 87
		[NonSerialized]
		private IList instances = new ArrayList();
	}
}
