using System;
using System.Collections;
using System.Collections.Specialized;
using System.Reflection;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel;
using Castle.MicroKernel.Facilities;

namespace Castle.Facilities.EventWiring
{
	// Token: 0x02000017 RID: 23
	public class EventWiringFacility : AbstractFacility
	{
		// Token: 0x0600005E RID: 94 RVA: 0x00002DE0 File Offset: 0x00001DE0
		protected override void Init()
		{
			base.Kernel.ComponentModelCreated += this.OnComponentModelCreated;
			base.Kernel.ComponentCreated += this.OnComponentCreated;
			base.Kernel.ComponentDestroyed += this.OnComponentDestroyed;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002E32 File Offset: 0x00001E32
		private void OnComponentModelCreated(ComponentModel model)
		{
			this.ExtractAndRegisterEventInformation(model);
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002E3C File Offset: 0x00001E3C
		private void ExtractAndRegisterEventInformation(ComponentModel model)
		{
			if (this.IsNotPublishingEvents(model))
			{
				return;
			}
			IConfiguration configuration = model.Configuration.Children["subscribers"];
			if (configuration.Children.Count < 1)
			{
				throw new EventWiringException("The subscribers node must have at least an one subsciber child. Check node subscribers of the " + model.Name + " component");
			}
			IDictionary dictionary = new HybridDictionary();
			foreach (object obj in configuration.Children)
			{
				IConfiguration subscriber = (IConfiguration)obj;
				string subscriberKey = EventWiringFacility.GetSubscriberKey(subscriber);
				this.AddSubscriberDependecyToModel(subscriberKey, model);
				this.ExtractAndAddEventInfo(dictionary, subscriberKey, subscriber, model);
			}
			model.ExtendedProperties["evts.subscriber.list"] = dictionary;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002F10 File Offset: 0x00001F10
		private void ExtractAndAddEventInfo(IDictionary subscribers2Evts, string subscriberKey, IConfiguration subscriber, ComponentModel model)
		{
			ArrayList arrayList = (ArrayList)subscribers2Evts[subscriberKey];
			if (arrayList == null)
			{
				arrayList = new ArrayList();
				subscribers2Evts[subscriberKey] = arrayList;
			}
			string text = subscriber.Attributes["event"];
			if (text == null || text.Length == 0)
			{
				throw new EventWiringException("You must supply an 'event' attribute which is the event name on the publisher you want to subscribe. Check node 'subscriber' for component " + model.Name + "and id = " + subscriberKey);
			}
			string text2 = subscriber.Attributes["handler"];
			if (text2 == null || text2.Length == 0)
			{
				throw new EventWiringException("You must supply an 'handler' attribute which is the method on the subscriber that will handle the event. Check node 'subscriber' for component " + model.Name + "and id = " + subscriberKey);
			}
			arrayList.Add(new WireInfo(text, text2));
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002FBC File Offset: 0x00001FBC
		private void AddSubscriberDependecyToModel(string subscriberKey, ComponentModel model)
		{
			DependencyModel model2 = new DependencyModel(DependencyType.ServiceOverride, subscriberKey, null, false);
			if (!model.Dependencies.Contains(model2))
			{
				model.Dependencies.Add(model2);
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002FF0 File Offset: 0x00001FF0
		private static string GetSubscriberKey(IConfiguration subscriber)
		{
			string text = subscriber.Attributes["id"];
			if (text == null || text.Length == 0)
			{
				throw new EventWiringException("The subscriber node must have a valid Id assigned");
			}
			return text;
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00003025 File Offset: 0x00002025
		private bool IsNotPublishingEvents(ComponentModel model)
		{
			return model.Configuration == null || model.Configuration.Children["subscribers"] == null;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00003049 File Offset: 0x00002049
		private void OnComponentCreated(ComponentModel model, object instance)
		{
			if (this.IsPublisher(model))
			{
				this.WirePublisher(model, instance);
			}
		}

		// Token: 0x06000066 RID: 102 RVA: 0x0000305C File Offset: 0x0000205C
		private void WirePublisher(ComponentModel model, object publisher)
		{
			this.StartAndWirePublisherSubscribers(model, publisher);
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003066 File Offset: 0x00002066
		private bool IsPublisher(ComponentModel model)
		{
			return model.ExtendedProperties["evts.subscriber.list"] != null;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003080 File Offset: 0x00002080
		private void StartAndWirePublisherSubscribers(ComponentModel model, object publisher)
		{
			IDictionary dictionary = (IDictionary)model.ExtendedProperties["evts.subscriber.list"];
			if (dictionary == null)
			{
				return;
			}
			foreach (object obj in dictionary)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				string text = (string)dictionaryEntry.Key;
				IList list = (IList)dictionaryEntry.Value;
				IHandler handler = base.Kernel.GetHandler(text);
				EventWiringFacility.AssertValidHandler(handler, text);
				object obj2;
				try
				{
					obj2 = handler.Resolve(CreationContext.Empty);
				}
				catch (Exception innerException)
				{
					throw new EventWiringException("Failed to start subscriber " + text, innerException);
				}
				Type implementation = model.Implementation;
				foreach (object obj3 in list)
				{
					WireInfo wireInfo = (WireInfo)obj3;
					string eventName = wireInfo.EventName;
					EventInfo @event = implementation.GetEvent(eventName, BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
					if (@event == null)
					{
						throw new EventWiringException("Could not find event on publisher. Event " + eventName + " Publisher " + implementation.FullName);
					}
					if (obj2.GetType().GetMethod(wireInfo.Handler, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic) == null)
					{
						throw new EventWiringException(string.Concat(new string[]
						{
							"Could not find the method '",
							wireInfo.Handler,
							"' to handle the event ",
							eventName,
							". Subscriber ",
							obj2.GetType().FullName
						}));
					}
					Delegate handler2 = Delegate.CreateDelegate(@event.EventHandlerType, obj2, wireInfo.Handler);
					@event.AddEventHandler(publisher, handler2);
				}
			}
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003290 File Offset: 0x00002290
		private static void AssertValidHandler(IHandler handler, string subscriberKey)
		{
			if (handler == null)
			{
				throw new EventWiringException("Publisher tried to start subscriber " + subscriberKey + " that was not found");
			}
			if (handler.CurrentState == HandlerState.WaitingDependency)
			{
				throw new EventWiringException("Publisher tried to start subscriber " + subscriberKey + " that is waiting for a dependency");
			}
		}

		// Token: 0x0600006A RID: 106 RVA: 0x000032CA File Offset: 0x000022CA
		private void OnComponentDestroyed(ComponentModel model, object instance)
		{
		}

		// Token: 0x04000015 RID: 21
		private const string SubscriberList = "evts.subscriber.list";
	}
}
