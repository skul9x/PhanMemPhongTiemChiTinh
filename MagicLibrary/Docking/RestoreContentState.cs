using System;
using System.Xml;

namespace Crownwood.Magic.Docking
{
	// Token: 0x02000067 RID: 103
	public class RestoreContentState : RestoreContent
	{
		// Token: 0x060005B1 RID: 1457 RVA: 0x0001BAE6 File Offset: 0x0001AAE6
		public RestoreContentState()
		{
		}

		// Token: 0x060005B2 RID: 1458 RVA: 0x0001BAEE File Offset: 0x0001AAEE
		public RestoreContentState(State state, Content content) : base(content)
		{
			this._state = state;
		}

		// Token: 0x060005B3 RID: 1459 RVA: 0x0001BAFE File Offset: 0x0001AAFE
		public RestoreContentState(Restore child, State state, Content content) : base(child, content)
		{
			this._state = state;
		}

		// Token: 0x060005B4 RID: 1460 RVA: 0x0001BB0F File Offset: 0x0001AB0F
		public override void PerformRestore(DockingManager dm)
		{
			dm.AddContentWithState(this._content, this._state);
		}

		// Token: 0x060005B5 RID: 1461 RVA: 0x0001BB24 File Offset: 0x0001AB24
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("State");
			xmlOut.WriteAttributeString("Value", this._state.ToString());
			xmlOut.WriteEndElement();
		}

		// Token: 0x060005B6 RID: 1462 RVA: 0x0001BB5C File Offset: 0x0001AB5C
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != "State")
			{
				throw new ArgumentException("Node 'State' expected but not found");
			}
			string attribute = xmlIn.GetAttribute(0);
			this._state = (State)Enum.Parse(typeof(State), attribute);
		}

		// Token: 0x04000233 RID: 563
		protected State _state;
	}
}
