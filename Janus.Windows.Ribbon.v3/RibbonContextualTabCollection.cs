using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x0200007F RID: 127
	public class RibbonContextualTabCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000BA9 RID: 2985 RVA: 0x0004F2D0 File Offset: 0x0004D4D0
		internal RibbonContextualTabCollection(Ribbon ribbon)
		{
			this.a = ribbon;
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000BAA RID: 2986 RVA: 0x0004F2DF File Offset: 0x0004D4DF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000BAB RID: 2987 RVA: 0x0004F2E2 File Offset: 0x0004D4E2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000219 RID: 537
		// (get) Token: 0x06000BAC RID: 2988 RVA: 0x0004F2E5 File Offset: 0x0004D4E5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ");
			}
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x0004F2F4 File Offset: 0x0004D4F4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				RibbonContextualTab ribbonContextualTab = this.a(text);
				if (ribbonContextualTab == null)
				{
					ribbonContextualTab = new RibbonContextualTab();
				}
				if (ribbonContextualTab.Container == null)
				{
					this.a(ribbonContextualTab, text);
					ribbonContextualTab.a = this.a;
				}
				propertyValue.DeserializeObject(ribbonContextualTab);
				arrayList.Add(ribbonContextualTab);
				ribbonContextualTab.a(num);
				num++;
				propertyValue = reader[global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ") + num];
			}
			for (int i = 0; i < base.Count; i++)
			{
				RibbonContextualTab ribbonContextualTab2 = (RibbonContextualTab)base.List[i];
				if (!arrayList.Contains(ribbonContextualTab2))
				{
					ribbonContextualTab2.Dispose();
					i--;
				}
			}
			this.a();
			foreach (object obj in arrayList)
			{
				RibbonContextualTab a_ = (RibbonContextualTab)obj;
				this.a(a_);
			}
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x0004F468 File Offset: 0x0004D668
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				RibbonContextualTab value = (RibbonContextualTab)obj;
				info.AddValue(global::a.a("ᒬᓘᓗᓝᓎᓡᓝᓞᓊᓕᒽᓊᓋ") + num, value);
				num++;
			}
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0004F4D8 File Offset: 0x0004D6D8
		private void a(Component A_1, string A_2)
		{
			if (this.a != null && this.a.p() && this.a.Container != null)
			{
				if (A_2 != null && A_2.Length > 0 && this.a.Site != null)
				{
					INameCreationService nameCreationService = (INameCreationService)this.a.Site.GetService(typeof(INameCreationService));
					if (nameCreationService == null || nameCreationService.IsValidName(A_2))
					{
						this.a.Container.Add(A_1, A_2);
						return;
					}
					this.a.Container.Add(A_1);
					return;
				}
				else
				{
					this.a.Container.Add(A_1);
				}
			}
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0004F588 File Offset: 0x0004D788
		public void Add(RibbonContextualTab tab)
		{
			base.List.Add(tab);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x0004F597 File Offset: 0x0004D797
		public void Insert(int index, RibbonContextualTab tab)
		{
			base.List.Insert(index, tab);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x0004F5A8 File Offset: 0x0004D7A8
		public void AddRange(RibbonContextualTab[] tabs)
		{
			foreach (RibbonContextualTab tab in tabs)
			{
				this.Add(tab);
			}
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0004F5D0 File Offset: 0x0004D7D0
		public void Remove(RibbonContextualTab tab)
		{
			base.List.Remove(tab);
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x0004F5DE File Offset: 0x0004D7DE
		internal void a(RibbonContextualTab A_1)
		{
			base.InnerList.Add(A_1);
			this.b();
			if (!A_1.e())
			{
				A_1.a = this.a;
			}
			this.a.a(A_1, false);
		}

		// Token: 0x06000BB5 RID: 2997 RVA: 0x0004F614 File Offset: 0x0004D814
		internal void b(RibbonContextualTab A_1)
		{
			if (base.List.Contains(A_1))
			{
				base.InnerList.Remove(A_1);
				this.a.b(A_1, false);
				A_1.a = null;
				this.b();
			}
		}

		// Token: 0x06000BB6 RID: 2998 RVA: 0x0004F64C File Offset: 0x0004D84C
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonContextualTab tab = (RibbonContextualTab)base.List[i];
				this.Remove(tab);
				i--;
			}
		}

		// Token: 0x06000BB7 RID: 2999 RVA: 0x0004F68C File Offset: 0x0004D88C
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonContextualTab a_ = (RibbonContextualTab)base.List[i];
				this.b(a_);
				i--;
			}
		}

		// Token: 0x06000BB8 RID: 3000 RVA: 0x0004F6CC File Offset: 0x0004D8CC
		internal RibbonContextualTab a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
				if (string.Compare(A_1, ribbonContextualTab.Name, true, invariantCulture) == 0)
				{
					return ribbonContextualTab;
				}
			}
			return null;
		}

		// Token: 0x06000BB9 RID: 3001 RVA: 0x0004F748 File Offset: 0x0004D948
		public bool Contains(RibbonContextualTab tab)
		{
			return base.List.Contains(tab);
		}

		// Token: 0x06000BBA RID: 3002 RVA: 0x0004F758 File Offset: 0x0004D958
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
				if (string.Compare(key, ribbonContextualTab.Key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000BBB RID: 3003 RVA: 0x0004F7CC File Offset: 0x0004D9CC
		public int IndexOf(RibbonContextualTab cTab)
		{
			return base.List.IndexOf(cTab);
		}

		// Token: 0x1700021A RID: 538
		public RibbonContextualTab this[int index]
		{
			get
			{
				return (RibbonContextualTab)base.List[index];
			}
		}

		// Token: 0x1700021B RID: 539
		public RibbonContextualTab this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
					if (string.Compare(key, ribbonContextualTab.Key, true, invariantCulture) == 0)
					{
						return ribbonContextualTab;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x0004F880 File Offset: 0x0004DA80
		private void b()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((RibbonContextualTab)base.List[i]).a(i);
			}
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x0004F8B8 File Offset: 0x0004DAB8
		protected override void OnInsertComplete(int index, object value)
		{
			this.b();
			RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)value;
			if (!ribbonContextualTab.e())
			{
				ribbonContextualTab.a = this.a;
			}
			this.a.a(ribbonContextualTab, true);
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x0004F8F4 File Offset: 0x0004DAF4
		protected override void OnRemoveComplete(int index, object value)
		{
			this.b();
			RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)value;
			this.a.b(ribbonContextualTab, true);
			if (!ribbonContextualTab.e())
			{
				ribbonContextualTab.a = null;
			}
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x0004F92C File Offset: 0x0004DB2C
		internal void c()
		{
			this.a = new List<RibbonContextualTab>();
			for (int i = 0; i < base.List.Count; i++)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)base.List[i];
				if (ribbonContextualTab.e())
				{
					this.a.Add(ribbonContextualTab);
					this.Remove(ribbonContextualTab);
					i--;
				}
			}
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x0004F98C File Offset: 0x0004DB8C
		internal void d()
		{
			if (this.a != null)
			{
				foreach (RibbonContextualTab ribbonContextualTab in this.a)
				{
					if (ribbonContextualTab.g() < base.Count)
					{
						this.Insert(ribbonContextualTab.g(), ribbonContextualTab);
					}
					else
					{
						this.Add(ribbonContextualTab);
					}
				}
			}
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x0004FA00 File Offset: 0x0004DC00
		internal RibbonContextualTab b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
				if (ribbonContextualTab.Key != null && string.Compare(ribbonContextualTab.Key, A_1, true, invariantCulture) == 0)
				{
					return ribbonContextualTab;
				}
			}
			return null;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x0004FA7C File Offset: 0x0004DC7C
		private void e()
		{
			foreach (object obj in this)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
				ribbonContextualTab.b(this.IndexOf(ribbonContextualTab));
			}
		}

		// Token: 0x06000BC5 RID: 3013 RVA: 0x0004FAD8 File Offset: 0x0004DCD8
		internal void a(RibbonContextualTabCollection A_1)
		{
			A_1.e();
			this.e();
			foreach (object obj in A_1)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)obj;
				if (ribbonContextualTab.AllowMerge)
				{
					CommandMergeType mergeType = ribbonContextualTab.MergeType;
					RibbonContextualTab ribbonContextualTab2 = this.b(ribbonContextualTab.Key);
					if (this.a != null)
					{
						ribbonContextualTab.a(this.a, true);
					}
					else
					{
						ribbonContextualTab.a(true);
					}
					ribbonContextualTab.b = this.a;
					switch (mergeType)
					{
					case CommandMergeType.Add:
						base.List.Add(ribbonContextualTab);
						continue;
					case CommandMergeType.MergeItems:
						if (ribbonContextualTab2 != null)
						{
							ribbonContextualTab2.Tabs.a(ribbonContextualTab.Tabs);
							continue;
						}
						base.List.Add(ribbonContextualTab);
						continue;
					case CommandMergeType.Hide:
						if (ribbonContextualTab2 != null && !this.Contains(ribbonContextualTab))
						{
							ribbonContextualTab2.b(true);
							ribbonContextualTab.a = ribbonContextualTab2;
							continue;
						}
						continue;
					}
					if (ribbonContextualTab2 != null)
					{
						if (!this.Contains(ribbonContextualTab))
						{
							ribbonContextualTab.a = ribbonContextualTab2;
							this.a(ribbonContextualTab2, ribbonContextualTab);
						}
					}
					else
					{
						base.List.Add(ribbonContextualTab);
					}
				}
			}
			JNSBW comparer = new JNSBW();
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x06000BC6 RID: 3014 RVA: 0x0004FC38 File Offset: 0x0004DE38
		internal void f()
		{
			for (int i = 0; i < base.Count; i++)
			{
				RibbonContextualTab ribbonContextualTab = (RibbonContextualTab)base.List[i];
				if (!ribbonContextualTab.e())
				{
					ribbonContextualTab.b(false);
					ribbonContextualTab.Tabs.f();
				}
				else if (ribbonContextualTab.a != null)
				{
					if (ribbonContextualTab.MergeType == CommandMergeType.Hide)
					{
						ribbonContextualTab.a.b(false);
					}
					else
					{
						this.a(ribbonContextualTab, ribbonContextualTab.a);
					}
					ribbonContextualTab.a = null;
					if (this.a != null)
					{
						ribbonContextualTab.a(this.a, false);
					}
					else
					{
						ribbonContextualTab.a(false);
					}
					ribbonContextualTab.b = null;
				}
				else
				{
					this.Remove(ribbonContextualTab);
					i--;
					if (this.a != null)
					{
						ribbonContextualTab.a(this.a, false);
					}
					else
					{
						ribbonContextualTab.a(false);
					}
					ribbonContextualTab.b = null;
				}
			}
			JNSBZ comparer = new JNSBZ();
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x0004FD30 File Offset: 0x0004DF30
		internal void a(RibbonContextualTab A_1, RibbonContextualTab A_2)
		{
			int num = base.List.IndexOf(A_1);
			base.List[num] = A_2;
			A_2.a(num);
		}

		// Token: 0x0400063C RID: 1596
		private Ribbon a;

		// Token: 0x0400063D RID: 1597
		private IList<RibbonContextualTab> a;
	}
}
