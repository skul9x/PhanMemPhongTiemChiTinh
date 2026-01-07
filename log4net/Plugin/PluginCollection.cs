using System;
using System.Collections;
using log4net.Util;

namespace log4net.Plugin
{
	// Token: 0x0200000D RID: 13
	public class PluginCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06000043 RID: 67 RVA: 0x000027EB File Offset: 0x000017EB
		public static PluginCollection ReadOnly(PluginCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new PluginCollection.ReadOnlyPluginCollection(list);
		}

		// Token: 0x06000044 RID: 68 RVA: 0x00002801 File Offset: 0x00001801
		public PluginCollection()
		{
			this.m_array = new IPlugin[16];
		}

		// Token: 0x06000045 RID: 69 RVA: 0x00002816 File Offset: 0x00001816
		public PluginCollection(int capacity)
		{
			this.m_array = new IPlugin[capacity];
		}

		// Token: 0x06000046 RID: 70 RVA: 0x0000282A File Offset: 0x0000182A
		public PluginCollection(PluginCollection c)
		{
			this.m_array = new IPlugin[c.Count];
			this.AddRange(c);
		}

		// Token: 0x06000047 RID: 71 RVA: 0x0000284B File Offset: 0x0000184B
		public PluginCollection(IPlugin[] a)
		{
			this.m_array = new IPlugin[a.Length];
			this.AddRange(a);
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00002869 File Offset: 0x00001869
		public PluginCollection(ICollection col)
		{
			this.m_array = new IPlugin[col.Count];
			this.AddRange(col);
		}

		// Token: 0x06000049 RID: 73 RVA: 0x0000288A File Offset: 0x0000188A
		protected internal PluginCollection(PluginCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600004A RID: 74 RVA: 0x00002899 File Offset: 0x00001899
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000028A1 File Offset: 0x000018A1
		public virtual void CopyTo(IPlugin[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000028AB File Offset: 0x000018AB
		public virtual void CopyTo(IPlugin[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000028DF File Offset: 0x000018DF
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000028EC File Offset: 0x000018EC
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x17000017 RID: 23
		public virtual IPlugin this[int index]
		{
			get
			{
				this.ValidateIndex(index);
				return this.m_array[index];
			}
			set
			{
				this.ValidateIndex(index);
				this.m_version++;
				this.m_array[index] = value;
			}
		}

		// Token: 0x06000051 RID: 81 RVA: 0x0000292C File Offset: 0x0000192C
		public virtual int Add(IPlugin item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x06000052 RID: 82 RVA: 0x00002984 File Offset: 0x00001984
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new IPlugin[16];
			this.m_count = 0;
		}

		// Token: 0x06000053 RID: 83 RVA: 0x000029A8 File Offset: 0x000019A8
		public virtual object Clone()
		{
			PluginCollection pluginCollection = new PluginCollection(this.m_count);
			Array.Copy(this.m_array, 0, pluginCollection.m_array, 0, this.m_count);
			pluginCollection.m_count = this.m_count;
			pluginCollection.m_version = this.m_version;
			return pluginCollection;
		}

		// Token: 0x06000054 RID: 84 RVA: 0x000029F4 File Offset: 0x000019F4
		public virtual bool Contains(IPlugin item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000055 RID: 85 RVA: 0x00002A28 File Offset: 0x00001A28
		public virtual int IndexOf(IPlugin item)
		{
			for (int num = 0; num != this.m_count; num++)
			{
				if (this.m_array[num].Equals(item))
				{
					return num;
				}
			}
			return -1;
		}

		// Token: 0x06000056 RID: 86 RVA: 0x00002A5C File Offset: 0x00001A5C
		public virtual void Insert(int index, IPlugin item)
		{
			this.ValidateIndex(index, true);
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index, this.m_array, index + 1, this.m_count - index);
			}
			this.m_array[index] = item;
			this.m_count++;
			this.m_version++;
		}

		// Token: 0x06000057 RID: 87 RVA: 0x00002ADC File Offset: 0x00001ADC
		public virtual void Remove(IPlugin item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002B18 File Offset: 0x00001B18
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			IPlugin[] sourceArray = new IPlugin[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000059 RID: 89 RVA: 0x00002B89 File Offset: 0x00001B89
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00002B8C File Offset: 0x00001B8C
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00002B8F File Offset: 0x00001B8F
		public virtual PluginCollection.IPluginCollectionEnumerator GetEnumerator()
		{
			return new PluginCollection.Enumerator(this);
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x0600005C RID: 92 RVA: 0x00002B97 File Offset: 0x00001B97
		// (set) Token: 0x0600005D RID: 93 RVA: 0x00002BA4 File Offset: 0x00001BA4
		public virtual int Capacity
		{
			get
			{
				return this.m_array.Length;
			}
			set
			{
				if (value < this.m_count)
				{
					value = this.m_count;
				}
				if (value != this.m_array.Length)
				{
					if (value > 0)
					{
						IPlugin[] array = new IPlugin[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
						return;
					}
					this.m_array = new IPlugin[16];
				}
			}
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00002C04 File Offset: 0x00001C04
		public virtual int AddRange(PluginCollection x)
		{
			if (this.m_count + x.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Count);
			}
			Array.Copy(x.m_array, 0, this.m_array, this.m_count, x.Count);
			this.m_count += x.Count;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00002C80 File Offset: 0x00001C80
		public virtual int AddRange(IPlugin[] x)
		{
			if (this.m_count + x.Length >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + x.Length);
			}
			Array.Copy(x, 0, this.m_array, this.m_count, x.Length);
			this.m_count += x.Length;
			this.m_version++;
			return this.m_count;
		}

		// Token: 0x06000060 RID: 96 RVA: 0x00002CEC File Offset: 0x00001CEC
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((IPlugin)obj);
			}
			return this.m_count;
		}

		// Token: 0x06000061 RID: 97 RVA: 0x00002D74 File Offset: 0x00001D74
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x06000062 RID: 98 RVA: 0x00002D82 File Offset: 0x00001D82
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x06000063 RID: 99 RVA: 0x00002D8C File Offset: 0x00001D8C
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x06000064 RID: 100 RVA: 0x00002DDC File Offset: 0x00001DDC
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x00002E0F File Offset: 0x00001E0F
		void ICollection.CopyTo(Array array, int start)
		{
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x1700001B RID: 27
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (IPlugin)value;
			}
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00002E3D File Offset: 0x00001E3D
		int IList.Add(object x)
		{
			return this.Add((IPlugin)x);
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00002E4B File Offset: 0x00001E4B
		bool IList.Contains(object x)
		{
			return this.Contains((IPlugin)x);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00002E59 File Offset: 0x00001E59
		int IList.IndexOf(object x)
		{
			return this.IndexOf((IPlugin)x);
		}

		// Token: 0x0600006B RID: 107 RVA: 0x00002E67 File Offset: 0x00001E67
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (IPlugin)x);
		}

		// Token: 0x0600006C RID: 108 RVA: 0x00002E76 File Offset: 0x00001E76
		void IList.Remove(object x)
		{
			this.Remove((IPlugin)x);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00002E84 File Offset: 0x00001E84
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00002E8D File Offset: 0x00001E8D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x04000013 RID: 19
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x04000014 RID: 20
		private IPlugin[] m_array;

		// Token: 0x04000015 RID: 21
		private int m_count;

		// Token: 0x04000016 RID: 22
		private int m_version;

		// Token: 0x0200000E RID: 14
		public interface IPluginCollectionEnumerator
		{
			// Token: 0x1700001C RID: 28
			// (get) Token: 0x0600006F RID: 111
			IPlugin Current { get; }

			// Token: 0x06000070 RID: 112
			bool MoveNext();

			// Token: 0x06000071 RID: 113
			void Reset();
		}

		// Token: 0x0200000F RID: 15
		protected internal enum Tag
		{
			// Token: 0x04000018 RID: 24
			Default
		}

		// Token: 0x02000010 RID: 16
		private sealed class Enumerator : IEnumerator, PluginCollection.IPluginCollectionEnumerator
		{
			// Token: 0x06000072 RID: 114 RVA: 0x00002E9A File Offset: 0x00001E9A
			internal Enumerator(PluginCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x1700001D RID: 29
			// (get) Token: 0x06000073 RID: 115 RVA: 0x00002EBC File Offset: 0x00001EBC
			public IPlugin Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000074 RID: 116 RVA: 0x00002ED0 File Offset: 0x00001ED0
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000075 RID: 117 RVA: 0x00002F1C File Offset: 0x00001F1C
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x1700001E RID: 30
			// (get) Token: 0x06000076 RID: 118 RVA: 0x00002F25 File Offset: 0x00001F25
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04000019 RID: 25
			private readonly PluginCollection m_collection;

			// Token: 0x0400001A RID: 26
			private int m_index;

			// Token: 0x0400001B RID: 27
			private int m_version;
		}

		// Token: 0x02000011 RID: 17
		private sealed class ReadOnlyPluginCollection : PluginCollection
		{
			// Token: 0x06000077 RID: 119 RVA: 0x00002F2D File Offset: 0x00001F2D
			internal ReadOnlyPluginCollection(PluginCollection list) : base(PluginCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x06000078 RID: 120 RVA: 0x00002F3D File Offset: 0x00001F3D
			public override void CopyTo(IPlugin[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x06000079 RID: 121 RVA: 0x00002F4B File Offset: 0x00001F4B
			public override void CopyTo(IPlugin[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x1700001F RID: 31
			// (get) Token: 0x0600007A RID: 122 RVA: 0x00002F5A File Offset: 0x00001F5A
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x17000020 RID: 32
			// (get) Token: 0x0600007B RID: 123 RVA: 0x00002F67 File Offset: 0x00001F67
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x17000021 RID: 33
			// (get) Token: 0x0600007C RID: 124 RVA: 0x00002F74 File Offset: 0x00001F74
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x17000022 RID: 34
			public override IPlugin this[int i]
			{
				get
				{
					return this.m_collection[i];
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x0600007F RID: 127 RVA: 0x00002F9B File Offset: 0x00001F9B
			public override int Add(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000080 RID: 128 RVA: 0x00002FA7 File Offset: 0x00001FA7
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000081 RID: 129 RVA: 0x00002FB3 File Offset: 0x00001FB3
			public override bool Contains(IPlugin x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x06000082 RID: 130 RVA: 0x00002FC1 File Offset: 0x00001FC1
			public override int IndexOf(IPlugin x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x06000083 RID: 131 RVA: 0x00002FCF File Offset: 0x00001FCF
			public override void Insert(int pos, IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000084 RID: 132 RVA: 0x00002FDB File Offset: 0x00001FDB
			public override void Remove(IPlugin x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000085 RID: 133 RVA: 0x00002FE7 File Offset: 0x00001FE7
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x17000023 RID: 35
			// (get) Token: 0x06000086 RID: 134 RVA: 0x00002FF3 File Offset: 0x00001FF3
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000024 RID: 36
			// (get) Token: 0x06000087 RID: 135 RVA: 0x00002FF6 File Offset: 0x00001FF6
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06000088 RID: 136 RVA: 0x00002FF9 File Offset: 0x00001FF9
			public override PluginCollection.IPluginCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x17000025 RID: 37
			// (get) Token: 0x06000089 RID: 137 RVA: 0x00003006 File Offset: 0x00002006
			// (set) Token: 0x0600008A RID: 138 RVA: 0x00003013 File Offset: 0x00002013
			public override int Capacity
			{
				get
				{
					return this.m_collection.Capacity;
				}
				set
				{
					throw new NotSupportedException("This is a Read Only Collection and can not be modified");
				}
			}

			// Token: 0x0600008B RID: 139 RVA: 0x0000301F File Offset: 0x0000201F
			public override int AddRange(PluginCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600008C RID: 140 RVA: 0x0000302B File Offset: 0x0000202B
			public override int AddRange(IPlugin[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0400001C RID: 28
			private readonly PluginCollection m_collection;
		}
	}
}
