using System;
using System.Drawing;
using System.Windows.Forms;
using System.Xml;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200006B RID: 107
	public class RestoreContentFloatingAffinity : RestoreContentState
	{
		// Token: 0x060005C5 RID: 1477 RVA: 0x0001C162 File Offset: 0x0001B162
		public RestoreContentFloatingAffinity()
		{
			this._best = new StringCollection();
			this._associates = new StringCollection();
		}

		// Token: 0x060005C6 RID: 1478 RVA: 0x0001C180 File Offset: 0x0001B180
		public RestoreContentFloatingAffinity(Restore child, State state, Content content, StringCollection best, StringCollection associates) : base(child, state, content)
		{
			this._best = best;
			this._associates = associates;
			this._size = content.DisplaySize;
			this._location = content.DisplayLocation;
			if (this._best.Contains(content.Title))
			{
				this._best.Remove(content.Title);
			}
			if (this._associates.Contains(content.Title))
			{
				this._associates.Remove(content.Title);
			}
		}

		// Token: 0x060005C7 RID: 1479 RVA: 0x0001C208 File Offset: 0x0001B208
		public override void PerformRestore(DockingManager dm)
		{
			Form[] ownedForms = dm.Container.FindForm().OwnedForms;
			FloatingForm floatingForm = null;
			foreach (Form form in ownedForms)
			{
				FloatingForm floatingForm2 = form as FloatingForm;
				if (floatingForm2 != null && ZoneHelper.ContentNames(floatingForm2.Zone).Contains(this._best))
				{
					floatingForm = floatingForm2;
					break;
				}
			}
			if (floatingForm == null)
			{
				foreach (Form form2 in ownedForms)
				{
					FloatingForm floatingForm3 = form2 as FloatingForm;
					if (floatingForm3 != null && ZoneHelper.ContentNames(floatingForm3.Zone).Contains(this._associates))
					{
						floatingForm = floatingForm3;
						break;
					}
				}
			}
			if (floatingForm != null)
			{
				this._child.PerformRestore(floatingForm.Zone);
			}
			else
			{
				this._content.DisplayLocation = this._location;
				this._content.DisplaySize = this._size;
				dm.AddContentWithState(this._content, State.Floating);
			}
		}

		// Token: 0x060005C8 RID: 1480 RVA: 0x0001C2FC File Offset: 0x0001B2FC
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("Position");
			xmlOut.WriteAttributeString("Size", ConversionHelper.SizeToString(this._size));
			xmlOut.WriteAttributeString("Location", ConversionHelper.PointToString(this._location));
			xmlOut.WriteEndElement();
			this._best.SaveToXml("Best", xmlOut);
			this._associates.SaveToXml("Associates", xmlOut);
		}

		// Token: 0x060005C9 RID: 1481 RVA: 0x0001C370 File Offset: 0x0001B370
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != "Position")
			{
				throw new ArgumentException("Node 'Position' expected but not found");
			}
			string attribute = xmlIn.GetAttribute(0);
			string attribute2 = xmlIn.GetAttribute(1);
			this._size = ConversionHelper.StringToSize(attribute);
			this._location = ConversionHelper.StringToPoint(attribute2);
			this._best.LoadFromXml("Best", xmlIn);
			this._associates.LoadFromXml("Associates", xmlIn);
		}

		// Token: 0x0400023F RID: 575
		protected Size _size;

		// Token: 0x04000240 RID: 576
		protected Point _location;

		// Token: 0x04000241 RID: 577
		protected StringCollection _best;

		// Token: 0x04000242 RID: 578
		protected StringCollection _associates;
	}
}
