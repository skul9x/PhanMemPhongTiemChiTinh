using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http
{
	/// <summary>A collection of <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances.</summary>
	// Token: 0x02000049 RID: 73
	public class HttpRouteCollection : ICollection<IHttpRoute>, IEnumerable<IHttpRoute>, IEnumerable, IDisposable
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpRouteCollection" /> class.</summary>
		// Token: 0x0600019F RID: 415 RVA: 0x00007E9B File Offset: 0x0000609B
		public HttpRouteCollection() : this("/")
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.HttpRouteCollection" /> class.</summary>
		/// <param name="virtualPathRoot">The virtual path root.</param>
		// Token: 0x060001A0 RID: 416 RVA: 0x00007EA8 File Offset: 0x000060A8
		public HttpRouteCollection(string virtualPathRoot)
		{
			if (virtualPathRoot == null)
			{
				throw Error.ArgumentNull("virtualPathRoot");
			}
			Uri uri = new Uri(HttpRouteCollection._referenceBaseAddress, virtualPathRoot);
			this._virtualPathRoot = uri.AbsolutePath;
		}

		/// <summary>Gets the virtual path root.</summary>
		/// <returns>The virtual path root.</returns>
		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001A1 RID: 417 RVA: 0x00007EFC File Offset: 0x000060FC
		public virtual string VirtualPathRoot
		{
			get
			{
				return this._virtualPathRoot;
			}
		}

		/// <summary>Gets the number of items in the collection.</summary>
		/// <returns>The number of items in the collection.</returns>
		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x00007F04 File Offset: 0x00006104
		public virtual int Count
		{
			get
			{
				return this._collection.Count;
			}
		}

		/// <summary>Gets a value indicating whether the collection is read-only.</summary>
		/// <returns>true if the collection is read-only; otherwise, false.</returns>
		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00007F11 File Offset: 0x00006111
		public virtual bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets or sets the element at the specified index.</summary>
		/// <returns>The  <see cref="T:System.Web.Http.Routing.IHttpRoute" /> at the specified index.</returns>
		/// <param name="index">The zero-based index of the element to get or set.</param>
		// Token: 0x1700004E RID: 78
		public virtual IHttpRoute this[int index]
		{
			get
			{
				return this._collection[index];
			}
		}

		/// <summary>Gets or sets the element with the specified route name.</summary>
		/// <returns>The  <see cref="T:System.Web.Http.Routing.IHttpRoute" /> at the specified index.</returns>
		/// <param name="name">The route name.</param>
		// Token: 0x1700004F RID: 79
		public virtual IHttpRoute this[string name]
		{
			get
			{
				return this._dictionary[name];
			}
		}

		/// <summary>Gets the route data for a specified HTTP request.</summary>
		/// <returns>An<see cref="T:System.Web.Http.Routing.IHttpRouteData" /> instance that represents the route data.</returns>
		/// <param name="request">The HTTP request.</param>
		// Token: 0x060001A6 RID: 422 RVA: 0x00007F30 File Offset: 0x00006130
		public virtual IHttpRouteData GetRouteData(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			foreach (IHttpRoute httpRoute in this._collection)
			{
				IHttpRouteData routeData = httpRoute.GetRouteData(this._virtualPathRoot, request);
				if (routeData != null)
				{
					return routeData;
				}
			}
			return null;
		}

		/// <summary>Gets a virtual path.</summary>
		/// <returns>An <see cref="T:System.Web.Http.Routing.IHttpVirtualPathData" /> instance that represents the virtual path.</returns>
		/// <param name="request">The HTTP request.</param>
		/// <param name="name">The route name.</param>
		/// <param name="values">The route values.</param>
		// Token: 0x060001A7 RID: 423 RVA: 0x00007F9C File Offset: 0x0000619C
		public virtual IHttpVirtualPathData GetVirtualPath(HttpRequestMessage request, string name, IDictionary<string, object> values)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute httpRoute;
			if (!this._dictionary.TryGetValue(name, out httpRoute))
			{
				throw Error.Argument("name", SRResources.RouteCollection_NameNotFound, new object[]
				{
					name
				});
			}
			IHttpVirtualPathData virtualPath = httpRoute.GetVirtualPath(request, values);
			if (virtualPath == null)
			{
				return null;
			}
			string text = this._virtualPathRoot;
			if (!text.EndsWith("/", StringComparison.Ordinal))
			{
				text += "/";
			}
			return new HttpVirtualPathData(virtualPath.Route, text + virtualPath.VirtualPath);
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		// Token: 0x060001A8 RID: 424 RVA: 0x00008038 File Offset: 0x00006238
		public IHttpRoute CreateRoute(string routeTemplate, object defaults, object constraints)
		{
			IDictionary<string, object> dataTokens = new Dictionary<string, object>();
			HttpMessageHandler handler = null;
			return this.CreateRoute(routeTemplate, new HttpRouteValueDictionary(defaults), new HttpRouteValueDictionary(constraints), dataTokens, handler);
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		/// <param name="dataTokens">The route data tokens.</param>
		// Token: 0x060001A9 RID: 425 RVA: 0x00008064 File Offset: 0x00006264
		public IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens)
		{
			HttpMessageHandler handler = null;
			return this.CreateRoute(routeTemplate, defaults, constraints, dataTokens, handler);
		}

		/// <summary>Creates an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</summary>
		/// <returns>The new <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance.</returns>
		/// <param name="routeTemplate">The route template.</param>
		/// <param name="defaults">An object that contains the default route parameters.</param>
		/// <param name="constraints">An object that contains the route constraints.</param>
		/// <param name="dataTokens">The route data tokens.</param>
		/// <param name="handler">The message handler for the route.</param>
		// Token: 0x060001AA RID: 426 RVA: 0x00008080 File Offset: 0x00006280
		public virtual IHttpRoute CreateRoute(string routeTemplate, IDictionary<string, object> defaults, IDictionary<string, object> constraints, IDictionary<string, object> dataTokens, HttpMessageHandler handler)
		{
			HttpRouteValueDictionary defaults2 = new HttpRouteValueDictionary(defaults);
			HttpRouteValueDictionary constraints2 = new HttpRouteValueDictionary(constraints);
			HttpRouteValueDictionary dataTokens2 = new HttpRouteValueDictionary(dataTokens);
			return new HttpRoute(routeTemplate, defaults2, constraints2, dataTokens2, handler);
		}

		// Token: 0x060001AB RID: 427 RVA: 0x000080B0 File Offset: 0x000062B0
		void ICollection<IHttpRoute>.Add(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[]
			{
				typeof(HttpRouteCollection).Name
			});
		}

		/// <summary>Adds an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance to the collection.</summary>
		/// <param name="name">The name of the route.</param>
		/// <param name="route">The <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance to add to the collection.</param>
		// Token: 0x060001AC RID: 428 RVA: 0x000080E1 File Offset: 0x000062E1
		public virtual void Add(string name, IHttpRoute route)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (route == null)
			{
				throw Error.ArgumentNull("route");
			}
			this._dictionary.Add(name, route);
			this._collection.Add(route);
		}

		/// <summary>Removes all items from  the collection.</summary>
		// Token: 0x060001AD RID: 429 RVA: 0x00008118 File Offset: 0x00006318
		public virtual void Clear()
		{
			this._dictionary.Clear();
			this._collection.Clear();
		}

		/// <summary>Determines whether the collection contains a specific <see cref="T:System.Web.Http.Routing.IHttpRoute" />.</summary>
		/// <returns>true if the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> is found in the collection; otherwise, false.</returns>
		/// <param name="item">The object to locate in the collection.</param>
		// Token: 0x060001AE RID: 430 RVA: 0x00008130 File Offset: 0x00006330
		public virtual bool Contains(IHttpRoute item)
		{
			if (item == null)
			{
				throw Error.ArgumentNull("item");
			}
			return this._collection.Contains(item);
		}

		/// <summary>Determines whether the collection contains an element with the specified key.</summary>
		/// <returns>true if the collection contains an element with the key; otherwise, false.</returns>
		/// <param name="name">The key to locate in the collection.</param>
		// Token: 0x060001AF RID: 431 RVA: 0x0000814C File Offset: 0x0000634C
		public virtual bool ContainsKey(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			return this._dictionary.ContainsKey(name);
		}

		/// <summary>Copies the route names and <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances of the collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The array that is the destination of the elements copied from the collection.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060001B0 RID: 432 RVA: 0x00008168 File Offset: 0x00006368
		public virtual void CopyTo(IHttpRoute[] array, int arrayIndex)
		{
			this._collection.CopyTo(array, arrayIndex);
		}

		/// <summary>Copies the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instances of the collection to an array, starting at a particular array index.</summary>
		/// <param name="array">The array that is the destination of the elements copied from the collection.</param>
		/// <param name="arrayIndex">The zero-based index in <paramref name="array" /> at which copying begins.</param>
		// Token: 0x060001B1 RID: 433 RVA: 0x00008177 File Offset: 0x00006377
		public virtual void CopyTo(KeyValuePair<string, IHttpRoute>[] array, int arrayIndex)
		{
			this._dictionary.CopyTo(array, arrayIndex);
		}

		/// <summary>Inserts an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance into the collection.</summary>
		/// <param name="index">The zero-based index at which <paramref name="value" /> should be inserted.</param>
		/// <param name="name">The route name.</param>
		/// <param name="value">The <see cref="T:System.Web.Http.Routing.IHttpRoute" /> to insert. The value cannot be null.</param>
		// Token: 0x060001B2 RID: 434 RVA: 0x00008188 File Offset: 0x00006388
		public virtual void Insert(int index, string name, IHttpRoute value)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			if (value == null)
			{
				throw Error.ArgumentNull("value");
			}
			if (this._collection[index] != null)
			{
				this._dictionary.Add(name, value);
				this._collection.Insert(index, value);
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000081DC File Offset: 0x000063DC
		bool ICollection<IHttpRoute>.Remove(IHttpRoute route)
		{
			throw Error.NotSupported(SRResources.Route_AddRemoveWithNoKeyNotSupported, new object[]
			{
				typeof(HttpRouteCollection).Name
			});
		}

		/// <summary>Removes an <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance from the collection.</summary>
		/// <returns>true if the element is successfully removed; otherwise, false. This method also returns false if <paramref name="name" /> was not found in the collection.</returns>
		/// <param name="name">The name of the route to remove.</param>
		// Token: 0x060001B4 RID: 436 RVA: 0x00008210 File Offset: 0x00006410
		public virtual bool Remove(string name)
		{
			if (name == null)
			{
				throw Error.ArgumentNull("name");
			}
			IHttpRoute item;
			if (this._dictionary.TryGetValue(name, out item))
			{
				bool result = this._dictionary.Remove(name);
				this._collection.Remove(item);
				return result;
			}
			return false;
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.Generic.IEnumerator`1" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060001B5 RID: 437 RVA: 0x00008258 File Offset: 0x00006458
		public virtual IEnumerator<IHttpRoute> GetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		/// <summary>Returns an enumerator that iterates through the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> object that can be used to iterate through the collection.</returns>
		// Token: 0x060001B6 RID: 438 RVA: 0x00008265 File Offset: 0x00006465
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.OnGetEnumerator();
		}

		/// <summary>Called internally to get the enumerator for the collection.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> that can be used to iterate through the collection.</returns>
		// Token: 0x060001B7 RID: 439 RVA: 0x0000826D File Offset: 0x0000646D
		protected virtual IEnumerator OnGetEnumerator()
		{
			return this._collection.GetEnumerator();
		}

		/// <summary>Gets the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> with the specified route name.</summary>
		/// <returns>true if the collection contains an element with the specified name; otherwise, false.</returns>
		/// <param name="name">The route name.</param>
		/// <param name="route">When this method returns, contains the <see cref="T:System.Web.Http.Routing.IHttpRoute" /> instance, if the route name is found; otherwise, null. This parameter is passed uninitialized.</param>
		// Token: 0x060001B8 RID: 440 RVA: 0x0000827A File Offset: 0x0000647A
		public virtual bool TryGetValue(string name, out IHttpRoute route)
		{
			return this._dictionary.TryGetValue(name, out route);
		}

		/// <summary>Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.</summary>
		// Token: 0x060001B9 RID: 441 RVA: 0x00008289 File Offset: 0x00006489
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		/// <summary>Releases the unmanaged resources that are used by the object and, optionally, releases the managed resources.</summary>
		/// <param name="disposing">true to release both managed and unmanaged resources; false to release only unmanaged resources.</param>
		// Token: 0x060001BA RID: 442 RVA: 0x00008298 File Offset: 0x00006498
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
			}
		}

		// Token: 0x0400007A RID: 122
		private static readonly Uri _referenceBaseAddress = new Uri("http://localhost");

		// Token: 0x0400007B RID: 123
		private readonly string _virtualPathRoot;

		// Token: 0x0400007C RID: 124
		private readonly Collection<IHttpRoute> _collection = new Collection<IHttpRoute>();

		// Token: 0x0400007D RID: 125
		private readonly IDictionary<string, IHttpRoute> _dictionary = new Dictionary<string, IHttpRoute>(StringComparer.OrdinalIgnoreCase);

		// Token: 0x0400007E RID: 126
		private bool _disposed;
	}
}
