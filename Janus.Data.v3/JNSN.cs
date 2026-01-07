using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Runtime.CompilerServices;

namespace Janus.Data
{
	// Token: 0x02000029 RID: 41
	[DefaultMember("Item")]
	internal class JNSN : IBindingList, IList, ICollection, IEnumerable, ITypedList
	{
		// Token: 0x06000489 RID: 1161 RVA: 0x0000FCE6 File Offset: 0x0000ECE6
		internal JNSN(JNSP manager, DataRowView parentRow)
		{
			this.a = parentRow;
			this.a = manager;
			this.a = new ArrayList();
			this.a = parentRow.Row;
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000FD14 File Offset: 0x0000ED14
		internal bool a(object[] A_1)
		{
			if (this.a == null)
			{
				return false;
			}
			if (A_1 == null)
			{
				return false;
			}
			if (this.a.Length != A_1.Length)
			{
				return false;
			}
			int num = this.a.Length;
			for (int i = 0; i < num; i++)
			{
				if (!this.a[i].Equals(A_1[i]))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000FD69 File Offset: 0x0000ED69
		internal DataRowView a()
		{
			return this.a;
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000FD71 File Offset: 0x0000ED71
		internal object a()
		{
			return this.a;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000FD7C File Offset: 0x0000ED7C
		internal void a()
		{
			if (!this.a)
			{
				foreach (object obj in this.a)
				{
					JNSM jnsm = (JNSM)obj;
					jnsm.a(null);
				}
				this.a.b(this);
				this.a = null;
				this.a.Clear();
				this.a = null;
				this.a = null;
				this.a = true;
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000FE10 File Offset: 0x0000EE10
		internal DataRowView a(int A_1)
		{
			if (A_1 >= 0 && A_1 < this.a.Count)
			{
				return ((JNSM)this.a[A_1]).a();
			}
			return null;
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0000FE3C File Offset: 0x0000EE3C
		internal void a(JNSM A_1)
		{
			A_1.a(this);
			if (!this.b)
			{
				int num = this.a.BinarySearch(A_1);
				if (num < 0)
				{
					num = -num;
					num--;
					this.a.Insert(num, A_1);
					this.a(new ListChangedEventArgs(ListChangedType.ItemAdded, num, -1));
					return;
				}
			}
			else
			{
				this.a.Add(A_1);
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0000FE9C File Offset: 0x0000EE9C
		internal void b(JNSM A_1)
		{
			if (A_1.a() == this)
			{
				A_1.a(null);
				int num = this.a.IndexOf(A_1);
				this.a.RemoveAt(num);
				this.a(new ListChangedEventArgs(ListChangedType.ItemDeleted, num, -1));
			}
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0000FEE0 File Offset: 0x0000EEE0
		internal int a(DataRowView A_1)
		{
			if (this.a != null)
			{
				DataRelation dataRelation = this.a.a();
				for (int i = 0; i < dataRelation.ParentColumns.Length; i++)
				{
					int num = JNSA.a(this.a.a.CurrentCulture, this.a[dataRelation.ParentColumns[i].ColumnName], A_1[dataRelation.ChildColumns[i].ColumnName], null, !dataRelation.ChildTable.CaseSensitive, false);
					if (num != 0)
					{
						return num;
					}
				}
				return 0;
			}
			return 1;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0000FF6D File Offset: 0x0000EF6D
		internal int a(JNSM A_1)
		{
			return this.a(A_1.a());
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000FF7B File Offset: 0x0000EF7B
		internal void a(object A_1)
		{
			this.a.a((DataRowView)A_1);
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0000FF8E File Offset: 0x0000EF8E
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.a.GetEnumerator();
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0000FF9B File Offset: 0x0000EF9B
		void ICollection.CopyTo(Array array, int index)
		{
			this.a.CopyTo(array, index);
		}

		// Token: 0x17000131 RID: 305
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000FFAA File Offset: 0x0000EFAA
		int ICollection.Count
		{
			get
			{
				if (this.a)
				{
					throw new Exception(global::a.a("ᒻᓎᓕᓊᓝᓎᓍᒭᓊᓝᓊᒿᓒᓎᓠᒉᓒᓜᒉᓍᓒᓜᓙᓘᓜᓎᓍ"));
				}
				return this.a.Count;
			}
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x06000497 RID: 1175 RVA: 0x0000FFCF File Offset: 0x0000EFCF
		object ICollection.SyncRoot
		{
			get
			{
				return this.a.SyncRoot;
			}
		}

		// Token: 0x17000133 RID: 307
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000FFDC File Offset: 0x0000EFDC
		bool ICollection.IsSynchronized
		{
			get
			{
				return this.a.IsSynchronized;
			}
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0000FFE9 File Offset: 0x0000EFE9
		int IList.Add(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000FFF0 File Offset: 0x0000EFF0
		void IList.Clear()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0000FFF7 File Offset: 0x0000EFF7
		bool IList.Contains(object value)
		{
			return this.a.Contains(value);
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x00010005 File Offset: 0x0000F005
		int IList.IndexOf(object value)
		{
			return this.a.IndexOf(value);
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x00010013 File Offset: 0x0000F013
		void IList.Insert(int index, object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000134 RID: 308
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0001001A File Offset: 0x0000F01A
		bool IList.IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000135 RID: 309
		// (get) Token: 0x0600049F RID: 1183 RVA: 0x0001001D File Offset: 0x0000F01D
		bool IList.IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x00010020 File Offset: 0x0000F020
		void IList.Remove(object value)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x00010027 File Offset: 0x0000F027
		void IList.RemoveAt(int index)
		{
			((JNSM)this.a[index]).a();
		}

		// Token: 0x17000136 RID: 310
		object IList.this[int index]
		{
			get
			{
				return this.a(index);
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0001004F File Offset: 0x0000F04F
		void IBindingList.AddIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x00010054 File Offset: 0x0000F054
		object IBindingList.AddNew()
		{
			if (this.a != null)
			{
				DataRowView dataRowView = this.a.a().AddNew();
				for (int i = 0; i < this.a.a().ParentColumns.Length; i++)
				{
					dataRowView[this.a.a().ChildColumns[i].ColumnName] = this.a[this.a.a().ParentColumns[i].ColumnName];
				}
				return dataRowView;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x17000137 RID: 311
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x000100DD File Offset: 0x0000F0DD
		bool IBindingList.AllowEdit
		{
			get
			{
				return this.a != null && this.a.a().AllowEdit;
			}
		}

		// Token: 0x17000138 RID: 312
		// (get) Token: 0x060004A7 RID: 1191 RVA: 0x000100F9 File Offset: 0x0000F0F9
		bool IBindingList.AllowNew
		{
			get
			{
				return this.a != null && this.a.a().AllowNew;
			}
		}

		// Token: 0x17000139 RID: 313
		// (get) Token: 0x060004A8 RID: 1192 RVA: 0x00010115 File Offset: 0x0000F115
		bool IBindingList.AllowRemove
		{
			get
			{
				return this.a != null && this.a.a().AllowDelete;
			}
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00010131 File Offset: 0x0000F131
		void IBindingList.ApplySort(PropertyDescriptor property, ListSortDirection direction)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00010138 File Offset: 0x0000F138
		int IBindingList.Find(PropertyDescriptor property, object key)
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700013A RID: 314
		// (get) Token: 0x060004AB RID: 1195 RVA: 0x0001013F File Offset: 0x0000F13F
		bool IBindingList.IsSorted
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x00010142 File Offset: 0x0000F142
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void a(ListChangedEventHandler A_1)
		{
			this.a = (ListChangedEventHandler)Delegate.Combine(this.a, A_1);
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0001015B File Offset: 0x0000F15B
		[MethodImpl(MethodImplOptions.Synchronized)]
		private void b(ListChangedEventHandler A_1)
		{
			this.a = (ListChangedEventHandler)Delegate.Remove(this.a, A_1);
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060004AE RID: 1198 RVA: 0x00010174 File Offset: 0x0000F174
		// (remove) Token: 0x060004AF RID: 1199 RVA: 0x0001018D File Offset: 0x0000F18D
		event ListChangedEventHandler IBindingList.ListChanged
		{
			add
			{
				this.a = (ListChangedEventHandler)Delegate.Combine(this.a, value);
			}
			remove
			{
				this.a = (ListChangedEventHandler)Delegate.Remove(this.a, value);
			}
		}

		// Token: 0x060004B0 RID: 1200 RVA: 0x000101A6 File Offset: 0x0000F1A6
		void IBindingList.RemoveIndex(PropertyDescriptor property)
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x000101A8 File Offset: 0x0000F1A8
		void IBindingList.RemoveSort()
		{
			throw new NotImplementedException();
		}

		// Token: 0x1700013B RID: 315
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x000101AF File Offset: 0x0000F1AF
		ListSortDirection IBindingList.SortDirection
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700013C RID: 316
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x000101B6 File Offset: 0x0000F1B6
		PropertyDescriptor IBindingList.SortProperty
		{
			get
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x1700013D RID: 317
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x000101BD File Offset: 0x0000F1BD
		bool IBindingList.SupportsChangeNotification
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700013E RID: 318
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x000101C0 File Offset: 0x0000F1C0
		bool IBindingList.SupportsSearching
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700013F RID: 319
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x000101C3 File Offset: 0x0000F1C3
		bool IBindingList.SupportsSorting
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x000101C6 File Offset: 0x0000F1C6
		private void a(ListChangedEventArgs A_1)
		{
			if (this.a != null)
			{
				this.a(this, A_1);
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x000101E0 File Offset: 0x0000F1E0
		internal void c(JNSM A_1)
		{
			int newIndex = this.a.IndexOf(A_1);
			this.a(new ListChangedEventArgs(ListChangedType.ItemChanged, newIndex, -1));
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00010208 File Offset: 0x0000F208
		internal void a(bool A_1)
		{
			this.b = true;
			if (A_1)
			{
				this.a.Clear();
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x0001021F File Offset: 0x0000F21F
		internal void b()
		{
			this.a.Sort();
			this.b = false;
			this.a(new ListChangedEventArgs(ListChangedType.Reset, -1));
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00010240 File Offset: 0x0000F240
		PropertyDescriptorCollection ITypedList.GetItemProperties(PropertyDescriptor[] accessors)
		{
			return ((ITypedList)this.a.a()).GetItemProperties(accessors);
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00010253 File Offset: 0x0000F253
		string ITypedList.GetListName(PropertyDescriptor[] accessors)
		{
			return global::a.a("");
		}

		// Token: 0x040000FD RID: 253
		private DataRowView a;

		// Token: 0x040000FE RID: 254
		private ArrayList a;

		// Token: 0x040000FF RID: 255
		private JNSP a;

		// Token: 0x04000100 RID: 256
		private object a;

		// Token: 0x04000101 RID: 257
		internal object[] a;

		// Token: 0x04000102 RID: 258
		private bool a;

		// Token: 0x04000103 RID: 259
		private ListChangedEventHandler a;

		// Token: 0x04000104 RID: 260
		private bool b;
	}
}
