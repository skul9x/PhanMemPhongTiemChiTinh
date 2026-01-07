using System;
using System.Xml;
using Crownwood.Magic.Collections;

namespace Crownwood.Magic.Docking
{
	// Token: 0x0200006D RID: 109
	public class RestoreWindowContent : RestoreContent
	{
		// Token: 0x060005CF RID: 1487 RVA: 0x0001C6A4 File Offset: 0x0001B6A4
		public RestoreWindowContent()
		{
			this._selected = false;
			this._next = new StringCollection();
			this._previous = new StringCollection();
		}

		// Token: 0x060005D0 RID: 1488 RVA: 0x0001C6C9 File Offset: 0x0001B6C9
		public RestoreWindowContent(Restore child, Content content, StringCollection next, StringCollection previous, bool selected) : base(child, content)
		{
			this._selected = selected;
			this._next = next;
			this._previous = previous;
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x0001C6EC File Offset: 0x0001B6EC
		public override void PerformRestore(Window w)
		{
			WindowContent windowContent = w as WindowContent;
			int num = -1;
			foreach (object obj in this._previous)
			{
				string text = (string)obj;
				if (windowContent.Contents.Contains(text))
				{
					int num2 = windowContent.Contents.IndexOf(windowContent.Contents[text]);
					if (num2 > num)
					{
						num = num2;
					}
				}
			}
			if (num >= 0)
			{
				windowContent.Contents.Insert(num + 1, this._content);
			}
			else
			{
				num = windowContent.Contents.Count;
				foreach (object obj2 in this._next)
				{
					string text2 = (string)obj2;
					if (windowContent.Contents.Contains(text2))
					{
						int num3 = windowContent.Contents.IndexOf(windowContent.Contents[text2]);
						if (num3 < num)
						{
							num = num3;
						}
					}
				}
				windowContent.Contents.Insert(num, this._content);
			}
			if (this._selected)
			{
				this._content.BringToFront();
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x0001C85C File Offset: 0x0001B85C
		public override void SaveInternalToXml(XmlTextWriter xmlOut)
		{
			base.SaveInternalToXml(xmlOut);
			this._next.SaveToXml("Next", xmlOut);
			this._previous.SaveToXml("Previous", xmlOut);
			xmlOut.WriteStartElement("Selected");
			xmlOut.WriteAttributeString("Value", this._selected.ToString());
			xmlOut.WriteEndElement();
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x0001C8BC File Offset: 0x0001B8BC
		public override void LoadInternalFromXml(XmlTextReader xmlIn, int formatVersion)
		{
			base.LoadInternalFromXml(xmlIn, formatVersion);
			this._next.LoadFromXml("Next", xmlIn);
			this._previous.LoadFromXml("Previous", xmlIn);
			if (formatVersion >= 4)
			{
				if (!xmlIn.Read())
				{
					throw new ArgumentException("Could not read in next expected node");
				}
				if (xmlIn.Name != "Selected")
				{
					throw new ArgumentException("Node 'Selected' expected but not found");
				}
				this._selected = Convert.ToBoolean(xmlIn.GetAttribute(0));
			}
		}

		// Token: 0x04000247 RID: 583
		protected bool _selected;

		// Token: 0x04000248 RID: 584
		protected StringCollection _next;

		// Token: 0x04000249 RID: 585
		protected StringCollection _previous;
	}
}
