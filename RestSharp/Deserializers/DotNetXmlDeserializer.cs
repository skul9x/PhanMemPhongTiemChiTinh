using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace RestSharp.Deserializers
{
	// Token: 0x0200001E RID: 30
	public class DotNetXmlDeserializer : IDeserializer
	{
		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000118 RID: 280 RVA: 0x00004833 File Offset: 0x00002A33
		// (set) Token: 0x06000119 RID: 281 RVA: 0x0000483B File Offset: 0x00002A3B
		public string DateFormat { get; set; }

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600011A RID: 282 RVA: 0x00004844 File Offset: 0x00002A44
		// (set) Token: 0x0600011B RID: 283 RVA: 0x0000484C File Offset: 0x00002A4C
		public string Namespace { get; set; }

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600011C RID: 284 RVA: 0x00004855 File Offset: 0x00002A55
		// (set) Token: 0x0600011D RID: 285 RVA: 0x0000485D File Offset: 0x00002A5D
		public string RootElement { get; set; }

		// Token: 0x0600011E RID: 286 RVA: 0x00004868 File Offset: 0x00002A68
		public T Deserialize<T>(IRestResponse response)
		{
			if (string.IsNullOrEmpty(response.Content))
			{
				return default(T);
			}
			T result;
			using (MemoryStream memoryStream = new MemoryStream(Encoding.UTF8.GetBytes(response.Content)))
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				result = (T)((object)xmlSerializer.Deserialize(memoryStream));
			}
			return result;
		}
	}
}
