using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;

namespace Janus.Data
{
	// Token: 0x0200002D RID: 45
	public class JanusValueItemCollectionBase : IList, ICollection, IJanusValueItemCollection, IEnumerable, ILookUpTable
	{
		// Token: 0x06000556 RID: 1366 RVA: 0x00011B32 File Offset: 0x00010B32
		internal static JanusValueItemCollectionBase a(JanusFieldBase A_0)
		{
			return new JanusValueItemCollectionBase(A_0);
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00011B3A File Offset: 0x00010B3A
		public JanusValueItemCollectionBase() : this(null)
		{
		}

		// Token: 0x06000558 RID: 1368 RVA: 0x00011B43 File Offset: 0x00010B43
		protected JanusValueItemCollectionBase(JanusFieldBase owner)
		{
			this.a = true;
			this.a = owner;
			this.a = new ArrayList();
			this.a = new Hashtable();
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000559 RID: 1369 RVA: 0x00011B6F File Offset: 0x00010B6F
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x00011B7C File Offset: 0x00010B7C
		public void RemoveAt(int index)
		{
			this.BaseRemove(this.BaseGet(index));
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x00011B8C File Offset: 0x00010B8C
		protected JanusValueItemBase BaseAdd(object value, string text)
		{
			JanusValueItemBase janusValueItemBase = this.CreateValueItem(value, text, null);
			this.BaseAdd(janusValueItemBase);
			return janusValueItemBase;
		}

		// Token: 0x0600055C RID: 1372 RVA: 0x00011BAC File Offset: 0x00010BAC
		protected JanusValueItemBase BaseAdd(object value, string text, int imageIndex)
		{
			JanusValueItemBase janusValueItemBase = this.CreateValueItem(value, text, null);
			((IJanusValueItem)janusValueItemBase).ImageIndex = imageIndex;
			this.BaseAdd(janusValueItemBase);
			return janusValueItemBase;
		}

		// Token: 0x0600055D RID: 1373 RVA: 0x00011BD4 File Offset: 0x00010BD4
		protected JanusValueItemBase BaseAdd(object value, string text, Image image)
		{
			JanusValueItemBase janusValueItemBase = this.CreateValueItem(value, text, image);
			this.BaseAdd(janusValueItemBase);
			return janusValueItemBase;
		}

		// Token: 0x0600055E RID: 1374 RVA: 0x00011BF4 File Offset: 0x00010BF4
		protected virtual JanusValueItemBase CreateValueItem(object value, string text, Image image)
		{
			return new JanusValueItemBase(value, text, image);
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600055F RID: 1375 RVA: 0x00011BFE File Offset: 0x00010BFE
		protected JanusFieldBase BaseOwner
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00011C08 File Offset: 0x00010C08
		protected int BaseAdd(JanusValueItemBase item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (item.a() != null)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒿᓊᓕᓞᓎᒵᓒᓜᓝ"));
			}
			object value = ((IJanusValueItem)item).Value;
			int result = this.a.Add(item);
			item.a(this);
			this.b(value, item);
			return result;
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00011C5C File Offset: 0x00010C5C
		protected void BaseInsert(int index, JanusValueItemBase item)
		{
			if (item == null)
			{
				throw new ArgumentNullException();
			}
			if (item.a() != null)
			{
				throw new InvalidOperationException(global::a.a("ᒲᓝᓎᓖᒉᓊᓕᓛᓎᓊᓍᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᒉᒿᓊᓕᓞᓎᒵᓒᓜᓝ"));
			}
			object value = ((IJanusValueItem)item).Value;
			this.a.Insert(index, item);
			item.a(this);
			this.b(value, item);
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00011CB0 File Offset: 0x00010CB0
		internal void a(object A_1, JanusValueItemBase A_2)
		{
			if (A_1 != null)
			{
				JanusValueItemBase janusValueItemBase = this.BaseGet(A_1);
				if (janusValueItemBase == A_2)
				{
					this.a.Remove(A_1);
				}
			}
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00011CD8 File Offset: 0x00010CD8
		internal void b(object A_1, JanusValueItemBase A_2)
		{
			if (A_1 != null && !this.a.ContainsKey(A_1))
			{
				this.a.Add(A_1, A_2);
			}
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00011CF8 File Offset: 0x00010CF8
		protected bool BaseContains(object value)
		{
			if (value != null)
			{
				return this.a.ContainsKey(value);
			}
			return this.BaseGet(value) != null;
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00011D17 File Offset: 0x00010D17
		protected JanusValueItemBase BaseGet(int index)
		{
			return (JanusValueItemBase)this.a[index];
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00011D2C File Offset: 0x00010D2C
		protected JanusValueItemBase BaseGet(object value)
		{
			if (value != null && this.a.ContainsKey(value))
			{
				return (JanusValueItemBase)this.a[value];
			}
			CultureInfo a_ = this.a();
			foreach (object obj in this.a)
			{
				IJanusValueItem janusValueItem = (IJanusValueItem)obj;
				if (JNSA.a(a_, janusValueItem.Value, value, null, true, true) == 0)
				{
					return (JanusValueItemBase)janusValueItem;
				}
			}
			return null;
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00011DCC File Offset: 0x00010DCC
		private CultureInfo a()
		{
			DataSourceManager a_ = null;
			if (this.a != null)
			{
				IJanusTable table = ((IJanusField)this.a).Table;
				if (table != null)
				{
					a_ = table.DataSourceManager;
				}
			}
			return JNSA.a(a_);
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00011E00 File Offset: 0x00010E00
		protected JanusValueItemBase BaseGet(string text)
		{
			CultureInfo a_ = this.a();
			foreach (object obj in this.a)
			{
				IJanusValueItem janusValueItem = (IJanusValueItem)obj;
				if (JNSA.a(a_, janusValueItem.Text, text, null, true, false) == 0)
				{
					return (JanusValueItemBase)janusValueItem;
				}
			}
			return null;
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00011E7C File Offset: 0x00010E7C
		protected int BaseIndexOf(JanusValueItemBase item)
		{
			if (item == null)
			{
				return -1;
			}
			return this.a.IndexOf(item);
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00011E90 File Offset: 0x00010E90
		protected int BaseIndexOf(object value)
		{
			CultureInfo a_ = this.a();
			for (int i = 0; i < this.a.Count; i++)
			{
				IJanusValueItem janusValueItem = (IJanusValueItem)this.a[i];
				if (JNSA.a(a_, janusValueItem.Value, value, null, true, true) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00011EE1 File Offset: 0x00010EE1
		protected void BaseRemove(JanusValueItemBase item)
		{
			if (item.a() == this)
			{
				this.a.Remove(item);
				this.a(((IJanusValueItem)item).Value, item);
				item.a(null);
			}
		}

		// Token: 0x0600056C RID: 1388 RVA: 0x00011F0C File Offset: 0x00010F0C
		protected void BaseRemoveAt(int index)
		{
			this.BaseRemove(this.BaseGet(index));
		}

		// Token: 0x0600056D RID: 1389 RVA: 0x00011F1C File Offset: 0x00010F1C
		protected void BaseClear()
		{
			foreach (object obj in this.a)
			{
				JanusValueItemBase janusValueItemBase = (JanusValueItemBase)obj;
				janusValueItemBase.a(null);
			}
			this.a.Clear();
			this.a.Clear();
		}

		// Token: 0x0600056E RID: 1390 RVA: 0x00011F8C File Offset: 0x00010F8C
		protected void BasePopulateValueList(IEnumerable list, string valueMember, string textMember, string imageMember, Color imageMaskColor, Size imageSize)
		{
			this.BaseClear();
			PropertyDescriptor propertyDescriptor = null;
			PropertyDescriptor propertyDescriptor2 = null;
			PropertyDescriptor propertyDescriptor3 = null;
			bool flag = false;
			foreach (object obj in list)
			{
				if (!flag)
				{
					PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(obj);
					if (valueMember.Length > 0)
					{
						propertyDescriptor = properties.Find(valueMember, true);
					}
					if (textMember.Length > 0)
					{
						propertyDescriptor2 = properties.Find(textMember, true);
					}
					if (imageMember.Length > 0)
					{
						propertyDescriptor3 = properties.Find(imageMember, true);
					}
				}
				string text = global::a.a("");
				if (propertyDescriptor2 != null)
				{
					text = string.Concat(propertyDescriptor2.GetValue(obj));
				}
				else
				{
					text = obj.ToString();
				}
				Image image;
				if (propertyDescriptor3 != null)
				{
					object value = propertyDescriptor3.GetValue(obj);
					if (!JNSA.c(value))
					{
						if (propertyDescriptor3.PropertyType == typeof(byte[]))
						{
							byte[] array = (byte[])value;
							MemoryStream memoryStream = new MemoryStream(array, 0, array.Length, true, true);
							memoryStream.Position = 0L;
							try
							{
								image = Image.FromStream(memoryStream);
							}
							catch
							{
								image = null;
							}
							memoryStream.Close();
							memoryStream = null;
							goto IL_114;
						}
						try
						{
							image = (Image)value;
							goto IL_114;
						}
						catch
						{
							image = null;
							goto IL_114;
						}
					}
					image = null;
				}
				else
				{
					image = null;
				}
				IL_114:
				if (image != null && (!imageSize.IsEmpty || !imageMaskColor.IsEmpty))
				{
					Bitmap bitmap;
					if (!imageSize.IsEmpty)
					{
						bitmap = new Bitmap(image, imageSize);
					}
					else
					{
						bitmap = new Bitmap(image);
					}
					if (!imageMaskColor.IsEmpty)
					{
						bitmap.MakeTransparent(imageMaskColor);
					}
					image = bitmap;
				}
				if (propertyDescriptor != null)
				{
					object value2 = propertyDescriptor.GetValue(obj);
					if (value2 != null)
					{
						this.BaseAdd(value2, text, image);
					}
				}
				else
				{
					this.BaseAdd(obj, text, image);
				}
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600056F RID: 1391 RVA: 0x00012198 File Offset: 0x00011198
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x000121A0 File Offset: 0x000111A0
		protected bool BaseReplaceValues
		{
			get
			{
				return this.a;
			}
			set
			{
				this.a = value;
			}
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x000121A9 File Offset: 0x000111A9
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x000121B6 File Offset: 0x000111B6
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000573 RID: 1395 RVA: 0x000121C5 File Offset: 0x000111C5
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000574 RID: 1396 RVA: 0x000121D2 File Offset: 0x000111D2
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x06000575 RID: 1397 RVA: 0x000121DF File Offset: 0x000111DF
		int IList.Add(object item)
		{
			return this.BaseAdd((JanusValueItemBase)item);
		}

		// Token: 0x06000576 RID: 1398 RVA: 0x000121ED File Offset: 0x000111ED
		void IList.Clear()
		{
			this.BaseClear();
		}

		// Token: 0x06000577 RID: 1399 RVA: 0x000121F5 File Offset: 0x000111F5
		bool IList.Contains(object item)
		{
			return this.a.Contains(item);
		}

		// Token: 0x06000578 RID: 1400 RVA: 0x00012203 File Offset: 0x00011203
		int IList.IndexOf(object item)
		{
			return this.a.IndexOf(item);
		}

		// Token: 0x06000579 RID: 1401 RVA: 0x00012211 File Offset: 0x00011211
		void IList.Insert(int index, object item)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x00012218 File Offset: 0x00011218
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x0600057B RID: 1403 RVA: 0x0001221B File Offset: 0x0001121B
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600057C RID: 1404 RVA: 0x0001221E File Offset: 0x0001121E
		void IList.Remove(object item)
		{
			this.BaseRemove((JanusValueItemBase)item);
		}

		// Token: 0x17000171 RID: 369
		object IList.this[int index]
		{
			get
			{
				return this.a[index];
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0600057F RID: 1407 RVA: 0x00012241 File Offset: 0x00011241
		protected void BaseSort()
		{
			this.a.Sort(new JNST(this.a(), false));
		}

		// Token: 0x06000580 RID: 1408 RVA: 0x0001225A File Offset: 0x0001125A
		internal void a()
		{
			this.a.Sort(new JNST(this.a(), true));
		}

		// Token: 0x17000172 RID: 370
		IJanusValueItem IJanusValueItemCollection.this[int index]
		{
			get
			{
				return this.BaseGet(index);
			}
		}

		// Token: 0x17000173 RID: 371
		IJanusValueItem IJanusValueItemCollection.this[object value]
		{
			get
			{
				return this.BaseGet(value);
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000583 RID: 1411 RVA: 0x00012285 File Offset: 0x00011285
		int IJanusValueItemCollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x0001228D File Offset: 0x0001128D
		void IJanusValueItemCollection.Sort()
		{
			this.BaseSort();
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00012295 File Offset: 0x00011295
		void IJanusValueItemCollection.Clear()
		{
			this.BaseClear();
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0001229D File Offset: 0x0001129D
		IJanusValueItem IJanusValueItemCollection.Add(object value, string text)
		{
			return this.BaseAdd(value, text);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x000122A7 File Offset: 0x000112A7
		IJanusValueItem IJanusValueItemCollection.Add(object value, string text, int imageIndex)
		{
			return this.BaseAdd(value, text, imageIndex);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x000122B2 File Offset: 0x000112B2
		IJanusValueItem IJanusValueItemCollection.Add(object value, string text, Image image)
		{
			return this.BaseAdd(value, text, image);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x000122BD File Offset: 0x000112BD
		void IJanusValueItemCollection.Remove(IJanusValueItem item)
		{
			this.BaseRemove((JanusValueItemBase)item);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x000122CB File Offset: 0x000112CB
		void IJanusValueItemCollection.RemoveAt(int index)
		{
			this.BaseRemoveAt(index);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000122D4 File Offset: 0x000112D4
		bool IJanusValueItemCollection.Contains(object value)
		{
			return this.BaseContains(value);
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600058C RID: 1420 RVA: 0x000122DD File Offset: 0x000112DD
		// (set) Token: 0x0600058D RID: 1421 RVA: 0x000122E5 File Offset: 0x000112E5
		bool IJanusValueItemCollection.ReplaceValues
		{
			get
			{
				return this.BaseReplaceValues;
			}
			set
			{
				this.BaseReplaceValues = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600058E RID: 1422 RVA: 0x000122EE File Offset: 0x000112EE
		bool ILookUpTable.ReplaceValues
		{
			get
			{
				return this.BaseReplaceValues;
			}
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x000122F6 File Offset: 0x000112F6
		IJanusValueItem ILookUpTable.GetItemFromValue(object value)
		{
			return this.BaseGet(value);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00012300 File Offset: 0x00011300
		IJanusValueItem ILookUpTable.GetItemFromText(string text)
		{
			foreach (object obj in ((IEnumerable)this))
			{
				IJanusValueItem janusValueItem = (IJanusValueItem)obj;
				if (string.Compare(text, janusValueItem.Text, true) == 0)
				{
					return janusValueItem;
				}
			}
			return null;
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x00012364 File Offset: 0x00011364
		int IJanusValueItemCollection.Add(IJanusValueItem item)
		{
			return this.BaseAdd((JanusValueItemBase)item);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00012372 File Offset: 0x00011372
		void IJanusValueItemCollection.Insert(int index, IJanusValueItem item)
		{
			this.BaseInsert(index, (JanusValueItemBase)item);
		}

		// Token: 0x0400012B RID: 299
		private ArrayList a;

		// Token: 0x0400012C RID: 300
		private Hashtable a;

		// Token: 0x0400012D RID: 301
		private JanusFieldBase a;

		// Token: 0x0400012E RID: 302
		private bool a;
	}
}
