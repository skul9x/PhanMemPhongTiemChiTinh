using System;
using System.Drawing;
using System.Xml;
using Crownwood.Magic.Collections;
using Crownwood.Magic.Common;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200006A RID: 106
	public class RestoreContentDockingAffinity : RestoreContentState
	{
		// Token: 0x060005C0 RID: 1472 RVA: 0x0001BD61 File Offset: 0x0001AD61
		public RestoreContentDockingAffinity()
		{
			this._best = new StringCollection();
			this._next = new StringCollection();
			this._previous = new StringCollection();
			this._nextAll = new StringCollection();
			this._previousAll = new StringCollection();
		}

		// Token: 0x060005C1 RID: 1473 RVA: 0x0001BDA0 File Offset: 0x0001ADA0
		public RestoreContentDockingAffinity(Restore child, State state, Content content, StringCollection best, StringCollection next, StringCollection previous, StringCollection nextAll, StringCollection previousAll) : base(child, state, content)
		{
			this._best = best;
			this._next = next;
			this._previous = previous;
			this._nextAll = nextAll;
			this._previousAll = previousAll;
			this._size = content.DisplaySize;
			this._location = content.DisplayLocation;
		}

		// Token: 0x060005C2 RID: 1474 RVA: 0x0001BDF8 File Offset: 0x0001ADF8
		public override void PerformRestore(DockingManager dm)
		{
			int count = dm.Container.Controls.Count;
			int num = -1;
			int num2 = count;
			if (dm.InnerControl != null)
			{
				num = dm.Container.Controls.IndexOf(dm.InnerControl);
			}
			if (dm.OuterControl != null)
			{
				num2 = dm.OuterControlIndex();
			}
			int num3 = -1;
			int num4 = num2;
			int num5 = -1;
			int num6 = num2;
			for (int i = 0; i < count; i++)
			{
				Zone zone = dm.Container.Controls[i] as Zone;
				if (zone != null)
				{
					StringCollection stringCollection = ZoneHelper.ContentNames(zone);
					if (this._state == zone.State)
					{
						if (stringCollection.Contains(this._best))
						{
							if (this._child != null)
							{
								this._child.PerformRestore(zone);
							}
							else
							{
								dm.AddContentToZone(this._content, zone, 0);
							}
							return;
						}
						if (stringCollection.Contains(this._previous) && i > num3)
						{
							num3 = i;
						}
						if (stringCollection.Contains(this._next) && i < num4)
						{
							num4 = i;
						}
					}
					else
					{
						if (stringCollection.Contains(this._previousAll) && i > num5)
						{
							num5 = i;
						}
						if (stringCollection.Contains(this._nextAll) && i < num6)
						{
							num6 = i;
						}
					}
				}
			}
			dm.Container.SuspendLayout();
			Zone zone2 = dm.CreateZoneForContent(this._state);
			this._content.DisplaySize = this._size;
			this._content.DisplayLocation = this._location;
			dm.AddContentToZone(this._content, zone2, 0);
			if (num3 != -1)
			{
				if (num5 > num3)
				{
					num3 = num5;
				}
				if (num3 >= num2)
				{
					num3 = num2 - 1;
				}
				dm.Container.Controls.SetChildIndex(zone2, num3 + 1);
			}
			else
			{
				if (num6 < num4)
				{
					num4 = num6;
				}
				if (num4 <= num)
				{
					num4 = num + 1;
				}
				if (num4 > num)
				{
					dm.Container.Controls.SetChildIndex(zone2, num4);
				}
				else
				{
					dm.ReorderZoneToInnerMost(zone2);
				}
			}
			dm.Container.ResumeLayout();
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x0001BFF8 File Offset: 0x0001AFF8
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("Position");
			xmlOut.WriteAttributeString("Size", ConversionHelper.SizeToString(this._size));
			xmlOut.WriteAttributeString("Location", ConversionHelper.PointToString(this._location));
			xmlOut.WriteEndElement();
			this._best.SaveToXml("Best", xmlOut);
			this._next.SaveToXml("Next", xmlOut);
			this._previous.SaveToXml("Previous", xmlOut);
			this._nextAll.SaveToXml("NextAll", xmlOut);
			this._previousAll.SaveToXml("PreviousAll", xmlOut);
		}

		// Token: 0x060005C4 RID: 1476 RVA: 0x0001C0A0 File Offset: 0x0001B0A0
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
			this._next.LoadFromXml("Next", xmlIn);
			this._previous.LoadFromXml("Previous", xmlIn);
			this._nextAll.LoadFromXml("NextAll", xmlIn);
			this._previousAll.LoadFromXml("PreviousAll", xmlIn);
		}

		// Token: 0x04000238 RID: 568
		protected Size _size;

		// Token: 0x04000239 RID: 569
		protected Point _location;

		// Token: 0x0400023A RID: 570
		protected StringCollection _best;

		// Token: 0x0400023B RID: 571
		protected StringCollection _next;

		// Token: 0x0400023C RID: 572
		protected StringCollection _previous;

		// Token: 0x0400023D RID: 573
		protected StringCollection _nextAll;

		// Token: 0x0400023E RID: 574
		protected StringCollection _previousAll;
	}
}
