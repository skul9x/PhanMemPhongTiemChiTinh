using System;
using System.Xml;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200006C RID: 108
	public class RestoreZoneAffinity : RestoreContent
	{
		// Token: 0x060005CA RID: 1482 RVA: 0x0001C3FF File Offset: 0x0001B3FF
		public RestoreZoneAffinity()
		{
			this._space = 50m;
			this._best = new StringCollection();
			this._next = new StringCollection();
			this._previous = new StringCollection();
		}

		// Token: 0x060005CB RID: 1483 RVA: 0x0001C438 File Offset: 0x0001B438
		public RestoreZoneAffinity(Restore child, Content content, StringCollection best, StringCollection next, StringCollection previous) : base(child, content)
		{
			this._best = best;
			this._next = next;
			this._previous = previous;
			if (content.Visible)
			{
				this._space = content.ParentWindowContent.ZoneArea;
			}
			else
			{
				this._space = 50m;
			}
		}

		// Token: 0x060005CC RID: 1484 RVA: 0x0001C48C File Offset: 0x0001B48C
		public override void PerformRestore(Zone z)
		{
			int count = z.Windows.Count;
			int num = -1;
			int num2 = count;
			for (int i = 0; i < count; i++)
			{
				WindowContent windowContent = z.Windows[i] as WindowContent;
				if (windowContent != null)
				{
					if (windowContent.Contents.Contains(this._best))
					{
						if (this._child == null)
						{
							windowContent.Contents.Add(this._content);
						}
						else
						{
							this._child.PerformRestore(windowContent);
						}
						return;
					}
					if (windowContent.Contents.Contains(this._previous) && i > num)
					{
						num = i;
					}
					if (windowContent.Contents.Contains(this._next) && i < num2)
					{
						num2 = i;
					}
				}
			}
			Window window = z.DockingManager.CreateWindowForContent(this._content);
			ZoneSequence zoneSequence = z as ZoneSequence;
			if (zoneSequence != null)
			{
				zoneSequence.SuppressReposition();
			}
			if (num >= 0)
			{
				z.Windows.Insert(num + 1, window);
			}
			else
			{
				z.Windows.Insert(num2, window);
			}
			if (zoneSequence != null)
			{
				zoneSequence.ModifyWindowSpace(window, this._space);
				return;
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x0001C5A8 File Offset: 0x0001B5A8
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			xmlOut.WriteStartElement("Space");
			xmlOut.WriteAttributeString("Value", this._space.ToString());
			xmlOut.WriteEndElement();
			this._best.SaveToXml("Best", xmlOut);
			this._next.SaveToXml("Next", xmlOut);
			this._previous.SaveToXml("Previous", xmlOut);
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x0001C618 File Offset: 0x0001B618
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			if (!xmlIn.Read())
			{
				throw new ArgumentException("Could not read in next expected node");
			}
			if (xmlIn.Name != "Space")
			{
				throw new ArgumentException("Node 'Space' expected but not found");
			}
			string attribute = xmlIn.GetAttribute(0);
			this._space = decimal.Parse(attribute);
			this._best.LoadFromXml("Best", xmlIn);
			this._next.LoadFromXml("Next", xmlIn);
			this._previous.LoadFromXml("Previous", xmlIn);
		}

		// Token: 0x04000243 RID: 579
		protected decimal _space;

		// Token: 0x04000244 RID: 580
		protected StringCollection _best;

		// Token: 0x04000245 RID: 581
		protected StringCollection _next;

		// Token: 0x04000246 RID: 582
		protected StringCollection _previous;
	}
}
