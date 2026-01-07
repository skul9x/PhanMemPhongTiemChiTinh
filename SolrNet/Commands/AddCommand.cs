using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Linq;

namespace SolrNet.Commands
{
	// Token: 0x020000F9 RID: 249
	public class AddCommand<T> : ISolrCommand
	{
		// Token: 0x0600051A RID: 1306 RVA: 0x000128DA File Offset: 0x00010ADA
		public AddCommand(IEnumerable<KeyValuePair<T, double?>> documents, ISolrDocumentSerializer<T> serializer, AddParameters parameters)
		{
			this.documents = documents;
			this.documentSerializer = serializer;
			this.parameters = parameters;
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x00012908 File Offset: 0x00010B08
		public string ConvertToXml()
		{
			XElement xelement = new XElement("add");
			if (this.parameters != null)
			{
				if (this.parameters.CommitWithin != null)
				{
					XAttribute content = new XAttribute("commitWithin", this.parameters.CommitWithin.Value.ToString(CultureInfo.InvariantCulture));
					xelement.Add(content);
				}
				if (this.parameters.Overwrite != null)
				{
					XAttribute content2 = new XAttribute("overwrite", this.parameters.Overwrite.Value.ToString().ToLowerInvariant());
					xelement.Add(content2);
				}
			}
			foreach (KeyValuePair<T, double?> keyValuePair in this.documents)
			{
				XElement content3 = this.documentSerializer.Serialize(keyValuePair.Key, keyValuePair.Value);
				xelement.Add(content3);
			}
			return xelement.ToString(SaveOptions.DisableFormatting);
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x00012A6C File Offset: 0x00010C6C
		public string Execute(ISolrConnection connection)
		{
			string s = this.ConvertToXml();
			return connection.Post("/update", s);
		}

		// Token: 0x040001E8 RID: 488
		private readonly IEnumerable<KeyValuePair<T, double?>> documents = new List<KeyValuePair<T, double?>>();

		// Token: 0x040001E9 RID: 489
		private readonly ISolrDocumentSerializer<T> documentSerializer;

		// Token: 0x040001EA RID: 490
		private readonly AddParameters parameters;
	}
}
