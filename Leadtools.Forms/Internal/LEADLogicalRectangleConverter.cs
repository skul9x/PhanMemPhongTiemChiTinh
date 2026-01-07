using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Leadtools.Forms.Internal
{
	// Token: 0x02000018 RID: 24
	internal class LEADLogicalRectangleConverter : ExpandableObjectConverter
	{
		// Token: 0x060000ED RID: 237 RVA: 0x0000790C File Offset: 0x00005B0C
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(LogicalRectangle))
			{
				if (true)
				{
				}
				return true;
			}
			return base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x0000793C File Offset: 0x00005B3C
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 2:
					goto IL_7C;
				case 3:
					if (value is LogicalRectangle)
					{
						num = 2;
						continue;
					}
					goto IL_7E;
				}
				if (true)
				{
				}
				if (destinationType != typeof(string))
				{
					goto IL_7E;
				}
				num = 0;
			}
			IL_7C:
			return ((LogicalRectangle)value).ToString();
			IL_7E:
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000079D4 File Offset: 0x00005BD4
		public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
		{
			if (sourceType == typeof(string))
			{
				return true;
			}
			if (true)
			{
			}
			return base.CanConvertFrom(context, sourceType);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00007A04 File Offset: 0x00005C04
		[SuppressMessage("Microsoft.Performance", "CA1800:DoNotCastUnnecessarily")]
		public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
		{
			if (value is string)
			{
				return RasterColorTypeConverter.ConvertFromString((string)value);
			}
			if (true)
			{
			}
			return base.ConvertFrom(context, culture, value);
		}
	}
}
