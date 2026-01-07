using System;
using log4net.Core;

namespace log4net.Layout.Pattern
{
	// Token: 0x02000015 RID: 21
	internal sealed class TypeNamePatternConverter : NamedPatternConverter
	{
		// Token: 0x06000097 RID: 151 RVA: 0x0000318A File Offset: 0x0000218A
		protected override string GetFullyQualifiedName(LoggingEvent loggingEvent)
		{
			return loggingEvent.LocationInformation.ClassName;
		}
	}
}
