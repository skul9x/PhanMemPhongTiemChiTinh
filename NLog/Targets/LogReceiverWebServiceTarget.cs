using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.ServiceModel;
using System.ServiceModel.Channels;
using NLog.Common;
using NLog.Config;
using NLog.Layouts;
using NLog.LogReceiverService;

namespace NLog.Targets
{
	/// <summary>
	/// Sends log messages to a NLog Receiver Service (using WCF or Web Services).
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/LogReceiverService_target">Documentation on NLog Wiki</seealso>
	// Token: 0x02000110 RID: 272
	[Target("LogReceiverService")]
	public class LogReceiverWebServiceTarget : Target
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.LogReceiverWebServiceTarget" /> class.
		/// </summary>
		// Token: 0x060008C7 RID: 2247 RVA: 0x0001824B File Offset: 0x0001644B
		public LogReceiverWebServiceTarget()
		{
			this.Parameters = new List<MethodCallParameter>();
		}

		/// <summary>
		/// Gets or sets the endpoint address.
		/// </summary>
		/// <value>The endpoint address.</value>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x060008C8 RID: 2248 RVA: 0x00018274 File Offset: 0x00016474
		// (set) Token: 0x060008C9 RID: 2249 RVA: 0x0001827C File Offset: 0x0001647C
		[RequiredParameter]
		public string EndpointAddress { get; set; }

