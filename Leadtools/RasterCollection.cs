using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Leadtools
{
	/// <summary>Represents a generic collection of objects. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <typeparam name="T">A generic <see cref="T:System.Type" /> parameter.</typeparam>
	/// <remarks>
	///   <para>The <see cref="T:Leadtools.RasterCollection`1" /> class provides a generic collection class that implements the .NET <see cref="T:System.Collections.Generic.IList`1" />,
	///       <see cref="T:System.Collections.Generic.ICollection`1" /> and <see cref="T:System.Collections.Generic.IEnumerable`1" /> interfaces.</para>
	///   <para>The class contains the <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> and <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" />
	///       events.  These events will fire whenever objects are added or removed to/from the collection.</para>
	/// </remarks>
	/// <example>
	///   <para>Sample to test the RasterCollection class.</para>
	///   <code lang="VB">       Public Sub RasterCollectionExample()
	///    Dim rc As RasterCollection(Of String) = New RasterCollection(Of String)()
	///    AddHandler rc.ItemAdded, AddressOf rasterCollection_ItemAdded
	///    AddHandler rc.ItemRemoved, AddressOf rasterCollection_ItemRemoved
	///
	///    ' add a few items
	///    Dim item1 As String = "item 1"
	///    Dim item2 As String = "item 2"
	///    Dim item3 As String = "item 3"
	///
	///    rc.Add(item1)
	///    rc.Add(item2)
	///    rc.Add(item3)
	///
	///    ' insert an item
	///    Dim newItem2 As String = "new item 2"
	///    rc.Insert(1, newItem2)
	///
	///    ' check if collection contains this new item
	///    Debug.Assert(rc.Contains(newItem2))
	///
	///    ' remove this new item
	///    rc.Remove(newItem2)
	///    Debug.Assert((Not rc.Contains(newItem2)))
	///
	///    ' remove the last item
	///    rc.RemoveAt(rc.Count - 1)
	///    Debug.Assert(rc.Count = 2)
	///
	///    ' send the first item to the end of the collection
	///    rc.SendToBack(item1, True)
	///    Debug.Assert(rc.IndexOf(item1) = rc.Count - 1)
	///
	///    ' bring it back to the front
	///    rc.BringToFront(item1, True)
	///    Debug.Assert(rc.IndexOf(item1) = 0)
	///
	///    ' copy to an array
	///    Dim items As String() = New String(rc.Count - 1) {}
	///    rc.CopyTo(items, 0)
	///    Debug.Assert(items.Length = rc.Count)
	///    Dim i As Integer = 0
	///    Do While i &lt; items.Length
	///       Debug.Assert(items(i) = rc(i))
	///       i += 1
	///    Loop
	///
	///    ' loop throw the items and show them
	///    For Each str As String In rc
	///       Console.WriteLine(str)
	///    Next str
	///
	///    ' clean the collection
	///    rc.Clear()
	///    Debug.Assert(rc.Count = 0)
	/// End Sub
	///
	/// Private Sub rasterCollection_ItemAdded(ByVal sender As System.Object, ByVal e As RasterCollectionEventArgs(Of String))
	///    Console.WriteLine("The Item ((" &amp; e.Item.ToString() &amp; ")) Has been added to the collection")
	/// End Sub
	///
	/// Private Sub rasterCollection_ItemRemoved(ByVal sender As System.Object, ByVal e As RasterCollectionEventArgs(Of String))
	///    Console.WriteLine("The Item ((" &amp; e.Item.ToString() &amp; ")) Has been removed from the collection")
	/// End Sub</code>
	///   <code lang="CS">      public void RasterCollectionExample()
	/// {
	///    RasterCollection&lt;string&gt; rc = new RasterCollection&lt;string&gt;();
	///    rc.ItemAdded += new EventHandler&lt;RasterCollectionEventArgs&lt;string&gt;&gt;(rasterCollection_ItemAdded);
	///    rc.ItemRemoved += new EventHandler&lt;RasterCollectionEventArgs&lt;string&gt;&gt;(rasterCollection_ItemRemoved);
	///
	///    // add a few items
	///    string item1 = "item 1";
	///    string item2 = "item 2";
	///    string item3 = "item 3";
	///
	///    rc.Add(item1);
	///    rc.Add(item2);
	///    rc.Add(item3);
	///
	///    // insert an item
	///    string newItem2 = "new item 2";
	///    rc.Insert(1, newItem2);
	///
	///    // check if collection contains this new item
	///    Debug.Assert(rc.Contains(newItem2));
	///
	///    // remove this new item
	///    rc.Remove(newItem2);
	///    Debug.Assert(!rc.Contains(newItem2));
	///
	///    // remove the last item
	///    rc.RemoveAt(rc.Count - 1);
	///    Debug.Assert(rc.Count == 2);
	///
	///    // send the first item to the end of the collection
	///    rc.SendToBack(item1, true);
	///    Debug.Assert(rc.IndexOf(item1) == rc.Count - 1);
	///
	///    // bring it back to the front
	///    rc.BringToFront(item1, true);
	///    Debug.Assert(rc.IndexOf(item1) == 0);
	///
	///    // copy to an array
	///    string[] items = new string[rc.Count];
	///    rc.CopyTo(items, 0);
	///    Debug.Assert(items.Length == rc.Count);
	///    for(int i = 0; i &lt; items.Length; i++)
	///       Debug.Assert(items[i] == rc[i]);
	///
	///    // loop throw the items and show them
	///    foreach(string str in rc)
	///       Console.WriteLine(str);
	///
	///    // clean the collection
	///    rc.Clear();
	///    Debug.Assert(rc.Count == 0);
	/// }
	///
	/// private void rasterCollection_ItemAdded(System.Object sender, RasterCollectionEventArgs&lt;string&gt; e)
	/// {
	///    Console.WriteLine("The Item ((" + e.Item.ToString() + ")) Has been added to the collection");
	/// }
	///
	/// private void rasterCollection_ItemRemoved(System.Object sender, RasterCollectionEventArgs&lt;string&gt; e)
	/// {
	///    Console.WriteLine("The Item ((" + e.Item.ToString() + ")) Has been removed from the collection");
	/// }</code>
	///   <code lang="SilverlightCSharp">      public void RasterCollectionExample()
	/// {
	///    RasterCollection&lt;string&gt; rc = new RasterCollection&lt;string&gt;();
	///    rc.ItemAdded += new EventHandler&lt;RasterCollectionEventArgs&lt;string&gt;&gt;(rasterCollection_ItemAdded);
	///    rc.ItemRemoved += new EventHandler&lt;RasterCollectionEventArgs&lt;string&gt;&gt;(rasterCollection_ItemRemoved);
	///    // add a few items
	///    string item1 = "item 1";
	///    string item2 = "item 2";
	///    string item3 = "item 3";
	///
	///    rc.Add(item1);
	///    rc.Add(item2);
	///    rc.Add(item3);
	///
	///    // insert an item
	///    string newItem2 = "new item 2";
	///    rc.Insert(1, newItem2);
	///
	///    // check if collection contains this new item
	///    Debug.Assert(rc.Contains(newItem2));
	///
	///    // remove this new item
	///    rc.Remove(newItem2);
	///    Debug.Assert(!rc.Contains(newItem2));
	///
	///    // remove the last item
	///    rc.RemoveAt(rc.Count - 1);
	///    Debug.Assert(rc.Count == 2);
	///
	///    // send the first item to the end of the collection
	///    rc.SendToBack(item1, true);
	///    Debug.Assert(rc.IndexOf(item1) == rc.Count - 1);
	///
	///    // bring it back to the front
	///    rc.BringToFront(item1, true);
	///    Debug.Assert(rc.IndexOf(item1) == 0);
	///
	///    // copy to an array
	///    string[] items = new string[rc.Count];
	///    rc.CopyTo(items, 0);
	///    Debug.Assert(items.Length == rc.Count);
	///    for(int i = 0; i &lt; items.Length; i++)
	///       Debug.Assert(items[i] == rc[i]);
	///
	///    // loop throw the items and show them
	///    foreach(string str in rc)
	///       Console.WriteLine(str);
	///
	///    // clean the collection
	///    rc.Clear();
	///    Debug.Assert(rc.Count == 0);
	/// }
	///
	/// private void rasterCollection_ItemAdded(System.Object sender, RasterCollectionEventArgs&lt;string&gt; e)
	/// {
	///    Console.WriteLine("The Item ((" + e.Item.ToString() + ")) Has been added to the collection");
	/// }
	///
	/// private void rasterCollection_ItemRemoved(System.Object sender, RasterCollectionEventArgs&lt;string&gt; e)
	/// {
	///    Console.WriteLine("The Item ((" + e.Item.ToString() + ")) Has been removed from the collection");
	/// }</code>
	///   <code lang="SilverlightVB">      Public Sub RasterCollectionExample()
	///    Dim rc As RasterCollection(Of String) = New RasterCollection(Of String)()
	///    AddHandler rc.ItemAdded, AddressOf rasterCollection_ItemAdded
	///    AddHandler rc.ItemRemoved, AddressOf rasterCollection_ItemRemoved
	///    ' add a few items
	///    Dim item1 As String = "item 1"
	///    Dim item2 As String = "item 2"
	///    Dim item3 As String = "item 3"
	///
	///    rc.Add(item1)
	///    rc.Add(item2)
	///    rc.Add(item3)
	///
	///    ' insert an item
	///    Dim newItem2 As String = "new item 2"
	///    rc.Insert(1, newItem2)
	///
	///    ' check if collection contains this new item
	///    Debug.Assert(rc.Contains(newItem2))
	///
	///    ' remove this new item
	///    rc.Remove(newItem2)
	///    Debug.Assert((Not rc.Contains(newItem2)))
	///
	///    ' remove the last item
	///    rc.RemoveAt(rc.Count - 1)
	///    Debug.Assert(rc.Count = 2)
	///
	///    ' send the first item to the end of the collection
	///    rc.SendToBack(item1, True)
	///    Debug.Assert(rc.IndexOf(item1) = rc.Count - 1)
	///
	///    ' bring it back to the front
	///    rc.BringToFront(item1, True)
	///    Debug.Assert(rc.IndexOf(item1) = 0)
	///
	///    ' copy to an array
	///    Dim items As String() = New String(rc.Count - 1){}
	///    rc.CopyTo(items, 0)
	///    Debug.Assert(items.Length = rc.Count)
	///    Dim i As Integer = 0
	///    Do While i &lt; items.Length
	///       Debug.Assert(items(i) = rc(i))
	///       i += 1
	///    Loop
	///
	///    ' loop throw the items and show them
	///    For Each str As String In rc
	///       Console.WriteLine(str)
	///    Next str
	///
	///    ' clean the collection
	///    rc.Clear()
	///    Debug.Assert(rc.Count = 0)
	/// End Sub
	///
	/// Private Sub rasterCollection_ItemAdded(ByVal sender As System.Object, ByVal e As RasterCollectionEventArgs(Of String))
	///    Console.WriteLine("The Item ((" &amp; e.Item.ToString() &amp; ")) Has been added to the collection")
	/// End Sub
	///
	/// Private Sub rasterCollection_ItemRemoved(ByVal sender As System.Object, ByVal e As RasterCollectionEventArgs(Of String))
	///    Console.WriteLine("The Item ((" &amp; e.Item.ToString() &amp; ")) Has been removed from the collection")
	/// End Sub</code>
	/// </example>
	// Token: 0x0200024A RID: 586
	[Serializable]
	public class RasterCollection<T> : IList<T>, ICollection<T>, IEnumerable<T>
	{
		/// <summary>Occurs when an item is added to the collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x14000002 RID: 2
		// (add) Token: 0x06000628 RID: 1576 RVA: 0x00003EA8 File Offset: 0x000032A8
		// (remove) Token: 0x06000629 RID: 1577 RVA: 0x00003ECC File Offset: 0x000032CC
		public event EventHandler<RasterCollectionEventArgs<T>> ItemAdded
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.a = (EventHandler<RasterCollectionEventArgs<T>>)Delegate.Combine(this.a, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.a = (EventHandler<RasterCollectionEventArgs<T>>)Delegate.Remove(this.a, value);
			}
		}

		/// <summary>Occurs when an item is removed from the collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x0600062B RID: 1579 RVA: 0x00003F10 File Offset: 0x00003310
		// (remove) Token: 0x0600062C RID: 1580 RVA: 0x00003F34 File Offset: 0x00003334
		public event EventHandler<RasterCollectionEventArgs<T>> ItemRemoved
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.b = (EventHandler<RasterCollectionEventArgs<T>>)Delegate.Combine(this.b, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.b = (EventHandler<RasterCollectionEventArgs<T>>)Delegate.Remove(this.b, value);
			}
		}

		/// <summary>
		///       Gets and sets the item at the specified index from within the collection.
		///       </summary>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		/// <value>The item at the specified index.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x1700003C RID: 60
		public virtual T this[int]
		{
			get
			{
				return this._list[A_1];
			}
			set
			{
				this._list[A_1] = value;
			}
		}

		/// <summary>Gets the number of items in the collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>The number of items in the collection.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x1700003B RID: 59
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x00003FCC File Offset: 0x000033CC
		public virtual int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		/// <summary>Specifies whether or not the collection is Read Only. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>true if the collection is read only; otherwise it is false.</value>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x1700003A RID: 58
		// (get) Token: 0x06000631 RID: 1585 RVA: 0x00003FE4 File Offset: 0x000033E4
		public virtual bool IsReadOnly
		{
			[return: MarshalAs(UnmanagedType.U1)]
			get
			{
				return false;
			}
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x000135D4 File Offset: 0x000129D4
		private void b(T A_1)
		{
			this.OnItemAdded(new RasterCollectionEventArgs<T>(A_1));
		}

		/// <summary>
		///       Raises the <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> event.
		///       </summary>
		/// <param name="e">An <see cref="T:Leadtools.RasterCollectionEventArgs`1" /> that contains the event data.</param>
		/// <remarks>
		///   <para>Raising an event invokes the event handler through a delegate.</para>
		///   <para>The <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> method also allows derived classes to handle the event without attaching a delegate.
		///       This is the preferred technique for handling the event in a derived class.</para>
		///   <para>
		///     <strong>Notes to Inheritors:</strong> When overriding <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> in a derived class, be sure to call the base 
		///       class <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> method so that registered delegates receive the event.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000633 RID: 1587 RVA: 0x00013780 File Offset: 0x00012B80
		protected virtual void OnItemAdded(RasterCollectionEventArgs<T> A_1)
		{
			if (this._ignoreEventsCounter == 0)
			{
				EventHandler<RasterCollectionEventArgs<T>> eventHandler = this.a;
				if (eventHandler != null)
				{
					eventHandler(this, A_1);
				}
			}
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x000135F0 File Offset: 0x000129F0
		private void a(T A_1)
		{
			this.OnItemRemoved(new RasterCollectionEventArgs<T>(A_1));
		}

		/// <summary>
		///       Raises the <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> event.
		///       </summary>
		/// <param name="e">An <see cref="T:Leadtools.RasterCollectionEventArgs`1" /> that contains the event data.</param>
		/// <remarks>
		///   <para>Raising an event invokes the event handler through a delegate.</para>
		///   <para>The <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> method also allows derived classes to handle the event without attaching a delegate.
		///       This is the preferred technique for handling the event in a derived class.</para>
		///   <para>
		///     <strong>Notes to Inheritors:</strong> When overriding <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> in a derived class, be sure to call the base 
		///       class <a href="Leadtools~Leadtools.RasterCollection`1~OnItemAdded.html">OnItemAdded</a> method so that registered delegates receive the event.</para>
		/// </remarks>
		/// <noexample />
		// Token: 0x06000635 RID: 1589 RVA: 0x000137A8 File Offset: 0x00012BA8
		protected virtual void OnItemRemoved(RasterCollectionEventArgs<T> A_1)
		{
			if (this._ignoreEventsCounter == 0)
			{
				EventHandler<RasterCollectionEventArgs<T>> eventHandler = this.b;
				if (eventHandler != null)
				{
					eventHandler(this, A_1);
				}
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x00003E58 File Offset: 0x00003258
		private object a(int A_1)
		{
			return this._list[A_1 % this._list.Count];
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x00003E94 File Offset: 0x00003294
		IEnumerator IEnumerable.GetEnumerator2()
		{
			return new RasterCollection<T>.CollectionEnumerator(this);
		}

		/// <summary>Creates a new instance of <see cref="T:Leadtools.RasterCollection`1" /> with default settings. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000638 RID: 1592 RVA: 0x000137D0 File Offset: 0x00012BD0
		public RasterCollection()
		{
			this._list = new List<T>();
			this._ignoreEventsCounter = 0;
		}

		/// <summary>Called to disable raising the <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> and <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> events. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>Calling <see cref="M:Leadtools.RasterCollection`1.DisableEvents" /> will increment an internal counter.  When the internal counter is 0,
		///       <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> or <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> event will be raised when items are added or removed
		///       to/from this <see cref="T:Leadtools.RasterCollection`1" />.</para>
		///   <para>When the internal counter is not 0, <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> and <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> events will not be
		///       raised.  Therefore, for each call to <see cref="M:Leadtools.RasterCollection`1.DisableEvents" />, there should be a corresponding call to
		///       <see cref="M:Leadtools.RasterCollection`1.EnableEvents" /> in order to restore the raising of events.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000639 RID: 1593 RVA: 0x000137F8 File Offset: 0x00012BF8
		public void DisableEvents()
		{
			this._ignoreEventsCounter++;
		}

		/// <summary>Called to enable raising the <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> and <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> events. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <remarks>
		///   <para>Calling <see cref="M:Leadtools.RasterCollection`1.DisableEvents" /> will increment an internal counter.  When the internal counter is 0,
		///       <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> or <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> event will be raised when items are added or removed
		///       to/from this <see cref="T:Leadtools.RasterCollection`1" />.</para>
		///   <para>When the internal counter is not 0, <see cref="E:Leadtools.RasterCollection`1.ItemAdded" /> and <see cref="E:Leadtools.RasterCollection`1.ItemRemoved" /> events will not be
		///       raised.  Therefore, for each call to <see cref="M:Leadtools.RasterCollection`1.DisableEvents" />, there should be a corresponding call to
		///       <see cref="M:Leadtools.RasterCollection`1.EnableEvents" /> in order to restore the raising of events.</para>
		/// </remarks>
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063A RID: 1594 RVA: 0x00013814 File Offset: 0x00012C14
		public void EnableEvents()
		{
			int ignoreEventsCounter = this._ignoreEventsCounter;
			if (ignoreEventsCounter <= 0)
			{
				throw new InvalidOperationException("EnableEvents is called without a pairing DisableEvents");
			}
			this._ignoreEventsCounter = ignoreEventsCounter - 1;
		}

		/// <summary>
		///       Returns the index of the specified item if it is found in the collection.
		///       </summary>
		/// <param name="item">Object to test.</param>
		/// <returns>The index of the specified item if it is found in the collection.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063B RID: 1595 RVA: 0x00003F78 File Offset: 0x00003378
		public virtual int IndexOf(T A_1)
		{
			return this._list.IndexOf(A_1);
		}

		/// <summary>
		///       Inserts the specified item at the specified index.
		///       </summary>
		/// <param name="index">Index at which to insert the item.</param>
		/// <param name="item">Item to insert.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063C RID: 1596 RVA: 0x00013840 File Offset: 0x00012C40
		public virtual void Insert(int A_1, T A_2)
		{
			this._list.Insert(A_1, A_2);
			this.OnItemAdded(new RasterCollectionEventArgs<T>(A_2));
		}

		/// <summary>Removes the item from the specified index. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <param name="index">Index of the item to remove.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063D RID: 1597 RVA: 0x00013868 File Offset: 0x00012C68
		public virtual void RemoveAt(int A_1)
		{
			T t = this._list[A_1];
			this._list.RemoveAt(A_1);
			this.OnItemRemoved(new RasterCollectionEventArgs<T>(t));
		}

		/// <summary>
		///       Adds the specified item to the end of the collection.
		///       </summary>
		/// <param name="item">Object to add.</param>
		/// <returns>The index of the newly added item.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063E RID: 1598 RVA: 0x0001389C File Offset: 0x00012C9C
		public virtual void Add(T A_1)
		{
			this._list.Add(A_1);
			this.OnItemAdded(new RasterCollectionEventArgs<T>(A_1));
		}

		/// <summary>Removes all items from the collection. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x0600063F RID: 1599 RVA: 0x000138C4 File Offset: 0x00012CC4
		public virtual void Clear()
		{
			if (this.Count > 0)
			{
				do
				{
					T t = this._list[0];
					this._list.RemoveAt(0);
					this.OnItemRemoved(new RasterCollectionEventArgs<T>(t));
				}
				while (this.Count > 0);
			}
		}

		/// <summary>
		///       Determines whether or not the specified item is contained in the collection.
		///       </summary>
		/// <param name="item">Object to test.</param>
		/// <returns>true if the item is found in the collection; otherwise, it is false.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000640 RID: 1600 RVA: 0x00003FF4 File Offset: 0x000033F4
		[return: MarshalAs(UnmanagedType.U1)]
		public virtual bool Contains(T A_1)
		{
			return ((this.IndexOf(A_1) != -1) ? 1 : 0) != 0;
		}

		/// <summary>
		///       Copies all the elements of the collection to the specified one-dimensional array starting at the specified destination array index.
		///       </summary>
		/// <param name="array">The one-dimensional array that is the destination of the elements copied from the current collection. </param>
		/// <param name="arrayIndex">The index at which copying begins.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000641 RID: 1601 RVA: 0x00004010 File Offset: 0x00003410
		public virtual void CopyTo(T[] A_1, int A_2)
		{
			this._list.CopyTo(A_1, A_2);
		}

		/// <summary>
		///       Removes the specified item.
		///       </summary>
		/// <param name="item">Item to remove.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000642 RID: 1602 RVA: 0x00013908 File Offset: 0x00012D08
		[return: MarshalAs(UnmanagedType.U1)]
		public virtual bool Remove(T A_1)
		{
			if (this.IndexOf(A_1) != -1)
			{
				this._list.Remove(A_1);
				this.OnItemRemoved(new RasterCollectionEventArgs<T>(A_1));
				return true;
			}
			return false;
		}

		/// <summary>Returns a generic enumerator that can iterate through the <see cref="T:Leadtools.RasterCollection`1" />. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <returns>A generic enumerator that can iterate through the <see cref="T:Leadtools.RasterCollection`1" />.</returns>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000643 RID: 1603 RVA: 0x00003E94 File Offset: 0x00003294
		public virtual IEnumerator<T> GetEnumerator()
		{
			return new RasterCollection<T>.CollectionEnumerator(this);
		}

		/// <summary>
		///       Adds the elements of an <see cref="T:System.Collections.ICollection" /> to the end of the collection.
		///       </summary>
		/// <param name="collection">The <see cref="T:System.Collections.ICollection" /> whose elements should be added to the end of the collection.</param>
		/// <remarks>
		///       The collection itself cannot be a null reference (<strong>Nothing</strong> in Visual Basic), but it can contain
		///       elements that are a null reference (<strong>Nothing</strong>).
		///       </remarks>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000644 RID: 1604 RVA: 0x0001393C File Offset: 0x00012D3C
		public virtual void AddRange(ICollection<T> A_1)
		{
			if (A_1 != null)
			{
				IEnumerator<T> enumerator = A_1.GetEnumerator();
				if (enumerator.MoveNext())
				{
					do
					{
						T t = enumerator.Current;
						this._list.Add(t);
						this.OnItemAdded(new RasterCollectionEventArgs<T>(t));
					}
					while (enumerator.MoveNext());
				}
			}
		}

		/// <summary>
		///       Sends the specified item back in the collection.
		///       </summary>
		/// <param name="item">The item to move.</param>
		/// <param name="last">true to make the item the last item in the collection; false to move the item back one index.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000645 RID: 1605 RVA: 0x00013984 File Offset: 0x00012D84
		public virtual void SendToBack(T A_1, [MarshalAs(UnmanagedType.U1)] bool A_2)
		{
			int num = this.IndexOf(A_1);
			if (num >= 0)
			{
				this.Remove(A_1);
				int num2;
				if (A_2)
				{
					num2 = this.Count;
				}
				else
				{
					num2 = num + 1;
				}
				if (num2 < this.Count)
				{
					this.Insert(num2, A_1);
				}
				else
				{
					this.Add(A_1);
				}
			}
		}

		/// <summary>
		///       Brings the specified item forward in the collection.
		///       </summary>
		/// <param name="item">The item to move.</param>
		/// <param name="first">true to make the item the first item in the collection; false to move the item forward one index.</param>
		/// <noremarks />
		/// <example>For an example, refer to <see cref="T:Leadtools.RasterCollection`1" />.</example>
		// Token: 0x06000646 RID: 1606 RVA: 0x000139D0 File Offset: 0x00012DD0
		public virtual void BringToFront(T A_1, [MarshalAs(UnmanagedType.U1)] bool A_2)
		{
			int num = this.IndexOf(A_1);
			if (num != -1 && num <= this.Count - 1)
			{
				this.Remove(A_1);
				if (!A_2)
				{
					int num2 = num - 1;
					if (num2 > 0)
					{
						this.Insert(num2, A_1);
						return;
					}
				}
				this.Insert(0, A_1);
			}
		}

		// Token: 0x040007CC RID: 1996
		private int _ignoreEventsCounter;

		// Token: 0x040007CD RID: 1997
		private List<T> _list;

		// Token: 0x040007CE RID: 1998
		private EventHandler<RasterCollectionEventArgs<T>> a;

		// Token: 0x040007CF RID: 1999
		private EventHandler<RasterCollectionEventArgs<T>> b;

		// Token: 0x0200024B RID: 587
		private class CollectionEnumerator : IEnumerator<T>
		{
			// Token: 0x1700003E RID: 62
			// (get) Token: 0x06000647 RID: 1607 RVA: 0x0001364C File Offset: 0x00012A4C
			object IEnumerator.CurrentObject
			{
				get
				{
					object obj = this.a;
					if (obj != this.a._list)
					{
						return obj;
					}
					if (this.a == 0)
					{
						throw new InvalidOperationException();
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x1700003D RID: 61
			// (get) Token: 0x06000648 RID: 1608 RVA: 0x00013684 File Offset: 0x00012A84
			public virtual T Current
			{
				get
				{
					if (this.a != this.a._list)
					{
						return this.a;
					}
					if (this.a == 0)
					{
						throw new InvalidOperationException();
					}
					throw new InvalidOperationException();
				}
			}

			// Token: 0x06000649 RID: 1609 RVA: 0x0001360C File Offset: 0x00012A0C
			public CollectionEnumerator(RasterCollection<T> A_1)
			{
				this.a = A_1;
				this.a = A_1._list;
				int num2;
				int num = num2 = 0;
				if (this.a.Count <= 0)
				{
					num2 = ~num;
				}
				int num3 = num2;
				this.a = num3;
			}

			// Token: 0x0600064A RID: 1610 RVA: 0x000136C0 File Offset: 0x00012AC0
			[return: MarshalAs(UnmanagedType.U1)]
			public virtual bool MoveNext()
			{
				int num = this.a;
				bool result;
				if (num < 0)
				{
					this.a = this.a._list;
					result = false;
				}
				else
				{
					this.a = this.a.a(num);
					this.a = (T)((object)this.a.a(this.a));
					this.a++;
					if (this.a == this.a.Count)
					{
						this.a = -1;
					}
					result = true;
				}
				return result;
			}

			// Token: 0x0600064B RID: 1611 RVA: 0x00013748 File Offset: 0x00012B48
			public virtual void Reset()
			{
				int num2;
				int num = num2 = -1;
				if (this.a.Count != 0)
				{
					num2 = ~num;
				}
				int num3 = num2;
				this.a = num3;
				this.a = this.a._list;
			}

			// Token: 0x0600064C RID: 1612 RVA: 0x00003E84 File Offset: 0x00003284
			private void a()
			{
			}

			// Token: 0x0600064D RID: 1613 RVA: 0x00004048 File Offset: 0x00003448
			protected virtual void Dispose([MarshalAs(UnmanagedType.U1)] bool A_1)
			{
				if (!A_1)
				{
					base.Finalize();
				}
			}

			// Token: 0x0600064E RID: 1614 RVA: 0x0000402C File Offset: 0x0000342C
			public sealed void Dispose()
			{
				this.Dispose(true);
				GC.SuppressFinalize(this);
			}

			// Token: 0x040007D0 RID: 2000
			private RasterCollection<T> a;

			// Token: 0x040007D1 RID: 2001
			private int a;

			// Token: 0x040007D2 RID: 2002
			private object a;

			// Token: 0x040007D3 RID: 2003
			private T a;
		}
	}
}
