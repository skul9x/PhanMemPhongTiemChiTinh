using System;
using System.Collections;
using log4net.Util;

namespace log4net.Core
{
	// Token: 0x02000097 RID: 151
	public class LevelCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x060003D7 RID: 983 RVA: 0x0000CACC File Offset: 0x0000BACC
		public static LevelCollection ReadOnly(LevelCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new LevelCollection.ReadOnlyLevelCollection(list);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x0000CAE2 File Offset: 0x0000BAE2
		public LevelCollection()
		{
			this.m_array = new Level[16];
		}

		// Token: 0x060003D9 RID: 985 RVA: 0x0000CAF7 File Offset: 0x0000BAF7
		public LevelCollection(int capacity)
		{
			this.m_array = new Level[capacity];
		}

		// Token: 0x060003DA RID: 986 RVA: 0x0000CB0B File Offset: 0x0000BB0B
		public LevelCollection(LevelCollection c)
		{
			this.m_array = new Level[c.Count];
			this.AddRange(c);
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000CB2C File Offset: 0x0000BB2C
		public LevelCollection(Level[] a)
		{
			this.m_array = new Level[a.Length];
			this.AddRange(a);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000CB4A File Offset: 0x0000BB4A
		public LevelCollection(ICollection col)
		{
			this.m_array = new Level[col.Count];
			this.AddRange(col);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000CB6B File Offset: 0x0000BB6B
		protected internal LevelCollection(LevelCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x170000DF RID: 223
		// (get) Token: 0x060003DE RID: 990 RVA: 0x0000CB7A File Offset: 0x0000BB7A
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x060003DF RID: 991 RVA: 0x0000CB82 File Offset: 0x0000BB82
		public virtual void CopyTo(Level[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x060003E0 RID: 992 RVA: 0x0000CB8C File Offset: 0x0000BB8C
		public virtual void CopyTo(Level[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x170000E0 RID: 224
		// (get) Token: 0x060003E1 RID: 993 RVA: 0x0000CBC0 File Offset: 0x0000BBC0
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x0000CBCD File Offset: 0x0000BBCD
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x170000E2 RID: 226
		public virtual Level this[int index]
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

		// Token: 0x060003E5 RID: 997 RVA: 0x0000CC0C File Offset: 0x0000BC0C
		public virtual int Add(Level item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x060003E6 RID: 998 RVA: 0x0000CC64 File Offset: 0x0000BC64
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new Level[16];
			this.m_count = 0;
		}

		// Token: 0x060003E7 RID: 999 RVA: 0x0000CC88 File Offset: 0x0000BC88
		public virtual object Clone()
		{
			LevelCollection levelCollection = new LevelCollection(this.m_count);
			Array.Copy(this.m_array, 0, levelCollection.m_array, 0, this.m_count);
			levelCollection.m_count = this.m_count;
			levelCollection.m_version = this.m_version;
			return levelCollection;
		}

		// Token: 0x060003E8 RID: 1000 RVA: 0x0000CCD4 File Offset: 0x0000BCD4
		public virtual bool Contains(Level item)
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

		// Token: 0x060003E9 RID: 1001 RVA: 0x0000CD08 File Offset: 0x0000BD08
		public virtual int IndexOf(Level item)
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

		// Token: 0x060003EA RID: 1002 RVA: 0x0000CD3C File Offset: 0x0000BD3C
		public virtual void Insert(int index, Level item)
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

		// Token: 0x060003EB RID: 1003 RVA: 0x0000CDBC File Offset: 0x0000BDBC
		public virtual void Remove(Level item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x060003EC RID: 1004 RVA: 0x0000CDF8 File Offset: 0x0000BDF8
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			Level[] sourceArray = new Level[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x060003ED RID: 1005 RVA: 0x0000CE69 File Offset: 0x0000BE69
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x060003EE RID: 1006 RVA: 0x0000CE6C File Offset: 0x0000BE6C
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060003EF RID: 1007 RVA: 0x0000CE6F File Offset: 0x0000BE6F
		public virtual LevelCollection.ILevelCollectionEnumerator GetEnumerator()
		{
			return new LevelCollection.Enumerator(this);
		}

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x060003F0 RID: 1008 RVA: 0x0000CE77 File Offset: 0x0000BE77
		// (set) Token: 0x060003F1 RID: 1009 RVA: 0x0000CE84 File Offset: 0x0000BE84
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
						Level[] array = new Level[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
						return;
					}
					this.m_array = new Level[16];
				}
			}
		}

		// Token: 0x060003F2 RID: 1010 RVA: 0x0000CEE4 File Offset: 0x0000BEE4
		public virtual int AddRange(LevelCollection x)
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

		// Token: 0x060003F3 RID: 1011 RVA: 0x0000CF60 File Offset: 0x0000BF60
		public virtual int AddRange(Level[] x)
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

		// Token: 0x060003F4 RID: 1012 RVA: 0x0000CFCC File Offset: 0x0000BFCC
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((Level)obj);
			}
			return this.m_count;
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0000D054 File Offset: 0x0000C054
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x0000D062 File Offset: 0x0000C062
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x0000D06C File Offset: 0x0000C06C
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x0000D0BC File Offset: 0x0000C0BC
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x0000D0EF File Offset: 0x0000C0EF
		void ICollection.CopyTo(Array array, int start)
		{
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x170000E6 RID: 230
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (Level)value;
			}
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x0000D11D File Offset: 0x0000C11D
		int IList.Add(object x)
		{
			return this.Add((Level)x);
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x0000D12B File Offset: 0x0000C12B
		bool IList.Contains(object x)
		{
			return this.Contains((Level)x);
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x0000D139 File Offset: 0x0000C139
		int IList.IndexOf(object x)
		{
			return this.IndexOf((Level)x);
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0000D147 File Offset: 0x0000C147
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (Level)x);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x0000D156 File Offset: 0x0000C156
		void IList.Remove(object x)
		{
			this.Remove((Level)x);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x0000D164 File Offset: 0x0000C164
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x0000D16D File Offset: 0x0000C16D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x04000172 RID: 370
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x04000173 RID: 371
		private Level[] m_array;

		// Token: 0x04000174 RID: 372
		private int m_count;

		// Token: 0x04000175 RID: 373
		private int m_version;

		// Token: 0x02000098 RID: 152
		public interface ILevelCollectionEnumerator
		{
			// Token: 0x170000E7 RID: 231
			// (get) Token: 0x06000403 RID: 1027
			Level Current { get; }

			// Token: 0x06000404 RID: 1028
			bool MoveNext();

			// Token: 0x06000405 RID: 1029
			void Reset();
		}

		// Token: 0x02000099 RID: 153
		protected internal enum Tag
		{
			// Token: 0x04000177 RID: 375
			Default
		}

		// Token: 0x0200009A RID: 154
		private sealed class Enumerator : IEnumerator, LevelCollection.ILevelCollectionEnumerator
		{
			// Token: 0x06000406 RID: 1030 RVA: 0x0000D17A File Offset: 0x0000C17A
			internal Enumerator(LevelCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x170000E8 RID: 232
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x0000D19C File Offset: 0x0000C19C
			public Level Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000408 RID: 1032 RVA: 0x0000D1B0 File Offset: 0x0000C1B0
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000409 RID: 1033 RVA: 0x0000D1FC File Offset: 0x0000C1FC
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x170000E9 RID: 233
			// (get) Token: 0x0600040A RID: 1034 RVA: 0x0000D205 File Offset: 0x0000C205
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x04000178 RID: 376
			private readonly LevelCollection m_collection;

			// Token: 0x04000179 RID: 377
			private int m_index;

			// Token: 0x0400017A RID: 378
			private int m_version;
		}

		// Token: 0x0200009B RID: 155
		private sealed class ReadOnlyLevelCollection : LevelCollection
		{
			// Token: 0x0600040B RID: 1035 RVA: 0x0000D20D File Offset: 0x0000C20D
			internal ReadOnlyLevelCollection(LevelCollection list) : base(LevelCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x0600040C RID: 1036 RVA: 0x0000D21D File Offset: 0x0000C21D
			public override void CopyTo(Level[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x0600040D RID: 1037 RVA: 0x0000D22B File Offset: 0x0000C22B
			public override void CopyTo(Level[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x170000EA RID: 234
			// (get) Token: 0x0600040E RID: 1038 RVA: 0x0000D23A File Offset: 0x0000C23A
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x170000EB RID: 235
			// (get) Token: 0x0600040F RID: 1039 RVA: 0x0000D247 File Offset: 0x0000C247
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x170000EC RID: 236
			// (get) Token: 0x06000410 RID: 1040 RVA: 0x0000D254 File Offset: 0x0000C254
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x170000ED RID: 237
			public override Level this[int i]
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

			// Token: 0x06000413 RID: 1043 RVA: 0x0000D27B File Offset: 0x0000C27B
			public override int Add(Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000414 RID: 1044 RVA: 0x0000D287 File Offset: 0x0000C287
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000415 RID: 1045 RVA: 0x0000D293 File Offset: 0x0000C293
			public override bool Contains(Level x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x06000416 RID: 1046 RVA: 0x0000D2A1 File Offset: 0x0000C2A1
			public override int IndexOf(Level x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x06000417 RID: 1047 RVA: 0x0000D2AF File Offset: 0x0000C2AF
			public override void Insert(int pos, Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000418 RID: 1048 RVA: 0x0000D2BB File Offset: 0x0000C2BB
			public override void Remove(Level x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000419 RID: 1049 RVA: 0x0000D2C7 File Offset: 0x0000C2C7
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x170000EE RID: 238
			// (get) Token: 0x0600041A RID: 1050 RVA: 0x0000D2D3 File Offset: 0x0000C2D3
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x170000EF RID: 239
			// (get) Token: 0x0600041B RID: 1051 RVA: 0x0000D2D6 File Offset: 0x0000C2D6
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600041C RID: 1052 RVA: 0x0000D2D9 File Offset: 0x0000C2D9
			public override LevelCollection.ILevelCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x170000F0 RID: 240
			// (get) Token: 0x0600041D RID: 1053 RVA: 0x0000D2E6 File Offset: 0x0000C2E6
			// (set) Token: 0x0600041E RID: 1054 RVA: 0x0000D2F3 File Offset: 0x0000C2F3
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

			// Token: 0x0600041F RID: 1055 RVA: 0x0000D2FF File Offset: 0x0000C2FF
			public override int AddRange(LevelCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x0000D30B File Offset: 0x0000C30B
			public override int AddRange(Level[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0400017B RID: 379
			private readonly LevelCollection m_collection;
		}
	}
}
