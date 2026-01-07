using System;
using System.IO;
using System.Xml;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout
{
	// Token: 0x020000D2 RID: 210
	public abstract class XmlLayoutBase : LayoutSkeleton
	{
		// Token: 0x06000632 RID: 1586 RVA: 0x000127CA File Offset: 0x000117CA
		protected XmlLayoutBase() : this(false)
		{
			this.IgnoresException = false;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x000127DA File Offset: 0x000117DA
		protected XmlLayoutBase(bool locationInfo)
		{
			this.IgnoresException = false;
			this.m_locationInfo = locationInfo;
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000634 RID: 1588 RVA: 0x00012807 File Offset: 0x00011807
		// (set) Token: 0x06000635 RID: 1589 RVA: 0x0001280F File Offset: 0x0001180F
		public bool LocationInfo
		{
			get
			{
				return this.m_locationInfo;
			}
			set
			{
				this.m_locationInfo = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x06000636 RID: 1590 RVA: 0x00012818 File Offset: 0x00011818
		// (set) Token: 0x06000637 RID: 1591 RVA: 0x00012820 File Offset: 0x00011820
		public string InvalidCharReplacement
		{
			get
			{
				return this.m_invalidCharReplacement;
			}
			set
			{
				this.m_invalidCharReplacement = value;
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x00012829 File Offset: 0x00011829
		public override void ActivateOptions()
		{
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x06000639 RID: 1593 RVA: 0x0001282B File Offset: 0x0001182B
		public override string ContentType
		{
			get
			{
				return "text/xml";
			}
		}

		// Token: 0x0600063A RID: 1594 RVA: 0x00012834 File Offset: 0x00011834
		public override void Format(TextWriter writer, LoggingEvent loggingEvent)
		{
			if (loggingEvent == null)
			{
				throw new ArgumentNullException("loggingEvent");
			}
			this.m_protectCloseTextWriter.Attach(writer);
			XmlTextWriter xmlTextWriter = new XmlTextWriter(this.m_protectCloseTextWriter);
			xmlTextWriter.Formatting = Formatting.None;
			xmlTextWriter.Namespaces = false;
			this.FormatXml(xmlTextWriter, loggingEvent);
			xmlTextWriter.WriteWhitespace(SystemInfo.NewLine);
			xmlTextWriter.Close();
			this.m_protectCloseTextWriter.Attach(null);
		}

		// Token: 0x0600063B RID: 1595
		protected abstract void FormatXml(XmlWriter writer, LoggingEvent loggingEvent);

		// Token: 0x04000231 RID: 561
		private bool m_locationInfo;

		// Token: 0x04000232 RID: 562
		private readonly ProtectCloseTextWriter m_protectCloseTextWriter = new ProtectCloseTextWriter(null);

		// Token: 0x04000233 RID: 563
		private string m_invalidCharReplacement = "?";
	}
}
