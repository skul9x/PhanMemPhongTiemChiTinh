using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Web.Http.Routing
{
	/// <summary>Represents a route class for self-host of specified key/value pairs.</summary>
	// Token: 0x02000079 RID: 121
	public class HttpRouteValueDictionary : Dictionary<string, object>
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.HttpRouteValueDictionary" /> class.</summary>
		// Token: 0x06000298 RID: 664 RVA: 0x0000B684 File Offset: 0x00009884
		public HttpRouteValueDictionary() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.HttpRouteValueDictionary" /> class.</summary>
		/// <param name="dictionary">The dictionary.</param>
		// Token: 0x06000299 RID: 665 RVA: 0x0000B694 File Offset: 0x00009894
		public HttpRouteValueDictionary(IDictionary<string, object> dictionary) : base(StringComparer.OrdinalIgnoreCase)
		{
			if (dictionary != null)
			{
				foreach (KeyValuePair<string, object> keyValuePair in dictionary)
				{
					base.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Routing.HttpRouteValueDictionary" /> class.</summary>
		/// <param name="values">The key value.</param>
		// Token: 0x0600029A RID: 666 RVA: 0x0000B6F8 File Offset: 0x000098F8
		public HttpRouteValueDictionary(object values) : base(StringComparer.OrdinalIgnoreCase)
		{
			IDictionary<string, object> dictionary = values as IDictionary<string, object>;
			if (dictionary != null)
			{
				using (IEnumerator<KeyValuePair<string, object>> enumerator = dictionary.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						KeyValuePair<string, object> keyValuePair = enumerator.Current;
						base.Add(keyValuePair.Key, keyValuePair.Value);
					}
					return;
				}
			}
			if (values != null)
			{
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(values);
				foreach (object obj in properties)
				{
					PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
					object value = propertyDescriptor.GetValue(values);
					base.Add(propertyDescriptor.Name, value);
				}
			}
		}
	}
}
