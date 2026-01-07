using System;
using System.Collections;
using System.Text;

namespace Aspose.Words.NS013
{
	// Token: 0x020001AD RID: 429
	internal class c000091
	{
		// Token: 0x06000F60 RID: 3936 RVA: 0x0003B464 File Offset: 0x00039664
		public c000091()
		{
			this.f0001e6 = new int[16];
		}

		// Token: 0x06000F61 RID: 3937 RVA: 0x0003B47C File Offset: 0x0003967C
		public c000091(int capacity)
		{
			if (capacity < 0)
			{
				throw new ArgumentOutOfRangeException("capacity");
			}
			this.f0001e6 = new int[capacity];
		}

		// Token: 0x06000F62 RID: 3938 RVA: 0x0003B4A0 File Offset: 0x000396A0
		public c000091(ICollection c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c");
			}
			this.f0001e6 = new int[c.Count];
			this.AddRange(c);
		}

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06000F63 RID: 3939 RVA: 0x0003B4D0 File Offset: 0x000396D0
		// (set) Token: 0x06000F64 RID: 3940 RVA: 0x0003B4DC File Offset: 0x000396DC
		public virtual int Capacity
		{
			get
			{
				return this.f0001e6.Length;
			}
			set
			{
				if (value != this.f0001e6.Length)
				{
					if (value < this.f000052)
					{
						throw new ArgumentOutOfRangeException("value");
					}
					if (value > 0)
					{
						int[] destinationArray = new int[value];
						if (this.f000052 > 0)
						{
							Array.Copy(this.f0001e6, 0, destinationArray, 0, this.f000052);
						}
						this.f0001e6 = destinationArray;
						return;
					}
					this.f0001e6 = new int[16];
				}
			}
		}

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06000F65 RID: 3941 RVA: 0x0003B548 File Offset: 0x00039748
		public virtual int Count
		{
			get
			{
				return this.f000052;
			}
		}

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06000F66 RID: 3942 RVA: 0x0003B550 File Offset: 0x00039750
		public virtual bool IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06000F67 RID: 3943 RVA: 0x0003B554 File Offset: 0x00039754
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06000F68 RID: 3944 RVA: 0x0003B558 File Offset: 0x00039758
		public virtual bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06000F69 RID: 3945 RVA: 0x0003B55C File Offset: 0x0003975C
		public virtual object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000454 RID: 1108
		public virtual int this[int index]
		{
			get
			{
				if (index < 0 || index >= this.f000052)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.f0001e6[index];
			}
			set
			{
				if (index < 0 || index >= this.f000052)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				this.f0001e6[index] = value;
			}
		}

		// Token: 0x06000F6C RID: 3948 RVA: 0x0003B5A8 File Offset: 0x000397A8
		public virtual int Add(int value)
		{
			if (this.f000052 == this.f0001e6.Length)
			{
				this.m00006a(this.f000052 + 1);
			}
			this.f0001e6[this.f000052] = value;
			return this.f000052++;
		}

		// Token: 0x06000F6D RID: 3949 RVA: 0x0003B5F4 File Offset: 0x000397F4
		public virtual void AddRange(ICollection c)
		{
			this.InsertRange(this.f000052, c);
		}

