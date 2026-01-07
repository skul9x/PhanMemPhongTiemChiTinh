using System;
using System.Drawing;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.ListView.SearchForVirtualItem" /> event. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200035F RID: 863
	public class SearchForVirtualItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.SearchForVirtualItemEventArgs" /> class. </summary>
		/// <param name="isTextSearch">A value indicating whether the search is a text search.</param>
		/// <param name="isPrefixSearch">A value indicating whether the search is a prefix search.</param>
		/// <param name="includeSubItemsInSearch">A value indicating whether to include subitems of list items in the search.</param>
		/// <param name="text">The text of the item to search for.</param>
		/// <param name="startingPoint">The <see cref="T:System.Drawing.Point" /> at which to start the search.</param>
		/// <param name="direction">One of the <see cref="T:System.Windows.Forms.SearchDirectionHint" /> values.</param>
		/// <param name="startIndex">The index of the <see cref="T:System.Windows.Forms.ListViewItem" /> at which to start the search.</param>
		// Token: 0x0600386E RID: 14446 RVA: 0x000FA78C File Offset: 0x000F898C
		public SearchForVirtualItemEventArgs(bool isTextSearch, bool isPrefixSearch, bool includeSubItemsInSearch, string text, Point startingPoint, SearchDirectionHint direction, int startIndex)
		{
			this.isTextSearch = isTextSearch;
			this.isPrefixSearch = isPrefixSearch;
			this.includeSubItemsInSearch = includeSubItemsInSearch;
			this.text = text;
			this.startingPoint = startingPoint;
			this.direction = direction;
			this.startIndex = startIndex;
		}

		/// <summary>Gets a value indicating whether the search is a text search.</summary>
		/// <returns>true if the search is a text search; false if the search is a location search.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D66 RID: 3430
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x000FA7DB File Offset: 0x000F89DB
		public bool IsTextSearch
		{
			get
			{
				return this.isTextSearch;
			}
		}

		/// <summary>Gets a value indicating whether the search should include subitems of list items.</summary>
		/// <returns>true if subitems should be included in the search; otherwise, false. </returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D67 RID: 3431
		// (get) Token: 0x06003870 RID: 14448 RVA: 0x000FA7E3 File Offset: 0x000F89E3
		public bool IncludeSubItemsInSearch
		{
			get
			{
				return this.includeSubItemsInSearch;
			}
		}

		/// <summary>Gets or sets the index of the <see cref="T:System.Windows.Forms.ListViewItem" /> found in the <see cref="T:System.Windows.Forms.ListView" /> .</summary>
		/// <returns>The index of the <see cref="T:System.Windows.Forms.ListViewItem" /> found in the <see cref="T:System.Windows.Forms.ListView" />.</returns>
		// Token: 0x17000D68 RID: 3432
		// (get) Token: 0x06003871 RID: 14449 RVA: 0x000FA7EB File Offset: 0x000F89EB
		// (set) Token: 0x06003872 RID: 14450 RVA: 0x000FA7F3 File Offset: 0x000F89F3
		public int Index
		{
			get
			{
				return this.index;
			}
			set
			{
				this.index = value;
			}
		}

		/// <summary>Gets a value indicating whether the search should return an item if its text starts with the search text.</summary>
		/// <returns>true if the search should match item text that starts with the search text; otherwise, false.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D69 RID: 3433
		// (get) Token: 0x06003873 RID: 14451 RVA: 0x000FA7FC File Offset: 0x000F89FC
		public bool IsPrefixSearch
		{
			get
			{
				return this.isPrefixSearch;
			}
		}

		/// <summary>Gets the text used to find an item in the <see cref="T:System.Windows.Forms.ListView" /> control.</summary>
		/// <returns>The text used to find an item in the <see cref="T:System.Windows.Forms.ListView" /> control.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D6A RID: 3434
		// (get) Token: 0x06003874 RID: 14452 RVA: 0x000FA804 File Offset: 0x000F8A04
		public string Text
		{
			get
			{
				return this.text;
			}
		}

		/// <summary>Gets the starting location of the search.</summary>
		/// <returns>The <see cref="T:System.Drawing.Point" /> that indicates the starting location of the search.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D6B RID: 3435
		// (get) Token: 0x06003875 RID: 14453 RVA: 0x000FA80C File Offset: 0x000F8A0C
		public Point StartingPoint
		{
			get
			{
				return this.startingPoint;
			}
		}

		/// <summary>Gets the direction from the current item that the search should take place.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.SearchDirectionHint" /> values.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D6C RID: 3436
		// (get) Token: 0x06003876 RID: 14454 RVA: 0x000FA814 File Offset: 0x000F8A14
		public SearchDirectionHint Direction
		{
			get
			{
				return this.direction;
			}
		}

		/// <summary>Gets the index of the <see cref="T:System.Windows.Forms.ListViewItem" /> where the search starts.</summary>
		/// <returns>The index of the <see cref="T:System.Windows.Forms.ListViewItem" /> indicating where the search starts</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000D6D RID: 3437
		// (get) Token: 0x06003877 RID: 14455 RVA: 0x000FA81C File Offset: 0x000F8A1C
		public int StartIndex
		{
			get
			{
				return this.startIndex;
			}
		}

		// Token: 0x040021B1 RID: 8625
		private bool isTextSearch;

		// Token: 0x040021B2 RID: 8626
		private bool isPrefixSearch;

		// Token: 0x040021B3 RID: 8627
		private bool includeSubItemsInSearch;

		// Token: 0x040021B4 RID: 8628
		private string text;

		// Token: 0x040021B5 RID: 8629
		private Point startingPoint;

		// Token: 0x040021B6 RID: 8630
		private SearchDirectionHint direction;

		// Token: 0x040021B7 RID: 8631
		private int startIndex;

		// Token: 0x040021B8 RID: 8632
		private int index = -1;
	}
}
