using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000D4 RID: 212
	public class RawPropertyLayout : IRawLayout
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x00012C17 File Offset: 0x00011C17
		// (set) Token: 0x06000644 RID: 1604 RVA: 0x00012C1F File Offset: 0x00011C1F
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x00012C28 File Offset: 0x00011C28
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.LookupProperty(this.m_key);
		}

		// Token: 0x04000235 RID: 565
		private string m_key;
	}
}
