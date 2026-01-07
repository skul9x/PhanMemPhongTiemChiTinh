using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000075 RID: 117
	[Serializable]
	public class EnumConverter : AbstractTypeConverter
	{
		// Token: 0x0600022A RID: 554 RVA: 0x00008A90 File Offset: 0x00007A90
		public override bool CanHandleType(Type type)
		{
			return type.IsEnum;
		}

		// Token: 0x0600022B RID: 555 RVA: 0x00008A98 File Offset: 0x00007A98
		public override object PerformConversion(string value, Type targetType)
		{
			object result;
			try
			{
				result = Enum.Parse(targetType, value, true);
			}
			catch (ConverterException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				string message = string.Format("Could not convert from '{0}' to {1}.", value, targetType.FullName);
				throw new ConverterException(message, innerException);
			}
			return result;
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00008AEC File Offset: 0x00007AEC
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			return this.PerformConversion(configuration.Value, targetType);
		}
	}
}
