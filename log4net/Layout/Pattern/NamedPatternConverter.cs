using System;
using System.IO;
using log4net.Core;
using log4net.Util;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000014 RID: 20
	internal abstract class NamedPatternConverter : PatternLayoutConverter, IOptionHandler
	{
		// Token: 0x06000093 RID: 147 RVA: 0x000030A0 File Offset: 0x000020A0
		public void ActivateOptions()
		{
			this.m_precision = 0;
			if (this.Option != null)
			{
				string text = this.Option.Trim();
				if (text.Length > 0)
				{
					int num;
					if (SystemInfo.TryParse(text, out num))
					{
						if (num <= 0)
						{
							LogLog.Error("NamedPatternConverter: Precision option (" + text + ") isn't a positive integer.");
							return;
						}
						this.m_precision = num;
						return;
					}
					else
					{
						LogLog.Error("NamedPatternConverter: Precision option \"" + text + "\" not a decimal integer.");
					}
				}
			}
		}

		// Token: 0x06000094 RID: 148
		protected abstract string GetFullyQualifiedName(LoggingEvent loggingEvent);

		// Token: 0x06000095 RID: 149 RVA: 0x00003114 File Offset: 0x00002114
		protected override void Convert(TextWriter writer, LoggingEvent loggingEvent)
		{
			string fullyQualifiedName = this.GetFullyQualifiedName(loggingEvent);
			if (this.m_precision <= 0)
			{
				writer.Write(fullyQualifiedName);
				return;
			}
			int length = fullyQualifiedName.Length;
			int num = length - 1;
			for (int i = this.m_precision; i > 0; i--)
			{
				num = fullyQualifiedName.LastIndexOf('.', num - 1);
				if (num == -1)
				{
					writer.Write(fullyQualifiedName);
					return;
				}
			}
			writer.Write(fullyQualifiedName.Substring(num + 1, length - num - 1));
		}

		// Token: 0x0400001E RID: 30
		protected int m_precision;
	}
}
