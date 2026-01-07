using System;
using System.IO;
using System.Security;
using System.Security.Principal;

namespace log4net.Util.PatternStringConverters
{
	// Token: 0x020000DD RID: 221
	internal sealed class UserNamePatternConverter : PatternConverter
	{
		// Token: 0x06000665 RID: 1637 RVA: 0x0001314C File Offset: 0x0001214C
		protected override void Convert(TextWriter writer, object state)
		{
			try
			{
				WindowsIdentity current = WindowsIdentity.GetCurrent();
				if (current != null && current.Name != null)
				{
					writer.Write(current.Name);
				}
			}
			catch (SecurityException)
			{
				LogLog.Debug("UserNamePatternConverter: Security exception while trying to get current windows identity. Error Ignored.");
				writer.Write(SystemInfo.NotAvailableText);
			}
		}
	}
}
