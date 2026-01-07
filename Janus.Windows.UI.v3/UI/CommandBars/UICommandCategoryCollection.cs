using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.UI.CommandBars
{
	// Token: 0x02000025 RID: 37
	public class UICommandCategoryCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x1700014C RID: 332
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x00026288 File Offset: 0x00024488
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x0002628B File Offset: 0x0002448B
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600079E RID: 1950 RVA: 0x0002628E File Offset: 0x0002448E
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒬᓊᓝᓎᓐᓘᓛᓢ");
			}
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x0002629C File Offset: 0x0002449C
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒬᓊᓝᓎᓐᓘᓛᓢ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				UICommandCategory uicommandCategory;
				if (this.a(text))
				{
					uicommandCategory = this[text];
				}
				else
				{
					uicommandCategory = new UICommandCategory();
				}
				propertyValue.DeserializeObject(uicommandCategory);
				arrayList.Add(uicommandCategory);
				num++;
				propertyValue = reader[global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒬᓊᓝᓎᓐᓘᓛᓢ") + num];
			}
			this.Clear();
			foreach (object obj in arrayList)
			{
				UICommandCategory category = (UICommandCategory)obj;
				this.Add(category);
			}
		}

		// Token: 0x060007A0 RID: 1952 RVA: 0x000263B4 File Offset: 0x000245B4
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UICommandCategory value = (UICommandCategory)obj;
				info.AddValue(global::a.a("ᒬᓘᓖᓖᓊᓗᓍᒬᓊᓝᓎᓐᓘᓛᓢ") + num, value);
				num++;
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00026424 File Offset: 0x00024624
		internal UICommandCategoryCollection(UICommandManager manager)
		{
			this.a = manager;
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x00026434 File Offset: 0x00024634
		public void AddRange(UICommandCategory[] categories)
		{
			foreach (UICommandCategory category in categories)
			{
				this.Add(category);
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x0002645C File Offset: 0x0002465C
		public void Add(UICommandCategory category)
		{
			if (this.a(category.CategoryName))
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓌᓊᓗᒉᓗᓘᓝᒉᓑᓊᓟᓎᒉᓝᓠᓘᒉᒾᒲᒬᓘᓖᓖᓊᓗᓍᒬᓊᓝᓎᓐᓘᓛᓢᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᓝᓑᓎᒉᓜᓊᓖᓎᒉᒬᓊᓝᓎᓐᓘᓛᓢᒷᓊᓖᓎ"));
			}
			base.List.Add(category);
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x0002648C File Offset: 0x0002468C
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				UICommandCategory category = (UICommandCategory)base.List[i];
				this.Remove(category);
				i--;
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x000264CC File Offset: 0x000246CC
		public bool Contains(UICommandCategory category)
		{
			return base.List.Contains(category);
		}

		// Token: 0x1700014F RID: 335
		public UICommandCategory this[int index]
		{
			get
			{
				return (UICommandCategory)base.List[index];
			}
		}

		// Token: 0x17000150 RID: 336
		public UICommandCategory this[string categoryName]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in this)
				{
					UICommandCategory uicommandCategory = (UICommandCategory)obj;
					if (string.Compare(uicommandCategory.CategoryName, categoryName, true, invariantCulture) == 0)
					{
						return uicommandCategory;
					}
				}
				throw new ArgumentOutOfRangeException();
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00026564 File Offset: 0x00024764
		internal bool a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in this)
			{
				UICommandCategory uicommandCategory = (UICommandCategory)obj;
				if (string.Compare(uicommandCategory.CategoryName, A_1, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x000265D4 File Offset: 0x000247D4
		public void Remove(UICommandCategory category)
		{
			base.List.Remove(category);
		}

		// Token: 0x0400020D RID: 525
		internal UICommandManager a;
	}
}
