using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x0200006F RID: 111
	public class QuietTextWriter : TextWriterAdapter
	{
		// Token: 0x06000308 RID: 776 RVA: 0x00008E55 File Offset: 0x00007E55
		public QuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer)
		{
			if (errorHandler == null)
			{
				throw new ArgumentNullException("errorHandler");
			}
			this.ErrorHandler = errorHandler;
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00008E73 File Offset: 0x00007E73
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00008E7B File Offset: 0x00007E7B
		public IErrorHandler ErrorHandler
		{
			get
			{
				return this.m_errorHandler;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_errorHandler = value;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00008E92 File Offset: 0x00007E92
		public bool Closed
		{
			get
			{
				return this.m_closed;
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x00008E9C File Offset: 0x00007E9C
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x00008EE8 File Offset: 0x00007EE8
		public override void Write(char[] buffer, int index, int count)
		{
			try
			{
				base.Write(buffer, index, count);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00008F28 File Offset: 0x00007F28
		public override void Write(string value)
		{
			try
			{
				base.Write(value);
			}
			catch (Exception e)
			{
				this.m_errorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x0600030F RID: 783 RVA: 0x00008F70 File Offset: 0x00007F70
		public override void Close()
		{
			this.m_closed = true;
			base.Close();
		}

		// Token: 0x040000EB RID: 235
		private IErrorHandler m_errorHandler;

		// Token: 0x040000EC RID: 236
		private bool m_closed;
	}
}
