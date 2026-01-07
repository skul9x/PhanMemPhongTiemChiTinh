using System;
using System.Collections.Specialized;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability
{
	// Token: 0x0200006E RID: 110
	public static class CustomDataWmiMapperHelper
	{
		// Token: 0x060002D7 RID: 727 RVA: 0x00008500 File Offset: 0x00007500
		public static string[] GenerateAttributesArray(NameValueCollection attributes)
		{
			string[] array = new string[attributes.Count];
			int num = 0;
			foreach (string text in attributes.AllKeys)
			{
				array[num++] = KeyValuePairEncoder.EncodeKeyValuePair(text, attributes.Get(text));
			}
			return array;
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00008550 File Offset: 0x00007550
		public static NameValueCollection GenerateAttributesCollection(string[] attributes)
		{
			NameValueCollection nameValueCollection = new NameValueCollection(attributes.Length);
			foreach (string keyValue in attributes)
			{
				string name;
				string value;
				KeyValuePairParser.DecodeKeyValuePair(keyValue, out name, out value);
				nameValueCollection.Add(name, value);
			}
			return nameValueCollection;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00008598 File Offset: 0x00007598
		public static void UpdateAttributes(string[] encodedAttributes, NameValueCollection attributes)
		{
			attributes.Clear();
			NameValueCollection nameValueCollection = CustomDataWmiMapperHelper.GenerateAttributesCollection(encodedAttributes);
			foreach (object obj in nameValueCollection.Keys)
			{
				string name = (string)obj;
				attributes.Add(name, nameValueCollection[name]);
			}
		}
	}
}
