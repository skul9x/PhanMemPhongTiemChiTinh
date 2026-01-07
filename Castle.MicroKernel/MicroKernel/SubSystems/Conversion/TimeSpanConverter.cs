using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000078 RID: 120
	[Serializable]
	public class TimeSpanConverter : AbstractTypeConverter
	{
		// Token: 0x06000236 RID: 566 RVA: 0x00008D53 File Offset: 0x00007D53
		public override bool CanHandleType(Type type)
		{
			return type == typeof(TimeSpan);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00008D64 File Offset: 0x00007D64
		public override object PerformConversion(string value, Type targetType)
		{
			object result;
			try
			{
				result = TimeSpan.Parse(value);
			}
			catch (Exception innerException)
			{
				string message = string.Format("Could not convert from '{0}' to {1}", value, targetType.FullName);
				throw new ConverterException(message, innerException);
			}
			return result;
		}

		// Token: 0x06000238 RID: 568 RVA: 0x00008DAC File Offset: 0x00007DAC
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			return this.PerformConversion(configuration.Value, targetType);
		}
	}
}
