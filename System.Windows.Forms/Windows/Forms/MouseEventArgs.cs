using System;
using System.Drawing;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.Control.MouseUp" />, <see cref="E:System.Windows.Forms.Control.MouseDown" />, and <see cref="E:System.Windows.Forms.Control.MouseMove" /> events.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000301 RID: 769
	[ComVisible(true)]
	public class MouseEventArgs : EventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.MouseEventArgs" /> class.</summary>
		/// <param name="button">One of the <see cref="T:System.Windows.Forms.MouseButtons" /> values indicating which mouse button was pressed. </param>
		/// <param name="clicks">The number of times a mouse button was pressed. </param>
		/// <param name="x">The x-coordinate of a mouse click, in pixels. </param>
		/// <param name="y">The y-coordinate of a mouse click, in pixels. </param>
		/// <param name="delta">A signed count of the number of detents the wheel has rotated. </param>
		// Token: 0x06003125 RID: 12581 RVA: 0x000DD60C File Offset: 0x000DB80C
		public MouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta)
		{
			this.button = button;
			this.clicks = clicks;
			this.x = x;
			this.y = y;
			this.delta = delta;
		}

		/// <summary>Gets which mouse button was pressed.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.MouseButtons" /> values.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8A RID: 2954
		// (get) Token: 0x06003126 RID: 12582 RVA: 0x000DD639 File Offset: 0x000DB839
		public MouseButtons Button
		{
			get
			{
				return this.button;
			}
		}

		/// <summary>Gets the number of times the mouse button was pressed and released.</summary>
		/// <returns>An <see cref="T:System.Int32" /> containing the number of times the mouse button was pressed and released.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8B RID: 2955
		// (get) Token: 0x06003127 RID: 12583 RVA: 0x000DD641 File Offset: 0x000DB841
		public int Clicks
		{
			get
			{
				return this.clicks;
			}
		}

		/// <summary>Gets the x-coordinate of the mouse during the generating mouse event.</summary>
		/// <returns>The x-coordinate of the mouse, in pixels.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8C RID: 2956
		// (get) Token: 0x06003128 RID: 12584 RVA: 0x000DD649 File Offset: 0x000DB849
		public int X
		{
			get
			{
				return this.x;
			}
		}

		/// <summary>Gets the y-coordinate of the mouse during the generating mouse event.</summary>
		/// <returns>The y-coordinate of the mouse, in pixels.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8D RID: 2957
		// (get) Token: 0x06003129 RID: 12585 RVA: 0x000DD651 File Offset: 0x000DB851
		public int Y
		{
			get
			{
				return this.y;
			}
		}

		/// <summary>Gets a signed count of the number of detents the mouse wheel has rotated. A detent is one notch of the mouse wheel.</summary>
		/// <returns>A signed count of the number of detents the mouse wheel has rotated.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8E RID: 2958
		// (get) Token: 0x0600312A RID: 12586 RVA: 0x000DD659 File Offset: 0x000DB859
		public int Delta
		{
			get
			{
				return this.delta;
			}
		}

		/// <summary>Gets the location of the mouse during the generating mouse event.</summary>
		/// <returns>A <see cref="T:System.Drawing.Point" /> containing the x- and y- coordinate of the mouse, in pixels, relative to the top-left corner of the form.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000B8F RID: 2959
		// (get) Token: 0x0600312B RID: 12587 RVA: 0x000DD661 File Offset: 0x000DB861
		public Point Location
		{
			get
			{
				return new Point(this.x, this.y);
			}
		}

		// Token: 0x04001440 RID: 5184
		private readonly MouseButtons button;

		// Token: 0x04001441 RID: 5185
		private readonly int clicks;

		// Token: 0x04001442 RID: 5186
		private readonly int x;

		// Token: 0x04001443 RID: 5187
		private readonly int y;

		// Token: 0x04001444 RID: 5188
		private readonly int delta;
	}
}
