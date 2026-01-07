using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x0200025C RID: 604
	public sealed class LeadRectConverter : TypeConverter
	{
		// Token: 0x0600073F RID: 1855 RVA: 0x000239A0 File Offset: 0x00022DA0
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			int num;
			if (sourceType != typeof(string) && !base.CanConvertFrom(context, sourceType))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x00020440 File Offset: 0x0001F840
		[return: MarshalAs(UnmanagedType.U1)]
		public sealed override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			int num;
			if (destinationType != typeof(string) && !base.CanConvertTo(context, destinationType))
			{
				num = 0;
			}
			else
			{
				num = 1;
			}
			return (byte)num != 0;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x00005DC8 File Offset: 0x000051C8
		public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return LeadRect.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x00005E08 File Offset: 0x00005208
		public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value.GetType() == typeof(LeadRect))
			{
				LeadRect leadRect = (LeadRect)value;
				if (destinationType == typeof(string))
				{
					return leadRect.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
