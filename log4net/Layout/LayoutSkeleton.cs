using System;
using System.IO;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x02000043 RID: 67
	public abstract class LayoutSkeleton : ILayout, IOptionHandler
	{
		// Token: 0x060001AD RID: 429
		public abstract void ActivateOptions();

		// Token: 0x060001AE RID: 430
		public abstract void Format(TextWriter writer, LoggingEvent loggingEvent);

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060001AF RID: 431 RVA: 0x0000517A File Offset: 0x0000417A
		public virtual string ContentType
		{
			get
			{
				return "text/plain";
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00005181 File Offset: 0x00004181
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00005189 File Offset: 0x00004189
		public virtual string Header
		{
			get
			{
				return this.m_header;
			}
			set
			{
				this.m_header = value;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00005192 File Offset: 0x00004192
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x0000519A File Offset: 0x0000419A
		public virtual string Footer
		{
			get
			{
				return this.m_footer;
			}
			set
			{
				this.m_footer = value;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x000051A3 File Offset: 0x000041A3
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x000051AB File Offset: 0x000041AB
		public virtual bool IgnoresException
		{
			get
			{
				return this.m_ignoresException;
			}
			set
			{
				this.m_ignoresException = value;
			}
		}

		// Token: 0x0400007A RID: 122
		private string m_header;

		// Token: 0x0400007B RID: 123
		private string m_footer;

		// Token: 0x0400007C RID: 124
		private bool m_ignoresException = true;
	}
}
