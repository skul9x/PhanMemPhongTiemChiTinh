using System;
using System.Collections;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000076 RID: 118
	[Serializable]
	public class ListConverter : AbstractTypeConverter
	{
		// Token: 0x0600022F RID: 559 RVA: 0x00008B0B File Offset: 0x00007B0B
		public override bool CanHandleType(Type type)
		{
			return type == typeof(IList) || type == typeof(ArrayList);
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00008B29 File Offset: 0x00007B29
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000231 RID: 561 RVA: 0x00008B30 File Offset: 0x00007B30
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			ArrayList arrayList = new ArrayList();
			string text = configuration.Attributes["type"];
			Type targetType2 = typeof(string);
			if (text != null)
			{
				targetType2 = (Type)base.Context.Composition.PerformConversion(text, typeof(Type));
			}
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				arrayList.Add(base.Context.Composition.PerformConversion(configuration2.Value, targetType2));
			}
			return arrayList;
		}
	}
}
