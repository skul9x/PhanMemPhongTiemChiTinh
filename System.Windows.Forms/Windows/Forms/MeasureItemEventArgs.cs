using System;
using System.Drawing;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the MeasureItem event of the <see cref="T:System.Windows.Forms.ListBox" />, <see cref="T:System.Windows.Forms.ComboBox" />, <see cref="T:System.Windows.Forms.CheckedListBox" />, and <see cref="T:System.Windows.Forms.MenuItem" /> controls.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020002EF RID: 751
	public class MeasureItemEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.MeasureItemEventArgs" /> class providing a parameter for the item height.</summary>
		/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> object being written to. </param>
		/// <param name="index">The index of the item for which you need the height or width. </param>
		/// <param name="itemHeight">The height of the item to measure relative to the <paramref name="graphics" /> object. </param>
		// Token: 0x06002F93 RID: 12179 RVA: 0x000D6C2D File Offset: 0x000D4E2D
		public MeasureItemEventArgs(Graphics graphics, int index, int itemHeight)
		{
			this.graphics = graphics;
			this.index = index;
			this.itemHeight = itemHeight;
			this.itemWidth = 0;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.MeasureItemEventArgs" /> class.</summary>
		/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> object being written to. </param>
		/// <param name="index">The index of the item for which you need the height or width. </param>
		// Token: 0x06002F94 RID: 12180 RVA: 0x000D6C51 File Offset: 0x000D4E51
		public MeasureItemEventArgs(Graphics graphics, int index)
		{
			this.graphics = graphics;
			this.index = index;
			this.itemHeight = 0;
			this.itemWidth = 0;
		}

		/// <summary>Gets the <see cref="T:System.Drawing.Graphics" /> object to measure against.</summary>
		/// <returns>The <see cref="T:System.Drawing.Graphics" /> object to use to determine the scale of the item you are drawing.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B31 RID: 2865
		// (get) Token: 0x06002F95 RID: 12181 RVA: 0x000D6C75 File Offset: 0x000D4E75
		public Graphics Graphics
		{
			get
			{
				return this.graphics;
			}
		}

		/// <summary>Gets the index of the item for which the height and width is needed.</summary>
		/// <returns>The index of the item to be measured.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B32 RID: 2866
		// (get) Token: 0x06002F96 RID: 12182 RVA: 0x000D6C7D File Offset: 0x000D4E7D
		public int Index
		{
			get
			{
				return this.index;
			}
		}

		/// <summary>Gets or sets the height of the item specified by the <see cref="P:System.Windows.Forms.MeasureItemEventArgs.Index" />.</summary>
		/// <returns>The height of the item measured.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B33 RID: 2867
		// (get) Token: 0x06002F97 RID: 12183 RVA: 0x000D6C85 File Offset: 0x000D4E85
		// (set) Token: 0x06002F98 RID: 12184 RVA: 0x000D6C8D File Offset: 0x000D4E8D
		public int ItemHeight
		{
			get
			{
				return this.itemHeight;
			}
			set
			{
				this.itemHeight = value;
			}
		}

		/// <summary>Gets or sets the width of the item specified by the <see cref="P:System.Windows.Forms.MeasureItemEventArgs.Index" />.</summary>
		/// <returns>The width of the item measured.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B34 RID: 2868
		// (get) Token: 0x06002F99 RID: 12185 RVA: 0x000D6C96 File Offset: 0x000D4E96
		// (set) Token: 0x06002F9A RID: 12186 RVA: 0x000D6C9E File Offset: 0x000D4E9E
		public int ItemWidth
		{
			get
			{
				return this.itemWidth;
			}
			set
			{
				this.itemWidth = value;
			}
		}

		// Token: 0x0400139E RID: 5022
		private int itemHeight;

		// Token: 0x0400139F RID: 5023
		private int itemWidth;

		// Token: 0x040013A0 RID: 5024
		private int index;

		// Token: 0x040013A1 RID: 5025
		private readonly Graphics graphics;
	}
}
