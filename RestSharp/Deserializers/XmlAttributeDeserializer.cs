using System;
using System.Reflection;
using System.Xml.Linq;
using RestSharp.Extensions;

namespace RestSharp.Deserializers
{
	// Token: 0x02000021 RID: 33
	public class XmlAttributeDeserializer : XmlDeserializer
	{
		// Token: 0x0600014A RID: 330 RVA: 0x00005D54 File Offset: 0x00003F54
		protected override object GetValueFromXml(XElement root, XName name, PropertyInfo prop)
		{
			bool flag = false;
			DeserializeAsAttribute attribute = prop.GetAttribute<DeserializeAsAttribute>();
			if (attribute != null)
			{
				string name2 = attribute.Name;
				name = ((name2 != null) ? name2 : name);
				flag = attribute.Attribute;
			}
			if (flag)
			{
				XAttribute attributeByName = this.GetAttributeByName(root, name);
				if (attributeByName != null)
				{
					return attributeByName.Value;
				}
			}
			return base.GetValueFromXml(root, name, prop);
		}
	}
}
