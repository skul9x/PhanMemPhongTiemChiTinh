using System;
using System.Configuration;
using System.Xml;
using Microsoft.Practices.EnterpriseLibrary.Common.Properties;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x02000077 RID: 119
	public class NameTypeConfigurationElementCollection<T, TCustomElementData> : PolymorphicConfigurationElementCollection<T> where T : NameTypeConfigurationElement, new() where TCustomElementData : T, new()
	{
		// Token: 0x06000318 RID: 792 RVA: 0x00008EB8 File Offset: 0x00007EB8
		protected override Type RetrieveConfigurationElementType(XmlReader reader)
		{
			Type type = null;
			if (reader.AttributeCount > 0)
			{
				bool flag = reader.MoveToFirstAttribute();
				while (flag)
				{
					if ("type".Equals(reader.Name))
					{
						Type type2 = Type.GetType(reader.Value, false);
						if (type2 == null)
						{
							type = typeof(TCustomElementData);
							break;
						}
						Attribute customAttribute = Attribute.GetCustomAttribute(type2, typeof(ConfigurationElementTypeAttribute));
						if (customAttribute == null)
						{
							throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNoConfigurationElementAttribute, new object[]
							{
								type2.Name
							}));
						}
						type = ((ConfigurationElementTypeAttribute)customAttribute).ConfigurationType;
						break;
					}
					else
					{
						flag = reader.MoveToNextAttribute();
					}
				}
				if (type == null)
				{
					throw new ConfigurationErrorsException(string.Format(Resources.Culture, Resources.ExceptionNoTypeAttribute, new object[]
					{
						reader.Name
					}));
				}
				reader.MoveToElement();
			}
			return type;
		}

		// Token: 0x040000DD RID: 221
		private const string typeAttribute = "type";
	}
}
