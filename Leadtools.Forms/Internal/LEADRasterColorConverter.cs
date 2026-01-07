using System;
using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

namespace Leadtools.Forms.Internal
{
	// Token: 0x02000017 RID: 23
	internal class LEADRasterColorConverter : ExpandableObjectConverter
	{
		// Token: 0x060000E8 RID: 232 RVA: 0x00007784 File Offset: 0x00005984
		public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
		{
			if (destinationType == typeof(RasterColor))
			{
				if (true)
				{
				}
				return true;
			}
			return base.CanConvertTo(context, destinationType);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x000077B4 File Offset: 0x000059B4
		public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
		{
			int num = 1;
			RasterColor rasterColor;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (value is RasterColor)
					{
						num = 5;
						continue;
					}
					goto IL_BD;
				case 2:
					if (true)
					{
					}
					num = 0;
					continue;
				case 3:
					goto IL_87;
				case 4:
					if (rasterColor.IsKnownColor)
					{
						num = 3;
						continue;
					}
					goto IL_AF;
				case 5:
					rasterColor = (RasterColor)value;
					num = 4;
					continue;
				}
				if (destinationType != typeof(string))
				{
					goto IL_BD;
				}
				num = 2;
			}
			IL_87:
			return RasterColor.GetKnownColorName(rasterColor.GetKnownColor());
			IL_AF:
			return rasterColor.ToString();
			IL_BD:
			return base.ConvertTo(context, culture, value, destinationType);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000788C File Offset: 0x00005A8C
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

		// Token: 0x060000EB RID: 235 RVA: 0x000078BC File Offset: 0x00005ABC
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
