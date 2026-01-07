using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000077 RID: 119
	[Serializable]
	public class PrimitiveConverter : AbstractTypeConverter
	{
		// Token: 0x06000232 RID: 562 RVA: 0x00008BF0 File Offset: 0x00007BF0
		public PrimitiveConverter()
		{
			this.types = new Type[]
			{
				typeof(char),
				typeof(DateTime),
				typeof(decimal),
				typeof(bool),
				typeof(short),
				typeof(int),
				typeof(long),
				typeof(ushort),
				typeof(uint),
				typeof(ulong),
				typeof(byte),
				typeof(sbyte),
				typeof(float),
				typeof(double),
				typeof(string)
			};
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00008CDB File Offset: 0x00007CDB
		public override bool CanHandleType(Type type)
		{
			return Array.IndexOf<Type>(this.types, type) != -1;
		}

		// Token: 0x06000234 RID: 564 RVA: 0x00008CF0 File Offset: 0x00007CF0
		public override object PerformConversion(string value, Type targetType)
		{
			if (targetType == typeof(string))
			{
				return value;
			}
			object result;
			try
			{
				result = Convert.ChangeType(value, targetType);
			}
			catch (Exception innerException)
			{
				string message = string.Format("Could not convert from '{0}' to {1}", value, targetType.FullName);
				throw new ConverterException(message, innerException);
			}
			return result;
		}

		// Token: 0x06000235 RID: 565 RVA: 0x00008D44 File Offset: 0x00007D44
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			return this.PerformConversion(configuration.Value, targetType);
		}

		// Token: 0x04000081 RID: 129
		private Type[] types;
	}
}
