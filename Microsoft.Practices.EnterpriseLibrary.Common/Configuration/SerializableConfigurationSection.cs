using System;
using System.Configuration;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Microsoft.Practices.EnterpriseLibrary.Common.Configuration
{
	// Token: 0x0200001B RID: 27
	public class SerializableConfigurationSection : ConfigurationSection, IXmlSerializable
	{
		// Token: 0x060000B0 RID: 176 RVA: 0x00003548 File Offset: 0x00002548
		public XmlSchema GetSchema()
		{
			return null;
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x0000354B File Offset: 0x0000254B
		public void ReadXml(XmlReader reader)
		{
			reader.Read();
			this.DeserializeSection(reader);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x0000355C File Offset: 0x0000255C
		public void WriteXml(XmlWriter writer)
		{
			string data = this.SerializeSection(this, "SerializableConfigurationSection", ConfigurationSaveMode.Full);
			writer.WriteRaw(data);
		}
	}
}
