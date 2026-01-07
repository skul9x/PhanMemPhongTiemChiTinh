using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Threading;
using Microsoft.VisualBasic.CompilerServices;

namespace Microsoft.VisualBasic
{
	/// <summary>
	///               A Visual Basic Collection is an ordered set of items that can be referred to as a unit.
	///           </summary>
	/// <filterpriority>1</filterpriority>
	// Token: 0x02000018 RID: 24
	[DebuggerDisplay("Count = {Count}")]
	[DebuggerTypeProxy(typeof(Collection.CollectionDebugView))]
	[Serializable]
	public sealed class Collection : ICollection, IList, ISerializable, IDeserializationCallback
	{
		/// <summary>
		///               Creates and returns a new Visual Basic Collection Object (Visual Basic).
		///           </summary>
		// Token: 0x06000093 RID: 147 RVA: 0x00003B4C File Offset: 0x00002B4C
		public Collection()
		{
			this.Initialize(Utils.GetCultureInfo(), 0);
		}

		/// <summary>
		///               Adds an element to a Collection object.
		///           </summary>
		/// <param name="Item">
		///               Required. An object of any type that specifies the element to add to the collection.
		///           </param>
		/// <param name="Key">
		///               Optional. A unique String expression that specifies a key string that can be used instead of a positional index to access this new element in the collection.
		///           </param>
		/// <param name="Before">
		///               Optional. An expression that specifies a relative position in the collection. The element to be added is placed in the collection before the element identified by the <paramref name="Before" /> argument. If <paramref name="Before" /> is a numeric expression, it must be a number from 1 through the value of the collection's Count Property (Collection Object). If <paramref name="Before" /> is a String expression, it must correspond to the key string specified when the element being referred to was added to the collection. You cannot specify both <paramref name="Before" /> and <paramref name="After" />.
		///           </param>
		/// <param name="After">
		///               Optional. An expression that specifies a relative position in the collection. The element to be added is placed in the collection after the element identified by the <paramref name="After" /> argument. If <paramref name="After" /> is a numeric expression, it must be a number from 1 through the value of the collection's Count property. If <paramref name="After" /> is a String expression, it must correspond to the key string specified when the element referred to was added to the collection. You cannot specify both <paramref name="Before" /> and <paramref name="After" />.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x06000094 RID: 148 RVA: 0x00003B60 File Offset: 0x00002B60
		public void Add(object Item, string Key = null, object Before = null, object After = null)
		{
			if (Before != null && After != null)
			{
				throw new ArgumentException(Utils.GetResourceString("Collection_BeforeAfterExclusive"));
			}
			Collection.Node node = new Collection.Node(Key, Item);
			if (Key != null)
			{
				try
				{
					this.m_KeyedNodesHash.Add(Key, node);
				}
				catch (ArgumentException ex)
				{
					throw ExceptionUtils.VbMakeException(new ArgumentException(Utils.GetResourceString("Collection_DuplicateKey")), 457);
				}
			}
			try
			{
				if (Before == null && After == null)
				{
					this.m_ItemsList.Add(node);
				}
				else if (Before != null)
				{
					string text = Before as string;
					if (text != null)
					{
						Collection.Node nodeToInsertBefore = null;
						if (!this.m_KeyedNodesHash.TryGetValue(text, out nodeToInsertBefore))
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
							{
								"Before"
							}));
						}
						this.m_ItemsList.InsertBefore(node, nodeToInsertBefore);
					}
					else
					{
						this.m_ItemsList.Insert(checked(Conversions.ToInteger(Before) - 1), node);
					}
				}
				else
				{
					string text2 = After as string;
					if (text2 != null)
					{
						Collection.Node nodeToInsertAfter = null;
						if (!this.m_KeyedNodesHash.TryGetValue(text2, out nodeToInsertAfter))
						{
							throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
							{
								"After"
							}));
						}
						this.m_ItemsList.InsertAfter(node, nodeToInsertAfter);
					}
					else
					{
						this.m_ItemsList.Insert(Conversions.ToInteger(After), node);
					}
				}
			}
			catch (OutOfMemoryException ex2)
			{
				throw;
			}
			catch (ThreadAbortException ex3)
			{
				throw;
			}
			catch (StackOverflowException ex4)
			{
				throw;
			}
			catch (Exception ex5)
			{
				if (Key != null)
				{
					this.m_KeyedNodesHash.Remove(Key);
				}
				throw;
			}
			this.AdjustEnumeratorsOnNodeInserted(node);
		}

		/// <summary>
		///               Deletes all elements of a Visual Basic Collection object.
		///           </summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000095 RID: 149 RVA: 0x00003D10 File Offset: 0x00002D10
		public void Clear()
		{
			this.m_KeyedNodesHash.Clear();
			this.m_ItemsList.Clear();
			checked
			{
				for (int i = this.m_Iterators.Count - 1; i >= 0; i--)
				{
					WeakReference weakReference = (WeakReference)this.m_Iterators[i];
					if (weakReference.IsAlive)
					{
						ForEachEnum forEachEnum = (ForEachEnum)weakReference.Target;
						if (forEachEnum != null)
						{
							forEachEnum.AdjustOnListCleared();
						}
					}
					else
					{
						this.m_Iterators.RemoveAt(i);
					}
				}
			}
		}

		/// <summary>
		///               Returns a Boolean value indicating whether a Visual Basic Collection object contains an element with a specific key.
		///           </summary>
		/// <returns>
		///               Returns a Boolean value indicating whether a Visual Basic Collection object contains an element with a specific key.
		///           </returns>
		/// <param name="Key">
		///               Required. A String expression that specifies the key for which to search the elements of the collection.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000096 RID: 150 RVA: 0x00003D88 File Offset: 0x00002D88
		public bool Contains(string Key)
		{
			if (Key == null)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
				{
					"Key"
				}));
			}
			return this.m_KeyedNodesHash.ContainsKey(Key);
		}

		/// <summary>
		///               Removes an element from a Collection object.
		///           </summary>
		/// <param name="Key">
		///               A unique String expression that specifies a key string that can be used, instead of a positional index, to access an element of the collection. <paramref name="Key" /> must correspond to the <paramref name="Key" /> argument specified when the element was added to the collection.
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000097 RID: 151 RVA: 0x00003DC4 File Offset: 0x00002DC4
		public void Remove(string Key)
		{
			Collection.Node node = null;
			if (this.m_KeyedNodesHash.TryGetValue(Key, out node))
			{
				this.AdjustEnumeratorsOnNodeRemoved(node);
				this.m_KeyedNodesHash.Remove(Key);
				this.m_ItemsList.RemoveNode(node);
				node.m_Prev = null;
				node.m_Next = null;
				return;
			}
			throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
			{
				"Key"
			}));
		}

		/// <summary>
		///               Removes an element from a Collection object.
		///           </summary>
		/// <param name="Index">
		///               A numeric expression that specifies the position of an element of the collection. <paramref name="Index" /> must be a number from 1 through the value of the collection's Count Property (Collection Object).
		///           </param>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000098 RID: 152 RVA: 0x00003E34 File Offset: 0x00002E34
		public void Remove(int Index)
		{
			this.IndexCheck(Index);
			Collection.Node node = this.m_ItemsList.RemoveAt(checked(Index - 1));
			this.AdjustEnumeratorsOnNodeRemoved(node);
			if (node.m_Key != null)
			{
				this.m_KeyedNodesHash.Remove(node.m_Key);
			}
			node.m_Prev = null;
			node.m_Next = null;
		}

		/// <summary>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </summary>
		/// <returns>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </returns>
		/// <param name="Index">
		///               (A) A numeric expression that specifies the position of an element of the collection. <paramref name="Index" /> must be a number from 1 through the value of the collection's Count Property (Collection Object). Or (B) An Object expression that specifies the position or key string of an element of the collection.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700002A RID: 42
		public object this[int Index]
		{
			get
			{
				this.IndexCheck(Index);
				Collection.Node node = this.m_ItemsList.get_Item(checked(Index - 1));
				return node.m_Value;
			}
		}

		/// <summary>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </summary>
		/// <returns>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </returns>
		/// <param name="Key">
		///               A unique String expression that specifies a key string that can be used, instead of a positional index, to access an element of the collection. <paramref name="Key" /> must correspond to the <paramref name="Key" /> argument specified when the element was added to the collection.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700002B RID: 43
		public object this[string Key]
		{
			get
			{
				if (Key == null)
				{
					throw new IndexOutOfRangeException(Utils.GetResourceString("Argument_CollectionIndex"));
				}
				Collection.Node node = null;
				if (!this.m_KeyedNodesHash.TryGetValue(Key, out node))
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"Index"
					}));
				}
				return node.m_Value;
			}
		}

		/// <summary>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </summary>
		/// <returns>
		///               Returns a specific element of a Collection object either by position or by key. Read-only.
		///           </returns>
		/// <param name="Index">
		///               (A) A numeric expression that specifies the position of an element of the collection. <paramref name="Index" /> must be a number from 1 through the value of the collection's Count Property (Collection Object). Or (B) An Object expression that specifies the position or key string of an element of the collection.
		///           </param>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode" />
		/// </PermissionSet>
		// Token: 0x1700002C RID: 44
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public object this[object Index]
		{
			get
			{
				if (!(Index is string))
				{
					if (!(Index is char))
					{
						if (!(Index is char[]))
						{
							int index;
							try
							{
								index = Conversions.ToInteger(Index);
							}
							catch (StackOverflowException ex)
							{
								throw ex;
							}
							catch (OutOfMemoryException ex2)
							{
								throw ex2;
							}
							catch (ThreadAbortException ex3)
							{
								throw ex3;
							}
							catch (Exception)
							{
								throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
								{
									"Index"
								}));
							}
							return this[index];
						}
					}
				}
				string key = Conversions.ToString(Index);
				return this[key];
			}
		}

		/// <summary>
		///               Returns an Integer containing the number of elements in a collection. Read-only.
		///           </summary>
		/// <returns>
		///               Returns an Integer containing the number of elements in a collection. Read-only.
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600009C RID: 156 RVA: 0x00003FB8 File Offset: 0x00002FB8
		public int Count
		{
			get
			{
				return this.m_ItemsList.Count();
			}
		}

		/// <summary>
		///               Returns a reference to an enumerator object, which is used to iterate over a Collection Object (Visual Basic).
		///           </summary>
		/// <returns>
		///               Returns a reference to an enumerator object, which is used to iterate over a Collection Object (Visual Basic).
		///           </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x0600009D RID: 157 RVA: 0x00003FD0 File Offset: 0x00002FD0
		public IEnumerator GetEnumerator()
		{
			checked
			{
				for (int i = this.m_Iterators.Count - 1; i >= 0; i--)
				{
					WeakReference weakReference = (WeakReference)this.m_Iterators[i];
					if (!weakReference.IsAlive)
					{
						this.m_Iterators.RemoveAt(i);
					}
				}
				ForEachEnum forEachEnum = new ForEachEnum(this);
				WeakReference weakReference2 = new WeakReference(forEachEnum);
				forEachEnum.WeakRef = weakReference2;
				this.m_Iterators.Add(weakReference2);
				return forEachEnum;
			}
		}

		// Token: 0x0600009E RID: 158 RVA: 0x00004044 File Offset: 0x00003044
		internal void RemoveIterator(WeakReference weakref)
		{
			this.m_Iterators.Remove(weakref);
		}

		// Token: 0x0600009F RID: 159 RVA: 0x00004054 File Offset: 0x00003054
		internal void AddIterator(WeakReference weakref)
		{
			this.m_Iterators.Add(weakref);
		}

		// Token: 0x060000A0 RID: 160 RVA: 0x00004064 File Offset: 0x00003064
		internal Collection.Node GetFirstListNode()
		{
			return this.m_ItemsList.GetFirstListNode();
		}

		// Token: 0x060000A1 RID: 161 RVA: 0x0000407C File Offset: 0x0000307C
		private void Initialize(CultureInfo CultureInfo, int StartingHashCapacity = 0)
		{
			if (StartingHashCapacity > 0)
			{
				this.m_KeyedNodesHash = new Dictionary<string, Collection.Node>(StartingHashCapacity, StringComparer.Create(CultureInfo, true));
			}
			else
			{
				this.m_KeyedNodesHash = new Dictionary<string, Collection.Node>(StringComparer.Create(CultureInfo, true));
			}
			this.m_ItemsList = new Collection.FastList();
			this.m_Iterators = new ArrayList();
			this.m_CultureInfo = CultureInfo;
		}

		// Token: 0x060000A2 RID: 162 RVA: 0x000040D4 File Offset: 0x000030D4
		private void AdjustEnumeratorsOnNodeInserted(Collection.Node NewNode)
		{
			this.AdjustEnumeratorsHelper(NewNode, ForEachEnum.AdjustIndexType.Insert);
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x000040E0 File Offset: 0x000030E0
		private void AdjustEnumeratorsOnNodeRemoved(Collection.Node RemovedNode)
		{
			this.AdjustEnumeratorsHelper(RemovedNode, ForEachEnum.AdjustIndexType.Remove);
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x000040EC File Offset: 0x000030EC
		private void AdjustEnumeratorsHelper(Collection.Node NewOrRemovedNode, ForEachEnum.AdjustIndexType Type)
		{
			checked
			{
				for (int i = this.m_Iterators.Count - 1; i >= 0; i--)
				{
					WeakReference weakReference = (WeakReference)this.m_Iterators[i];
					if (weakReference.IsAlive)
					{
						ForEachEnum forEachEnum = (ForEachEnum)weakReference.Target;
						if (forEachEnum != null)
						{
							forEachEnum.Adjust(NewOrRemovedNode, Type);
						}
					}
					else
					{
						this.m_Iterators.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x00004150 File Offset: 0x00003150
		private void IndexCheck(int Index)
		{
			if (Index < 1 || Index > this.m_ItemsList.Count())
			{
				throw new IndexOutOfRangeException(Utils.GetResourceString("Argument_CollectionIndex"));
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00004174 File Offset: 0x00003174
		private Collection.FastList InternalItemsList()
		{
			return this.m_ItemsList;
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00004188 File Offset: 0x00003188
		private Collection(SerializationInfo info, StreamingContext context)
		{
			this.m_DeserializationInfo = info;
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00004198 File Offset: 0x00003198
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.SerializationFormatter)]
		void ISerializable.GetObjectData(SerializationInfo info, StreamingContext context)
		{
			checked
			{
				string[] array = new string[this.Count - 1 + 1];
				object[] array2 = new object[this.Count - 1 + 1];
				Collection.Node node = this.GetFirstListNode();
				int num = 0;
				while (node != null)
				{
					if (node.m_Key != null)
					{
						num++;
					}
					int num2;
					array[num2] = node.m_Key;
					array2[num2] = node.m_Value;
					num2++;
					node = node.m_Next;
				}
				info.AddValue("Keys", array, typeof(string[]));
				info.AddValue("KeysCount", num, typeof(int));
				info.AddValue("Values", array2, typeof(object[]));
				info.AddValue("CultureInfo", this.m_CultureInfo);
			}
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00004258 File Offset: 0x00003258
		void IDeserializationCallback.OnDeserialization(object sender)
		{
			checked
			{
				try
				{
					CultureInfo cultureInfo = (CultureInfo)this.m_DeserializationInfo.GetValue("CultureInfo", typeof(CultureInfo));
					if (cultureInfo == null)
					{
						throw new SerializationException(Utils.GetResourceString("Serialization_MissingCultureInfo"));
					}
					string[] array = (string[])this.m_DeserializationInfo.GetValue("Keys", typeof(string[]));
					object[] array2 = (object[])this.m_DeserializationInfo.GetValue("Values", typeof(object[]));
					if (array == null)
					{
						throw new SerializationException(Utils.GetResourceString("Serialization_MissingKeys"));
					}
					if (array2 == null)
					{
						throw new SerializationException(Utils.GetResourceString("Serialization_MissingValues"));
					}
					if (array.Length != array2.Length)
					{
						throw new SerializationException(Utils.GetResourceString("Serialization_KeyValueDifferentSizes"));
					}
					int num = this.m_DeserializationInfo.GetInt32("KeysCount");
					if (num < 0 || num > array.Length)
					{
						num = 0;
					}
					this.Initialize(cultureInfo, num);
					int num2 = 0;
					int num3 = array.Length - 1;
					for (int i = num2; i <= num3; i++)
					{
						this.Add(array2[i], array[i], null, null);
					}
					this.m_DeserializationInfo = null;
				}
				finally
				{
					if (this.m_DeserializationInfo != null)
					{
						this.m_DeserializationInfo = null;
						this.Initialize(Utils.GetCultureInfo(), 0);
					}
				}
			}
		}

		// Token: 0x060000AA RID: 170 RVA: 0x000043A4 File Offset: 0x000033A4
		IEnumerator IEnumerable.ICollectionGetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000AB RID: 171 RVA: 0x000043B8 File Offset: 0x000033B8
		int ICollection.ICollectionCount
		{
			get
			{
				return this.m_ItemsList.Count();
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000AC RID: 172 RVA: 0x000043D0 File Offset: 0x000033D0
		bool ICollection.ICollectionIsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000AD RID: 173 RVA: 0x000043E0 File Offset: 0x000033E0
		object ICollection.ICollectionSyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x060000AE RID: 174 RVA: 0x000043F0 File Offset: 0x000033F0
		bool IList.IListIsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x060000AF RID: 175 RVA: 0x00004400 File Offset: 0x00003400
		bool IList.IListIsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x00004410 File Offset: 0x00003410
		void ICollection.ICollectionCopyTo(Array array, int index)
		{
			if (array == null)
			{
				throw new ArgumentNullException(Utils.GetResourceString("Argument_InvalidNullValue1", new string[]
				{
					"array"
				}));
			}
			if (array.Rank != 1)
			{
				throw new ArgumentException(Utils.GetResourceString("Argument_RankEQOne1", new string[]
				{
					"array"
				}));
			}
			checked
			{
				if (index < 0 || array.Length - index < this.Count)
				{
					throw new ArgumentException(Utils.GetResourceString("Argument_InvalidValue1", new string[]
					{
						"index"
					}));
				}
				object[] array2 = array as object[];
				if (array2 != null)
				{
					int num = 1;
					int count = this.Count;
					for (int i = num; i <= count; i++)
					{
						array2[index + i - 1] = this[i];
					}
				}
				else
				{
					int num2 = 1;
					int count2 = this.Count;
					for (int i = num2; i <= count2; i++)
					{
						array.SetValue(this[i], index + i - 1);
					}
				}
			}
		}

		// Token: 0x060000B1 RID: 177 RVA: 0x000044F4 File Offset: 0x000034F4
		int IList.IListAdd(object value)
		{
			this.Add(value, null, null, null);
			return checked(this.m_ItemsList.Count() - 1);
		}

		// Token: 0x060000B2 RID: 178 RVA: 0x00004518 File Offset: 0x00003518
		void IList.IListInsert(int index, object value)
		{
			Collection.Node node = new Collection.Node(null, value);
			this.m_ItemsList.Insert(index, node);
			this.AdjustEnumeratorsOnNodeInserted(node);
		}

		// Token: 0x060000B3 RID: 179 RVA: 0x00004544 File Offset: 0x00003544
		void IList.IListRemoveAt(int index)
		{
			Collection.Node node = this.m_ItemsList.RemoveAt(index);
			this.AdjustEnumeratorsOnNodeRemoved(node);
			if (node.m_Key != null)
			{
				this.m_KeyedNodesHash.Remove(node.m_Key);
			}
			node.m_Prev = null;
			node.m_Next = null;
		}

		// Token: 0x060000B4 RID: 180 RVA: 0x00004590 File Offset: 0x00003590
		void IList.IListRemove(object value)
		{
			int num = this.IListIndexOf(value);
			if (num != -1)
			{
				this.IListRemoveAt(num);
			}
		}

		// Token: 0x060000B5 RID: 181 RVA: 0x000045B0 File Offset: 0x000035B0
		void IList.IListClear()
		{
			this.Clear();
		}

		// Token: 0x17000033 RID: 51
		object IList.this[int index]
		{
			get
			{
				Collection.Node node = this.m_ItemsList.get_Item(index);
				return node.m_Value;
			}
			set
			{
				Collection.Node node = this.m_ItemsList.get_Item(index);
				node.m_Value = value;
			}
		}

		// Token: 0x060000B8 RID: 184 RVA: 0x000045FC File Offset: 0x000035FC
		bool IList.IListContains(object value)
		{
			return this.IListIndexOf(value) != -1;
		}

		// Token: 0x060000B9 RID: 185 RVA: 0x00004618 File Offset: 0x00003618
		int IList.IListIndexOf(object value)
		{
			return this.m_ItemsList.IndexOfValue(value);
		}

		// Token: 0x04000042 RID: 66
		private const string SERIALIZATIONKEY_KEYS = "Keys";

		// Token: 0x04000043 RID: 67
		private const string SERIALIZATIONKEY_KEYSCOUNT = "KeysCount";

		// Token: 0x04000044 RID: 68
		private const string SERIALIZATIONKEY_VALUES = "Values";

		// Token: 0x04000045 RID: 69
		private const string SERIALIZATIONKEY_CULTUREINFO = "CultureInfo";

		// Token: 0x04000046 RID: 70
		private SerializationInfo m_DeserializationInfo;

		// Token: 0x04000047 RID: 71
		private Dictionary<string, Collection.Node> m_KeyedNodesHash;

		// Token: 0x04000048 RID: 72
		private Collection.FastList m_ItemsList;

		// Token: 0x04000049 RID: 73
		private ArrayList m_Iterators;

		// Token: 0x0400004A RID: 74
		private CultureInfo m_CultureInfo;

		// Token: 0x02000019 RID: 25
		internal sealed class Node
		{
			// Token: 0x060000BA RID: 186 RVA: 0x00004634 File Offset: 0x00003634
			internal Node(string Key, object Value)
			{
				this.m_Value = Value;
				this.m_Key = Key;
			}

			// Token: 0x0400004B RID: 75
			internal object m_Value;

			// Token: 0x0400004C RID: 76
			internal string m_Key;

			// Token: 0x0400004D RID: 77
			internal Collection.Node m_Next;

			// Token: 0x0400004E RID: 78
			internal Collection.Node m_Prev;
		}

		// Token: 0x0200001A RID: 26
		internal sealed class CollectionDebugView
		{
			// Token: 0x060000BB RID: 187 RVA: 0x0000464C File Offset: 0x0000364C
			public CollectionDebugView(Collection RealClass)
			{
				this.m_InstanceBeingWatched = RealClass;
			}

			// Token: 0x17000034 RID: 52
			// (get) Token: 0x060000BC RID: 188 RVA: 0x0000465C File Offset: 0x0000365C
			[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
			public object[] Items
			{
				get
				{
					int count = this.m_InstanceBeingWatched.Count;
					if (count == 0)
					{
						return null;
					}
					checked
					{
						object[] array = new object[count + 1];
						array[0] = Utils.GetResourceString("EmptyPlaceHolderMessage");
						int num = 1;
						int num2 = count;
						for (int i = num; i <= num2; i++)
						{
							Collection.Node node = this.m_InstanceBeingWatched.InternalItemsList().get_Item(i - 1);
							object[] array2 = array;
							int num3 = i;
							Collection.KeyValuePair keyValuePair = new Collection.KeyValuePair(node.m_Key, node.m_Value);
							array2[num3] = keyValuePair;
						}
						return array;
					}
				}
			}

			// Token: 0x0400004F RID: 79
			[DebuggerBrowsable(DebuggerBrowsableState.Never)]
			private Collection m_InstanceBeingWatched;
		}

		// Token: 0x0200001B RID: 27
		private sealed class FastList
		{
			// Token: 0x060000BD RID: 189 RVA: 0x000046D8 File Offset: 0x000036D8
			internal FastList()
			{
				this.m_Count = 0;
			}

			// Token: 0x060000BE RID: 190 RVA: 0x000046E8 File Offset: 0x000036E8
			internal void Add(Collection.Node Node)
			{
				if (this.m_StartOfList == null)
				{
					this.m_StartOfList = Node;
				}
				else
				{
					this.m_EndOfList.m_Next = Node;
					Node.m_Prev = this.m_EndOfList;
				}
				this.m_EndOfList = Node;
				checked
				{
					this.m_Count++;
				}
			}

			// Token: 0x060000BF RID: 191 RVA: 0x00004728 File Offset: 0x00003728
			internal int IndexOfValue(object Value)
			{
				Collection.Node node = this.m_StartOfList;
				int num = 0;
				checked
				{
					while (node != null)
					{
						if (this.DataIsEqual(node.m_Value, Value))
						{
							return num;
						}
						node = node.m_Next;
						num++;
					}
					return -1;
				}
			}

			// Token: 0x060000C0 RID: 192 RVA: 0x00004760 File Offset: 0x00003760
			internal void RemoveNode(Collection.Node NodeToBeDeleted)
			{
				this.DeleteNode(NodeToBeDeleted, NodeToBeDeleted.m_Prev);
			}

			// Token: 0x060000C1 RID: 193 RVA: 0x00004770 File Offset: 0x00003770
			internal Collection.Node RemoveAt(int Index)
			{
				Collection.Node node = this.m_StartOfList;
				int num = 0;
				Collection.Node prevNode = null;
				checked
				{
					while (num < Index && node != null)
					{
						prevNode = node;
						node = node.m_Next;
						num++;
					}
					if (node == null)
					{
						throw new ArgumentOutOfRangeException("Index");
					}
					this.DeleteNode(node, prevNode);
					return node;
				}
			}

			// Token: 0x060000C2 RID: 194 RVA: 0x000047B8 File Offset: 0x000037B8
			internal int Count()
			{
				return this.m_Count;
			}

			// Token: 0x060000C3 RID: 195 RVA: 0x000047CC File Offset: 0x000037CC
			internal void Clear()
			{
				this.m_StartOfList = null;
				this.m_EndOfList = null;
				this.m_Count = 0;
			}

			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000C4 RID: 196 RVA: 0x000047E4 File Offset: 0x000037E4
			internal Collection.Node Item
			{
				get
				{
					Collection.Node node = null;
					Collection.Node nodeAtIndex = this.GetNodeAtIndex(Index, ref node);
					if (nodeAtIndex == null)
					{
						throw new ArgumentOutOfRangeException("Index");
					}
					return nodeAtIndex;
				}
			}

			// Token: 0x060000C5 RID: 197 RVA: 0x0000480C File Offset: 0x0000380C
			internal void Insert(int Index, Collection.Node Node)
			{
				Collection.Node prevNode = null;
				if (Index < 0 || Index > this.m_Count)
				{
					throw new ArgumentOutOfRangeException("Index");
				}
				Collection.Node nodeAtIndex = this.GetNodeAtIndex(Index, ref prevNode);
				this.Insert(Node, prevNode, nodeAtIndex);
			}

			// Token: 0x060000C6 RID: 198 RVA: 0x00004848 File Offset: 0x00003848
			internal void InsertBefore(Collection.Node Node, Collection.Node NodeToInsertBefore)
			{
				this.Insert(Node, NodeToInsertBefore.m_Prev, NodeToInsertBefore);
			}

			// Token: 0x060000C7 RID: 199 RVA: 0x00004858 File Offset: 0x00003858
			internal void InsertAfter(Collection.Node Node, Collection.Node NodeToInsertAfter)
			{
				this.Insert(Node, NodeToInsertAfter, NodeToInsertAfter.m_Next);
			}

			// Token: 0x060000C8 RID: 200 RVA: 0x00004868 File Offset: 0x00003868
			internal Collection.Node GetFirstListNode()
			{
				return this.m_StartOfList;
			}

			// Token: 0x060000C9 RID: 201 RVA: 0x0000487C File Offset: 0x0000387C
			private bool DataIsEqual(object obj1, object obj2)
			{
				return obj1 == obj2 || (obj1.GetType() == obj2.GetType() && object.Equals(obj1, obj2));
			}

			// Token: 0x060000CA RID: 202 RVA: 0x000048A8 File Offset: 0x000038A8
			private Collection.Node GetNodeAtIndex(int Index, ref Collection.Node PrevNode = null)
			{
				Collection.Node node = this.m_StartOfList;
				int num = 0;
				PrevNode = null;
				checked
				{
					while (num < Index && node != null)
					{
						PrevNode = node;
						node = node.m_Next;
						num++;
					}
					return node;
				}
			}

			// Token: 0x060000CB RID: 203 RVA: 0x000048DC File Offset: 0x000038DC
			private void Insert(Collection.Node Node, Collection.Node PrevNode, Collection.Node CurrentNode)
			{
				Node.m_Next = CurrentNode;
				if (CurrentNode != null)
				{
					CurrentNode.m_Prev = Node;
				}
				if (PrevNode == null)
				{
					this.m_StartOfList = Node;
				}
				else
				{
					PrevNode.m_Next = Node;
					Node.m_Prev = PrevNode;
				}
				if (Node.m_Next == null)
				{
					this.m_EndOfList = Node;
				}
				checked
				{
					this.m_Count++;
				}
			}

			// Token: 0x060000CC RID: 204 RVA: 0x00004934 File Offset: 0x00003934
			private void DeleteNode(Collection.Node NodeToBeDeleted, Collection.Node PrevNode)
			{
				if (PrevNode == null)
				{
					this.m_StartOfList = this.m_StartOfList.m_Next;
					if (this.m_StartOfList == null)
					{
						this.m_EndOfList = null;
					}
					else
					{
						this.m_StartOfList.m_Prev = null;
					}
				}
				else
				{
					PrevNode.m_Next = NodeToBeDeleted.m_Next;
					if (PrevNode.m_Next == null)
					{
						this.m_EndOfList = PrevNode;
					}
					else
					{
						PrevNode.m_Next.m_Prev = PrevNode;
					}
				}
				checked
				{
					this.m_Count--;
				}
			}

			// Token: 0x04000050 RID: 80
			private Collection.Node m_StartOfList;

			// Token: 0x04000051 RID: 81
			private Collection.Node m_EndOfList;

			// Token: 0x04000052 RID: 82
			private int m_Count;
		}

		// Token: 0x0200001C RID: 28
		private struct KeyValuePair
		{
			// Token: 0x060000CD RID: 205 RVA: 0x000049AC File Offset: 0x000039AC
			internal KeyValuePair(object NewKey, object NewValue)
			{
				this = default(Collection.KeyValuePair);
				this.m_Key = NewKey;
				this.m_Value = NewValue;
			}

			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000CE RID: 206 RVA: 0x000049C4 File Offset: 0x000039C4
			public object Key
			{
				get
				{
					return this.m_Key;
				}
			}

			// Token: 0x17000037 RID: 55
			// (get) Token: 0x060000CF RID: 207 RVA: 0x000049D8 File Offset: 0x000039D8
			public object Value
			{
				get
				{
					return this.m_Value;
				}
			}

			// Token: 0x04000053 RID: 83
			private object m_Key;

			// Token: 0x04000054 RID: 84
			private object m_Value;
		}
	}
}
