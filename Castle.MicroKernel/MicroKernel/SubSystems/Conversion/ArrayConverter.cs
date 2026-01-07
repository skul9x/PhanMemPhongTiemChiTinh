using System;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200006F RID: 111
	[Serializable]
	public class ArrayConverter : AbstractTypeConverter
	{
		// Token: 0x0600020C RID: 524 RVA: 0x00008240 File Offset: 0x00007240
		public override bool CanHandleType(Type type)
		{
			return type.IsArray;
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00008248 File Offset: 0x00007248
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600020E RID: 526 RVA: 0x00008250 File Offset: 0x00007250
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			int count = configuration.Children.Count;
			Type elementType = targetType.GetElementType();
			Array array = Array.CreateInstance(elementType, count);
			int num = 0;
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				object value = base.Context.Composition.PerformConversion(configuration2, elementType);
				array.SetValue(value, num++);
			}
			return array;
		}
	}
}
