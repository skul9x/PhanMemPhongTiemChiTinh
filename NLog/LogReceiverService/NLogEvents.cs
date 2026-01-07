using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.Serialization;
using System.Xml.Serialization;

namespace NLog.LogReceiverService
{
	/// <summary>
	/// Wire format for NLog event package.
	/// </summary>
	// Token: 0x020000EC RID: 236
	[XmlRoot("events", Namespace = "http://nlog-project.org/ws/")]
	[XmlType(Namespace = "http://nlog-project.org/ws/")]
	[DebuggerDisplay("Count = {Events.Length}")]
	[DataContract(Name = "events", Namespace = "http://nlog-project.org/ws/")]
	public class NLogEvents
	{
		/// <summary>
		/// Gets or sets the name of the client.
		/// </summary>
		/// <value>The name of the client.</value>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00013D4D File Offset: 0x00011F4D
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00013D55 File Offset: 0x00011F55
		[XmlElement("cli", Order = 0)]
		[DataMember(Name = "cli", Order = 0)]
		public string ClientName { get; set; }

		/// <summary>
		/// Gets or sets the base time (UTC ticks) for all events in the package.
		/// </summary>
		/// <value>The base time UTC.</value>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00013D5E File Offset: 0x00011F5E
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00013D66 File Offset: 0x00011F66
		[XmlElement("bts", Order = 1)]
		[DataMember(Name = "bts", Order = 1)]
		public long BaseTimeUtc { get; set; }

		/// <summary>
		/// Gets or sets the collection of layout names which are shared among all events.
		/// </summary>
		/// <value>The layout names.</value>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00013D6F File Offset: 0x00011F6F
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00013D77 File Offset: 0x00011F77
		[XmlArrayItem("l")]
		[DataMember(Name = "lts", Order = 100)]
		[XmlArray("lts", Order = 100)]
		public StringCollection LayoutNames { get; set; }

		/// <summary>
		/// Gets or sets the collection of logger names.
		/// </summary>
		/// <value>The logger names.</value>
		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00013D80 File Offset: 0x00011F80
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00013D88 File Offset: 0x00011F88
		[XmlArrayItem("l")]
		[DataMember(Name = "str", Order = 200)]
		[XmlArray("str", Order = 200)]
		public StringCollection Strings { get; set; }

		/// <summary>
		/// Gets or sets the list of events.
		/// </summary>
		/// <value>The events.</value>
		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x00013D91 File Offset: 0x00011F91
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x00013D99 File Offset: 0x00011F99
		[XmlArrayItem("e")]
		[DataMember(Name = "ev", Order = 1000)]
		[XmlArray("ev", Order = 1000)]
		public NLogEvent[] Events { get; set; }

		/// <summary>
		/// Converts the events to sequence of <see cref="T:NLog.LogEventInfo" /> objects suitable for routing through NLog.
		/// </summary>
		/// <param name="loggerNamePrefix">The logger name prefix to prepend in front of each logger name.</param>
		/// <returns>
		/// Sequence of <see cref="T:NLog.LogEventInfo" /> objects.
		/// </returns>
		// Token: 0x06000720 RID: 1824 RVA: 0x00013DA4 File Offset: 0x00011FA4
		public IList<LogEventInfo> ToEventInfo(string loggerNamePrefix)
		{
			LogEventInfo[] array = new LogEventInfo[this.Events.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = this.Events[i].ToEventInfo(this, loggerNamePrefix);
			}
			return array;
		}

		/// <summary>
		/// Converts the events to sequence of <see cref="T:NLog.LogEventInfo" /> objects suitable for routing through NLog.
		/// </summary>
		/// <returns>
		/// Sequence of <see cref="T:NLog.LogEventInfo" /> objects.
		/// </returns>
		// Token: 0x06000721 RID: 1825 RVA: 0x00013DE0 File Offset: 0x00011FE0
		public IList<LogEventInfo> ToEventInfo()
		{
			return this.ToEventInfo(string.Empty);
		}
	}
}
