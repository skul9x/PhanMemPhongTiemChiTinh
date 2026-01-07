using System;
using System.Xml;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000065 RID: 101
	public class Restore
	{
		// Token: 0x0600059D RID: 1437 RVA: 0x0001B841 File Offset: 0x0001A841
		public Restore()
		{
			this._child = null;
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x0001B850 File Offset: 0x0001A850
		public Restore(Restore child)
		{
			this._child = child;
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600059F RID: 1439 RVA: 0x0001B860 File Offset: 0x0001A860
		// (set) Token: 0x060005A0 RID: 1440 RVA: 0x0001B877 File Offset: 0x0001A877
		public Restore Child
		{
			get
			{
				return this._child;
			}
			set
			{
				this._child = value;
			}
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0001B880 File Offset: 0x0001A880
		public virtual void PerformRestore(DockingManager dm)
		{
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x0001B883 File Offset: 0x0001A883
		public virtual void PerformRestore(Window w)
		{
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x0001B886 File Offset: 0x0001A886
		public virtual void PerformRestore(Zone z)
		{
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x0001B889 File Offset: 0x0001A889
		public virtual void PerformRestore()
		{
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x0001B88C File Offset: 0x0001A88C
		public virtual void Reconnect(DockingManager dm)
		{
			if (this._child != null)
			{
				this._child.Reconnect(dm);
			}
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x0001B8A4 File Offset: 0x0001A8A4
		public virtual void SaveToXml(XmlTextWriter xmlOut)
		{
			xmlOut.WriteAttributeString("Type", base.GetType().ToString());
			this.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("Child");
			if (this._child == null)
			{
				xmlOut.WriteAttributeString("Type", "null");
			}
			else
			{
				this._child.SaveToXml(xmlOut);
			}
			xmlOut.WriteEndElement();
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0001B908 File Offset: 0x0001A908
		public virtual void LoadFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			this.LoadInternalFromXml(xmlIn, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != "Child")
			{
				throw new ArgumentException("Node 'Child' expected but not found");
			}
			string attribute = xmlIn.GetAttribute(0);
			if (attribute != "null")
			{
				this._child = Restore.CreateFromXml(xmlIn, false, formatVersion);
			}
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.NodeType != XmlNodeType.EndElement)
			{
				throw new ArgumentException("EndElement expected but not found");
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x0001B998 File Offset: 0x0001A998
		public virtual void SaveInternalToXml(XmlTextWriter xmlOut)
		{
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x0001B99B File Offset: 0x0001A99B
		public virtual void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x0001B9A0 File Offset: 0x0001A9A0
		public static Restore CreateFromXml(XmlTextReader xmlIn, bool readIn, int formatVersion)
		{
			if (readIn && !xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			string attribute = xmlIn.GetAttribute(0);
			Type type = Type.GetType(attribute);
			Restore restore = type.Assembly.CreateInstance(attribute) as Restore;
			restore.LoadFromXml(xmlIn, formatVersion);
			return restore;
		}

		// Token: 0x04000230 RID: 560
		protected Restore _child;
	}
}
