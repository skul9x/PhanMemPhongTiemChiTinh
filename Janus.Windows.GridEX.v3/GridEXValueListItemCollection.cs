using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using Janus.Data;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.GridEX
{
	// Token: 0x02000055 RID: 85
	public class GridEXValueListItemCollection : JanusValueItemCollectionBase, IJanusXmlLayoutsSupport, ITypedList
	{
		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06000E64 RID: 3684 RVA: 0x0005F982 File Offset: 0x0005DB82
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06000E65 RID: 3685 RVA: 0x0005F985 File Offset: 0x0005DB85
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06000E66 RID: 3686 RVA: 0x0005F988 File Offset: 0x0005DB88
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x0005F994 File Offset: 0x0005DB94
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			this.ReplaceValues = (bool)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), typeof(bool), true);
			int num = 0;
			for (GridEXValueListItem item = (GridEXValueListItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(GridEXValueListItem), null); item != null; item = (GridEXValueListItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(GridEXValueListItem), null))
			{
				base.BaseAdd(item);
				num++;
			}
		}

		// Token: 0x06000E68 RID: 3688 RVA: 0x0005FA38 File Offset: 0x0005DC38
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			if (!this.ReplaceValues)
			{
				info.AddValue(global::a.a("ᒻᓎᓙᓕᓊᓌᓎᒿᓊᓕᓞᓎᓜ"), this.ReplaceValues);
			}
			int num = 0;
			foreach (object obj in ((IEnumerable)this))
			{
				GridEXValueListItem value = (GridEXValueListItem)obj;
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0005FACC File Offset: 0x0005DCCC
		public GridEXValueListItemCollection()
		{
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x0005FAD4 File Offset: 0x0005DCD4
		internal GridEXValueListItemCollection(GridEXColumn column) : base(column)
		{
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x0005FADD File Offset: 0x0005DCDD
		internal GridEXColumn a()
		{
			return (GridEXColumn)base.BaseOwner;
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x0005FAEA File Offset: 0x0005DCEA
		internal GridEX a()
		{
			if (this.a() == null)
			{
				return null;
			}
			return this.a().GridEX;
		}

		// Token: 0x06000E6D RID: 3693 RVA: 0x0005FB01 File Offset: 0x0005DD01
		public void PopulateValueList(IEnumerable list)
		{
			this.PopulateValueList(list, string.Empty, string.Empty);
		}

		// Token: 0x06000E6E RID: 3694 RVA: 0x0005FB14 File Offset: 0x0005DD14
		public void PopulateValueList(IEnumerable list, string textMember)
		{
			this.PopulateValueList(list, string.Empty, textMember);
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0005FB23 File Offset: 0x0005DD23
		public void PopulateValueList(IEnumerable list, string valueMember, string textMember)
		{
			this.PopulateValueList(list, valueMember, textMember, string.Empty, Color.Empty, Size.Empty);
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x0005FB3D File Offset: 0x0005DD3D
		public void PopulateValueList(IEnumerable list, string valueMember, string textMember, string imageMember, Color imageMaskColor, Size imageSize)
		{
			base.BasePopulateValueList(list, valueMember, textMember, imageMember, imageMaskColor, imageSize);
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0005FB4E File Offset: 0x0005DD4E
		public void Add(GridEXValueListItem item)
		{
			base.BaseAdd(item);
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0005FB58 File Offset: 0x0005DD58
		public void AddRange(GridEXValueListItem[] items)
		{
			foreach (GridEXValueListItem item in items)
			{
				base.BaseAdd(item);
			}
		}

		// Token: 0x06000E73 RID: 3699 RVA: 0x0005FB81 File Offset: 0x0005DD81
		public GridEXValueListItem Add(object value, string text)
		{
			return (GridEXValueListItem)base.BaseAdd(value, text, null);
		}

		// Token: 0x06000E74 RID: 3700 RVA: 0x0005FB94 File Offset: 0x0005DD94
		public GridEXValueListItem Add(object value, string text, int imageIndex)
		{
			GridEXValueListItem gridEXValueListItem = new GridEXValueListItem(value, text, imageIndex);
			base.BaseAdd(gridEXValueListItem);
			return gridEXValueListItem;
		}

		// Token: 0x06000E75 RID: 3701 RVA: 0x0005FBB4 File Offset: 0x0005DDB4
		public GridEXValueListItem Add(object value, string text, string imageKey)
		{
			GridEXValueListItem gridEXValueListItem = new GridEXValueListItem(value, text, imageKey);
			base.BaseAdd(gridEXValueListItem);
			return gridEXValueListItem;
		}

		// Token: 0x06000E76 RID: 3702 RVA: 0x0005FBD4 File Offset: 0x0005DDD4
		public GridEXValueListItem Add(object value, string text, Image image)
		{
			GridEXValueListItem gridEXValueListItem = new GridEXValueListItem(value, text);
			gridEXValueListItem.Image = image;
			base.BaseAdd(gridEXValueListItem);
			return gridEXValueListItem;
		}

		// Token: 0x1700032D RID: 813
		public GridEXValueListItem this[int index]
		{
			get
			{
				return (GridEXValueListItem)base.BaseGet(index);
			}
		}

		// Token: 0x1700032E RID: 814
		public GridEXValueListItem this[object value]
		{
			get
			{
				return (GridEXValueListItem)base.BaseGet(value);
			}
		}

		// Token: 0x1700032F RID: 815
		public GridEXValueListItem this[string text]
		{
			get
			{
				return (GridEXValueListItem)base.BaseGet(text);
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0005FC23 File Offset: 0x0005DE23
		public int IndexOf(GridEXValueListItem item)
		{
			return base.BaseIndexOf(item);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0005FC2C File Offset: 0x0005DE2C
		public void Sort()
		{
			base.BaseSort();
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0005FC34 File Offset: 0x0005DE34
		public void Clear()
		{
			base.BaseClear();
		}

		// Token: 0x06000E7D RID: 3709 RVA: 0x0005FC3C File Offset: 0x0005DE3C
		public void Remove(GridEXValueListItem item)
		{
			base.BaseRemove(item);
		}

		// Token: 0x06000E7E RID: 3710 RVA: 0x0005FC48 File Offset: 0x0005DE48
		internal GridEXValueListItem a(string A_1)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				GridEXValueListItem gridEXValueListItem = (GridEXValueListItem)obj;
				string text = gridEXValueListItem.Text;
				if (text.Length >= A_1.Length && string.Compare(text, 0, A_1, 0, A_1.Length, true) == 0)
				{
					return gridEXValueListItem;
				}
			}
			return null;
		}

		// Token: 0x06000E7F RID: 3711 RVA: 0x0005FCC8 File Offset: 0x0005DEC8
		internal GridEXValueListItem a(int A_1, string A_2)
		{
			int num = A_1;
			for (;;)
			{
				num++;
				if (num >= base.Count)
				{
					if (A_1 == -1)
					{
						break;
					}
					num = 0;
				}
				string text = this[num].Text;
				if (text.Length >= A_2.Length && string.Compare(text, 0, A_2, 0, A_2.Length, true) == 0)
				{
					goto Block_4;
				}
				if (num == A_1)
				{
					goto Block_5;
				}
			}
			return null;
			Block_4:
			return this[num];
			Block_5:
			return null;
		}

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0005FD26 File Offset: 0x0005DF26
		// (set) Token: 0x06000E81 RID: 3713 RVA: 0x0005FD2E File Offset: 0x0005DF2E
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

		// Token: 0x06000E82 RID: 3714 RVA: 0x0005FD37 File Offset: 0x0005DF37
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return TypeDescriptor.GetProperties(typeof(GridEXValueListItem));
			}
			return null;
		}

		// Token: 0x06000E83 RID: 3715 RVA: 0x0005FD4D File Offset: 0x0005DF4D
		string ITypedList.GetListName(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return global::a.a("ᒿᓊᓕᓞᓎᒵᓒᓜᓝ");
			}
			return global::a.a("");
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x0005FD68 File Offset: 0x0005DF68
		protected override JanusValueItemBase CreateValueItem(object value, string text, Image image)
		{
			return new GridEXValueListItem(value, text)
			{
				Image = image
			};
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x0005FD85 File Offset: 0x0005DF85
		public bool Contains(object value)
		{
			return base.BaseContains(value);
		}
	}
}
