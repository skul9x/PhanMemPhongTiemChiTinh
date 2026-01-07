using System;

namespace Leadtools
{
	/// <summary>Provides information for <see cref="E:Leadtools.RasterCollection`1.ItemAdded">RasterCollection&lt;T&gt;.ItemAdded</see> and
	///       <see cref="E:Leadtools.RasterCollection`1.ItemRemoved">RasterCollection&lt;T&gt;.ItemRemoved</see> methods. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
	/// <typeparam name="T">A generic <see cref="T:System.Type" /> parameter.</typeparam>
	/// <noremarks />
	/// <noexample />
	// Token: 0x02000249 RID: 585
	[Serializable]
	public class RasterCollectionEventArgs<T> : EventArgs
	{
		/// <summary>The object that has been added or removed. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <value>
		///       The object that has been added or removed.
		///       </value>
		/// <noremarks />
		/// <noexample />
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00003E44 File Offset: 0x00003244
		public T Item
		{
			get
			{
				return this._item;
			}
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x00003E1C File Offset: 0x0000321C
		internal void SetItem(T A_1)
		{
			this._item = A_1;
		}

		/// <summary>Initializes a new instance of the <see cref="T:Leadtools.RasterCollectionEventArgs`1" /> class with default parameters. <a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="dotnet.png" alt=".NET support" border="0" /></a><a href="ms-help://Leadtools.DotNet175/Leadtools.Topics/Leadtools.Topics~Leadtools.Topics.LEADTOOLSDocumentation.html"><img src="silverlight.png" alt="Silverlight support" border="0" /></a></summary>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000626 RID: 1574 RVA: 0x00003E30 File Offset: 0x00003230
		public RasterCollectionEventArgs()
		{
		}

		/// <summary>
		///       Initializes a new instance of the <see cref="T:Leadtools.RasterCollectionEventArgs`1" /> class with the specified parameters.
		///       </summary>
		/// <param name="item">The object that has been added or removed.</param>
		/// <noremarks />
		/// <noexample />
		// Token: 0x06000627 RID: 1575 RVA: 0x000135B8 File Offset: 0x000129B8
		public RasterCollectionEventArgs(T A_1)
		{
			this._item = A_1;
		}

		// Token: 0x040007CB RID: 1995
		private T _item;
	}
}
