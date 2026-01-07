using System;
using System.Drawing;

namespace System.Windows.Forms
{
	/// <summary>Provides data for the <see cref="E:System.Windows.Forms.ToolStripRenderer.RenderGrip" /> event. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020003C6 RID: 966
	public class ToolStripGripRenderEventArgs : ToolStripRenderEventArgs
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.ToolStripGripRenderEventArgs" /> class.</summary>
		/// <param name="g">The <see cref="T:System.Drawing.Graphics" /> object used to paint the move handle.</param>
		/// <param name="toolStrip">The <see cref="T:System.Windows.Forms.ToolStrip" /> the move handle is to be drawn on.</param>
		// Token: 0x0600418A RID: 16778 RVA: 0x001188FB File Offset: 0x00116AFB
		public ToolStripGripRenderEventArgs(Graphics g, ToolStrip toolStrip) : base(g, toolStrip)
		{
		}

		/// <summary>Gets the rectangle representing the area in which to paint the move handle.</summary>
		/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the area in which to paint the move handle.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x00118905 File Offset: 0x00116B05
		public Rectangle GripBounds
		{
			get
			{
				return base.ToolStrip.GripRectangle;
			}
		}

		/// <summary>Gets the style that indicates whether the move handle is displayed vertically or horizontally.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ToolStripGripDisplayStyle" /> values.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x00118912 File Offset: 0x00116B12
		public ToolStripGripDisplayStyle GripDisplayStyle
		{
			get
			{
				return base.ToolStrip.GripDisplayStyle;
			}
		}

		/// <summary>Gets the style that indicates whether or not the move handle is visible.</summary>
		/// <returns>One of the <see cref="T:System.Windows.Forms.ToolStripGripDisplayStyle" /> values.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x0600418D RID: 16781 RVA: 0x0011891F File Offset: 0x00116B1F
		public ToolStripGripStyle GripStyle
		{
			get
			{
				return base.ToolStrip.GripStyle;
			}
		}
	}
}
