using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x020000CD RID: 205
	public class UIContextMenuCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170003FB RID: 1019
		// (get) Token: 0x06001798 RID: 6040 RVA: 0x00098BDF File Offset: 0x00096DDF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003FC RID: 1020
		// (get) Token: 0x06001799 RID: 6041 RVA: 0x00098BE2 File Offset: 0x00096DE2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003FD RID: 1021
		// (get) Token: 0x0600179A RID: 6042 RVA: 0x00098BE5 File Offset: 0x00096DE5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ");
			}
		}

		// Token: 0x0600179B RID: 6043 RVA: 0x00098BF4 File Offset: 0x00096DF4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞ") + num])
			{
				UIContextMenu uicontextMenu = new UIContextMenu();
				base.InnerList.Add(uicontextMenu);
				uicontextMenu.a = num;
				num++;
				propertyValue.DeserializeObject(uicontextMenu);
			}
		}

		// Token: 0x0600179C RID: 6044 RVA: 0x00098C68 File Offset: 0x00096E68
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			foreach (object obj in this)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj;
				info.AddValue(uicontextMenu.Key, uicontextMenu);
			}
		}

		// Token: 0x0600179D RID: 6045 RVA: 0x00098CC4 File Offset: 0x00096EC4
		internal UIContextMenuCollection(UICommandManager commandManager)
		{
			this.a = commandManager;
		}

		// Token: 0x0600179E RID: 6046 RVA: 0x00098CD3 File Offset: 0x00096ED3
		public bool Contains(UIContextMenu contextMenu)
		{
			return base.List.Contains(contextMenu);
		}

		// Token: 0x0600179F RID: 6047 RVA: 0x00098CE1 File Offset: 0x00096EE1
		public int IndexOf(UIContextMenu contextMenu)
		{
			return base.List.IndexOf(contextMenu);
		}

		// Token: 0x170003FE RID: 1022
		public UIContextMenu this[int index]
		{
			get
			{
				return (UIContextMenu)base.List[index];
			}
		}

		// Token: 0x060017A1 RID: 6049 RVA: 0x00098D04 File Offset: 0x00096F04
		public void AddRange(UIContextMenu[] contextMenus)
		{
			foreach (UIContextMenu contextMenu in contextMenus)
			{
				this.Add(contextMenu);
			}
		}

		// Token: 0x060017A2 RID: 6050 RVA: 0x00098D2C File Offset: 0x00096F2C
		public void Add(UIContextMenu contextMenu)
		{
			if (base.List.Contains(contextMenu))
			{
				if (this.a == null || this.a.f())
				{
					return;
				}
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒾᒲᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			else
			{
				if (contextMenu.CommandManager != null && contextMenu.CommandManager != this.a)
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᒾᒲᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᓕᓘᓐᒉᓝᓘᒉᓝᓠᓘᒉᓍᓒᓏᓏᓎᓛᓎᓗᓝᒉᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
				}
				base.List.Add(contextMenu);
				return;
			}
		}

		// Token: 0x060017A3 RID: 6051 RVA: 0x00098DA0 File Offset: 0x00096FA0
		public void Remove(UIContextMenu contextMenu)
		{
			base.List.Remove(contextMenu);
		}

		// Token: 0x060017A4 RID: 6052 RVA: 0x00098DAE File Offset: 0x00096FAE
		public new void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x170003FF RID: 1023
		public UIContextMenu this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					UIContextMenu uicontextMenu = (UIContextMenu)obj;
					if (string.Compare(uicontextMenu.Key, key, true, invariantCulture) == 0)
					{
						return uicontextMenu;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060017A6 RID: 6054 RVA: 0x00098E50 File Offset: 0x00097050
		internal UIContextMenu a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UIContextMenu uicontextMenu = (UIContextMenu)obj;
				if (string.Compare(uicontextMenu.Key, A_1, true, invariantCulture) == 0)
				{
					return uicontextMenu;
				}
			}
			return null;
		}

		// Token: 0x060017A7 RID: 6055 RVA: 0x00098EC4 File Offset: 0x000970C4
		protected override void OnInsertComplete(int index, object value)
		{
			UIContextMenu a_ = (UIContextMenu)value;
			this.b();
			this.a.a(a_);
		}

		// Token: 0x060017A8 RID: 6056 RVA: 0x00098EEC File Offset: 0x000970EC
		protected override void OnRemoveComplete(int index, object value)
		{
			UIContextMenu uicontextMenu = (UIContextMenu)value;
			uicontextMenu.a = -1;
			this.a.b(uicontextMenu);
			this.b();
		}

		// Token: 0x060017A9 RID: 6057 RVA: 0x00098F19 File Offset: 0x00097119
		protected override void OnInsert(int index, object value)
		{
			this.a((UIContextMenu)value);
			base.OnInsert(index, value);
		}

		// Token: 0x060017AA RID: 6058 RVA: 0x00098F30 File Offset: 0x00097130
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UIContextMenu contextMenu = (UIContextMenu)base.List[i];
				this.Remove(contextMenu);
				i--;
			}
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x00098F70 File Offset: 0x00097170
		internal void a()
		{
			base.InnerList.Clear();
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x00098F7D File Offset: 0x0009717D
		internal void a(UIContextMenu A_1)
		{
			if (A_1.CommandManager != null && this.a != null && A_1.CommandManager != this.a)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓘᒉᓊᓍᓍᒉᓝᓑᓎᒉᒾᒲᒬᓘᓗᓝᓎᓡᓝᒶᓎᓗᓞᒉᓢᓘᓞᒉᓖᓞᓜᓝᒉᓏᓒᓛᓜᓝᒉᓛᓎᓖᓘᓟᓎᒉᓒᓝᒉᓏᓛᓘᓖᒉᓒᓝᒉᓌᓞᓛᓛᓎᓗᓝᒉᒬᓘᓖᓖᓊᓗᓍᒶᓊᓗᓊᓐᓎᓛ"));
			}
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00098FB0 File Offset: 0x000971B0
		internal void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				this[i].a = i;
			}
		}

		// Token: 0x04000942 RID: 2370
		internal UICommandManager a;
	}
}
