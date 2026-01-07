using System;
using System.Collections.Generic;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200006D RID: 109
	[Serializable]
	public class GenericListConverter : AbstractTypeConverter
	{
		// Token: 0x06000207 RID: 519 RVA: 0x000080AC File Offset: 0x000070AC
		public override bool CanHandleType(Type type)
		{
			if (!type.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IList<>) || genericTypeDefinition == typeof(ICollection<>) || genericTypeDefinition == typeof(List<>) || genericTypeDefinition == typeof(IEnumerable<>);
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00008100 File Offset: 0x00007100
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00008108 File Offset: 0x00007108
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			Type[] genericArguments = targetType.GetGenericArguments();
			if (genericArguments.Length != 1)
			{
				throw new ConverterException("Expected type with one generic argument.");
			}
			string text = configuration.Attributes["type"];
			Type type = genericArguments[0];
			if (text != null)
			{
				type = (Type)base.Context.Composition.PerformConversion(text, typeof(Type));
			}
			IGenericCollectionConverterHelper genericCollectionConverterHelper = (IGenericCollectionConverterHelper)Activator.CreateInstance(typeof(GenericListConverter.ListHelper<>).MakeGenericType(new Type[]
			{
				type
			}), new object[]
			{
				this
			});
			return genericCollectionConverterHelper.ConvertConfigurationToCollection(configuration);
		}

		// Token: 0x0200006E RID: 110
		private class ListHelper<T> : IGenericCollectionConverterHelper
		{
			// Token: 0x0600020A RID: 522 RVA: 0x000081A5 File Offset: 0x000071A5
			public ListHelper(GenericListConverter parent)
			{
				this.parent = parent;
			}

			// Token: 0x0600020B RID: 523 RVA: 0x000081B4 File Offset: 0x000071B4
			public object ConvertConfigurationToCollection(IConfiguration configuration)
			{
				List<T> list = new List<T>();
				foreach (object obj in configuration.Children)
				{
					IConfiguration configuration2 = (IConfiguration)obj;
					T item = (T)((object)this.parent.Context.Composition.PerformConversion(configuration2, typeof(T)));
					list.Add(item);
				}
				return list;
			}

			// Token: 0x0400007F RID: 127
			private GenericListConverter parent;
		}
	}
}
