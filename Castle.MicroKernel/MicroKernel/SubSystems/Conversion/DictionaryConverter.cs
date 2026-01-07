using System;
using System.Collections;
using Castle.Core.Configuration;

namespace Castle.MicroKernel.SubSystems.Conversion
{
	// Token: 0x02000074 RID: 116
	[Serializable]
	public class DictionaryConverter : AbstractTypeConverter
	{
		// Token: 0x06000226 RID: 550 RVA: 0x00008850 File Offset: 0x00007850
		public override bool CanHandleType(Type type)
		{
			return type == typeof(IDictionary) || type == typeof(Hashtable);
		}

		// Token: 0x06000227 RID: 551 RVA: 0x0000886E File Offset: 0x0000786E
		public override object PerformConversion(string value, Type targetType)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06000228 RID: 552 RVA: 0x00008878 File Offset: 0x00007878
		public override object PerformConversion(IConfiguration configuration, Type targetType)
		{
			Hashtable hashtable = new Hashtable();
			string text = configuration.Attributes["keyType"];
			Type type = typeof(string);
			string text2 = configuration.Attributes["valueType"];
			Type type2 = typeof(string);
			if (text != null)
			{
				type = (Type)base.Context.Composition.PerformConversion(text, typeof(Type));
			}
			if (text2 != null)
			{
				type2 = (Type)base.Context.Composition.PerformConversion(text2, typeof(Type));
			}
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				string text3 = configuration2.Attributes["key"];
				if (text3 == null)
				{
					throw new ConverterException("You must provide a key for the dictionary entry");
				}
				Type targetType2 = type;
				if (configuration2.Attributes["keyType"] != null)
				{
					targetType2 = (Type)base.Context.Composition.PerformConversion(configuration2.Attributes["keyType"], typeof(Type));
				}
				object key = base.Context.Composition.PerformConversion(text3, targetType2);
				Type targetType3 = type2;
				if (configuration2.Attributes["valueType"] != null)
				{
					targetType3 = (Type)base.Context.Composition.PerformConversion(configuration2.Attributes["valueType"], typeof(Type));
				}
				object value;
				if (configuration2.Children.Count == 0)
				{
					value = base.Context.Composition.PerformConversion(configuration2, targetType3);
				}
				else
				{
					value = base.Context.Composition.PerformConversion(configuration2.Children[0], targetType3);
				}
				hashtable.Add(key, value);
			}
			return hashtable;
		}
	}
}
