using System;
using System.Reflection;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x02000005 RID: 5
	public class EventBinder
	{
		// Token: 0x06000010 RID: 16 RVA: 0x00002311 File Offset: 0x00001311
		public EventBinder(object source, object listener)
		{
			this.source = source;
			this.listener = listener;
		}

		// Token: 0x06000011 RID: 17 RVA: 0x00002328 File Offset: 0x00001328
		public virtual void Bind(EventInfo sourceEvent, MethodInfo listenerMethod)
		{
			Delegate handler = Delegate.CreateDelegate(sourceEvent.EventHandlerType, this.listener, listenerMethod);
			sourceEvent.AddEventHandler(this.source, handler);
		}

		// Token: 0x04000007 RID: 7
		private object source;

		// Token: 0x04000008 RID: 8
		private object listener;
	}
}
