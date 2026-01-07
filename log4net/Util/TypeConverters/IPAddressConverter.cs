using System;
using System.Net;

namespace log4net.Util.TypeConverters
{
	// Token: 0x020000BD RID: 189
	internal class IPAddressConverter : IConvertFrom
	{
		// Token: 0x06000577 RID: 1399 RVA: 0x00010E76 File Offset: 0x0000FE76
		public bool CanConvertFrom(Type sourceType)
		{
			return sourceType == typeof(string);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00010E88 File Offset: 0x0000FE88
		public object ConvertFrom(object source)
		{
			string text = source as string;
			if (text != null && text.Length > 0)
			{
				try
				{
					if (text.Trim(IPAddressConverter.validIpAddressChars).Length == 0)
					{
						try
						{
							return IPAddress.Parse(text);
						}
						catch (FormatException)
						{
						}
					}
					IPHostEntry hostByName = Dns.GetHostByName(text);
					if (hostByName != null && hostByName.AddressList != null && hostByName.AddressList.Length > 0 && hostByName.AddressList[0] != null)
					{
						return hostByName.AddressList[0];
					}
				}
				catch (Exception innerException)
				{
					throw ConversionNotSupportedException.Create(typeof(IPAddress), source, innerException);
				}
			}
			throw ConversionNotSupportedException.Create(typeof(IPAddress), source);
		}

		// Token: 0x040001F1 RID: 497
		private static readonly char[] validIpAddressChars = new char[]
		{
			'0',
			'1',
			'2',
			'3',
			'4',
			'5',
			'6',
			'7',
			'8',
			'9',
			'a',
			'b',
			'c',
			'd',
			'e',
			'f',
			'A',
			'B',
			'C',
			'D',
			'E',
			'F',
			'x',
			'X',
			'.',
			':',
			'%'
		};
	}
}
