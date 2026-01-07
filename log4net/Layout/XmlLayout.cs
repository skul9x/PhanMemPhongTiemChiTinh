using System;
using System.Collections;
using System.Text;
using System.Xml;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x020000E1 RID: 225
	public class XmlLayout : XmlLayoutBase
	{
		// Token: 0x06000672 RID: 1650 RVA: 0x0001336C File Offset: 0x0001236C
		public XmlLayout()
		{
		}

		// Token: 0x06000673 RID: 1651 RVA: 0x000133CC File Offset: 0x000123CC
		public XmlLayout(bool locationInfo) : base(locationInfo)
		{
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000674 RID: 1652 RVA: 0x0001342D File Offset: 0x0001242D
		// (set) Token: 0x06000675 RID: 1653 RVA: 0x00013435 File Offset: 0x00012435
		public string Prefix
		{
			get
			{
				return this.m_prefix;
			}
			set
			{
				this.m_prefix = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000676 RID: 1654 RVA: 0x0001343E File Offset: 0x0001243E
		// (set) Token: 0x06000677 RID: 1655 RVA: 0x00013446 File Offset: 0x00012446
		public bool Base64EncodeMessage
		{
			get
			{
				return this.m_base64Message;
			}
			set
			{
				this.m_base64Message = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000678 RID: 1656 RVA: 0x0001344F File Offset: 0x0001244F
		// (set) Token: 0x06000679 RID: 1657 RVA: 0x00013457 File Offset: 0x00012457
		public bool Base64EncodeProperties
		{
			get
			{
				return this.m_base64Properties;
			}
			set
			{
				this.m_base64Properties = value;
			}
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x00013460 File Offset: 0x00012460
		public override void ActivateOptions()
		{
			base.ActivateOptions();
			if (this.m_prefix != null && this.m_prefix.Length > 0)
			{
				this.m_elmEvent = this.m_prefix + ":event";
				this.m_elmMessage = this.m_prefix + ":message";
				this.m_elmProperties = this.m_prefix + ":properties";
				this.m_elmData = this.m_prefix + ":data";
				this.m_elmException = this.m_prefix + ":exception";
				this.m_elmLocation = this.m_prefix + ":locationInfo";
			}
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x00013514 File Offset: 0x00012514
		protected override void FormatXml(XmlWriter writer, LoggingEvent loggingEvent)
		{
			writer.WriteStartElement(this.m_elmEvent);
			writer.WriteAttributeString("logger", loggingEvent.LoggerName);
			writer.WriteAttributeString("timestamp", XmlConvert.ToString(loggingEvent.TimeStamp));
			writer.WriteAttributeString("level", loggingEvent.Level.DisplayName);
			writer.WriteAttributeString("thread", loggingEvent.ThreadName);
			if (loggingEvent.Domain != null && loggingEvent.Domain.Length > 0)
			{
				writer.WriteAttributeString("domain", loggingEvent.Domain);
			}
			if (loggingEvent.Identity != null && loggingEvent.Identity.Length > 0)
			{
				writer.WriteAttributeString("identity", loggingEvent.Identity);
			}
			if (loggingEvent.UserName != null && loggingEvent.UserName.Length > 0)
			{
				writer.WriteAttributeString("username", loggingEvent.UserName);
			}
			writer.WriteStartElement(this.m_elmMessage);
			if (!this.Base64EncodeMessage)
			{
				Transform.WriteEscapedXmlString(writer, loggingEvent.RenderedMessage, base.InvalidCharReplacement);
			}
			else
			{
				byte[] bytes = Encoding.UTF8.GetBytes(loggingEvent.RenderedMessage);
				string textData = Convert.ToBase64String(bytes, 0, bytes.Length);
				Transform.WriteEscapedXmlString(writer, textData, base.InvalidCharReplacement);
			}
			writer.WriteEndElement();
			PropertiesDictionary properties = loggingEvent.GetProperties();
			if (properties.Count > 0)
			{
				writer.WriteStartElement(this.m_elmProperties);
				foreach (object obj in ((IEnumerable)properties))
				{
					DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
					writer.WriteStartElement(this.m_elmData);
					writer.WriteAttributeString("name", Transform.MaskXmlInvalidCharacters((string)dictionaryEntry.Key, base.InvalidCharReplacement));
					string value;
					if (!this.Base64EncodeProperties)
					{
						value = Transform.MaskXmlInvalidCharacters(loggingEvent.Repository.RendererMap.FindAndRender(dictionaryEntry.Value), base.InvalidCharReplacement);
					}
					else
					{
						byte[] bytes2 = Encoding.UTF8.GetBytes(loggingEvent.Repository.RendererMap.FindAndRender(dictionaryEntry.Value));
						value = Convert.ToBase64String(bytes2, 0, bytes2.Length);
					}
					writer.WriteAttributeString("value", value);
					writer.WriteEndElement();
				}
				writer.WriteEndElement();
			}
			string exceptionString = loggingEvent.GetExceptionString();
			if (exceptionString != null && exceptionString.Length > 0)
			{
				writer.WriteStartElement(this.m_elmException);
				Transform.WriteEscapedXmlString(writer, exceptionString, base.InvalidCharReplacement);
				writer.WriteEndElement();
			}
			if (base.LocationInfo)
			{
				LocationInfo locationInformation = loggingEvent.LocationInformation;
				writer.WriteStartElement(this.m_elmLocation);
				writer.WriteAttributeString("class", locationInformation.ClassName);
				writer.WriteAttributeString("method", locationInformation.MethodName);
				writer.WriteAttributeString("file", locationInformation.FileName);
				writer.WriteAttributeString("line", locationInformation.LineNumber);
				writer.WriteEndElement();
			}
			writer.WriteEndElement();
		}

		// Token: 0x04000243 RID: 579
		private const string PREFIX = "log4net";

		// Token: 0x04000244 RID: 580
		private const string ELM_EVENT = "event";

		// Token: 0x04000245 RID: 581
		private const string ELM_MESSAGE = "message";

		// Token: 0x04000246 RID: 582
		private const string ELM_PROPERTIES = "properties";

		// Token: 0x04000247 RID: 583
		private const string ELM_GLOBAL_PROPERTIES = "global-properties";

		// Token: 0x04000248 RID: 584
		private const string ELM_DATA = "data";

		// Token: 0x04000249 RID: 585
		private const string ELM_EXCEPTION = "exception";

		// Token: 0x0400024A RID: 586
		private const string ELM_LOCATION = "locationInfo";

		// Token: 0x0400024B RID: 587
		private const string ATTR_LOGGER = "logger";

		// Token: 0x0400024C RID: 588
		private const string ATTR_TIMESTAMP = "timestamp";

		// Token: 0x0400024D RID: 589
		private const string ATTR_LEVEL = "level";

		// Token: 0x0400024E RID: 590
		private const string ATTR_THREAD = "thread";

		// Token: 0x0400024F RID: 591
		private const string ATTR_DOMAIN = "domain";

		// Token: 0x04000250 RID: 592
		private const string ATTR_IDENTITY = "identity";

		// Token: 0x04000251 RID: 593
		private const string ATTR_USERNAME = "username";

		// Token: 0x04000252 RID: 594
		private const string ATTR_CLASS = "class";

		// Token: 0x04000253 RID: 595
		private const string ATTR_METHOD = "method";

		// Token: 0x04000254 RID: 596
		private const string ATTR_FILE = "file";

		// Token: 0x04000255 RID: 597
		private const string ATTR_LINE = "line";

		// Token: 0x04000256 RID: 598
		private const string ATTR_NAME = "name";

		// Token: 0x04000257 RID: 599
		private const string ATTR_VALUE = "value";

		// Token: 0x04000258 RID: 600
		private string m_prefix = "log4net";

		// Token: 0x04000259 RID: 601
		private string m_elmEvent = "event";

		// Token: 0x0400025A RID: 602
		private string m_elmMessage = "message";

		// Token: 0x0400025B RID: 603
		private string m_elmData = "data";

		// Token: 0x0400025C RID: 604
		private string m_elmProperties = "properties";

		// Token: 0x0400025D RID: 605
		private string m_elmException = "exception";

		// Token: 0x0400025E RID: 606
		private string m_elmLocation = "locationInfo";

		// Token: 0x0400025F RID: 607
		private bool m_base64Message;

		// Token: 0x04000260 RID: 608
		private bool m_base64Properties;
	}
}
