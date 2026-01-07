using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;

namespace Leadtools.Forms.Internal
{
	// Token: 0x02000020 RID: 32
	internal static class XmlHelper
	{
		// Token: 0x06000126 RID: 294 RVA: 0x00009134 File Offset: 0x00007334
		public static XmlAttribute CreateAttribute(IXPathNavigable document, string name, string value)
		{
			int a_ = 19;
			for (;;)
			{
				XmlDocument xmlDocument = document as XmlDocument;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						XmlAttribute xmlAttribute;
						return xmlAttribute;
					}
					case 1:
						goto IL_50;
					case 2:
					{
						if (true)
						{
						}
						if (xmlDocument == null)
						{
							num = 1;
							continue;
						}
						XmlAttribute xmlAttribute = xmlDocument.CreateAttribute(name);
						num = 3;
						continue;
					}
					case 3:
					{
						if (value != null)
						{
							num = 4;
							continue;
						}
						XmlAttribute xmlAttribute;
						return xmlAttribute;
					}
					case 4:
					{
						XmlAttribute xmlAttribute;
						xmlAttribute.Value = value;
						num = 0;
						continue;
					}
					}
					break;
				}
			}
			IL_50:
			throw new ArgumentException(FormsResources.GetString(FormsResources.StringName.NotXmlDocument), <Module>.a("鿺鋼鳾琀渂怄椆紈", a_));
		}

		// Token: 0x06000127 RID: 295 RVA: 0x000091E8 File Offset: 0x000073E8
		public static XmlElement CreateValueElement(IXPathNavigable document, string attributeName, string name, string value)
		{
			int a_ = 15;
			XmlDocument xmlDocument = document as XmlDocument;
			if (xmlDocument == null)
			{
				if (true)
				{
				}
				throw new ArgumentException(FormsResources.GetString(FormsResources.StringName.NotXmlDocument), <Module>.a("鏶雸飺裼鋾搀洂焄", a_));
			}
			XmlElement xmlElement = xmlDocument.CreateElement(attributeName);
			xmlElement.Attributes.Append(XmlHelper.CreateAttribute(xmlDocument, name, value));
			return xmlElement;
		}

		// Token: 0x06000128 RID: 296 RVA: 0x0000924C File Offset: 0x0000744C
		public static IList<KeyValuePair<string, string>> ReadValues(IXPathNavigable navigator, string parentAttributeName, string attributeName)
		{
			int a_ = 4;
			for (;;)
			{
				XPathNavigator xpathNavigator = navigator as XPathNavigator;
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						XPathNavigator xpathNavigator2;
						if (!xpathNavigator2.MoveToNextAttribute())
						{
							num = 12;
							continue;
						}
						List<KeyValuePair<string, string>> list;
						list.Add(new KeyValuePair<string, string>(xpathNavigator2.Name, xpathNavigator2.Value));
						num = 1;
						continue;
					}
					case 1:
						goto IL_13A;
					case 2:
					{
						XPathNavigator xpathNavigator3;
						if (xpathNavigator3 != null)
						{
							num = 5;
							continue;
						}
						List<KeyValuePair<string, string>> list;
						return list;
					}
					case 3:
					{
						XPathNavigator xpathNavigator2;
						List<KeyValuePair<string, string>> list;
						list.Add(new KeyValuePair<string, string>(xpathNavigator2.Name, xpathNavigator2.Value));
						num = 4;
						continue;
					}
					case 4:
						goto IL_13A;
					case 5:
					{
						XPathNavigator xpathNavigator3;
						XPathNodeIterator xpathNodeIterator = xpathNavigator3.Select(attributeName);
						num = 6;
						continue;
					}
					case 6:
						goto IL_F7;
					case 7:
					{
						XPathNodeIterator xpathNodeIterator;
						if (!xpathNodeIterator.MoveNext())
						{
							num = 9;
							continue;
						}
						XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
						xpathNavigator2.MoveToFirstAttribute();
						num = 8;
						continue;
					}
					case 8:
					{
						if (true)
						{
						}
						XPathNavigator xpathNavigator2;
						if (xpathNavigator2.Name != null)
						{
							num = 3;
							continue;
						}
						goto IL_13A;
					}
					case 9:
					{
						List<KeyValuePair<string, string>> list;
						return list;
					}
					case 10:
					{
						if (xpathNavigator == null)
						{
							num = 11;
							continue;
						}
						List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
						XPathNavigator xpathNavigator3 = xpathNavigator.SelectSingleNode(parentAttributeName);
						num = 2;
						continue;
					}
					case 11:
						goto IL_68;
					case 12:
						goto IL_F7;
					}
					break;
					IL_F7:
					num = 7;
					continue;
					IL_13A:
					num = 0;
				}
			}
			IL_68:
			throw new ArgumentException(FormsResources.GetString(FormsResources.StringName.NotXmlNavigator), <Module>.a("苫迭蛯鯱鏳韵賷闹軻", a_));
		}

		// Token: 0x06000129 RID: 297 RVA: 0x0000941C File Offset: 0x0000761C
		public static IList<KeyValuePair<string, string>> ReadValuesDirect(IXPathNavigable navigator, string attributeName)
		{
			int a_ = 2;
			for (;;)
			{
				XPathNavigator xpathNavigator = navigator as XPathNavigator;
				int num = 6;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						XPathNavigator xpathNavigator2;
						if (!xpathNavigator2.MoveToNextAttribute())
						{
							num = 5;
							continue;
						}
						List<KeyValuePair<string, string>> list;
						list.Add(new KeyValuePair<string, string>(xpathNavigator2.Name, xpathNavigator2.Value));
						num = 8;
						continue;
					}
					case 1:
					{
						XPathNavigator xpathNavigator2;
						if (xpathNavigator2.Name != null)
						{
							num = 2;
							continue;
						}
						goto IL_114;
					}
					case 2:
					{
						XPathNavigator xpathNavigator2;
						List<KeyValuePair<string, string>> list;
						list.Add(new KeyValuePair<string, string>(xpathNavigator2.Name, xpathNavigator2.Value));
						num = 9;
						continue;
					}
					case 3:
					{
						List<KeyValuePair<string, string>> list;
						return list;
					}
					case 4:
						goto IL_60;
					case 5:
						goto IL_D1;
					case 6:
					{
						if (xpathNavigator == null)
						{
							num = 4;
							continue;
						}
						List<KeyValuePair<string, string>> list = new List<KeyValuePair<string, string>>();
						XPathNodeIterator xpathNodeIterator = xpathNavigator.Select(attributeName);
						num = 10;
						continue;
					}
					case 7:
					{
						XPathNodeIterator xpathNodeIterator;
						if (!xpathNodeIterator.MoveNext())
						{
							num = 3;
							continue;
						}
						XPathNavigator xpathNavigator2 = xpathNodeIterator.Current;
						xpathNavigator2.MoveToFirstAttribute();
						if (true)
						{
						}
						num = 1;
						continue;
					}
					case 8:
						goto IL_114;
					case 9:
						goto IL_114;
					case 10:
						goto IL_D1;
					}
					break;
					IL_D1:
					num = 7;
					continue;
					IL_114:
					num = 0;
				}
			}
			IL_60:
			throw new ArgumentException(FormsResources.GetString(FormsResources.StringName.NotXmlNavigator), <Module>.a("蓩跫飭駯闱闳苵韷裹", a_));
		}
	}
}
