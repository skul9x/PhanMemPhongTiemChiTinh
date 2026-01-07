using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000030 RID: 48
	public interface IConvertFrom
	{
		// Token: 0x06000161 RID: 353
		bool CanConvertFrom(Type sourceType);

		// Token: 0x06000162 RID: 354
		object ConvertFrom(object source);
	}
}
