using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000079 RID: 121
	[Serializable]
	public class TypeNameConverter : AbstractTypeConverter
	{
		// Token: 0x0600023A RID: 570 RVA: 0x00008DC3 File Offset: 0x00007DC3
		public override bool CanHandleType(Type type)
		{
			return type == typeof(Type);
		}

		// Token: 0x0600023B RID: 571 RVA: 0x00008DD4 File Offset: 0x00007DD4
		public override object PerformConversion(string value, Type targetType)
		{
			object result;
			try
			{
				Type type = Type.GetType(value, true, false);
				if (type == null)
				{
					string message = string.Format("Could not convert from '{0}' to {1} - Maybe type could not be found", value, targetType.FullName);
					throw new ConverterException(message);
				}
				result = type;
			}
			catch (ConverterException)
			{
				throw;
			}
			catch (Exception innerException)
			{
				string message2 = string.Format("Could not convert from '{0}' to {1}.", value, targetType.FullName);
				throw new ConverterException(message2, innerException);
			}
			return result;
		}

		// Token: 0x0600023C RID: 572 RVA: 0x00008E48 File Offset: 0x00007E48
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			return this.PerformConversion(configuration.Value, targetType);
		}
	}
}
