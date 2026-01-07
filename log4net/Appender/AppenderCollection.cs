using System;
using System.Collections;
using log4net.Util;

namespace log4net.Appender
{
	// Token: 0x020000B7 RID: 183
	public class AppenderCollection : IList, ICollection, IEnumerable, ICloneable
	{
		// Token: 0x06000525 RID: 1317 RVA: 0x0001053A File Offset: 0x0000F53A
		public static AppenderCollection ReadOnly(AppenderCollection list)
		{
			if (list == null)
			{
				throw new ArgumentNullException("list");
			}
			return new AppenderCollection.ReadOnlyAppenderCollection(list);
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x00010550 File Offset: 0x0000F550
		public AppenderCollection()
		{
			this.m_array = new IAppender[16];
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x00010565 File Offset: 0x0000F565
		public AppenderCollection(int capacity)
		{
			this.m_array = new IAppender[capacity];
		}

		// Token: 0x06000528 RID: 1320 RVA: 0x00010579 File Offset: 0x0000F579
		public AppenderCollection(AppenderCollection c)
		{
			this.m_array = new IAppender[c.Count];
			this.AddRange(c);
		}

		// Token: 0x06000529 RID: 1321 RVA: 0x0001059A File Offset: 0x0000F59A
		public AppenderCollection(IAppender[] a)
		{
			this.m_array = new IAppender[a.Length];
			this.AddRange(a);
		}

		// Token: 0x0600052A RID: 1322 RVA: 0x000105B8 File Offset: 0x0000F5B8
		public AppenderCollection(ICollection col)
		{
			this.m_array = new IAppender[col.Count];
			this.AddRange(col);
		}

		// Token: 0x0600052B RID: 1323 RVA: 0x000105D9 File Offset: 0x0000F5D9
		protected internal AppenderCollection(AppenderCollection.Tag tag)
		{
			this.m_array = null;
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x0600052C RID: 1324 RVA: 0x000105E8 File Offset: 0x0000F5E8
		public virtual int Count
		{
			get
			{
				return this.m_count;
			}
		}

		// Token: 0x0600052D RID: 1325 RVA: 0x000105F0 File Offset: 0x0000F5F0
		public virtual void CopyTo(IAppender[] array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x0600052E RID: 1326 RVA: 0x000105FA File Offset: 0x0000F5FA
		public virtual void CopyTo(IAppender[] array, int start)
		{
			if (this.m_count > array.GetUpperBound(0) + 1 - start)
			{
				throw new ArgumentException("Destination array was not long enough.");
			}
			Array.Copy(this.m_array, 0, array, start, this.m_count);
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001062E File Offset: 0x0000F62E
		public virtual bool IsSynchronized
		{
			get
			{
				return this.m_array.IsSynchronized;
			}
		}

		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000530 RID: 1328 RVA: 0x0001063B File Offset: 0x0000F63B
		public virtual object SyncRoot
		{
			get
			{
				return this.m_array.SyncRoot;
			}
		}

		// Token: 0x1700011F RID: 287
		public virtual IAppender this[int index]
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

		// Token: 0x06000533 RID: 1331 RVA: 0x0001067C File Offset: 0x0000F67C
		public virtual int Add(IAppender item)
		{
			if (this.m_count == this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + 1);
			}
			this.m_array[this.m_count] = item;
			this.m_version++;
			return this.m_count++;
		}

		// Token: 0x06000534 RID: 1332 RVA: 0x000106D4 File Offset: 0x0000F6D4
		public virtual void Clear()
		{
			this.m_version++;
			this.m_array = new IAppender[16];
			this.m_count = 0;
		}

		// Token: 0x06000535 RID: 1333 RVA: 0x000106F8 File Offset: 0x0000F6F8
		public virtual object Clone()
		{
			AppenderCollection appenderCollection = new AppenderCollection(this.m_count);
			Array.Copy(this.m_array, 0, appenderCollection.m_array, 0, this.m_count);
			appenderCollection.m_count = this.m_count;
			appenderCollection.m_version = this.m_version;
			return appenderCollection;
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x00010744 File Offset: 0x0000F744
		public virtual bool Contains(IAppender item)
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

		// Token: 0x06000537 RID: 1335 RVA: 0x00010778 File Offset: 0x0000F778
		public virtual int IndexOf(IAppender item)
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

		// Token: 0x06000538 RID: 1336 RVA: 0x000107AC File Offset: 0x0000F7AC
		public virtual void Insert(int index, IAppender item)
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

		// Token: 0x06000539 RID: 1337 RVA: 0x0001082C File Offset: 0x0000F82C
		public virtual void Remove(IAppender item)
		{
			int num = this.IndexOf(item);
			if (num < 0)
			{
				throw new ArgumentException("Cannot remove the specified item because it was not found in the specified Collection.");
			}
			this.m_version++;
			this.RemoveAt(num);
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x00010868 File Offset: 0x0000F868
		public virtual void RemoveAt(int index)
		{
			this.ValidateIndex(index);
			this.m_count--;
			if (index < this.m_count)
			{
				Array.Copy(this.m_array, index + 1, this.m_array, index, this.m_count - index);
			}
			IAppender[] sourceArray = new IAppender[1];
			Array.Copy(sourceArray, 0, this.m_array, this.m_count, 1);
			this.m_version++;
		}

		// Token: 0x17000120 RID: 288
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x000108D9 File Offset: 0x0000F8D9
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000121 RID: 289
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x000108DC File Offset: 0x0000F8DC
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000108DF File Offset: 0x0000F8DF
		public virtual AppenderCollection.IAppenderCollectionEnumerator GetEnumerator()
		{
			return new AppenderCollection.Enumerator(this);
		}

		// Token: 0x17000122 RID: 290
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x000108E7 File Offset: 0x0000F8E7
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x000108F4 File Offset: 0x0000F8F4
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
						IAppender[] array = new IAppender[value];
						Array.Copy(this.m_array, 0, array, 0, this.m_count);
						this.m_array = array;
						return;
					}
					this.m_array = new IAppender[16];
				}
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00010954 File Offset: 0x0000F954
		public virtual int AddRange(AppenderCollection x)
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

		// Token: 0x06000541 RID: 1345 RVA: 0x000109D0 File Offset: 0x0000F9D0
		public virtual int AddRange(IAppender[] x)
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

		// Token: 0x06000542 RID: 1346 RVA: 0x00010A3C File Offset: 0x0000FA3C
		public virtual int AddRange(ICollection col)
		{
			if (this.m_count + col.Count >= this.m_array.Length)
			{
				this.EnsureCapacity(this.m_count + col.Count);
			}
			foreach (object obj in col)
			{
				this.Add((IAppender)obj);
			}
			return this.m_count;
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00010AC4 File Offset: 0x0000FAC4
		public virtual void TrimToSize()
		{
			this.Capacity = this.m_count;
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00010AD4 File Offset: 0x0000FAD4
		public virtual IAppender[] ToArray()
		{
			IAppender[] array = new IAppender[this.m_count];
			if (this.m_count > 0)
			{
				Array.Copy(this.m_array, 0, array, 0, this.m_count);
			}
			return array;
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00010B0B File Offset: 0x0000FB0B
		private void ValidateIndex(int i)
		{
			this.ValidateIndex(i, false);
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x00010B18 File Offset: 0x0000FB18
		private void ValidateIndex(int i, bool allowEqualEnd)
		{
			int num = allowEqualEnd ? this.m_count : (this.m_count - 1);
			if (i < 0 || i > num)
			{
				throw SystemInfo.CreateArgumentOutOfRangeException("i", i, "Index was out of range. Must be non-negative and less than the size of the collection. [" + i + "] Specified argument was out of the range of valid values.");
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00010B68 File Offset: 0x0000FB68
		private void EnsureCapacity(int min)
		{
			int num = (this.m_array.Length == 0) ? 16 : (this.m_array.Length * 2);
			if (num < min)
			{
				num = min;
			}
			this.Capacity = num;
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00010B9B File Offset: 0x0000FB9B
		void ICollection.CopyTo(Array array, int start)
		{
			if (this.m_count > 0)
			{
				Array.Copy(this.m_array, 0, array, start, this.m_count);
			}
		}

		// Token: 0x17000123 RID: 291
		object IList.this[int i]
		{
			get
			{
				return this[i];
			}
			set
			{
				this[i] = (IAppender)value;
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00010BD2 File Offset: 0x0000FBD2
		int IList.Add(object x)
		{
			return this.Add((IAppender)x);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00010BE0 File Offset: 0x0000FBE0
		bool IList.Contains(object x)
		{
			return this.Contains((IAppender)x);
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00010BEE File Offset: 0x0000FBEE
		int IList.IndexOf(object x)
		{
			return this.IndexOf((IAppender)x);
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00010BFC File Offset: 0x0000FBFC
		void IList.Insert(int pos, object x)
		{
			this.Insert(pos, (IAppender)x);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00010C0B File Offset: 0x0000FC0B
		void IList.Remove(object x)
		{
			this.Remove((IAppender)x);
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00010C19 File Offset: 0x0000FC19
		void IList.RemoveAt(int pos)
		{
			this.RemoveAt(pos);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00010C22 File Offset: 0x0000FC22
		IEnumerator IEnumerable.GetEnumerator()
		{
			return (IEnumerator)this.GetEnumerator();
		}

		// Token: 0x040001E6 RID: 486
		private const int DEFAULT_CAPACITY = 16;

		// Token: 0x040001E7 RID: 487
		private IAppender[] m_array;

		// Token: 0x040001E8 RID: 488
		private int m_count;

		// Token: 0x040001E9 RID: 489
		private int m_version;

		// Token: 0x040001EA RID: 490
		public static readonly AppenderCollection EmptyCollection = AppenderCollection.ReadOnly(new AppenderCollection(0));

		// Token: 0x020000B8 RID: 184
		public interface IAppenderCollectionEnumerator
		{
			// Token: 0x17000124 RID: 292
			// (get) Token: 0x06000553 RID: 1363
			IAppender Current { get; }

			// Token: 0x06000554 RID: 1364
			bool MoveNext();

			// Token: 0x06000555 RID: 1365
			void Reset();
		}

		// Token: 0x020000B9 RID: 185
		protected internal enum Tag
		{
			// Token: 0x040001EC RID: 492
			Default
		}

		// Token: 0x020000BA RID: 186
		private sealed class Enumerator : IEnumerator, AppenderCollection.IAppenderCollectionEnumerator
		{
			// Token: 0x06000556 RID: 1366 RVA: 0x00010C41 File Offset: 0x0000FC41
			internal Enumerator(AppenderCollection tc)
			{
				this.m_collection = tc;
				this.m_index = -1;
				this.m_version = tc.m_version;
			}

			// Token: 0x17000125 RID: 293
			// (get) Token: 0x06000557 RID: 1367 RVA: 0x00010C63 File Offset: 0x0000FC63
			public IAppender Current
			{
				get
				{
					return this.m_collection[this.m_index];
				}
			}

			// Token: 0x06000558 RID: 1368 RVA: 0x00010C78 File Offset: 0x0000FC78
			public bool MoveNext()
			{
				if (this.m_version != this.m_collection.m_version)
				{
					throw new InvalidOperationException("Collection was modified; enumeration operation may not execute.");
				}
				this.m_index++;
				return this.m_index < this.m_collection.Count;
			}

			// Token: 0x06000559 RID: 1369 RVA: 0x00010CC4 File Offset: 0x0000FCC4
			public void Reset()
			{
				this.m_index = -1;
			}

			// Token: 0x17000126 RID: 294
			// (get) Token: 0x0600055A RID: 1370 RVA: 0x00010CCD File Offset: 0x0000FCCD
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x040001ED RID: 493
			private readonly AppenderCollection m_collection;

			// Token: 0x040001EE RID: 494
			private int m_index;

			// Token: 0x040001EF RID: 495
			private int m_version;
		}

		// Token: 0x020000BB RID: 187
		private sealed class ReadOnlyAppenderCollection : AppenderCollection, ICollection, IEnumerable
		{
			// Token: 0x0600055B RID: 1371 RVA: 0x00010CD5 File Offset: 0x0000FCD5
			internal ReadOnlyAppenderCollection(AppenderCollection list) : base(AppenderCollection.Tag.Default)
			{
				this.m_collection = list;
			}

			// Token: 0x0600055C RID: 1372 RVA: 0x00010CE5 File Offset: 0x0000FCE5
			public override void CopyTo(IAppender[] array)
			{
				this.m_collection.CopyTo(array);
			}

			// Token: 0x0600055D RID: 1373 RVA: 0x00010CF3 File Offset: 0x0000FCF3
			public override void CopyTo(IAppender[] array, int start)
			{
				this.m_collection.CopyTo(array, start);
			}

			// Token: 0x0600055E RID: 1374 RVA: 0x00010D02 File Offset: 0x0000FD02
			void ICollection.CopyTo(Array array, int start)
			{
				((ICollection)this.m_collection).CopyTo(array, start);
			}

			// Token: 0x17000127 RID: 295
			// (get) Token: 0x0600055F RID: 1375 RVA: 0x00010D11 File Offset: 0x0000FD11
			public override int Count
			{
				get
				{
					return this.m_collection.Count;
				}
			}

			// Token: 0x17000128 RID: 296
			// (get) Token: 0x06000560 RID: 1376 RVA: 0x00010D1E File Offset: 0x0000FD1E
			public override bool IsSynchronized
			{
				get
				{
					return this.m_collection.IsSynchronized;
				}
			}

			// Token: 0x17000129 RID: 297
			// (get) Token: 0x06000561 RID: 1377 RVA: 0x00010D2B File Offset: 0x0000FD2B
			public override object SyncRoot
			{
				get
				{
					return this.m_collection.SyncRoot;
				}
			}

			// Token: 0x1700012A RID: 298
			public override IAppender this[int i]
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

			// Token: 0x06000564 RID: 1380 RVA: 0x00010D52 File Offset: 0x0000FD52
			public override int Add(IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000565 RID: 1381 RVA: 0x00010D5E File Offset: 0x0000FD5E
			public override void Clear()
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000566 RID: 1382 RVA: 0x00010D6A File Offset: 0x0000FD6A
			public override bool Contains(IAppender x)
			{
				return this.m_collection.Contains(x);
			}

			// Token: 0x06000567 RID: 1383 RVA: 0x00010D78 File Offset: 0x0000FD78
			public override int IndexOf(IAppender x)
			{
				return this.m_collection.IndexOf(x);
			}

			// Token: 0x06000568 RID: 1384 RVA: 0x00010D86 File Offset: 0x0000FD86
			public override void Insert(int pos, IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000569 RID: 1385 RVA: 0x00010D92 File Offset: 0x0000FD92
			public override void Remove(IAppender x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x0600056A RID: 1386 RVA: 0x00010D9E File Offset: 0x0000FD9E
			public override void RemoveAt(int pos)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x1700012B RID: 299
			// (get) Token: 0x0600056B RID: 1387 RVA: 0x00010DAA File Offset: 0x0000FDAA
			public override bool IsFixedSize
			{
				get
				{
					return true;
				}
			}

			// Token: 0x1700012C RID: 300
			// (get) Token: 0x0600056C RID: 1388 RVA: 0x00010DAD File Offset: 0x0000FDAD
			public override bool IsReadOnly
			{
				get
				{
					return true;
				}
			}

			// Token: 0x0600056D RID: 1389 RVA: 0x00010DB0 File Offset: 0x0000FDB0
			public override AppenderCollection.IAppenderCollectionEnumerator GetEnumerator()
			{
				return this.m_collection.GetEnumerator();
			}

			// Token: 0x1700012D RID: 301
			// (get) Token: 0x0600056E RID: 1390 RVA: 0x00010DBD File Offset: 0x0000FDBD
			// (set) Token: 0x0600056F RID: 1391 RVA: 0x00010DCA File Offset: 0x0000FDCA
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

			// Token: 0x06000570 RID: 1392 RVA: 0x00010DD6 File Offset: 0x0000FDD6
			public override int AddRange(AppenderCollection x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x06000571 RID: 1393 RVA: 0x00010DE2 File Offset: 0x0000FDE2
			public override int AddRange(IAppender[] x)
			{
				throw new NotSupportedException("This is a Read Only Collection and can not be modified");
			}

			// Token: 0x040001F0 RID: 496
			private readonly AppenderCollection m_collection;
		}
	}
}
