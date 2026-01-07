using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Ribbon
{
	// Token: 0x02000077 RID: 119
	public class GalleryItemCollection : CollectionBase, IJanusXmlLayoutsSupport
	{
		// Token: 0x06000B22 RID: 2850 RVA: 0x0004B79A File Offset: 0x0004999A
		internal GalleryItemCollection(JNSQ parent)
		{
			this.a = parent;
		}

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x06000B23 RID: 2851 RVA: 0x0004B7A9 File Offset: 0x000499A9
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x0004B7AC File Offset: 0x000499AC
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000B25 RID: 2853 RVA: 0x0004B7AF File Offset: 0x000499AF
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖ");
			}
		}

		// Token: 0x06000B26 RID: 2854 RVA: 0x0004B7BC File Offset: 0x000499BC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader reader)
		{
			int num = 0;
			PropertyValue propertyValue = reader[global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖ") + num];
			ArrayList arrayList = new ArrayList();
			while (propertyValue != null)
			{
				JanusLayoutReader layoutReader = propertyValue.GetLayoutReader();
				string text = (string)JanusLayoutReader.GetPropertyValue(layoutReader, global::a.a("ᒷᓊᓖᓎ"), typeof(string), global::a.a(""));
				GalleryItem galleryItem = this.a(text);
				if (galleryItem == null)
				{
					galleryItem = new GalleryItem();
				}
				if (galleryItem.Container == null)
				{
					if (!(this.a is Ribbon) && this.a.Ribbon != null)
					{
						this.a.Ribbon.a(this.a as Component, global::a.a("ᒴᓎᓢ"));
					}
					this.a(galleryItem, text);
					galleryItem.a(this.a);
				}
				propertyValue.DeserializeObject(galleryItem);
				arrayList.Add(galleryItem);
				galleryItem.a(num);
				num++;
				propertyValue = reader[global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖ") + num];
			}
			JNSQ jnsq = this.a;
			this.b();
			this.a = jnsq;
			foreach (object obj in arrayList)
			{
				GalleryItem a_ = (GalleryItem)obj;
				this.b(a_);
			}
		}

		// Token: 0x06000B27 RID: 2855 RVA: 0x0004B940 File Offset: 0x00049B40
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				GalleryItem value = (GalleryItem)obj;
				info.AddValue(global::a.a("ᒰᓊᓕᓕᓎᓛᓢᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x06000B28 RID: 2856 RVA: 0x0004B9B0 File Offset: 0x00049BB0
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

		// Token: 0x06000B29 RID: 2857 RVA: 0x0004BA49 File Offset: 0x00049C49
		public void Add(GalleryItem item)
		{
			base.List.Add(item);
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0004BA58 File Offset: 0x00049C58
		public void AddRange(GalleryItem[] items)
		{
			foreach (GalleryItem item in items)
			{
				this.Add(item);
			}
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0004BA80 File Offset: 0x00049C80
		public void Remove(GalleryItem item)
		{
			base.List.Remove(item);
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0004BA8E File Offset: 0x00049C8E
		internal void a(GalleryItem A_1)
		{
			if (this.Contains(A_1))
			{
				base.InnerList.Remove(A_1);
				A_1.a(null);
				this.c();
			}
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0004BAB2 File Offset: 0x00049CB2
		public void Insert(int index, GalleryItem item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0004BAC1 File Offset: 0x00049CC1
		internal void b(GalleryItem A_1)
		{
			base.InnerList.Add(A_1);
			this.c();
			if (!A_1.g())
			{
				A_1.a(this.a);
			}
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0004BAEC File Offset: 0x00049CEC
		public new void Clear()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				GalleryItem item = (GalleryItem)base.List[i];
				this.Remove(item);
				i--;
			}
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0004BB2C File Offset: 0x00049D2C
		internal void a()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				GalleryItem a_ = (GalleryItem)base.List[i];
				this.a(a_);
				i--;
			}
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0004BB6C File Offset: 0x00049D6C
		public bool Contains(GalleryItem item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0004BB7A File Offset: 0x00049D7A
		public int IndexOf(GalleryItem item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x06000B33 RID: 2867 RVA: 0x0004BB88 File Offset: 0x00049D88
		internal void b()
		{
			this.a = null;
			base.InnerList.Clear();
		}

		// Token: 0x06000B34 RID: 2868 RVA: 0x0004BB9C File Offset: 0x00049D9C
		internal GalleryItem a(string A_1)
		{
			if (A_1.Length == 0)
			{
				return null;
			}
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (string.Compare(A_1, galleryItem.Name, true, invariantCulture) == 0)
				{
					return galleryItem;
				}
			}
			return null;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0004BC18 File Offset: 0x00049E18
		public bool Contains(string key)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (galleryItem.Key != null && string.Compare(key, galleryItem.Key, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x1700020F RID: 527
		public GalleryItem this[int index]
		{
			get
			{
				return (GalleryItem)base.List[index];
			}
		}

		// Token: 0x17000210 RID: 528
		public GalleryItem this[string key]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.List)
				{
					GalleryItem galleryItem = (GalleryItem)obj;
					if (galleryItem.Key != null && string.Compare(key, galleryItem.Key, true, invariantCulture) == 0)
					{
						return galleryItem;
					}
				}
				throw new ArgumentOutOfRangeException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓗᓘᒉᓘᓋᓓᓎᓌᓝᒉᓠᓒᓝᓑᒉᒐ") + key + global::a.a("ᒐᒉᓔᓎᓢᒉᓒᓗᒉᓝᓑᓎᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0004BD40 File Offset: 0x00049F40
		private void c()
		{
			for (int i = 0; i < base.Count; i++)
			{
				((GalleryItem)base.List[i]).a(i);
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0004BD78 File Offset: 0x00049F78
		protected override void OnInsertComplete(int index, object value)
		{
			this.c();
			GalleryItem galleryItem = (GalleryItem)value;
			if (!galleryItem.g())
			{
				galleryItem.a(this.a);
			}
			this.a.CommandAdded(galleryItem);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0004BDB4 File Offset: 0x00049FB4
		protected override void OnRemoveComplete(int index, object value)
		{
			this.c();
			GalleryItem galleryItem = (GalleryItem)value;
			if (!galleryItem.g())
			{
				galleryItem.a(null);
			}
			this.a.CommandRemoved(galleryItem);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0004BDEC File Offset: 0x00049FEC
		internal GalleryItemCollection a(JNSQ A_1)
		{
			GalleryItemCollection galleryItemCollection = new GalleryItemCollection(A_1);
			foreach (object obj in base.List)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				GalleryItem galleryItem2 = (GalleryItem)galleryItem.Clone();
				galleryItemCollection.Add(galleryItem);
			}
			return galleryItemCollection;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0004BE5C File Offset: 0x0004A05C
		internal GalleryItem b(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.List)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				if (galleryItem.Key != null && string.Compare(A_1, galleryItem.Key, true, invariantCulture) == 0)
				{
					return galleryItem;
				}
			}
			return null;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0004BED8 File Offset: 0x0004A0D8
		private void d()
		{
			foreach (object obj in this)
			{
				CommandBase commandBase = (CommandBase)obj;
				commandBase.b(this.IndexOf(commandBase as GalleryItem));
			}
		}

		// Token: 0x06000B3E RID: 2878 RVA: 0x0004BF38 File Offset: 0x0004A138
		internal void a(GalleryItemCollection A_1)
		{
			this.d();
			A_1.d();
			foreach (object obj in A_1)
			{
				GalleryItem galleryItem = (GalleryItem)obj;
				CommandMergeType mergeType = galleryItem.MergeType;
				GalleryItem galleryItem2 = this.b(galleryItem.Key);
				if (this.a != null)
				{
					galleryItem.a(this.a.Ribbon, true);
				}
				else
				{
					galleryItem.b(true);
				}
				galleryItem.a = this.a.Ribbon;
				switch (mergeType)
				{
				case CommandMergeType.Add:
					base.List.Add(galleryItem);
					continue;
				case CommandMergeType.MergeItems:
					base.List.Add(galleryItem);
					continue;
				case CommandMergeType.Hide:
					if (galleryItem2 != null && !this.Contains(galleryItem))
					{
						galleryItem2.a(true);
						galleryItem.a = galleryItem2;
						continue;
					}
					continue;
				}
				if (galleryItem2 != null)
				{
					if (!this.Contains(galleryItem))
					{
						galleryItem.a = galleryItem2;
						this.a(galleryItem2, galleryItem);
					}
				}
				else
				{
					base.List.Add(galleryItem);
				}
			}
			JNSBU comparer = new JNSBU(this);
			base.InnerList.Sort(comparer);
			this.c();
		}

		// Token: 0x06000B3F RID: 2879 RVA: 0x0004C080 File Offset: 0x0004A280
		internal void e()
		{
			for (int i = 0; i < base.Count; i++)
			{
				GalleryItem galleryItem = (GalleryItem)base.List[i];
				if (!galleryItem.g())
				{
					galleryItem.a(false);
				}
				else if (galleryItem.a != null)
				{
					if (galleryItem.MergeType == CommandMergeType.Hide)
					{
						galleryItem.a.a(false);
					}
					else
					{
						this.a(galleryItem, galleryItem.a);
					}
					galleryItem.a = null;
					if (this.a != null)
					{
						galleryItem.a(this.a.Ribbon, false);
					}
					else
					{
						galleryItem.b(false);
					}
					galleryItem.a = null;
				}
				else
				{
					this.Remove(galleryItem);
					i--;
					if (this.a != null)
					{
						galleryItem.a(this.a.Ribbon, false);
					}
					else
					{
						galleryItem.b(false);
					}
					galleryItem.a = null;
				}
			}
			JNSBX comparer = new JNSBX(this);
			base.InnerList.Sort(comparer);
			this.c();
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0004C178 File Offset: 0x0004A378
		internal void a(CommandBase A_1, CommandBase A_2)
		{
			int num = base.List.IndexOf(A_1);
			base.List[num] = A_2;
			A_2.a(num);
		}

		// Token: 0x0400060C RID: 1548
		internal JNSQ a;
	}
}
