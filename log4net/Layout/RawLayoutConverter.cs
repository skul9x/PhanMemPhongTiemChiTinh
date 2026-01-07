using System;
using log4net.Util.TypeConverters;

namespace log4net.Layout
{
	// Token: 0x02000031 RID: 49
	public class RawLayoutConverter : IConvertFrom
	{
		// Token: 0x06000163 RID: 355 RVA: 0x00004AAC File Offset: 0x00003AAC
		public bool CanConvertFrom(Type sourceType)
		{
			return typeof(ILayout).IsAssignableFrom(sourceType);
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00004AC0 File Offset: 0x00003AC0
		public object ConvertFrom(object source)
		{
			ILayout layout = source as ILayout;
			if (layout != null)
			{
				return new Layout2RawLayoutAdapter(layout);
			}
			throw ConversionNotSupportedException.Create(typeof(IRawLayout), source);
		}
	}
}
