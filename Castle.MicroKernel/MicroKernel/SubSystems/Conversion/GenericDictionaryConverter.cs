using System;
using System.Collections.Generic;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x0200006A RID: 106
	[Serializable]
	public class GenericDictionaryConverter : AbstractTypeConverter
	{
		// Token: 0x06000200 RID: 512 RVA: 0x00007D7C File Offset: 0x00006D7C
		public override bool CanHandleType(Type type)
		{
			if (!type.IsGenericType)
			{
				return false;
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			return genericTypeDefinition == typeof(IDictionary<, >) || genericTypeDefinition == typeof(Dictionary<, >);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00007DB6 File Offset: 0x00006DB6
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00007DC0 File Offset: 0x00006DC0
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			Type[] genericArguments = targetType.GetGenericArguments();
			if (genericArguments.Length != 2)
			{
				throw new ConverterException("Expected type with two generic arguments.");
			}
			string text = configuration.Attributes["keyType"];
			Type type = genericArguments[0];
			string text2 = configuration.Attributes["valueType"];
			Type type2 = genericArguments[1];
			if (text != null)
			{
				type = (Type)base.Context.Composition.PerformConversion(text, typeof(Type));
			}
			if (text2 != null)
			{
				type2 = (Type)base.Context.Composition.PerformConversion(text2, typeof(Type));
			}
			IGenericCollectionConverterHelper genericCollectionConverterHelper = (IGenericCollectionConverterHelper)Activator.CreateInstance(typeof(GenericDictionaryConverter.DictionaryHelper<, >).MakeGenericType(new Type[]
			{
				type,
				type2
			}), new object[]
			{
				this
			});
			return genericCollectionConverterHelper.ConvertConfigurationToCollection(configuration);
		}

		// Token: 0x0200006C RID: 108
		private class DictionaryHelper<TKey, TValue> : IGenericCollectionConverterHelper
		{
			// Token: 0x06000204 RID: 516 RVA: 0x00007EA0 File Offset: 0x00006EA0
			public DictionaryHelper(GenericDictionaryConverter parent)
			{
				this.parent = parent;
			}

			// Token: 0x06000205 RID: 517 RVA: 0x00007EB0 File Offset: 0x00006EB0
			public object ConvertConfigurationToCollection(IConfiguration configuration)
			{
				Dictionary<TKey, TValue> dictionary = new Dictionary<TKey, TValue>();
				foreach (object obj in configuration.Children)
				{
					IConfiguration configuration2 = (IConfiguration)obj;
					string text = configuration2.Attributes["key"];
					if (text == null)
					{
						throw new ConverterException("You must provide a key for the dictionary entry");
					}
					Type type = typeof(TKey);
					if (configuration2.Attributes["keyType"] != null)
					{
						type = (Type)this.parent.Context.Composition.PerformConversion(configuration2.Attributes["keyType"], typeof(Type));
					}
					if (!typeof(TKey).IsAssignableFrom(type))
					{
						throw new ArgumentException(string.Format("Could not create dictionary<{0},{1}> because {2} is not assignmable to key type {0}", typeof(TKey), typeof(TValue), type));
					}
					TKey key = (TKey)((object)this.parent.Context.Composition.PerformConversion(text, type));
					Type type2 = typeof(TValue);
					if (configuration2.Attributes["valueType"] != null)
					{
						type2 = (Type)this.parent.Context.Composition.PerformConversion(configuration2.Attributes["valueType"], typeof(Type));
					}
					if (!typeof(TValue).IsAssignableFrom(type2))
					{
						throw new ArgumentException(string.Format("Could not create dictionary<{0},{1}> because {2} is not assignmable to value type {1}", typeof(TKey), typeof(TValue), type2));
					}
					TValue value = (TValue)((object)this.parent.Context.Composition.PerformConversion(configuration2.Value, type2));
					dictionary.Add(key, value);
				}
				return dictionary;
			}

			// Token: 0x0400007E RID: 126
			private GenericDictionaryConverter parent;
		}
	}
}
