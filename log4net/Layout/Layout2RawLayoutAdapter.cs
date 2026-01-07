using System;
using System.Globalization;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000018 RID: 24
	public class Layout2RawLayoutAdapter : IRawLayout
	{
		// Token: 0x0600009C RID: 156 RVA: 0x000031B0 File Offset: 0x000021B0
		public Layout2RawLayoutAdapter(ILayout layout)
		{
			this.m_layout = layout;
		}

		// Token: 0x0600009D RID: 157 RVA: 0x000031C0 File Offset: 0x000021C0
		public virtual object Format(LoggingEvent loggingEvent)
		{
			StringWriter stringWriter = new StringWriter(CultureInfo.InvariantCulture);
			this.m_layout.Format(stringWriter, loggingEvent);
			return stringWriter.ToString();
		}

		// Token: 0x0400001F RID: 31
		private ILayout m_layout;
	}
}
