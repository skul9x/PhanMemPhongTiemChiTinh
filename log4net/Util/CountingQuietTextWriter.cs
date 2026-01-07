using System;
using System.IO;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x020000F8 RID: 248
	public class CountingQuietTextWriter : QuietTextWriter
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x00015805 File Offset: 0x00014805
		public CountingQuietTextWriter(TextWriter writer, IErrorHandler errorHandler) : base(writer, errorHandler)
		{
			this.m_countBytes = 0L;
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x00015818 File Offset: 0x00014818
		public override void Write(char value)
		{
			try
			{
				base.Write(value);
				this.m_countBytes += (long)this.Encoding.GetByteCount(new char[]
				{
					value
				});
			}
			catch (Exception e)
			{
				base.ErrorHandler.Error("Failed to write [" + value + "].", e, ErrorCode.WriteFailure);
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00015888 File Offset: 0x00014888
		public override void Write(char[] buffer, int index, int count)
		{
			if (count > 0)
			{
				try
				{
					base.Write(buffer, index, count);
					this.m_countBytes += (long)this.Encoding.GetByteCount(buffer, index, count);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write buffer.", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x000158E8 File Offset: 0x000148E8
		public override void Write(string str)
		{
			if (str != null && str.Length > 0)
			{
				try
				{
					base.Write(str);
					this.m_countBytes += (long)this.Encoding.GetByteCount(str);
				}
				catch (Exception e)
				{
					base.ErrorHandler.Error("Failed to write [" + str + "].", e, ErrorCode.WriteFailure);
				}
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x00015954 File Offset: 0x00014954
		// (set) Token: 0x0600071E RID: 1822 RVA: 0x0001595C File Offset: 0x0001495C
		public long Count
		{
			get
			{
				return this.m_countBytes;
			}
			set
			{
				this.m_countBytes = value;
			}
		}

		// Token: 0x04000287 RID: 647
		private long m_countBytes;
	}
}
