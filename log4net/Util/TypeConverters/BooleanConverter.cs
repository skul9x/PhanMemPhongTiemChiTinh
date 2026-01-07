using System;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000BE RID: 190
	internal class BooleanConverter : IConvertFrom
	{
		// Token: 0x0600057B RID: 1403 RVA: 0x00010F97 File Offset: 0x0000FF97
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x00010FA8 File Offset: 0x0000FFA8
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return bool.Parse(text);
			}
			throw ConversionNotSupportedException.Create(typeof(bool), source);
		}
	}
}
