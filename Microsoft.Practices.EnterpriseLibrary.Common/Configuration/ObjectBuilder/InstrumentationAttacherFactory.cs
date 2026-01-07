using System;
using Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.ObjectBuilder
{
	// Token: 0x02000089 RID: 137
	public class InstrumentationAttacherFactory
	{
		// Token: 0x0600034E RID: 846 RVA: 0x0000983C File Offset: 0x0000883C
		public IInstrumentationAttacher CreateBinder(object createdObject, object[] constructorArgs, ConfigurationReflectionCache reflectionCache)
		{
			InstrumentationListenerAttribute instrumentationListenerAttribute = InstrumentationAttacherFactory.GetInstrumentationListenerAttribute(createdObject, reflectionCache);
			if (instrumentationListenerAttribute == null)
			{
				return new NoBindingInstrumentationAttacher();
			}
			Type listenerType = instrumentationListenerAttribute.ListenerType;
			Type listenerBinderType = instrumentationListenerAttribute.ListenerBinderType;
			if (listenerBinderType == null)
			{
				return new ReflectionInstrumentationAttacher(createdObject, listenerType, constructorArgs);
			}
			return new ExplicitInstrumentationAttacher(createdObject, listenerType, constructorArgs, listenerBinderType);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00009880 File Offset: 0x00008880
		private static InstrumentationListenerAttribute GetInstrumentationListenerAttribute(object createdObject, ConfigurationReflectionCache reflectionCache)
		{
			Type type = createdObject.GetType();
			return reflectionCache.GetCustomAttribute<InstrumentationListenerAttribute>(type, true);
		}
	}
}