		/// <summary>
		/// Gets or sets the name of the endpoint configuration in WCF configuration file.
		/// </summary>
		/// <value>The name of the endpoint configuration.</value>
		/// <docgen category="Connection Options" order="10" />
		// Token: 0x170001BF RID: 447
		// (get) Token: 0x060008CA RID: 2250 RVA: 0x00018285 File Offset: 0x00016485
		// (set) Token: 0x060008CB RID: 2251 RVA: 0x0001828D File Offset: 0x0001648D
		public string EndpointConfigurationName { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to use binary message encoding.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060008CC RID: 2252 RVA: 0x00018296 File Offset: 0x00016496
		// (set) Token: 0x060008CD RID: 2253 RVA: 0x0001829E File Offset: 0x0001649E
		public bool UseBinaryEncoding { get; set; }

		/// <summary>
		/// Gets or sets the client ID.
		/// </summary>
		/// <value>The client ID.</value>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060008CE RID: 2254 RVA: 0x000182A7 File Offset: 0x000164A7
		// (set) Token: 0x060008CF RID: 2255 RVA: 0x000182AF File Offset: 0x000164AF
		public Layout ClientId { get; set; }

		/// <summary>
		/// Gets the list of parameters.
		/// </summary>
		/// <value>The parameters.</value>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060008D0 RID: 2256 RVA: 0x000182B8 File Offset: 0x000164B8
		// (set) Token: 0x060008D1 RID: 2257 RVA: 0x000182C0 File Offset: 0x000164C0
		[ArrayParameter(typeof(MethodCallParameter), "parameter")]
		public IList<MethodCallParameter> Parameters { get; private set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include per-event properties in the payload sent to the server.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060008D2 RID: 2258 RVA: 0x000182C9 File Offset: 0x000164C9
		// (set) Token: 0x060008D3 RID: 2259 RVA: 0x000182D1 File Offset: 0x000164D1
		public bool IncludeEventProperties { get; set; }

		/// <summary>
		/// Called when log events are being sent (test hook).
		/// </summary>
		/// <param name="events">The events.</param>
		/// <param name="asyncContinuations">The async continuations.</param>
		/// <returns>True if events should be sent, false to stop processing them.</returns>
		// Token: 0x060008D4 RID: 2260 RVA: 0x000182DA File Offset: 0x000164DA
		protected internal virtual bool OnSend(NLogEvents events, IEnumerable<AsyncLogEventInfo> asyncContinuations)
		{
			return true;
		}

		/// <summary>
		/// Writes logging event to the log target. Must be overridden in inheriting
		/// classes.
		/// </summary>
		/// <param name="logEvent">Logging event to be written out.</param>
		// Token: 0x060008D5 RID: 2261 RVA: 0x000182E0 File Offset: 0x000164E0
		protected override void Write(AsyncLogEventInfo logEvent)
		{
			this.Write(new AsyncLogEventInfo[]
			{
				logEvent
			});
		}

		/// <summary>
		/// Writes an array of logging events to the log target. By default it iterates on all
		/// events and passes them to "Append" method. Inheriting classes can use this method to
		/// optimize batch writes.
		/// </summary>
		/// <param name="logEvents">Logging events to be written out.</param>
		// Token: 0x060008D6 RID: 2262 RVA: 0x00018308 File Offset: 0x00016508
		protected override void Write(AsyncLogEventInfo[] logEvents)
		{
			if (this.inCall)
			{
				foreach (AsyncLogEventInfo eventInfo in logEvents)
				{
					this.buffer.Append(eventInfo);
				}
				return;
			}
			NLogEvents events = this.TranslateLogEvents(logEvents);
			this.Send(events, logEvents);
		}

		// Token: 0x060008D7 RID: 2263 RVA: 0x00018358 File Offset: 0x00016558
		private static int GetStringOrdinal(NLogEvents context, Dictionary<string, int> stringTable, string value)
		{
			int count;
			if (!stringTable.TryGetValue(value, out count))
			{
				count = context.Strings.Count;
				stringTable.Add(value, count);
				context.Strings.Add(value);
			}
			return count;
		}

		// Token: 0x060008D8 RID: 2264 RVA: 0x00018394 File Offset: 0x00016594
		private NLogEvents TranslateLogEvents(AsyncLogEventInfo[] logEvents)
		{
			string clientName = string.Empty;
			if (this.ClientId != null)
			{
				clientName = this.ClientId.Render(logEvents[0].LogEvent);
			}
			NLogEvents nlogEvents = new NLogEvents
			{
				ClientName = clientName,
				LayoutNames = new StringCollection(),
				Strings = new StringCollection(),
				BaseTimeUtc = logEvents[0].LogEvent.TimeStamp.ToUniversalTime().Ticks
			};
			Dictionary<string, int> stringTable = new Dictionary<string, int>();
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				nlogEvents.LayoutNames.Add(this.Parameters[i].Name);
			}
			if (this.IncludeEventProperties)
			{
				for (int j = 0; j < logEvents.Length; j++)
				{
					LogEventInfo logEvent = logEvents[j].LogEvent;
					foreach (KeyValuePair<object, object> keyValuePair in logEvent.Properties)
					{
						string text = keyValuePair.Key as string;
						if (text != null && !nlogEvents.LayoutNames.Contains(text))
						{
							nlogEvents.LayoutNames.Add(text);
						}
					}
				}
			}
			nlogEvents.Events = new NLogEvent[logEvents.Length];
			for (int k = 0; k < logEvents.Length; k++)
			{
				nlogEvents.Events[k] = this.TranslateEvent(logEvents[k].LogEvent, nlogEvents, stringTable);
			}
			return nlogEvents;
		}

		// Token: 0x060008D9 RID: 2265 RVA: 0x00018598 File Offset: 0x00016798
		private void Send(NLogEvents events, IEnumerable<AsyncLogEventInfo> asyncContinuations)
		{
			if (!this.OnSend(events, asyncContinuations))
			{
				return;
			}
			WcfLogReceiverClient wcfLogReceiverClient;
			if (string.IsNullOrEmpty(this.EndpointConfigurationName))
			{
				Binding binding;
				if (this.UseBinaryEncoding)
				{
					binding = new CustomBinding(new BindingElement[]
					{
						new BinaryMessageEncodingBindingElement(),
						new HttpTransportBindingElement()
					});
				}
				else
				{
					binding = new BasicHttpBinding();
				}
				wcfLogReceiverClient = new WcfLogReceiverClient(binding, new EndpointAddress(this.EndpointAddress));
			}
			else
			{
				wcfLogReceiverClient = new WcfLogReceiverClient(this.EndpointConfigurationName, new EndpointAddress(this.EndpointAddress));
			}
			wcfLogReceiverClient.ProcessLogMessagesCompleted += delegate(object sender, AsyncCompletedEventArgs e)
			{
				foreach (AsyncLogEventInfo asyncLogEventInfo in asyncContinuations)
				{
					asyncLogEventInfo.Continuation(e.Error);
				}
				this.SendBufferedEvents();
			};
			this.inCall = true;
			wcfLogReceiverClient.ProcessLogMessagesAsync(events);
		}

		// Token: 0x060008DA RID: 2266 RVA: 0x00018650 File Offset: 0x00016850
		private void SendBufferedEvents()
		{
			lock (base.SyncRoot)
			{
				AsyncLogEventInfo[] eventsAndClear = this.buffer.GetEventsAndClear();
				if (eventsAndClear.Length > 0)
				{
					NLogEvents events = this.TranslateLogEvents(eventsAndClear);
					this.Send(events, eventsAndClear);
				}
				else
				{
					this.inCall = false;
				}
			}
		}

		// Token: 0x060008DB RID: 2267 RVA: 0x000186B0 File Offset: 0x000168B0
		private NLogEvent TranslateEvent(LogEventInfo eventInfo, NLogEvents context, Dictionary<string, int> stringTable)
		{
			NLogEvent nlogEvent = new NLogEvent();
			nlogEvent.Id = eventInfo.SequenceID;
			nlogEvent.MessageOrdinal = LogReceiverWebServiceTarget.GetStringOrdinal(context, stringTable, eventInfo.FormattedMessage);
			nlogEvent.LevelOrdinal = eventInfo.Level.Ordinal;
			nlogEvent.LoggerOrdinal = LogReceiverWebServiceTarget.GetStringOrdinal(context, stringTable, eventInfo.LoggerName);
			nlogEvent.TimeDelta = eventInfo.TimeStamp.ToUniversalTime().Ticks - context.BaseTimeUtc;
			for (int i = 0; i < this.Parameters.Count; i++)
			{
				MethodCallParameter methodCallParameter = this.Parameters[i];
				string value = methodCallParameter.Layout.Render(eventInfo);
				int stringOrdinal = LogReceiverWebServiceTarget.GetStringOrdinal(context, stringTable, value);
				nlogEvent.ValueIndexes.Add(stringOrdinal);
			}
			for (int j = this.Parameters.Count; j < context.LayoutNames.Count; j++)
			{
				object value2;
				string value3;
				if (eventInfo.Properties.TryGetValue(context.LayoutNames[j], out value2))
				{
					value3 = Convert.ToString(value2, CultureInfo.InvariantCulture);
				}
				else
				{
					value3 = string.Empty;
				}
				int stringOrdinal2 = LogReceiverWebServiceTarget.GetStringOrdinal(context, stringTable, value3);
				nlogEvent.ValueIndexes.Add(stringOrdinal2);
			}
			return nlogEvent;
		}

		// Token: 0x040002B5 RID: 693
		private LogEventInfoBuffer buffer = new LogEventInfoBuffer(10000, false, 10000);

		// Token: 0x040002B6 RID: 694
		private bool inCall;
	}
}
