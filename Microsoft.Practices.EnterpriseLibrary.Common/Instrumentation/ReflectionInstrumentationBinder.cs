using System;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Instrumentation
{
	// Token: 0x0200000C RID: 12
	public class ReflectionInstrumentationBinder
	{
		// Token: 0x06000026 RID: 38 RVA: 0x0000244C File Offset: 0x0000144C
		public void Bind(object eventSource, object eventListener)
		{
			EventBinder eventBinder = new EventBinder(eventSource, eventListener);
			Dictionary<string, List<EventInfo>> instrumentationEvents = this.GetInstrumentationEvents(eventSource);
			Dictionary<string, List<MethodInfo>> instrumentationListeners = this.GetInstrumentationListeners(eventListener);
			foreach (string key in instrumentationEvents.Keys)
			{
				if (instrumentationListeners.ContainsKey(key))
				{
					List<EventInfo> list = instrumentationEvents[key];
					List<MethodInfo> list2 = instrumentationListeners[key];
					foreach (EventInfo sourceEvent in list)
					{
						foreach (MethodInfo listenerMethod in list2)
						{
							eventBinder.Bind(sourceEvent, listenerMethod);
						}
					}
				}
			}
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002550 File Offset: 0x00001550
		private EventInfo[] GetEventInfo(Type t)
		{
			return t.GetEvents();
		}

		// Token: 0x06000028 RID: 40 RVA: 0x00002561 File Offset: 0x00001561
		private Dictionary<string, List<EventInfo>> GetInstrumentationEvents(object eventSource)
		{
			return this.GetAttributedMembers<EventInfo, InstrumentationProviderAttribute>(eventSource, (Type t) => this.GetEventInfo(t));
		}

		// Token: 0x06000029 RID: 41 RVA: 0x00002576 File Offset: 0x00001576
		private MethodInfo[] GetMethodInfo(Type t)
		{
			return t.GetMethods();
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002587 File Offset: 0x00001587
		private Dictionary<string, List<MethodInfo>> GetInstrumentationListeners(object eventListener)
		{
			return this.GetAttributedMembers<MethodInfo, InstrumentationConsumerAttribute>(eventListener, (Type t) => this.GetMethodInfo(t));
		}

		// Token: 0x0600002B RID: 43 RVA: 0x0000259C File Offset: 0x0000159C
		private Dictionary<string, List<TMemberInfoType>> GetAttributedMembers<TMemberInfoType, TAttributeType>(object target, ReflectionInstrumentationBinder.MemberFinder<TMemberInfoType> memberFinder) where TMemberInfoType : MemberInfo where TAttributeType : InstrumentationBaseAttribute
		{
			Dictionary<string, List<TMemberInfoType>> dictionary = new Dictionary<string, List<TMemberInfoType>>();
			Type type = target.GetType();
			MemberInfo[] array = (MemberInfo[])memberFinder(type);
			foreach (MemberInfo memberInfo in array)
			{
				object[] customAttributes = memberInfo.GetCustomAttributes(typeof(TAttributeType), false);
				foreach (InstrumentationBaseAttribute instrumentationBaseAttribute in customAttributes)
				{
					if (!dictionary.ContainsKey(instrumentationBaseAttribute.SubjectName))
					{
						dictionary.Add(instrumentationBaseAttribute.SubjectName, new List<TMemberInfoType>());
					}
					List<TMemberInfoType> list = dictionary[instrumentationBaseAttribute.SubjectName];
					list.Add((TMemberInfoType)((object)memberInfo));
				}
			}
			return dictionary;
		}

		// Token: 0x0200000D RID: 13
		// (Invoke) Token: 0x06000030 RID: 48
		private delegate T[] MemberFinder<T>(Type t);
	}
}
