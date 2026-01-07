using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000088 RID: 136
	public class ReflectionInstrumentationAttacher : IInstrumentationAttacher
	{
		// Token: 0x0600034A RID: 842 RVA: 0x000097CF File Offset: 0x000087CF
		public ReflectionInstrumentationAttacher(object source, Type listenerType, object[] listenerConstructorArgs)
		{
			this.source = source;
			this.listenerType = listenerType;
			this.listenerConstructorArgs = listenerConstructorArgs;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x000097EC File Offset: 0x000087EC
		public void BindInstrumentation()
		{
			object listener = this.CreateListener();
			this.BindSourceToListener(this.source, listener);
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0000980D File Offset: 0x0000880D
		private object CreateListener()
		{
			return Activator.CreateInstance(this.listenerType, this.listenerConstructorArgs);
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00009820 File Offset: 0x00008820
		private void BindSourceToListener(object createdObject, object listener)
		{
			ReflectionInstrumentationBinder reflectionInstrumentationBinder = new ReflectionInstrumentationBinder();
			reflectionInstrumentationBinder.Bind(createdObject, listener);
		}

		// Token: 0x040000F3 RID: 243
		private object source;

		// Token: 0x040000F4 RID: 244
		private Type listenerType;

		// Token: 0x040000F5 RID: 245
		private object[] listenerConstructorArgs;
	}
}
