using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.TimeLine
{
	// Token: 0x0200004B RID: 75
	public class TimeLineValueListItemCollection : JanusValueItemCollectionBase, ITypedList, IJanusXmlLayoutsSupport
	{
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000805 RID: 2053 RVA: 0x0003049B File Offset: 0x0002E69B
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000806 RID: 2054 RVA: 0x0003049E File Offset: 0x0002E69E
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000807 RID: 2055 RVA: 0x000304A1 File Offset: 0x0002E6A1
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x06000808 RID: 2056 RVA: 0x000304B0 File Offset: 0x0002E6B0
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			base.BaseClear();
			this.ReplaceValues = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), typeof(bool), true);
			int num = 0;
			for (TimeLineValueListItem item = (TimeLineValueListItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(TimeLineValueListItem), null); item != null; item = (TimeLineValueListItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(TimeLineValueListItem), null))
			{
				this.Add(item);
				num++;
			}
		}

		// Token: 0x06000809 RID: 2057 RVA: 0x00030558 File Offset: 0x0002E758
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.ReplaceValues)
			{
				info.AddValue(global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), this.ReplaceValues);
			}
			int num = 0;
			foreach (object obj in ((IEnumerable)this))
			{
				TimeLineValueListItem value = (TimeLineValueListItem)obj;
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x0600080A RID: 2058 RVA: 0x000305EC File Offset: 0x0002E7EC
		public TimeLineValueListItemCollection()
		{
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x000305F4 File Offset: 0x0002E7F4
		internal TimeLineValueListItemCollection(TimeLineField field) : base(field)
		{
		}

		// Token: 0x0600080C RID: 2060 RVA: 0x00030600 File Offset: 0x0002E800
		internal TimeLine a()
		{
			TimeLineField timeLineField = (TimeLineField)base.BaseOwner;
			if (timeLineField == null)
			{
				return null;
			}
			return timeLineField.TimeLine;
		}

		// Token: 0x0600080D RID: 2061 RVA: 0x00030624 File Offset: 0x0002E824
		public void PopulateValueList(IEnumerable list)
		{
			this.PopulateValueList(list, string.Empty, string.Empty, global::a.a(""), Color.Empty, Size.Empty);
		}

		// Token: 0x0600080E RID: 2062 RVA: 0x0003064B File Offset: 0x0002E84B
		public void PopulateValueList(IEnumerable list, string textMember)
		{
			this.PopulateValueList(list, string.Empty, textMember, global::a.a(""), Color.Empty, Size.Empty);
		}

		// Token: 0x0600080F RID: 2063 RVA: 0x0003066E File Offset: 0x0002E86E
		public void PopulateValueList(IEnumerable list, string valueMember, string textMember)
		{
			this.PopulateValueList(list, valueMember, textMember, global::a.a(""), Color.Empty, Size.Empty);
		}

		// Token: 0x06000810 RID: 2064 RVA: 0x0003068D File Offset: 0x0002E88D
		public void PopulateValueList(IEnumerable list, string valueMember, string textMember, string imageMember, Color imageMaskColor, Size imageSize)
		{
			base.BasePopulateValueList(list, valueMember, textMember, imageMember, imageMaskColor, imageSize);
		}

		// Token: 0x06000811 RID: 2065 RVA: 0x0003069E File Offset: 0x0002E89E
		public void Add(TimeLineValueListItem item)
		{
			base.BaseAdd(item);
		}

		// Token: 0x06000812 RID: 2066 RVA: 0x000306A8 File Offset: 0x0002E8A8
		public void AddRange(TimeLineValueListItem[] items)
		{
			foreach (TimeLineValueListItem item in items)
			{
				this.Add(item);
			}
		}

		// Token: 0x170001A6 RID: 422
		public TimeLineValueListItem this[int index]
		{
			get
			{
				return (TimeLineValueListItem)base.BaseGet(index);
			}
		}

		// Token: 0x170001A7 RID: 423
		public TimeLineValueListItem this[object value]
		{
			get
			{
				return (TimeLineValueListItem)base.BaseGet(value);
			}
		}

		// Token: 0x170001A8 RID: 424
		public TimeLineValueListItem this[string text]
		{
			get
			{
				return (TimeLineValueListItem)base.BaseGet(text);
			}
		}

		// Token: 0x06000816 RID: 2070 RVA: 0x000306FA File Offset: 0x0002E8FA
		public int IndexOf(TimeLineValueListItem item)
		{
			return base.BaseIndexOf(item);
		}

		// Token: 0x06000817 RID: 2071 RVA: 0x00030703 File Offset: 0x0002E903
		public void Sort()
		{
			base.BaseSort();
		}

		// Token: 0x06000818 RID: 2072 RVA: 0x0003070B File Offset: 0x0002E90B
		public void Remove(TimeLineValueListItem item)
		{
			base.BaseRemove(item);
		}

		// Token: 0x06000819 RID: 2073 RVA: 0x00030714 File Offset: 0x0002E914
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x0600081A RID: 2074 RVA: 0x0003071C File Offset: 0x0002E91C
		internal TimeLineValueListItem a(string A_1)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				TimeLineValueListItem timeLineValueListItem = (TimeLineValueListItem)obj;
				string text = timeLineValueListItem.Text;
				if (text.Length >= A_1.Length && string.Compare(text, 0, A_1, 0, A_1.Length, true) == 0)
				{
					return timeLineValueListItem;
				}
			}
			return null;
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x0600081B RID: 2075 RVA: 0x0003079C File Offset: 0x0002E99C
		// (set) Token: 0x0600081C RID: 2076 RVA: 0x000307A4 File Offset: 0x0002E9A4
		public bool ReplaceValues
		{
			get
			{
				return base.BaseReplaceValues;
			}
			set
			{
				base.BaseReplaceValues = value;
			}
		}

		// Token: 0x0600081D RID: 2077 RVA: 0x000307AD File Offset: 0x0002E9AD
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return TypeDescriptor.GetProperties(typeof(TimeLineValueListItem));
			}
			return null;
		}

		// Token: 0x0600081E RID: 2078 RVA: 0x000307C3 File Offset: 0x0002E9C3
		string ITypedList.GetListName(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ");
			}
			return global::a.a("");
		}

		// Token: 0x0600081F RID: 2079 RVA: 0x000307E0 File Offset: 0x0002E9E0
		protected override JanusValueItemBase CreateValueItem(object value, string text, Image image)
		{
			return new TimeLineValueListItem(value, text, -1)
			{
				Image = image
			};
		}
	}
}
