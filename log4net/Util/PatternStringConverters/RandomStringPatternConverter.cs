using System;
using System.IO;
using log4net.Core;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000E7 RID: 231
	internal sealed class RandomStringPatternConverter : PatternConverter, IOptionHandler
	{
		// Token: 0x060006AE RID: 1710 RVA: 0x00014598 File Offset: 0x00013598
		public void ActivateOptions()
		{
			string option = this.Option;
			if (option != null && option.Length > 0)
			{
				int length;
				if (SystemInfo.TryParse(option, out length))
				{
					this.m_length = length;
					return;
				}
				LogLog.Error("RandomStringPatternConverter: Could not convert Option [" + option + "] to Length Int32");
			}
		}

		// Token: 0x060006AF RID: 1711 RVA: 0x000145E0 File Offset: 0x000135E0
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				lock (RandomStringPatternConverter.s_random)
				{
					for (int i = 0; i < this.m_length; i++)
					{
						int num = RandomStringPatternConverter.s_random.Next(36);
						if (num < 26)
						{
							char value = (char)(65 + num);
							writer.Write(value);
						}
						else if (num < 36)
						{
							char value2 = (char)(48 + (num - 26));
							writer.Write(value2);
						}
						else
						{
							writer.Write('X');
						}
					}
				}
			}
			catch (Exception exception)
			{
				LogLog.Error("RandomStringPatternConverter: Error occurred while converting.", exception);
			}
		}

		// Token: 0x04000267 RID: 615
		private static readonly Random s_random = new Random();

		// Token: 0x04000268 RID: 616
		private int m_length = 4;
	}
}
