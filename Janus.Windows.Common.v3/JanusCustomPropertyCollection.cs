using System;
using System.Collections;
using System.Globalization;
using Janus.Windows.Common.Layouts;

namespace Janus.Windows.Common
{
	// Token: 0x0200001D RID: 29
	public class JanusCustomPropertyCollection : IList, ICollection, IEnumerable, IJanusXmlLayoutsSupport
	{
		// Token: 0x060001E9 RID: 489 RVA: 0x00018BAC File Offset: 0x00017BAC
		public JanusCustomPropertyCollection()
		{
			this.a = new ArrayList();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x00018BC0 File Offset: 0x00017BC0
		public JanusCustomProperty Add(string name, object value)
		{
			if (name == null || name.Length == 0)
			{
				throw new ArgumentException(global::a.a("ᒷᓊᓖᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒉᓗᓘᓛᒉᓊᓗᒉᓎᓖᓙᓝᓢᒉᓜᓝᓛᓒᓗᓐᒗ"));
			}
			if (this.Contains(name))
			{
				throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓠᓒᓝᓑᒉᓝᓑᓊᓝᒉᓗᓊᓖᓎᒗ"));
			}
			JanusCustomProperty janusCustomProperty = new JanusCustomProperty(this, name, value);
			this.a.Add(janusCustomProperty);
			return janusCustomProperty;
		}

		// Token: 0x060001EB RID: 491 RVA: 0x00018C18 File Offset: 0x00017C18
		public int Add(JanusCustomProperty property)
		{
			if (property.a() != null)
			{
				if (property.a() == this)
				{
					return this.IndexOf(property);
				}
				throw new InvalidOperationException(global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓢᒉᓋᓎᓕᓘᓗᓐᓜᒉᓝᓘᒉᓊᓗᓘᓝᓑᓎᓛᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒗ"));
			}
			else
			{
				if (property.Name == null || property.Name.Length == 0)
				{
					throw new ArgumentException(global::a.a("ᒷᓊᓖᓎᒉᓌᓊᓗᒉᓗᓘᓝᒉᓋᓎᒉᓗᓞᓕᓕᒉᓗᓘᓛᒉᓊᓗᒉᓎᓖᓙᓝᓢᒉᓜᓝᓛᓒᓗᓐᒗ"));
				}
				if (this.Contains(property.Name))
				{
					throw new InvalidOperationException(global::a.a("ᒽᓑᓎᓛᓎᒉᓒᓜᒉᓊᓕᓛᓎᓊᓍᓢᒉᓊᓗᓘᓝᓑᓎᓛᒉᓙᓛᓘᓙᓎᓛᓝᓢᒉᓠᓒᓝᓑᒉᓝᓑᓊᓝᒉᓗᓊᓖᓎᒗ"));
				}
				property.a(this);
				return this.a.Add(property);
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00018CA4 File Offset: 0x00017CA4
		public int Count
		{
			get
			{
				return this.a.Count;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00018CB4 File Offset: 0x00017CB4
		public void Remove(string propertyName)
		{
			int num = this.IndexOf(propertyName);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00018CD4 File Offset: 0x00017CD4
		public void Remove(JanusCustomProperty property)
		{
			int num = this.IndexOf(property);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00018CF4 File Offset: 0x00017CF4
		public void RemoveAt(int index)
		{
			JanusCustomProperty janusCustomProperty = this[index];
			janusCustomProperty.a(null);
			this.a.RemoveAt(index);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00018D1C File Offset: 0x00017D1C
		public bool Contains(string propertyName)
		{
			return this.IndexOf(propertyName) != -1;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00018D2B File Offset: 0x00017D2B
		public bool Contains(JanusCustomProperty property)
		{
			return this.a.Contains(property);
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00018D39 File Offset: 0x00017D39
		public int IndexOf(JanusCustomProperty property)
		{
			return this.a.IndexOf(property);
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00018D48 File Offset: 0x00017D48
		public int IndexOf(string propertyName)
		{
			for (int i = 0; i < this.a.Count; i++)
			{
				JanusCustomProperty janusCustomProperty = (JanusCustomProperty)this.a[i];
				if (string.Compare(janusCustomProperty.Name, propertyName, true, CultureInfo.InvariantCulture) == 0)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x1700005B RID: 91
		public JanusCustomProperty this[string name]
		{
			get
			{
				int num = this.IndexOf(name);
				if (num != -1)
				{
					return (JanusCustomProperty)this.a[num];
				}
				return null;
			}
		}

		// Token: 0x1700005C RID: 92
		public JanusCustomProperty this[int index]
		{
			get
			{
				return (JanusCustomProperty)this.a[index];
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00018DD4 File Offset: 0x00017DD4
		public void Clear()
		{
			foreach (object obj in this.a)
			{
				JanusCustomProperty janusCustomProperty = (JanusCustomProperty)obj;
				janusCustomProperty.a(null);
			}
			this.a.Clear();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00018E38 File Offset: 0x00017E38
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x00018E47 File Offset: 0x00017E47
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00018E54 File Offset: 0x00017E54
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00018E61 File Offset: 0x00017E61
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00018E6E File Offset: 0x00017E6E
		int IList.Add(object value)
		{
			if (value == null)
			{
				throw new ArgumentNullException();
			}
			return this.Add((JanusCustomProperty)value);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00018E85 File Offset: 0x00017E85
		bool IList.Contains(object value)
		{
			return this.a.Contains(value);
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00018E93 File Offset: 0x00017E93
		int IList.IndexOf(object value)
		{
			return this.a.IndexOf(value);
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00018EA1 File Offset: 0x00017EA1
		void IList.Insert(int index, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001FF RID: 511 RVA: 0x00018EA8 File Offset: 0x00017EA8
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x06000200 RID: 512 RVA: 0x00018EAB File Offset: 0x00017EAB
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00018EAE File Offset: 0x00017EAE
		void IList.Remove(object value)
		{
			this.Remove((JanusCustomProperty)value);
		}

		// Token: 0x17000061 RID: 97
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

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00018ED1 File Offset: 0x00017ED1
		string IJanusXmlLayoutsSupport.CollectionElementName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00018ED4 File Offset: 0x00017ED4
		string IJanusXmlLayoutsSupport.Identifier
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x06000206 RID: 518 RVA: 0x00018ED7 File Offset: 0x00017ED7
		bool IJanusXmlLayoutsSupport.IsCollection
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000207 RID: 519 RVA: 0x00018EDC File Offset: 0x00017EDC
		void IJanusXmlLayoutsSupport.Deserialize(JanusLayoutReader info)
		{
			int num = 0;
			for (PropertyValue propertyValue = info[global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓢ") + num]; propertyValue != null; propertyValue = info[global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓢ") + num])
			{
				JanusCustomProperty janusCustomProperty = new JanusCustomProperty();
				propertyValue.DeserializeObject(janusCustomProperty);
				this.a.Add(janusCustomProperty);
				janusCustomProperty.a(this);
				num++;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00018F50 File Offset: 0x00017F50
		void IJanusXmlLayoutsSupport.Serialize(JanusLayoutWriter info)
		{
			int num = 0;
			foreach (object obj in ((IEnumerable)this))
			{
				JanusCustomProperty value = (JanusCustomProperty)obj;
				info.AddValue(global::a.a("ᒹᓛᓘᓙᓎᓛᓝᓢ") + num, value);
				num++;
			}
		}

		// Token: 0x04000219 RID: 537
		private ArrayList a;
	}
}
