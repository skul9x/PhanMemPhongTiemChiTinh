using System;
using System.Collections;
using System.Globalization;
using System.Text;
using System.Xml;

namespace SubSonic.Parser
{
	/// <summary>
	/// Some of this code was initially published on http://www.phdcc.com/xml2json.htm - thanks for your hard work!
	/// </summary>
	// Token: 0x02000095 RID: 149
	public class XmlToJSONParser
	{
		/// <summary>
		/// XMLs to JSON.
		/// </summary>
		/// <param name="xmlDoc">The XML doc.</param>
		/// <returns></returns>
		// Token: 0x06000824 RID: 2084 RVA: 0x00025BE8 File Offset: 0x00023DE8
		public static string XmlToJSON(XmlDocument xmlDoc)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("{ ");
			XmlToJSONParser.XmlToJSONnode(stringBuilder, xmlDoc.DocumentElement, true);
			stringBuilder.Append("}");
			return stringBuilder.ToString();
		}

		/// <summary>
		/// XmlToJSONnode:  Output an XmlElement, possibly as part of a higher array
		/// </summary>
		/// <param name="sbJSON">The sb JSON.</param>
		/// <param name="node">The node.</param>
		/// <param name="showNodeName">if set to <c>true</c> [show node name].</param>
		// Token: 0x06000825 RID: 2085 RVA: 0x00025C28 File Offset: 0x00023E28
		private static void XmlToJSONnode(StringBuilder sbJSON, XmlNode node, bool showNodeName)
		{
			if (showNodeName)
			{
				sbJSON.Append(node.Name + ": ");
			}
			sbJSON.Append("{");
			SortedList sortedList = new SortedList();
			if (node.Attributes != null)
			{
				foreach (object obj in node.Attributes)
				{
					XmlAttribute xmlAttribute = (XmlAttribute)obj;
					XmlToJSONParser.StoreChildNode(sortedList, xmlAttribute.Name, xmlAttribute.InnerText);
				}
			}
			foreach (object obj2 in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj2;
				if (xmlNode is XmlText)
				{
					XmlToJSONParser.StoreChildNode(sortedList, "value", xmlNode.InnerText);
				}
				else if (xmlNode is XmlElement)
				{
					XmlToJSONParser.StoreChildNode(sortedList, xmlNode.Name, xmlNode);
				}
			}
			foreach (object obj3 in sortedList.Keys)
			{
				string text = (string)obj3;
				ArrayList arrayList = (ArrayList)sortedList[text];
				if (arrayList.Count == 1)
				{
					XmlToJSONParser.OutputNode(text, arrayList[0], sbJSON, true);
				}
				else
				{
					sbJSON.Append(text + ": [ ");
					foreach (object alChild in arrayList)
					{
						XmlToJSONParser.OutputNode(text, alChild, sbJSON, false);
					}
					sbJSON.Remove(sbJSON.Length - 2, 2);
					sbJSON.Append(" ], ");
				}
			}
			sbJSON.Remove(sbJSON.Length - 2, 2);
			sbJSON.Append(" }");
		}

		/// <summary>
		/// StoreChildNode: Store data associated with each nodeName
		/// so that we know whether the nodeName is an array or not.
		/// </summary>
		/// <param name="childNodeNames">The child node names.</param>
		/// <param name="nodeName">Name of the node.</param>
		/// <param name="nodeValue">The node value.</param>
		// Token: 0x06000826 RID: 2086 RVA: 0x00025E4C File Offset: 0x0002404C
		private static void StoreChildNode(IDictionary childNodeNames, string nodeName, object nodeValue)
		{
			if (nodeValue is XmlElement)
			{
				XmlNode xmlNode = (XmlNode)nodeValue;
				if (xmlNode.Attributes.Count == 0)
				{
					XmlNodeList childNodes = xmlNode.ChildNodes;
					if (childNodes.Count == 0)
					{
						nodeValue = null;
					}
					else if (childNodes.Count == 1 && childNodes[0] is XmlText)
					{
						nodeValue = childNodes[0].InnerText;
					}
				}
			}
			object obj = childNodeNames[nodeName];
			ArrayList arrayList;
			if (obj == null)
			{
				arrayList = new ArrayList();
				childNodeNames[nodeName] = arrayList;
			}
			else
			{
				arrayList = (ArrayList)obj;
			}
			arrayList.Add(nodeValue);
		}

		/// <summary>
		/// Outputs the node.
		/// </summary>
		/// <param name="childname">The childname.</param>
		/// <param name="alChild">The al child.</param>
		/// <param name="sbJSON">The sb JSON.</param>
		/// <param name="showNodeName">if set to <c>true</c> [show node name].</param>
		// Token: 0x06000827 RID: 2087 RVA: 0x00025ED8 File Offset: 0x000240D8
		private static void OutputNode(string childname, object alChild, StringBuilder sbJSON, bool showNodeName)
		{
			if (alChild == null)
			{
				if (showNodeName)
				{
					sbJSON.Append(XmlToJSONParser.SafeJSON(childname) + ": ");
				}
				sbJSON.Append("null");
			}
			else if (alChild is string)
			{
				if (showNodeName)
				{
					sbJSON.Append(XmlToJSONParser.SafeJSON(childname) + ": ");
				}
				string text = (string)alChild;
				text = text.Trim();
				sbJSON.Append(XmlToJSONParser.SafeJSON(text));
			}
			else
			{
				XmlToJSONParser.XmlToJSONnode(sbJSON, (XmlElement)alChild, showNodeName);
			}
			sbJSON.Append(", ");
		}

		/// <summary>
		/// make the json string safe for delivery across the wire
		/// </summary>
		/// <param name="s">The s.</param>
		/// <returns></returns>
		// Token: 0x06000828 RID: 2088 RVA: 0x00025F68 File Offset: 0x00024168
		public static string SafeJSON(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return "\"\"";
			}
			int length = s.Length;
			StringBuilder stringBuilder = new StringBuilder(length + 4);
			stringBuilder.Append('"');
			for (int i = 0; i < length; i++)
			{
				char c = s[i];
				if (c == '\\' || c == '"' || c == '>')
				{
					stringBuilder.Append('\\');
					stringBuilder.Append(c);
				}
				else if (c == '\b')
				{
					stringBuilder.Append("\\b");
				}
				else if (c == '\t')
				{
					stringBuilder.Append("\\t");
				}
				else if (c == '\n')
				{
					stringBuilder.Append("\\n");
				}
				else if (c == '\f')
				{
					stringBuilder.Append("\\f");
				}
				else if (c == '\r')
				{
					stringBuilder.Append("\\r");
				}
				else if (c < ' ')
				{
					string s2 = new string(c, 1);
					string text = "000" + int.Parse(s2, NumberStyles.HexNumber);
					stringBuilder.Append("\\u" + text.Substring(text.Length - 4));
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			stringBuilder.Append('"');
			return stringBuilder.ToString();
		}
	}
}
