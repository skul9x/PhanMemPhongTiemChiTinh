using System;
using System.Collections;

namespace Castle.MicroKernel.SubSystems.Naming
{
	// Token: 0x02000083 RID: 131
	[Serializable]
	public class DefaultNamingSubSystem : AbstractSubSystem, INamingSubSystem, ISubSystem
	{
		// Token: 0x0600029C RID: 668 RVA: 0x00009C90 File Offset: 0x00008C90
		public DefaultNamingSubSystem()
		{
			this.key2Handler = Hashtable.Synchronized(new Hashtable());
			this.service2Handler = Hashtable.Synchronized(new Hashtable());
		}

		// Token: 0x0600029D RID: 669 RVA: 0x00009CC4 File Offset: 0x00008CC4
		public virtual void Register(string key, IHandler handler)
		{
			Type service = handler.ComponentModel.Service;
			lock (this.locker)
			{
				if (this.key2Handler.Contains(key))
				{
					throw new ComponentRegistrationException(string.Format("There is a component already registered for the given key {0}", key));
				}
				if (!this.service2Handler.Contains(service))
				{
					this[service] = handler;
				}
				this[key] = handler;
			}
		}

		// Token: 0x0600029E RID: 670 RVA: 0x00009D40 File Offset: 0x00008D40
		public virtual bool Contains(string key)
		{
			bool result;
			lock (this.locker)
			{
				result = this.key2Handler.Contains(key);
			}
			return result;
		}

		// Token: 0x0600029F RID: 671 RVA: 0x00009D84 File Offset: 0x00008D84
		public virtual bool Contains(Type service)
		{
			bool result;
			lock (this.locker)
			{
				result = this.service2Handler.Contains(service);
			}
			return result;
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x00009DC8 File Offset: 0x00008DC8
		public virtual void UnRegister(string key)
		{
			lock (this.locker)
			{
				this.key2Handler.Remove(key);
			}
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x00009E08 File Offset: 0x00008E08
		public virtual void UnRegister(Type service)
		{
			lock (this.locker)
			{
				this.service2Handler.Remove(service);
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x00009E48 File Offset: 0x00008E48
		public virtual int ComponentCount
		{
			get
			{
				int count;
				lock (this.locker)
				{
					count = this.key2Handler.Count;
				}
				return count;
			}
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x00009E88 File Offset: 0x00008E88
		public virtual IHandler GetHandler(string key)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			IHandler result;
			lock (this.locker)
			{
				result = (this.key2Handler[key] as IHandler);
			}
			return result;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00009EDC File Offset: 0x00008EDC
		public virtual IHandler[] GetHandlers(string query)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00009EE4 File Offset: 0x00008EE4
		public virtual IHandler GetHandler(Type service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			IHandler result;
			lock (this.locker)
			{
				IHandler handler = this.service2Handler[service] as IHandler;
				result = handler;
			}
			return result;
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00009F3C File Offset: 0x00008F3C
		public virtual IHandler GetHandler(string key, Type service)
		{
			if (key == null)
			{
				throw new ArgumentNullException("key");
			}
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			IHandler result;
			lock (this.locker)
			{
				IHandler handler = this.key2Handler[key] as IHandler;
				result = handler;
			}
			return result;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x00009FA0 File Offset: 0x00008FA0
		public virtual IHandler[] GetHandlers(Type service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			ArrayList arrayList = new ArrayList();
			foreach (IHandler handler in this.GetHandlers())
			{
				if (service == handler.ComponentModel.Service)
				{
					arrayList.Add(handler);
				}
			}
			return (IHandler[])arrayList.ToArray(typeof(IHandler));
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000A008 File Offset: 0x00009008
		public virtual IHandler[] GetAssignableHandlers(Type service)
		{
			if (service == null)
			{
				throw new ArgumentNullException("service");
			}
			ArrayList arrayList = new ArrayList();
			foreach (IHandler handler in this.GetHandlers())
			{
				if (service.IsAssignableFrom(handler.ComponentModel.Service))
				{
					arrayList.Add(handler);
				}
			}
			return (IHandler[])arrayList.ToArray(typeof(IHandler));
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000A074 File Offset: 0x00009074
		public virtual IHandler[] GetHandlers()
		{
			IHandler[] result;
			lock (this.locker)
			{
				IHandler[] array = new IHandler[this.key2Handler.Values.Count];
				int num = 0;
				foreach (object obj2 in this.key2Handler.Values)
				{
					IHandler handler = (IHandler)obj2;
					array[num++] = handler;
				}
				result = array;
			}
			return result;
		}

		// Token: 0x1700004E RID: 78
		public virtual IHandler this[Type service]
		{
			set
			{
				lock (this.locker)
				{
					this.service2Handler[service] = value;
				}
			}
		}

		// Token: 0x1700004F RID: 79
		public virtual IHandler this[string key]
		{
			set
			{
				lock (this.locker)
				{
					this.key2Handler[key] = value;
				}
			}
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000A19C File Offset: 0x0000919C
		public IDictionary GetKey2Handler()
		{
			return this.key2Handler;
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000A1A4 File Offset: 0x000091A4
		public IDictionary GetService2Handler()
		{
			return this.service2Handler;
		}

		// Token: 0x04000093 RID: 147
		protected IDictionary key2Handler;

		// Token: 0x04000094 RID: 148
		protected IDictionary service2Handler;

		// Token: 0x04000095 RID: 149
		private object locker = new object();
	}
}
