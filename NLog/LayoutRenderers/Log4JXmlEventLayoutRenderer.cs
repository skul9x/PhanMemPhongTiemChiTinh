using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Xml;
using NLog.Config;
using NLog.Internal;
using NLog.Targets;

namespace NLog.LayoutRenderers
{
	/// <summary>
	/// XML event description compatible with log4j, Chainsaw and NLogViewer.
	/// </summary>
	// Token: 0x020000A8 RID: 168
	[LayoutRenderer("log4jxmlevent")]
	public class Log4JXmlEventLayoutRenderer : LayoutRenderer, IUsesStackTrace
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.LayoutRenderers.Log4JXmlEventLayoutRenderer" /> class.
		/// </summary>
		// Token: 0x060003DA RID: 986 RVA: 0x0000B758 File Offset: 0x00009958
		public Log4JXmlEventLayoutRenderer()
		{
			this.IncludeNLogData = true;
			this.NdcItemSeparator = " ";
			this.AppInfo = string.Format(CultureInfo.InvariantCulture, "{0}({1})", new object[]
			{
				AppDomain.CurrentDomain.FriendlyName,
				ThreadIDHelper.Instance.CurrentProcessID
			});
			this.Parameters = new List<NLogViewerParameterInfo>();
		}

		/// <summary>
		/// Gets or sets a value indicating whether to include NLog-specific extensions to log4j schema.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x060003DB RID: 987 RVA: 0x0000B7C4 File Offset: 0x000099C4
		// (set) Token: 0x060003DC RID: 988 RVA: 0x0000B7CC File Offset: 0x000099CC
		[DefaultValue(true)]
		public bool IncludeNLogData { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether the XML should use spaces for indentation.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x060003DD RID: 989 RVA: 0x0000B7D5 File Offset: 0x000099D5
		// (set) Token: 0x060003DE RID: 990 RVA: 0x0000B7DD File Offset: 0x000099DD
		public bool IndentXml { get; set; }

		/// <summary>
		/// Gets or sets the AppInfo field. By default it's the friendly name of the current AppDomain.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x060003DF RID: 991 RVA: 0x0000B7E6 File Offset: 0x000099E6
		// (set) Token: 0x060003E0 RID: 992 RVA: 0x0000B7EE File Offset: 0x000099EE
		public string AppInfo { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include call site (class and method name) in the information sent over the network.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000B7F7 File Offset: 0x000099F7
		// (set) Token: 0x060003E2 RID: 994 RVA: 0x0000B7FF File Offset: 0x000099FF
		public bool IncludeCallSite { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include source info (file name and line number) in the information sent over the network.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060003E3 RID: 995 RVA: 0x0000B808 File Offset: 0x00009A08
		// (set) Token: 0x060003E4 RID: 996 RVA: 0x0000B810 File Offset: 0x00009A10
		public bool IncludeSourceInfo { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include contents of the <see cref="T:NLog.MappedDiagnosticsContext" /> dictionary.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060003E5 RID: 997 RVA: 0x0000B819 File Offset: 0x00009A19
		// (set) Token: 0x060003E6 RID: 998 RVA: 0x0000B821 File Offset: 0x00009A21
		public bool IncludeMdc { get; set; }

		/// <summary>
		/// Gets or sets a value indicating whether to include contents of the <see cref="T:NLog.NestedDiagnosticsContext" /> stack.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060003E7 RID: 999 RVA: 0x0000B82A File Offset: 0x00009A2A
		// (set) Token: 0x060003E8 RID: 1000 RVA: 0x0000B832 File Offset: 0x00009A32
		public bool IncludeNdc { get; set; }

		/// <summary>
		/// Gets or sets the NDC item separator.
		/// </summary>
		/// <docgen category="Payload Options" order="10" />
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060003E9 RID: 1001 RVA: 0x0000B83B File Offset: 0x00009A3B
		// (set) Token: 0x060003EA RID: 1002 RVA: 0x0000B843 File Offset: 0x00009A43
		[DefaultValue(" ")]
		public string NdcItemSeparator { get; set; }

		/// <summary>
		/// Gets the level of stack trace information required by the implementing class.
		/// </summary>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060003EB RID: 1003 RVA: 0x0000B84C File Offset: 0x00009A4C
		StackTraceUsage IUsesStackTrace.StackTraceUsage
		{
			get
			{
				if (this.IncludeSourceInfo)
				{
					return StackTraceUsage.WithSource;
				}
				if (this.IncludeCallSite)
				{
					return StackTraceUsage.WithoutSource;
				}
				return StackTraceUsage.None;
			}
		}

		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060003EC RID: 1004 RVA: 0x0000B863 File Offset: 0x00009A63
		// (set) Token: 0x060003ED RID: 1005 RVA: 0x0000B86B File Offset: 0x00009A6B
		internal IList<NLogViewerParameterInfo> Parameters { get; set; }

		// Token: 0x060003EE RID: 1006 RVA: 0x0000B874 File Offset: 0x00009A74
		internal void AppendToStringBuilder(StringBuilder sb, LogEventInfo logEvent)
		{
			this.Append(sb, logEvent);
		}

		/// <summary>
		/// Renders the XML logging event and appends it to the specified <see cref="T:System.Text.StringBuilder" />.
		/// </summary>
		/// <param name="builder">The <see cref="T:System.Text.StringBuilder" /> to append the rendered data to.</param>
		/// <param name="logEvent">Logging event.</param>
		// Token: 0x060003EF RID: 1007 RVA: 0x0000B880 File Offset: 0x00009A80
		protected override void Append(StringBuilder builder, LogEventInfo logEvent)
		{
			XmlWriterSettings settings = new XmlWriterSettings
			{
				Indent = this.IndentXml,
				ConformanceLevel = ConformanceLevel.Fragment,
				IndentChars = "  "
			};
			StringBuilder stringBuilder = new StringBuilder();
			using (XmlWriter xmlWriter = XmlWriter.Create(stringBuilder, settings))
			{
				xmlWriter.WriteStartElement("log4j", "event", Log4JXmlEventLayoutRenderer.dummyNamespace);
				xmlWriter.WriteAttributeString("xmlns", "nlog", null, Log4JXmlEventLayoutRenderer.dummyNLogNamespace);
				xmlWriter.WriteAttributeString("logger", logEvent.LoggerName);
				xmlWriter.WriteAttributeString("level", logEvent.Level.Name.ToUpper(CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("timestamp", Convert.ToString((long)(logEvent.TimeStamp.ToUniversalTime() - Log4JXmlEventLayoutRenderer.log4jDateBase).TotalMilliseconds, CultureInfo.InvariantCulture));
				xmlWriter.WriteAttributeString("thread", Thread.CurrentThread.ManagedThreadId.ToString(CultureInfo.InvariantCulture));
				xmlWriter.WriteElementString("log4j", "message", Log4JXmlEventLayoutRenderer.dummyNamespace, logEvent.FormattedMessage);
				if (this.IncludeNdc)
				{
					xmlWriter.WriteElementString("log4j", "NDC", Log4JXmlEventLayoutRenderer.dummyNamespace, string.Join(this.NdcItemSeparator, NestedDiagnosticsContext.GetAllMessages()));
				}
				if (this.IncludeCallSite || this.IncludeSourceInfo)
				{
					StackFrame userStackFrame = logEvent.UserStackFrame;
					MethodBase method = userStackFrame.GetMethod();
					Type declaringType = method.DeclaringType;
					xmlWriter.WriteStartElement("log4j", "locationInfo", Log4JXmlEventLayoutRenderer.dummyNamespace);
					if (declaringType != null)
					{
						xmlWriter.WriteAttributeString("class", declaringType.FullName);
					}
					xmlWriter.WriteAttributeString("method", method.ToString());
					if (this.IncludeSourceInfo)
					{
						xmlWriter.WriteAttributeString("file", userStackFrame.GetFileName());
						xmlWriter.WriteAttributeString("line", userStackFrame.GetFileLineNumber().ToString(CultureInfo.InvariantCulture));
					}
					xmlWriter.WriteEndElement();
					if (this.IncludeNLogData)
					{
						xmlWriter.WriteElementString("nlog", "eventSequenceNumber", Log4JXmlEventLayoutRenderer.dummyNLogNamespace, logEvent.SequenceID.ToString(CultureInfo.InvariantCulture));
						xmlWriter.WriteStartElement("nlog", "locationInfo", Log4JXmlEventLayoutRenderer.dummyNLogNamespace);
						if (declaringType != null)
						{
							xmlWriter.WriteAttributeString("assembly", declaringType.Assembly.FullName);
						}
						xmlWriter.WriteEndElement();
					}
				}
				xmlWriter.WriteStartElement("log4j", "properties", Log4JXmlEventLayoutRenderer.dummyNamespace);
				if (this.IncludeMdc)
				{
					foreach (KeyValuePair<string, string> keyValuePair in MappedDiagnosticsContext.ThreadDictionary)
					{
						xmlWriter.WriteStartElement("log4j", "data", Log4JXmlEventLayoutRenderer.dummyNamespace);
						xmlWriter.WriteAttributeString("name", keyValuePair.Key);
						xmlWriter.WriteAttributeString("value", keyValuePair.Value);
						xmlWriter.WriteEndElement();
					}
				}
				foreach (NLogViewerParameterInfo nlogViewerParameterInfo in this.Parameters)
				{
					xmlWriter.WriteStartElement("log4j", "data", Log4JXmlEventLayoutRenderer.dummyNamespace);
					xmlWriter.WriteAttributeString("name", nlogViewerParameterInfo.Name);
					xmlWriter.WriteAttributeString("value", nlogViewerParameterInfo.Layout.Render(logEvent));
					xmlWriter.WriteEndElement();
				}
				xmlWriter.WriteStartElement("log4j", "data", Log4JXmlEventLayoutRenderer.dummyNamespace);
				xmlWriter.WriteAttributeString("name", "log4japp");
				xmlWriter.WriteAttributeString("value", this.AppInfo);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteStartElement("log4j", "data", Log4JXmlEventLayoutRenderer.dummyNamespace);
				xmlWriter.WriteAttributeString("name", "log4jmachinename");
				xmlWriter.WriteAttributeString("value", Environment.MachineName);
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.WriteEndElement();
				xmlWriter.Flush();
				stringBuilder.Replace(" xmlns:log4j=\"" + Log4JXmlEventLayoutRenderer.dummyNamespace + "\"", string.Empty);
				stringBuilder.Replace(" xmlns:nlog=\"" + Log4JXmlEventLayoutRenderer.dummyNLogNamespace + "\"", string.Empty);
				builder.Append(stringBuilder.ToString());
			}
		}

		// Token: 0x04000131 RID: 305
		private static readonly DateTime log4jDateBase = new DateTime(1970, 1, 1);

		// Token: 0x04000132 RID: 306
		private static readonly string dummyNamespace = "http://nlog-project.org/dummynamespace/" + Guid.NewGuid();

		// Token: 0x04000133 RID: 307
		private static readonly string dummyNLogNamespace = "http://nlog-project.org/dummynamespace/" + Guid.NewGuid();
	}
}
