using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.Tab
{
	// Token: 0x020000B4 RID: 180
	public class UITabPageCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x170003AD RID: 941
		// (get) Token: 0x060015B0 RID: 5552 RVA: 0x00088D6A File Offset: 0x00086F6A
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x060015B1 RID: 5553 RVA: 0x00088D6D File Offset: 0x00086F6D
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x060015B2 RID: 5554 RVA: 0x00088D70 File Offset: 0x00086F70
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒽᓊᓋᒹᓊᓐᓎ");
			}
		}

		// Token: 0x060015B3 RID: 5555 RVA: 0x00088D7C File Offset: 0x00086F7C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			for (PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋᒹᓊᓐᓎ") + num]; propertyValue != null; propertyValue = reader[global::a.a("ᒽᓊᓋᒹᓊᓐᓎ") + num])
			{
				UITabPage uitabPage = new UITabPage();
				base.InnerList.Add(uitabPage);
				uitabPage.a = num;
				num++;
				propertyValue.DeserializeObject(uitabPage);
			}
		}

		// Token: 0x060015B4 RID: 5556 RVA: 0x00088DF0 File Offset: 0x00086FF0
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UITabPage value = (UITabPage)obj;
				info.AddValue(global::a.a("ᒽᓊᓋᒹᓊᓐᓎ") + num, value);
				num++;
			}
		}

		// Token: 0x060015B5 RID: 5557 RVA: 0x00088E60 File Offset: 0x00087060
		internal UITabPageCollection(UITab tabControl)
		{
			this.a = tabControl;
		}

		// Token: 0x060015B6 RID: 5558 RVA: 0x00088E70 File Offset: 0x00087070
		public void AddRange(UITabPage[] tabPages)
		{
			if (tabPages != null)
			{
				foreach (UITabPage value in tabPages)
				{
					base.List.Add(value);
				}
			}
		}

		// Token: 0x060015B7 RID: 5559 RVA: 0x00088EA4 File Offset: 0x000870A4
		public new void Clear()
		{
			for (int i = 0; i < base.Count; i++)
			{
				UITabPage tabPage = (UITabPage)base.List[i];
				this.Remove(tabPage);
				i--;
			}
		}

		// Token: 0x060015B8 RID: 5560 RVA: 0x00088EDF File Offset: 0x000870DF
		internal void a()
		{
			base.InnerList.Clear();
		}

		// Token: 0x060015B9 RID: 5561 RVA: 0x00088EEC File Offset: 0x000870EC
		public void Add(UITabPage tabPage)
		{
			base.List.Add(tabPage);
		}

		// Token: 0x060015BA RID: 5562 RVA: 0x00088EFB File Offset: 0x000870FB
		public void Remove(UITabPage tabPage)
		{
			if (base.List.Contains(tabPage))
			{
				base.List.Remove(tabPage);
			}
		}

		// Token: 0x060015BB RID: 5563 RVA: 0x00088F17 File Offset: 0x00087117
		public bool Contains(UITabPage tabPage)
		{
			return base.List.Contains(tabPage);
		}

		// Token: 0x060015BC RID: 5564 RVA: 0x00088F28 File Offset: 0x00087128
		internal UITabPage a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				UITabPage uitabPage = (UITabPage)obj;
				if (string.Compare(uitabPage.Name, A_1, true, invariantCulture) == 0)
				{
					return uitabPage;
				}
			}
			return null;
		}

		// Token: 0x060015BD RID: 5565 RVA: 0x00088F9C File Offset: 0x0008719C
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UITabPage uitabPage = (UITabPage)obj;
				if (string.Compare(uitabPage.Key, key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060015BE RID: 5566 RVA: 0x0008900C File Offset: 0x0008720C
		public void Insert(int index, UITabPage tabPage)
		{
			if (this.Contains(tabPage))
			{
				this.Remove(tabPage);
			}
			if (index >= base.List.Count)
			{
				this.Add(tabPage);
				return;
			}
			base.List.Insert(index, tabPage);
		}

		// Token: 0x170003B0 RID: 944
		public UITabPage this[int index]
		{
			get
			{
				return (UITabPage)base.List[index];
			}
		}

		// Token: 0x170003B1 RID: 945
		public UITabPage this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					UITabPage uitabPage = (UITabPage)obj;
					if (string.Compare(uitabPage.Key, key, true, invariantCulture) == 0)
					{
						return uitabPage;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x060015C1 RID: 5569 RVA: 0x000890E4 File Offset: 0x000872E4
		protected override void OnInsertComplete(int index, object value)
		{
			UITabPage uitabPage = (UITabPage)value;
			uitabPage.a(this);
			this.b();
			this.a.a(uitabPage);
			this.c();
		}

		// Token: 0x060015C2 RID: 5570 RVA: 0x00089118 File Offset: 0x00087318
		protected override void OnRemoveComplete(int index, object value)
		{
			UITabPage uitabPage = (UITabPage)value;
			this.b();
			uitabPage.a(null);
			this.a.c(uitabPage);
			uitabPage.a = -1;
			this.c();
		}

		// Token: 0x060015C3 RID: 5571 RVA: 0x00089154 File Offset: 0x00087354
		internal void b()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UITabPage uitabPage = (UITabPage)base.List[i];
				uitabPage.a = i;
			}
		}

		// Token: 0x060015C4 RID: 5572 RVA: 0x00089190 File Offset: 0x00087390
		private void c()
		{
			this.a.h();
		}

		// Token: 0x04000842 RID: 2114
		internal UITab a;
	}
}
