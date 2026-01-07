using System;
using System.Text;

namespace log4net.Util.TypeConverters
{
	// Token: 0x0200003E RID: 62
	internal class EncodingConverter : IConvertFrom
	{
		// Token: 0x06000194 RID: 404 RVA: 0x00004FE6 File Offset: 0x00003FE6
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000195 RID: 405 RVA: 0x00004FF8 File Offset: 0x00003FF8
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null)
			{
				return Encoding.GetEncoding(text);
			}
			throw ConversionNotSupportedException.Create(typeof(Encoding), source);
		}
	}
}
