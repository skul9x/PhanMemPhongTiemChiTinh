using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x02000094 RID: 148
	public interface IConvertTo
	{
		// Token: 0x060003D0 RID: 976
		bool CanConvertTo(Type targetType);

		// Token: 0x060003D1 RID: 977
		object ConvertTo(object source, Type targetType);
	}
}
