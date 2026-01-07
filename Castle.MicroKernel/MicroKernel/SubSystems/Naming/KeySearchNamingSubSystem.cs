using System;
using System.Collections;
using System.Runtime.CompilerServices;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x02000084 RID: 132
	[Serializable]
	public class KeySearchNamingSubSystem : DefaultNamingSubSystem
	{
		// Token: 0x060002AE RID: 686 RVA: 0x0000A1AF File Offset: 0x000091AF
		public KeySearchNamingSubSystem() : this((string A_0) => true)
		{
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000A1D4 File Offset: 0x000091D4
		public KeySearchNamingSubSystem(Predicate<string> keyPredicate)
		{
			if (keyPredicate == null)
			{
				throw new ArgumentNullException("keyPredicate");
			}
			this.service2Keys = Hashtable.Synchronized(new Hashtable());
			this.keyPredicate = keyPredicate;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000A204 File Offset: 0x00009204
		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void Register(string key, IHandler handler)
		{
			base.Register(key, handler);
			Type service = handler.ComponentModel.Service;
			if (!this.service2Keys.Contains(service))
			{
				if (!this.service2Keys.Contains(service))
				{
					IList list = ArrayList.Synchronized(new ArrayList());
					list.Add(key);
					this.service2Keys[service] = list;
					return;
				}
			}
			else
			{
				IList list = (IList)this.service2Keys[service];
				if (!list.Contains(key) && !list.Contains(key))
				{
					list.Add(key);
				}
			}
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000A290 File Offset: 0x00009290
		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void UnRegister(string key)
		{
			IHandler handler = this.key2Handler[key] as IHandler;
			base.UnRegister(key);
			if (handler != null)
			{
				IList list = this.service2Keys[handler.ComponentModel.Service] as IList;
				if (list != null)
				{
					list.Remove(key);
				}
			}
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000A2DF File Offset: 0x000092DF
		[MethodImpl(MethodImplOptions.Synchronized)]
		public override void UnRegister(Type service)
		{
			base.UnRegister(service);
			this.service2Keys.Remove(service);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000A2F4 File Offset: 0x000092F4
		[MethodImpl(MethodImplOptions.Synchronized)]
		public override IHandler GetHandler(Type service)
		{
			IList list = this.service2Keys[service] as IList;
			if (list == null)
			{
				return null;
			}
			if (list.Count == 1)
			{
				return base.GetHandler(service);
			}
			for (int i = 0; i < list.Count; i++)
			{
				string text = (string)list[i];
				if (this.keyPredicate(text))
				{
					return this.GetHandler(text);
				}
			}
			return base.GetHandler(service);
		}

		// Token: 0x04000096 RID: 150
		protected readonly IDictionary service2Keys;

		// Token: 0x04000097 RID: 151
		protected readonly Predicate<string> keyPredicate;

		// Token: 0x04000098 RID: 152
		[CompilerGenerated]
		private static Predicate<string> <>9__CachedAnonymousMethodDelegate1;
	}
}
