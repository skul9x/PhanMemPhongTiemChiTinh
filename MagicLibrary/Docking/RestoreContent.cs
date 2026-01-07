using System;
using System.Xml;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000066 RID: 102
	public class RestoreContent : Restore
	{
		// Token: 0x060005AB RID: 1451 RVA: 0x0001B9F1 File Offset: 0x0001A9F1
		public RestoreContent()
		{
			this._title = "";
			this._content = null;
		}

		// Token: 0x060005AC RID: 1452 RVA: 0x0001BA0B File Offset: 0x0001AA0B
		public RestoreContent(Content content)
		{
			this._title = content.Title;
			this._content = content;
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x0001BA26 File Offset: 0x0001AA26
		public RestoreContent(Restore child, Content content) : base(child)
		{
			this._title = content.Title;
			this._content = content;
		}

		// Token: 0x060005AE RID: 1454 RVA: 0x0001BA42 File Offset: 0x0001AA42
		public override void Reconnect(DockingManager dm)
		{
			this._content = dm.Contents[this._title];
			base.Reconnect(dm);
		}

		// Token: 0x060005AF RID: 1455 RVA: 0x0001BA62 File Offset: 0x0001AA62
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("Content");
			xmlOut.WriteAttributeString("Name", this._content.Title);
			xmlOut.WriteEndElement();
		}

		// Token: 0x060005B0 RID: 1456 RVA: 0x0001BA94 File Offset: 0x0001AA94
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != "Content")
			{
				throw new ArgumentException("Node 'Content' expected but not found");
			}
			this._title = xmlIn.GetAttribute(0);
		}

		// Token: 0x04000231 RID: 561
		protected string _title;

		// Token: 0x04000232 RID: 562
		protected Content _content;
	}
}
