using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using System.Text;
using System.Xml.Serialization;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Wire format for NLog Event.
	/// </summary>
	// Token: 0x020000EB RID: 235
	[DebuggerDisplay("Event ID = {Id} Level={LevelName} Values={Values.Count}")]
	[DataContract(Name = "e", Namespace = "http://nlog-project.org/ws/")]
	[XmlType(Namespace = "http://nlog-project.org/ws/")]
	public class NLogEvent
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LogReceiverService.NLogEvent" /> class.
		/// </summary>
		// Token: 0x06000706 RID: 1798 RVA: 0x00013B2E File Offset: 0x00011D2E
		public NLogEvent()
		{
			this.ValueIndexes = new List<int>();
		}

		/// <summary>
		/// Gets or sets the client-generated identifier of the event.
		/// </summary>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x00013B41 File Offset: 0x00011D41
		// (set) Token: 0x06000708 RID: 1800 RVA: 0x00013B49 File Offset: 0x00011D49
		[DataMember(Name = "id", Order = 0)]
		[XmlElement("id", Order = 0)]
		public int Id { get; set; }

		/// <summary>
		/// Gets or sets the ordinal of the log level.
		/// </summary>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00013B52 File Offset: 0x00011D52
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00013B5A File Offset: 0x00011D5A
		[XmlElement("lv", Order = 1)]
		[DataMember(Name = "lv", Order = 1)]
		public int LevelOrdinal { get; set; }

		/// <summary>
		/// Gets or sets the logger ordinal (index into <see cref="P:NLog.LogReceiverService.NLogEvents.Strings" />.
		/// </summary>
		/// <value>The logger ordinal.</value>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00013B63 File Offset: 0x00011D63
		// (set) Token: 0x0600070C RID: 1804 RVA: 0x00013B6B File Offset: 0x00011D6B
		[DataMember(Name = "lg", Order = 2)]
		[XmlElement("lg", Order = 2)]
		public int LoggerOrdinal { get; set; }

		/// <summary>
		/// Gets or sets the time delta (in ticks) between the time of the event and base time.
		/// </summary>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x00013B74 File Offset: 0x00011D74
		// (set) Token: 0x0600070E RID: 1806 RVA: 0x00013B7C File Offset: 0x00011D7C
		[XmlElement("ts", Order = 3)]
		[DataMember(Name = "ts", Order = 3)]
		public long TimeDelta { get; set; }

		/// <summary>
		/// Gets or sets the message string index.
		/// </summary>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600070F RID: 1807 RVA: 0x00013B85 File Offset: 0x00011D85
		// (set) Token: 0x06000710 RID: 1808 RVA: 0x00013B8D File Offset: 0x00011D8D
		[DataMember(Name = "m", Order = 4)]
		[XmlElement("m", Order = 4)]
		public int MessageOrdinal { get; set; }

		/// <summary>
		/// Gets or sets the collection of layout values.
		/// </summary>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00013B98 File Offset: 0x00011D98
		// (set) Token: 0x06000712 RID: 1810 RVA: 0x00013C10 File Offset: 0x00011E10
		[DataMember(Name = "val", Order = 100)]
		[XmlElement("val", Order = 100)]
		public string Values
		{
			get
			{
				StringBuilder stringBuilder = new StringBuilder();
				string value = string.Empty;
				if (this.ValueIndexes != null)
				{
					foreach (int value2 in this.ValueIndexes)
					{
						stringBuilder.Append(value);
						stringBuilder.Append(value2);
						value = "|";
					}
				}
				return stringBuilder.ToString();
			}
			set
			{
				if (this.ValueIndexes != null)
				{
					this.ValueIndexes.Clear();
				}
				else
				{
					this.ValueIndexes = new List<int>();
				}
				if (!string.IsNullOrEmpty(value))
				{
					string[] array = value.Split(new char[]
					{
						'|'
					});
					foreach (string value2 in array)
					{
						this.ValueIndexes.Add(Convert.ToInt32(value2, CultureInfo.InvariantCulture));
					}
				}
			}
		}

		/// <summary>
		/// Gets the collection of indexes into <see cref="P:NLog.LogReceiverService.NLogEvents.Strings" /> array for each layout value.
		/// </summary>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00013C88 File Offset: 0x00011E88
		// (set) Token: 0x06000714 RID: 1812 RVA: 0x00013C90 File Offset: 0x00011E90
		[XmlIgnore]
		[IgnoreDataMember]
		internal IList<int> ValueIndexes { get; private set; }

		/// <summary>
		/// Converts the <see cref="T:NLog.LogReceiverService.NLogEvent" /> to <see cref="T:NLog.LogEventInfo" />.
		/// </summary>
		/// <param name="context">The <see cref="T:NLog.LogReceiverService.NLogEvent" /> object this <see cref="T:NLog.LogReceiverService.NLogEvent" /> is part of..</param>
		/// <param name="loggerNamePrefix">The logger name prefix to prepend in front of the logger name.</param>
		/// <returns>Converted <see cref="T:NLog.LogEventInfo" />.</returns>
		// Token: 0x06000715 RID: 1813 RVA: 0x00013C9C File Offset: 0x00011E9C
		internal LogEventInfo ToEventInfo(NLogEvents context, string loggerNamePrefix)
		{
			LogEventInfo logEventInfo = new LogEventInfo(LogLevel.FromOrdinal(this.LevelOrdinal), loggerNamePrefix + context.Strings[this.LoggerOrdinal], context.Strings[this.MessageOrdinal]);
			logEventInfo.TimeStamp = new DateTime(context.BaseTimeUtc + this.TimeDelta, DateTimeKind.Utc).ToLocalTime();
			for (int i = 0; i < context.LayoutNames.Count; i++)
			{
				string key = context.LayoutNames[i];
				string value = context.Strings[this.ValueIndexes[i]];
				logEventInfo.Properties[key] = value;
			}
			return logEventInfo;
		}
	}
}