		// Token: 0x06000F6E RID: 3950 RVA: 0x0003B604 File Offset: 0x00039804
		public virtual int BinarySearch(int index, int count, int value)
		{
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count");
			}
			if (this.f000052 - index < count)
			{
				throw new ArgumentException("index and count");
			}
			return c00026d.m000191(this.f0001e6, index, count, value);
		}

		// Token: 0x06000F6F RID: 3951 RVA: 0x0003B654 File Offset: 0x00039854
		public virtual int BinarySearch(int value)
		{
			return this.BinarySearch(0, this.Count, value);
		}

		// Token: 0x06000F70 RID: 3952 RVA: 0x0003B664 File Offset: 0x00039864
		public virtual void Clear()
		{
			Array.Clear(this.f0001e6, 0, this.f000052);
			this.f000052 = 0;
		}

		// Token: 0x06000F71 RID: 3953 RVA: 0x0003B680 File Offset: 0x00039880
		public virtual c000091 Clone()
		{
			c000091 c = new c000091(this.f000052);
			c.f000052 = this.f000052;
			Array.Copy(this.f0001e6, 0, c.f0001e6, 0, this.f000052);
			return c;
		}

		// Token: 0x06000F72 RID: 3954 RVA: 0x0003B6C0 File Offset: 0x000398C0
		public virtual bool Contains(int item)
		{
			for (int i = 0; i < this.f000052; i++)
			{
				if (item == this.f0001e6[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000F73 RID: 3955 RVA: 0x0003B6EC File Offset: 0x000398EC
		public virtual void CopyTo(Array array)
		{
			this.CopyTo(array, 0);
		}

		// Token: 0x06000F74 RID: 3956 RVA: 0x0003B6F8 File Offset: 0x000398F8
		public virtual void CopyTo(Array array, int arrayIndex)
		{
			if (array != null && array.Rank != 1)
			{
				throw new ArgumentException("array");
			}
			Array.Copy(this.f0001e6, 0, array, arrayIndex, this.f000052);
		}

		// Token: 0x06000F75 RID: 3957 RVA: 0x0003B728 File Offset: 0x00039928
		public virtual void CopyTo(int index, Array array, int arrayIndex, int count)
		{
			if (this.f000052 - index < count)
			{
				throw new ArgumentException("index and count");
			}
			if (array != null && array.Rank != 1)
			{
				throw new ArgumentException("array");
			}
			Array.Copy(this.f0001e6, index, array, arrayIndex, count);
		}

		// Token: 0x06000F76 RID: 3958 RVA: 0x0003B768 File Offset: 0x00039968
		private void m00006a(int p0)
		{
			if (this.f0001e6.Length < p0)
			{
				int num = (this.f0001e6.Length == 0) ? 16 : (this.f0001e6.Length * 2);
				if (num < p0)
				{
					num = p0;
				}
				this.Capacity = num;
			}
		}

		// Token: 0x06000F77 RID: 3959 RVA: 0x0003B7A8 File Offset: 0x000399A8
		public virtual int IndexOf(object value)
		{
			return Array.IndexOf(this.f0001e6, value, 0, this.f000052);
		}

		// Token: 0x06000F78 RID: 3960 RVA: 0x0003B7C0 File Offset: 0x000399C0
		public virtual int IndexOf(int value, int startIndex)
		{
			if (startIndex > this.f000052)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return Array.IndexOf<int>(this.f0001e6, value, startIndex, this.f000052 - startIndex);
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0003B7EC File Offset: 0x000399EC
		public virtual int IndexOf(int value, int startIndex, int count)
		{
			if (startIndex + count > this.f000052)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			return Array.IndexOf<int>(this.f0001e6, value, startIndex, count);
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0003B814 File Offset: 0x00039A14
		public virtual void Insert(int index, int value)
		{
			if (index < 0 || index > this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this.f000052 == this.f0001e6.Length)
			{
				this.m00006a(this.f000052 + 1);
			}
			if (index < this.f000052)
			{
				Array.Copy(this.f0001e6, index, this.f0001e6, index + 1, this.f000052 - index);
			}
			this.f0001e6[index] = value;
			this.f000052++;
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x0003B894 File Offset: 0x00039A94
		public virtual void InsertRange(int index, ICollection c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c");
			}
			if (index < 0 || index > this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			int count = c.Count;
			if (count > 0)
			{
				this.m00006a(this.f000052 + count);
				if (index < this.f000052)
				{
					Array.Copy(this.f0001e6, index, this.f0001e6, index + count, this.f000052 - index);
				}
				if (this == c.SyncRoot)
				{
					Array.Copy(this.f0001e6, 0, this.f0001e6, index, index);
					Array.Copy(this.f0001e6, index + count, this.f0001e6, index * 2, this.f000052 - index);
				}
				else
				{
					c.CopyTo(this.f0001e6, index);
				}
				this.f000052 += count;
			}
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x0003B964 File Offset: 0x00039B64
		public virtual int LastIndexOf(object value)
		{
			return this.LastIndexOf(value, this.f000052 - 1, this.f000052);
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x0003B97C File Offset: 0x00039B7C
		public virtual int LastIndexOf(object value, int startIndex)
		{
			if (startIndex >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("startIndex");
			}
			return this.LastIndexOf(value, startIndex, startIndex + 1);
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x0003B9A0 File Offset: 0x00039BA0
		public virtual int LastIndexOf(object value, int startIndex, int count)
		{
			if (this.f000052 == 0)
			{
				return -1;
			}
			if (startIndex < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((startIndex < 0) ? "startIndex" : "count");
			}
			if (startIndex >= this.f000052 || count > startIndex + 1)
			{
				throw new ArgumentOutOfRangeException((startIndex >= this.f000052) ? "startIndex" : "count");
			}
			return Array.LastIndexOf(this.f0001e6, value, startIndex, count);
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x0003BA10 File Offset: 0x00039C10
		public virtual void Remove(int obj)
		{
			int num = this.IndexOf(obj);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0003BA38 File Offset: 0x00039C38
		public virtual void RemoveAt(int index)
		{
			if (index < 0 || index >= this.f000052)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			this.f000052--;
			if (index < this.f000052)
			{
				Array.Copy(this.f0001e6, index + 1, this.f0001e6, index, this.f000052 - index);
			}
			this.f0001e6[this.f000052] = 0;
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0003BAA0 File Offset: 0x00039CA0
		public virtual void RemoveRange(int index, int count)
		{
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count");
			}
			if (this.f000052 - index < count)
			{
				throw new ArgumentException("index and count");
			}
			if (count > 0)
			{
				int i = this.f000052;
				this.f000052 -= count;
				if (index < this.f000052)
				{
					Array.Copy(this.f0001e6, index + count, this.f0001e6, index, this.f000052 - index);
				}
				while (i > this.f000052)
				{
					this.f0001e6[--i] = 0;
				}
			}
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0003BB38 File Offset: 0x00039D38
		public virtual void Reverse()
		{
			this.Reverse(0, this.Count);
		}

		// Token: 0x06000F83 RID: 3971 RVA: 0x0003BB48 File Offset: 0x00039D48
		public virtual void Reverse(int index, int count)
		{
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count");
			}
			if (this.f000052 - index < count)
			{
				throw new ArgumentException("index and count");
			}
			Array.Reverse(this.f0001e6, index, count);
		}

		// Token: 0x06000F84 RID: 3972 RVA: 0x0003BB98 File Offset: 0x00039D98
		public virtual void SetRange(int index, ICollection c)
		{
			if (c == null)
			{
				throw new ArgumentNullException("c");
			}
			int count = c.Count;
			if (index < 0 || index > this.f000052 - count)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (count > 0)
			{
				c.CopyTo(this.f0001e6, index);
			}
		}

		// Token: 0x06000F85 RID: 3973 RVA: 0x0003BBE8 File Offset: 0x00039DE8
		public virtual void Sort()
		{
			this.Sort(0, this.Count, Comparer.Default);
		}

		// Token: 0x06000F86 RID: 3974 RVA: 0x0003BBFC File Offset: 0x00039DFC
		public virtual void Sort(IComparer comparer)
		{
			this.Sort(0, this.Count, comparer);
		}

		// Token: 0x06000F87 RID: 3975 RVA: 0x0003BC0C File Offset: 0x00039E0C
		public virtual void Sort(int index, int count, IComparer comparer)
		{
			if (index < 0 || count < 0)
			{
				throw new ArgumentOutOfRangeException((index < 0) ? "index" : "count");
			}
			if (this.f000052 - index < count)
			{
				throw new ArgumentException("index and count");
			}
			Array.Sort(this.f0001e6, index, count, comparer);
		}

		// Token: 0x06000F88 RID: 3976 RVA: 0x0003BC5C File Offset: 0x00039E5C
		public virtual int[] ToArray()
		{
			int[] array = new int[this.f000052];
			Array.Copy(this.f0001e6, 0, array, 0, this.f000052);
			return array;
		}

		// Token: 0x06000F89 RID: 3977 RVA: 0x0003BC8C File Offset: 0x00039E8C
		public virtual Array ToArray(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Array array = Array.CreateInstance(type, this.f000052);
			Array.Copy(this.f0001e6, 0, array, 0, this.f000052);
			return array;
		}

		// Token: 0x06000F8A RID: 3978 RVA: 0x0003BCCC File Offset: 0x00039ECC
		public virtual void TrimToSize()
		{
			this.Capacity = this.f000052;
		}

		// Token: 0x06000F8B RID: 3979 RVA: 0x0003BCDC File Offset: 0x00039EDC
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.Count; i++)
			{
				stringBuilder.Append(this[i]);
				if (i < this.Count - 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x04000EC6 RID: 3782
		private const int f00004f = 16;

		// Token: 0x04000EC7 RID: 3783
		private int[] f0001e6;

		// Token: 0x04000EC8 RID: 3784
		private int f000052;
	}
}
