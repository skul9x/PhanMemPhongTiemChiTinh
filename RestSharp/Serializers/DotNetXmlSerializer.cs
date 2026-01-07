using System;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace RestSharp.Serializers
{
	// Token: 0x0200004B RID: 75
	public class DotNetXmlSerializer : ISerializer
	{
		// Token: 0x06000493 RID: 1171 RVA: 0x0000CF5A File Offset: 0x0000B15A
		public DotNetXmlSerializer()
		{
			this.ContentType = "application/xml";
			this.Encoding = Encoding.UTF8;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000CF78 File Offset: 0x0000B178
		public DotNetXmlSerializer(string @namespace) : this()
		{
			this.Namespace = @namespace;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000CF88 File Offset: 0x0000B188
		public string Serialize(object obj)
		{
			XmlSerializerNamespaces xmlSerializerNamespaces = new XmlSerializerNamespaces();
			xmlSerializerNamespaces.Add(string.Empty, this.Namespace);
			XmlSerializer xmlSerializer = new XmlSerializer(obj.GetType());
			DotNetXmlSerializer.EncodingStringWriter encodingStringWriter = new DotNetXmlSerializer.EncodingStringWriter(this.Encoding);
			xmlSerializer.Serialize(encodingStringWriter, obj, xmlSerializerNamespaces);
			return encodingStringWriter.ToString();
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000CFD3 File Offset: 0x0000B1D3
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x0000CFDB File Offset: 0x0000B1DB
		public string RootElement { get; set; }

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000CFE4 File Offset: 0x0000B1E4
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		public string Namespace { get; set; }

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000CFF5 File Offset: 0x0000B1F5
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x0000CFFD File Offset: 0x0000B1FD
		public string DateFormat { get; set; }

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000D006 File Offset: 0x0000B206
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x0000D00E File Offset: 0x0000B20E
		public string ContentType { get; set; }

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000D017 File Offset: 0x0000B217
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x0000D01F File Offset: 0x0000B21F
		public Encoding Encoding { get; set; }

		// Token: 0x0200004C RID: 76
		private class EncodingStringWriter : StringWriter
		{
			// Token: 0x060004A0 RID: 1184 RVA: 0x0000D028 File Offset: 0x0000B228
			public EncodingStringWriter(Encoding encoding)
			{
				this.encoding = encoding;
			}

			// Token: 0x17000140 RID: 320
			// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000D037 File Offset: 0x0000B237
			public override Encoding Encoding
			{
				get
				{
					return this.encoding;
				}
			}

			// Token: 0x0400015E RID: 350
			private readonly Encoding encoding;
		}
	}
}
