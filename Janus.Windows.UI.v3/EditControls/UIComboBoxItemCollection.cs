using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using Janus.Windows.Common.Layouts;
using Janus.Windows.UI;

namespace Janus.Windows.EditControls
{
	// Token: 0x0200002C RID: 44
	public class UIComboBoxItemCollection : CollectionBase, IJanusXmlLayoutsSupport, ITypedList
	{
		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x0600099F RID: 2463 RVA: 0x0002EFBF File Offset: 0x0002D1BF
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x0002EFC2 File Offset: 0x0002D1C2
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x060009A1 RID: 2465 RVA: 0x0002EFC5 File Offset: 0x0002D1C5
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return global::a.a("ᒲᓝᓎᓖ");
			}
		}

		// Token: 0x060009A2 RID: 2466 RVA: 0x0002EFD4 File Offset: 0x0002D1D4
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(UIComboBoxItem), null); uicomboBoxItem != null; uicomboBoxItem = (UIComboBoxItem)JanusLayoutReader.GetPropertyValue(info, global::a.a("ᒲᓝᓎᓖ") + num, typeof(UIComboBoxItem), null))
			{
				base.InnerList.Add(uicomboBoxItem);
				uicomboBoxItem.a(this);
				num++;
			}
		}

		// Token: 0x060009A3 RID: 2467 RVA: 0x0002F058 File Offset: 0x0002D258
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in this)
			{
				UIComboBoxItem value = (UIComboBoxItem)obj;
				info.AddValue(global::a.a("ᒲᓝᓎᓖ") + num, value);
				num++;
			}
		}

		// Token: 0x060009A4 RID: 2468 RVA: 0x0002F0C8 File Offset: 0x0002D2C8
		internal UIComboBoxItemCollection(UIComboBase comboBox)
		{
			this.a = comboBox;
		}

		// Token: 0x060009A5 RID: 2469 RVA: 0x0002F0D8 File Offset: 0x0002D2D8
		public void Add(UIComboBoxItem item)
		{
			if (!this.a.e())
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒐᓝᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᒲᓝᓎᓖᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓜᒉᓜᓎᓝ"));
			}
			if (item == null)
			{
				throw new ArgumentNullException(global::a.a("ᓒᓝᓎᓖ"), global::a.a("ᒬᓊᓗᒉᓗᓘᓝᒉᓊᓍᓍᒉᓊᒉᓗᓞᓕᓕᒉᓒᓝᓎᓖ"));
			}
			if (item.a() != null)
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᒉᓒᓝᓎᓖᒉᓢᓘᓞᒉᓊᓛᓎᒉᓝᓛᓢᓒᓗᓐᒉᓝᓘᒉᓊᓍᓍᒕᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒾᒲᒬᓘᓖᓋᓘᒫᓘᓡᒲᓝᓎᓖᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ"));
			}
			if (this.a)
			{
				JNSCU a_ = new JNSCU();
				item.a = base.List.Count - 1;
				int index = this.a(item, 0, base.List.Count - 1, a_, 0);
				base.List.Insert(index, item);
				this.b();
			}
			else
			{
				item.b = base.List.Count;
				base.List.Add(item);
			}
			item.a(this);
		}

		// Token: 0x060009A6 RID: 2470 RVA: 0x0002F1AC File Offset: 0x0002D3AC
		public void Insert(int index, UIComboBoxItem item)
		{
			if (this.a)
			{
				JNSCU a_ = new JNSCU();
				item.a = index;
				int index2 = this.a(item, 0, base.List.Count - 1, a_, 0);
				base.List.Insert(index2, item);
			}
			else
			{
				item.b = index;
				base.List.Insert(index, item);
			}
			this.b();
		}

		// Token: 0x060009A7 RID: 2471 RVA: 0x0002F210 File Offset: 0x0002D410
		public void AddRange(UIComboBoxItem[] items)
		{
			foreach (UIComboBoxItem item in items)
			{
				this.Add(item);
			}
		}

		// Token: 0x060009A8 RID: 2472 RVA: 0x0002F238 File Offset: 0x0002D438
		public UIComboBoxItem Add(object value)
		{
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(value);
			this.Add(uicomboBoxItem);
			return uicomboBoxItem;
		}

		// Token: 0x060009A9 RID: 2473 RVA: 0x0002F254 File Offset: 0x0002D454
		private int a(UIComboBoxItem A_1, int A_2, int A_3, JNSCU A_4, int A_5)
		{
			if (A_2 > A_3)
			{
				return A_2;
			}
			A_5 = (A_3 + A_2) / 2;
			UIComboBoxItem x = (UIComboBoxItem)base.List[A_5];
			int num = A_4.Compare(x, A_1);
			if (num == 0)
			{
				return A_5;
			}
			if (num > 0)
			{
				return this.a(A_1, A_2, A_5 - 1, A_4, A_5);
			}
			return this.a(A_1, A_5 + 1, A_3, A_4, A_5);
		}

		// Token: 0x060009AA RID: 2474 RVA: 0x0002F2B8 File Offset: 0x0002D4B8
		public UIComboBoxItem Add(string text, object value)
		{
			UIComboBoxItem uicomboBoxItem = new UIComboBoxItem(text, value);
			this.Add(uicomboBoxItem);
			return uicomboBoxItem;
		}

		// Token: 0x060009AB RID: 2475 RVA: 0x0002F2D8 File Offset: 0x0002D4D8
		internal void a(UIComboBoxItem A_1)
		{
			if (this.a)
			{
				JNSCU a_ = new JNSCU();
				A_1.a = base.List.Count - 1;
				int index = this.a(A_1, 0, base.List.Count - 1, a_, 0);
				base.List.Insert(index, A_1);
				this.b();
			}
			else
			{
				A_1.b = base.List.Count;
				base.List.Add(A_1);
			}
			A_1.a(this);
		}

		// Token: 0x060009AC RID: 2476 RVA: 0x0002F358 File Offset: 0x0002D558
		internal void a(int A_1, UIComboBoxItem A_2)
		{
			if (A_1 >= base.List.Count)
			{
				this.a(A_2);
				return;
			}
			if (this.a)
			{
				JNSCU a_ = new JNSCU();
				A_2.a = A_1;
				int index = this.a(A_2, 0, base.List.Count - 1, a_, 0);
				base.List.Insert(index, A_2);
			}
			else
			{
				A_2.b = A_1;
				base.List.Insert(A_1, A_2);
			}
			A_2.a(this);
			this.b();
		}

		// Token: 0x170001BC RID: 444
		public UIComboBoxItem this[int index]
		{
			get
			{
				return (UIComboBoxItem)base.List[index];
			}
		}

		// Token: 0x060009AE RID: 2478 RVA: 0x0002F3EB File Offset: 0x0002D5EB
		internal UIComboBoxItem a(int A_1)
		{
			if (A_1 >= 0 && A_1 < base.Count)
			{
				return (UIComboBoxItem)base.List[A_1];
			}
			return null;
		}

		// Token: 0x170001BD RID: 445
		public UIComboBoxItem this[object value]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
					if (JNSBD.a(value, uicomboBoxItem.Value, null, true) == 0)
					{
						return uicomboBoxItem;
					}
				}
				return null;
			}
		}

		// Token: 0x060009B0 RID: 2480 RVA: 0x0002F47C File Offset: 0x0002D67C
		public bool Contains(object value)
		{
			foreach (object obj in base.InnerList)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				if (JNSBD.a(value, uicomboBoxItem.Value, null, true) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009B1 RID: 2481 RVA: 0x0002F4E8 File Offset: 0x0002D6E8
		internal UIComboBoxItem a(FontFamily A_1)
		{
			UIComboBoxItem result;
			try
			{
				foreach (object obj in base.InnerList)
				{
					UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
					FontFamily fontFamily = ((Font)uicomboBoxItem.Value).FontFamily;
					if (JNSBD.b(A_1, fontFamily, null, true) == 0)
					{
						return uicomboBoxItem;
					}
				}
				result = null;
			}
			catch
			{
				result = null;
			}
			return result;
		}

		// Token: 0x170001BE RID: 446
		public UIComboBoxItem this[string text]
		{
			get
			{
				CultureInfo invariantCulture = CultureInfo.InvariantCulture;
				foreach (object obj in base.InnerList)
				{
					UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
					if (string.Compare(uicomboBoxItem.Text, text, true, invariantCulture) == 0)
					{
						return uicomboBoxItem;
					}
				}
				return null;
			}
		}

		// Token: 0x060009B3 RID: 2483 RVA: 0x0002F5E8 File Offset: 0x0002D7E8
		public bool Contains(string text)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.InnerList)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				if (string.Compare(uicomboBoxItem.Text, text, true, invariantCulture) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060009B4 RID: 2484 RVA: 0x0002F65C File Offset: 0x0002D85C
		public int IndexOf(UIComboBoxItem item)
		{
			if (item == null)
			{
				return -1;
			}
			return base.InnerList.IndexOf(item);
		}

		// Token: 0x060009B5 RID: 2485 RVA: 0x0002F670 File Offset: 0x0002D870
		internal void a()
		{
			if (this.a)
			{
				this.a = false;
				JNSCV comparer = new JNSCV();
				base.InnerList.Sort(comparer);
				this.b();
			}
		}

		// Token: 0x060009B6 RID: 2486 RVA: 0x0002F6A4 File Offset: 0x0002D8A4
		public void Sort()
		{
			if (!this.a)
			{
				for (int i = 0; i < base.List.Count; i++)
				{
					((UIComboBoxItem)base.List[i]).a = i;
				}
			}
			this.a = true;
			JNSCU comparer = new JNSCU();
			base.InnerList.Sort(comparer);
			this.b();
		}

		// Token: 0x060009B7 RID: 2487 RVA: 0x0002F705 File Offset: 0x0002D905
		public void Remove(UIComboBoxItem item)
		{
			if (!this.a.e())
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒐᓝᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᒲᓝᓎᓖᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓜᒉᓜᓎᓝ"));
			}
			item.b = -1;
			base.InnerList.Remove(item);
			item.a(null);
			this.b();
		}

		// Token: 0x060009B8 RID: 2488 RVA: 0x0002F744 File Offset: 0x0002D944
		internal void b(UIComboBoxItem A_1)
		{
			A_1.b = -1;
			base.InnerList.Remove(A_1);
			A_1.a(null);
			this.b();
		}

		// Token: 0x060009B9 RID: 2489 RVA: 0x0002F768 File Offset: 0x0002D968
		private void b()
		{
			for (int i = 0; i < base.List.Count; i++)
			{
				((UIComboBoxItem)base.List[i]).b = i;
			}
		}

		// Token: 0x060009BA RID: 2490 RVA: 0x0002F7A2 File Offset: 0x0002D9A2
		internal void a(UIComboBoxItem A_1, int A_2)
		{
			this.b(A_1);
			A_1.b = A_2;
			base.InnerList.Insert(A_2, A_1);
			A_1.a(this);
		}

		// Token: 0x060009BB RID: 2491 RVA: 0x0002F7C8 File Offset: 0x0002D9C8
		internal void c()
		{
			foreach (object obj in base.List)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				uicomboBoxItem.b = -1;
				uicomboBoxItem.DataRow = null;
				uicomboBoxItem.a(null);
			}
			base.InnerList.Clear();
		}

		// Token: 0x060009BC RID: 2492 RVA: 0x0002F83C File Offset: 0x0002DA3C
		protected override void OnClear()
		{
			if (!this.a.e())
			{
				throw new InvalidOperationException(global::a.a("ᒬᓊᓗᒐᓝᒉᓖᓘᓍᓒᓏᓢᒉᓝᓑᓎᒉᒲᓝᓎᓖᓜᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓠᓑᓎᓗᒉᓝᓑᓎᒉᒭᓊᓝᓊᒼᓘᓞᓛᓌᓎᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓒᓜᒉᓜᓎᓝ"));
			}
			foreach (object obj in base.InnerList)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				uicomboBoxItem.b = -1;
				uicomboBoxItem.a(null);
			}
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x0002F8BC File Offset: 0x0002DABC
		protected override void OnRemoveComplete(int index, object value)
		{
			if (this.a != null && this.a is UIComboBox)
			{
				UIComboBox uicomboBox = this.a as UIComboBox;
				if (uicomboBox.SelectedItem == value)
				{
					uicomboBox.SelectedItem = null;
				}
			}
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x0002F8FC File Offset: 0x0002DAFC
		internal UIComboBoxItem a(string A_1)
		{
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			foreach (object obj in base.InnerList)
			{
				UIComboBoxItem uicomboBoxItem = (UIComboBoxItem)obj;
				string text = uicomboBoxItem.Text;
				if (text != null && text.Length >= A_1.Length && string.Compare(text, 0, A_1, 0, A_1.Length, true, invariantCulture) == 0)
				{
					return uicomboBoxItem;
				}
			}
			return null;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x0002F990 File Offset: 0x0002DB90
		internal UIComboBoxItem a(int A_1, string A_2)
		{
			int num = A_1;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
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
				if (text != null && text.Length >= A_2.Length && string.Compare(text, 0, A_2, 0, A_2.Length, true, invariantCulture) == 0)
				{
					goto Block_5;
				}
				if (num == A_1)
				{
					goto Block_6;
				}
			}
			return null;
			Block_5:
			return this[num];
			Block_6:
			return null;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x0002F9F8 File Offset: 0x0002DBF8
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return TypeDescriptor.GetProperties(typeof(UIComboBoxItem));
			}
			return null;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x0002FA0E File Offset: 0x0002DC0E
		string ITypedList.GetListName(PropertyDescriptor[] properties)
		{
			if (properties == null)
			{
				return global::a.a("ᒾᒲᒬᓘᓖᓋᓘᒫᓘᓡᒲᓝᓎᓖᒬᓘᓕᓕᓎᓌᓝᓒᓘᓗ");
			}
			return global::a.a("");
		}

		// Token: 0x040002B9 RID: 697
		internal UIComboBase a;

		// Token: 0x040002BA RID: 698
		internal bool a;
	}
}
