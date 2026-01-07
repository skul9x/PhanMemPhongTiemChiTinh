using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000083 RID: 131
	public class ExplicitInstrumentationAttacher : IInstrumentationAttacher
	{
		// Token: 0x06000340 RID: 832 RVA: 0x00009690 File Offset: 0x00008690
		public ExplicitInstrumentationAttacher(object source, Type listenerType, object[] listenerConstructorArguments, Type explicitBinderType)
		{
			this.source = source;
			this.listenerType = listenerType;
			this.listenerConstructorArguments = listenerConstructorArguments;
			this.explicitBinderType = explicitBinderType;
		}

		// Token: 0x06000341 RID: 833 RVA: 0x000096B8 File Offset: 0x000086B8
		public void BindInstrumentation()
		{
			IExplicitInstrumentationBinder explicitInstrumentationBinder = (IExplicitInstrumentationBinder)Activator.CreateInstance(this.explicitBinderType);
			object listener = Activator.CreateInstance(this.listenerType, this.listenerConstructorArguments);
			explicitInstrumentationBinder.Bind(this.source, listener);
		}

		// Token: 0x040000ED RID: 237
		private object source;

		// Token: 0x040000EE RID: 238
		private Type listenerType;

		// Token: 0x040000EF RID: 239
		private object[] listenerConstructorArguments;

		// Token: 0x040000F0 RID: 240
		private Type explicitBinderType;
	}
}
