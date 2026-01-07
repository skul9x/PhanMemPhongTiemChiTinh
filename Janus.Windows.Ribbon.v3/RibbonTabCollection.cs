using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000036 RID: 54
	public class RibbonTabCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x0600073F RID: 1855 RVA: 0x00030E45 File Offset: 0x0002F045
		internal RibbonTabCollection(JNSAD owner)
		{
			this.a = owner;
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00030E54 File Offset: 0x0002F054
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x00030E57 File Offset: 0x0002F057
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00030E5A File Offset: 0x0002F05A
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒽᓊᓋ");
			}
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x00030E68 File Offset: 0x0002F068
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒽᓊᓋ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				RibbonTab ribbonTab = this.a(text);
				if (ribbonTab == null)
				{
					ribbonTab = new RibbonTab();
				}
				if (ribbonTab.Container == null)
				{
					if (!(this.a is Ribbon) && this.a.Ribbon != null)
					{
						this.a.Ribbon.a(this.a as Component, global::a.a("ᒴᓎᓢ"));
					}
					this.a(ribbonTab, text);
					ribbonTab.a(this.a);
				}
				propertyValue.DeserializeObject(ribbonTab);
				arrayList.Add(ribbonTab);
				ribbonTab.a(num);
				num++;
				propertyValue = reader[global::a.a("ᒽᓊᓋ") + num];
			}
			for (int i = 0; i < base.Count; i++)
			{
				RibbonTab ribbonTab2 = (RibbonTab)base.List[i];
				if (!arrayList.Contains(ribbonTab2))
				{
					ribbonTab2.Dispose();
					i--;
				}
			}
			this.a();
			foreach (object obj in arrayList)
			{
				RibbonTab a_ = (RibbonTab)obj;
				this.b(a_);
			}
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0003101C File Offset: 0x0002F21C
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				RibbonTab value = (RibbonTab)obj;
				info.AddValue(global::a.a("ᒽᓊᓋ") + num, value);
				num++;
			}
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0003108C File Offset: 0x0002F28C
		private void a(Component A_1, string A_2)
		{
			if (this.a != null)
			{
				Ribbon ribbon = this.a.Ribbon;
				if (ribbon != null && ribbon.p() && ribbon.Container != null)
				{
					if (A_2 != null && A_2.Length > 0 && ribbon.Site != null)
					{
						INameCreationService nameCreationService = (INameCreationService)ribbon.Site.GetService(typeof(INameCreationService));
						if (nameCreationService == null || nameCreationService.IsValidName(A_2))
						{
							ribbon.Container.Add(A_1, A_2);
							return;
						}
						ribbon.Container.Add(A_1);
						return;
					}
					else
					{
						ribbon.Container.Add(A_1);
					}
				}
			}
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x00031125 File Offset: 0x0002F325
		public void Add(RibbonTab tab)
		{
			base.List.Add(tab);
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x00031134 File Offset: 0x0002F334
		public void AddRange(RibbonTab[] tabs)
		{
			foreach (RibbonTab tab in tabs)
			{
				this.Add(tab);
			}
		}

		// Token: 0x06000748 RID: 1864 RVA: 0x0003115C File Offset: 0x0002F35C
		public void Insert(int index, RibbonTab tab)
		{
			base.List.Insert(index, tab);
		}

		// Token: 0x06000749 RID: 1865 RVA: 0x0003116B File Offset: 0x0002F36B
		public void Remove(RibbonTab tab)
		{
			base.List.Remove(tab);
		}

		// Token: 0x0600074A RID: 1866 RVA: 0x00031179 File Offset: 0x0002F379
		internal void a(RibbonTab A_1)
		{
			if (this.Contains(A_1))
			{
				base.InnerList.Remove(A_1);
				A_1.a(null);
				this.b();
			}
		}

		// Token: 0x0600074B RID: 1867 RVA: 0x0003119D File Offset: 0x0002F39D
		internal void b(RibbonTab A_1)
		{
			base.InnerList.Add(A_1);
			this.b();
			if (!A_1.a())
			{
				A_1.a(this.a);
			}
		}

		// Token: 0x0600074C RID: 1868 RVA: 0x000311C8 File Offset: 0x0002F3C8
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonTab tab = (RibbonTab)base.List[i];
				this.Remove(tab);
				i--;
			}
		}

		// Token: 0x0600074D RID: 1869 RVA: 0x00031208 File Offset: 0x0002F408
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonTab a_ = (RibbonTab)base.List[i];
				this.a(a_);
				i--;
			}
		}

		// Token: 0x0600074E RID: 1870 RVA: 0x00031248 File Offset: 0x0002F448
		public bool Contains(RibbonTab tab)
		{
			return base.List.Contains(tab);
		}

		// Token: 0x0600074F RID: 1871 RVA: 0x00031258 File Offset: 0x0002F458
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (string.Compare(key, ribbonTab.Key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000750 RID: 1872 RVA: 0x000312CC File Offset: 0x0002F4CC
		public int IndexOf(RibbonTab tab)
		{
			return base.List.IndexOf(tab);
		}

		// Token: 0x06000751 RID: 1873 RVA: 0x000312DC File Offset: 0x0002F4DC
		internal RibbonTab a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (string.Compare(A_1, ribbonTab.Name, true, invariantCulture) == 0)
				{
					return ribbonTab;
				}
			}
			return null;
		}

		// Token: 0x17000169 RID: 361
		public RibbonTab this[int index]
		{
			get
			{
				return (RibbonTab)base.List[index];
			}
		}

		// Token: 0x1700016A RID: 362
		public RibbonTab this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					RibbonTab ribbonTab = (RibbonTab)obj;
					if (string.Compare(key, ribbonTab.Key, true, invariantCulture) == 0)
					{
						return ribbonTab;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000754 RID: 1876 RVA: 0x000313FC File Offset: 0x0002F5FC
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((RibbonTab)base.List[i]).a(i);
			}
		}

		// Token: 0x06000755 RID: 1877 RVA: 0x00031434 File Offset: 0x0002F634
		protected override void OnInsertComplete(int index, object value)
		{
			this.b();
			RibbonTab ribbonTab = (RibbonTab)value;
			if (!ribbonTab.a())
			{
				ribbonTab.a(this.a);
			}
			this.a.TabAdded(ribbonTab);
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00031470 File Offset: 0x0002F670
		protected override void OnRemoveComplete(int index, object value)
		{
			this.b();
			RibbonTab ribbonTab = (RibbonTab)value;
			if (!ribbonTab.a())
			{
				ribbonTab.a(null);
			}
			this.a.TabRemoved(ribbonTab);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x000314A8 File Offset: 0x0002F6A8
		internal RibbonTab b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.Key != null && string.Compare(ribbonTab.Key, A_1, true, invariantCulture) == 0)
				{
					return ribbonTab;
				}
			}
			return null;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00031524 File Offset: 0x0002F724
		private void c()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonTab ribbonTab = (RibbonTab)base.List[i];
				ribbonTab.b(i);
			}
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00031560 File Offset: 0x0002F760
		internal void d()
		{
			this.a = new List<RibbonTab>();
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonTab ribbonTab = (RibbonTab)base.List[i];
				if (ribbonTab.a())
				{
					this.a.Add(ribbonTab);
					base.InnerList.Remove(ribbonTab);
					i--;
				}
			}
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x000315C4 File Offset: 0x0002F7C4
		internal void e()
		{
			if (this.a != null)
			{
				foreach (RibbonTab ribbonTab in this.a)
				{
					if (ribbonTab.c() < base.InnerList.Count)
					{
						base.InnerList.Insert(ribbonTab.c(), ribbonTab);
					}
					else
					{
						base.InnerList.Add(ribbonTab);
					}
					if (this.a != null)
					{
						ribbonTab.a(this.a.Ribbon.b, false);
					}
					else
					{
						ribbonTab.a(false);
					}
				}
				this.a = new List<RibbonTab>();
			}
		}

		// Token: 0x0600075B RID: 1883 RVA: 0x0003167C File Offset: 0x0002F87C
		internal void a(RibbonTabCollection A_1)
		{
			A_1.c();
			this.c();
			foreach (object obj in A_1)
			{
				RibbonTab ribbonTab = (RibbonTab)obj;
				if (ribbonTab.AllowMerge)
				{
					CommandMergeType mergeType = ribbonTab.MergeType;
					RibbonTab ribbonTab2 = this.b(ribbonTab.Key);
					if (this.a != null)
					{
						ribbonTab.a(this.a.Ribbon, true);
					}
					else
					{
						ribbonTab.a(true);
					}
					ribbonTab.a = this.a.Ribbon;
					switch (mergeType)
					{
					case CommandMergeType.Add:
						base.List.Add(ribbonTab);
						continue;
					case CommandMergeType.MergeItems:
						if (ribbonTab2 != null)
						{
							ribbonTab2.Groups.a(ribbonTab.Groups);
							continue;
						}
						base.List.Add(ribbonTab);
						continue;
					case CommandMergeType.Hide:
						if (ribbonTab2 != null && !this.Contains(ribbonTab))
						{
							ribbonTab2.d(true);
							ribbonTab.a = ribbonTab2;
							continue;
						}
						continue;
					}
					if (ribbonTab2 != null)
					{
						if (!this.Contains(ribbonTab))
						{
							ribbonTab.a = ribbonTab2;
							this.a(ribbonTab2, ribbonTab);
						}
					}
					else
					{
						base.List.Add(ribbonTab);
					}
				}
			}
			JNSBV comparer = new JNSBV();
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x0600075C RID: 1884 RVA: 0x000317F0 File Offset: 0x0002F9F0
		internal void f()
		{
			for (int i = 0; i < base.Count; i++)
			{
				RibbonTab ribbonTab = (RibbonTab)base.List[i];
				if (!ribbonTab.a())
				{
					ribbonTab.d(false);
					ribbonTab.Groups.d();
				}
				else if (ribbonTab.a != null)
				{
					if (ribbonTab.MergeType == CommandMergeType.Hide)
					{
						ribbonTab.a.d(false);
					}
					else
					{
						this.a(ribbonTab, ribbonTab.a);
					}
					ribbonTab.a = null;
					if (this.a != null)
					{
						ribbonTab.a(this.a.Ribbon, false);
					}
					else
					{
						ribbonTab.a(false);
					}
					ribbonTab.a = null;
				}
				else
				{
					this.Remove(ribbonTab);
					i--;
					if (this.a != null)
					{
						ribbonTab.a(this.a.Ribbon, false);
					}
					else
					{
						ribbonTab.a(false);
					}
					ribbonTab.a = null;
				}
			}
			JNSBY comparer = new JNSBY();
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x0600075D RID: 1885 RVA: 0x000318F4 File Offset: 0x0002FAF4
		internal void a(RibbonTab A_1, RibbonTab A_2)
		{
			int num = base.List.IndexOf(A_1);
			base.List[num] = A_2;
			A_2.a(num);
		}

		// Token: 0x04000476 RID: 1142
		private JNSAD a;

		// Token: 0x04000477 RID: 1143
		private IList<RibbonTab> a;
	}
}
