using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Leadtools
{
	// Token: 0x02000258 RID: 600
	public sealed class LeadPointConverter : TypeConverter
	{
		// Token: 0x060006EA RID: 1770 RVA: 0x000239A0 File Offset: 0x00022DA0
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

		// Token: 0x060006EB RID: 1771 RVA: 0x00020440 File Offset: 0x0001F840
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

		// Token: 0x060006EC RID: 1772 RVA: 0x00004D90 File Offset: 0x00004190
		public sealed override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value == null)
			{
				throw base.GetConvertFromException(value);
			}
			string text = value as string;
			if (text != null)
			{
				return LeadPoint.Parse(text);
			}
			return base.ConvertFrom(context, culture, value);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x00004DD0 File Offset: 0x000041D0
		public sealed override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			if (destinationType != null && value.GetType() == typeof(LeadPoint))
			{
				LeadPoint leadPoint = (LeadPoint)value;
				if (destinationType == typeof(string))
				{
					return leadPoint.ConvertToString(null, culture);
				}
			}
			return base.ConvertTo(context, culture, value, destinationType);
		}
	}
}
