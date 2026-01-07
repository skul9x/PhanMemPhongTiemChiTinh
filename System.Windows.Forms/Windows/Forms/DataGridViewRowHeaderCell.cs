using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	/// <summary>Represents a row header of a <see cref="T:System.Windows.Forms.DataGridView" /> control.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200020E RID: 526
	public class DataGridViewRowHeaderCell : DataGridViewHeaderCell
	{
		// Token: 0x170007CA RID: 1994
		// (get) Token: 0x0600227D RID: 8829 RVA: 0x000A4F7D File Offset: 0x000A317D
		private static Bitmap LeftArrowBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.leftArrowBmp == null)
				{
					DataGridViewRowHeaderCell.leftArrowBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.left.ico");
				}
				return DataGridViewRowHeaderCell.leftArrowBmp;
			}
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x0600227E RID: 8830 RVA: 0x000A4F9A File Offset: 0x000A319A
		private static Bitmap LeftArrowStarBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.leftArrowStarBmp == null)
				{
					DataGridViewRowHeaderCell.leftArrowStarBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.leftstar.ico");
				}
				return DataGridViewRowHeaderCell.leftArrowStarBmp;
			}
		}

		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x0600227F RID: 8831 RVA: 0x000A4FB7 File Offset: 0x000A31B7
		private static Bitmap PencilLTRBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.pencilLTRBmp == null)
				{
					DataGridViewRowHeaderCell.pencilLTRBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.pencil_ltr.ico");
				}
				return DataGridViewRowHeaderCell.pencilLTRBmp;
			}
		}

		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x000A4FD4 File Offset: 0x000A31D4
		private static Bitmap PencilRTLBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.pencilRTLBmp == null)
				{
					DataGridViewRowHeaderCell.pencilRTLBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.pencil_rtl.ico");
				}
				return DataGridViewRowHeaderCell.pencilRTLBmp;
			}
		}

		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002281 RID: 8833 RVA: 0x000A4FF1 File Offset: 0x000A31F1
		private static Bitmap RightArrowBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.rightArrowBmp == null)
				{
					DataGridViewRowHeaderCell.rightArrowBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.right.ico");
				}
				return DataGridViewRowHeaderCell.rightArrowBmp;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x000A500E File Offset: 0x000A320E
		private static Bitmap RightArrowStarBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.rightArrowStarBmp == null)
				{
					DataGridViewRowHeaderCell.rightArrowStarBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.rightstar.ico");
				}
				return DataGridViewRowHeaderCell.rightArrowStarBmp;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06002283 RID: 8835 RVA: 0x000A502B File Offset: 0x000A322B
		private static Bitmap StarBitmap
		{
			get
			{
				if (DataGridViewRowHeaderCell.starBmp == null)
				{
					DataGridViewRowHeaderCell.starBmp = DataGridViewRowHeaderCell.GetBitmapFromIcon("DataGridViewRow.star.ico");
				}
				return DataGridViewRowHeaderCell.starBmp;
			}
		}

		/// <returns>An <see cref="T:System.Object" /> that represents the cloned <see cref="T:System.Windows.Forms.DataGridViewHeaderCell" />.</returns>
		/// <filterpriority>1</filterpriority>
		/// <PermissionSet>
		///   <IPermission class="System.Security.Permissions.EnvironmentPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.FileIOPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		///   <IPermission class="System.Security.Permissions.SecurityPermission, mscorlib, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Flags="UnmanagedCode, ControlEvidence" />
		///   <IPermission class="System.Diagnostics.PerformanceCounterPermission, System, Version=2.0.3600.0, Culture=neutral, PublicKeyToken=b77a5c561934e089" version="1" Unrestricted="true" />
		/// </PermissionSet>
		// Token: 0x06002284 RID: 8836 RVA: 0x000A5048 File Offset: 0x000A3248
		public override object Clone()
		{
			Type type = base.GetType();
			DataGridViewRowHeaderCell dataGridViewRowHeaderCell;
			if (type == DataGridViewRowHeaderCell.cellType)
			{
				dataGridViewRowHeaderCell = new DataGridViewRowHeaderCell();
			}
			else
			{
				dataGridViewRowHeaderCell = (DataGridViewRowHeaderCell)Activator.CreateInstance(type);
			}
			base.CloneInternal(dataGridViewRowHeaderCell);
			dataGridViewRowHeaderCell.Value = base.Value;
			return dataGridViewRowHeaderCell;
		}

		/// <summary>Creates a new accessible object for the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" />. </summary>
		/// <returns>A new <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" /> for the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" />. </returns>
		// Token: 0x06002285 RID: 8837 RVA: 0x000A5091 File Offset: 0x000A3291
		protected override AccessibleObject CreateAccessibilityInstance()
		{
			return new DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject(this);
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x000A5099 File Offset: 0x000A3299
		private static Bitmap GetArrowBitmap(bool rightToLeft)
		{
			if (!rightToLeft)
			{
				return DataGridViewRowHeaderCell.RightArrowBitmap;
			}
			return DataGridViewRowHeaderCell.LeftArrowBitmap;
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x000A50A9 File Offset: 0x000A32A9
		private static Bitmap GetArrowStarBitmap(bool rightToLeft)
		{
			if (!rightToLeft)
			{
				return DataGridViewRowHeaderCell.RightArrowStarBitmap;
			}
			return DataGridViewRowHeaderCell.LeftArrowStarBitmap;
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000A50BC File Offset: 0x000A32BC
		private static Bitmap GetBitmapFromIcon(string iconName)
		{
			Size size = new Size((int)DataGridViewCell.iconsWidth, (int)DataGridViewCell.iconsHeight);
			Icon icon = new Icon(BitmapSelector.GetResourceStream(typeof(DataGridViewRowHeaderCell), iconName), size);
			Bitmap bitmap = icon.ToBitmap();
			icon.Dispose();
			if (DpiHelper.IsScalingRequired && (bitmap.Size.Width != (int)DataGridViewCell.iconsWidth || bitmap.Size.Height != (int)DataGridViewCell.iconsHeight))
			{
				Bitmap bitmap2 = DpiHelper.CreateResizedBitmap(bitmap, size);
				if (bitmap2 != null)
				{
					bitmap.Dispose();
					bitmap = bitmap2;
				}
			}
			return bitmap;
		}

		/// <summary>Retrieves the formatted value of the cell to copy to the <see cref="T:System.Windows.Forms.Clipboard" />.</summary>
		/// <returns>A <see cref="T:System.Object" /> that represents the value of the cell to copy to the <see cref="T:System.Windows.Forms.Clipboard" />.</returns>
		/// <param name="rowIndex">The zero-based index of the row containing the cell.</param>
		/// <param name="firstCell">true to indicate that the cell is in the first column of the region defined by the selected cells; otherwise, false.</param>
		/// <param name="lastCell">true to indicate that the cell is the last column of the region defined by the selected cells; otherwise, false.</param>
		/// <param name="inFirstRow">true to indicate that the cell is in the first row of the region defined by the selected cells; otherwise, false.</param>
		/// <param name="inLastRow">true to indicate that the cell is in the last row of the region defined by the selected cells; otherwise, false.</param>
		/// <param name="format">The current format string of the cell.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="rowIndex" /> is less than zero or greater than or equal to the number of rows in the control.</exception>
		// Token: 0x06002289 RID: 8841 RVA: 0x000A5148 File Offset: 0x000A3348
		protected override object GetClipboardContent(int rowIndex, bool firstCell, bool lastCell, bool inFirstRow, bool inLastRow, string format)
		{
			if (base.DataGridView == null)
			{
				return null;
			}
			if (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count)
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			object value = this.GetValue(rowIndex);
			StringBuilder stringBuilder = new StringBuilder(64);
			if (string.Equals(format, DataFormats.Html, StringComparison.OrdinalIgnoreCase))
			{
				if (inFirstRow)
				{
					stringBuilder.Append("<TABLE>");
				}
				stringBuilder.Append("<TR>");
				stringBuilder.Append("<TD ALIGN=\"center\">");
				if (value != null)
				{
					stringBuilder.Append("<B>");
					DataGridViewCell.FormatPlainTextAsHtml(value.ToString(), new StringWriter(stringBuilder, CultureInfo.CurrentCulture));
					stringBuilder.Append("</B>");
				}
				else
				{
					stringBuilder.Append("&nbsp;");
				}
				stringBuilder.Append("</TD>");
				if (lastCell)
				{
					stringBuilder.Append("</TR>");
					if (inLastRow)
					{
						stringBuilder.Append("</TABLE>");
					}
				}
				return stringBuilder.ToString();
			}
			bool flag = string.Equals(format, DataFormats.CommaSeparatedValue, StringComparison.OrdinalIgnoreCase);
			if (flag || string.Equals(format, DataFormats.Text, StringComparison.OrdinalIgnoreCase) || string.Equals(format, DataFormats.UnicodeText, StringComparison.OrdinalIgnoreCase))
			{
				if (value != null)
				{
					bool flag2 = false;
					int length = stringBuilder.Length;
					DataGridViewCell.FormatPlainText(value.ToString(), flag, new StringWriter(stringBuilder, CultureInfo.CurrentCulture), ref flag2);
					if (flag2)
					{
						stringBuilder.Insert(length, '"');
					}
				}
				if (lastCell)
				{
					if (!inLastRow)
					{
						stringBuilder.Append('\r');
						stringBuilder.Append('\n');
					}
				}
				else
				{
					stringBuilder.Append(flag ? ',' : '\t');
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		/// <returns>The <see cref="T:System.Drawing.Rectangle" /> that bounds the cell's contents.</returns>
		/// <param name="graphics">The graphics context for the cell.</param>
		/// <param name="cellStyle">The <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> to be applied to the cell.</param>
		/// <param name="rowIndex">The index of the cell's parent row.</param>
		// Token: 0x0600228A RID: 8842 RVA: 0x000A52D4 File Offset: 0x000A34D4
		protected override Rectangle GetContentBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (base.DataGridView == null || base.OwningRow == null)
			{
				return Rectangle.Empty;
			}
			object value = this.GetValue(rowIndex);
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates dataGridViewElementState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out dataGridViewElementState, out rectangle);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, dataGridViewElementState, value, null, cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, true, false, false);
		}

		/// <returns>The <see cref="T:System.Drawing.Rectangle" /> that bounds the cell's error icon, if one is displayed; otherwise, <see cref="F:System.Drawing.Rectangle.Empty" />.</returns>
		/// <param name="graphics">The graphics context for the cell.</param>
		/// <param name="cellStyle">The <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> to be applied to the cell.</param>
		/// <param name="rowIndex">The index of the cell's parent row.</param>
		// Token: 0x0600228B RID: 8843 RVA: 0x000A5334 File Offset: 0x000A3534
		protected override Rectangle GetErrorIconBounds(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			if (base.DataGridView == null || rowIndex < 0 || !base.DataGridView.ShowRowErrors || string.IsNullOrEmpty(this.GetErrorText(rowIndex)))
			{
				return Rectangle.Empty;
			}
			DataGridViewAdvancedBorderStyle advancedBorderStyle;
			DataGridViewElementStates dataGridViewElementState;
			Rectangle rectangle;
			base.ComputeBorderStyleCellStateAndCellBounds(rowIndex, out advancedBorderStyle, out dataGridViewElementState, out rectangle);
			object value = this.GetValue(rowIndex);
			object formattedValue = this.GetFormattedValue(value, rowIndex, ref cellStyle, null, null, DataGridViewDataErrorContexts.Formatting);
			return this.PaintPrivate(graphics, rectangle, rectangle, rowIndex, dataGridViewElementState, formattedValue, this.GetErrorText(rowIndex), cellStyle, advancedBorderStyle, DataGridViewPaintParts.ContentForeground, false, true, false);
		}

		/// <returns>A string that describes the error for the current <see cref="T:System.Windows.Forms.DataGridViewCell" />.</returns>
		/// <param name="rowIndex">The row index of the cell.</param>
		// Token: 0x0600228C RID: 8844 RVA: 0x000A53BE File Offset: 0x000A35BE
		protected internal override string GetErrorText(int rowIndex)
		{
			if (base.OwningRow == null)
			{
				return base.GetErrorText(rowIndex);
			}
			return base.OwningRow.GetErrorText(rowIndex);
		}

		/// <summary>Retrieves the inherited shortcut menu for the specified row.</summary>
		/// <returns>The <see cref="T:System.Windows.Forms.ContextMenuStrip" /> of the row if one exists; otherwise, the <see cref="T:System.Windows.Forms.ContextMenuStrip" /> inherited from <see cref="T:System.Windows.Forms.DataGridView" />.</returns>
		/// <param name="rowIndex">The index of the row to get the <see cref="T:System.Windows.Forms.ContextMenuStrip" /> of. The index must be -1 to indicate the row of column headers.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <see cref="P:System.Windows.Forms.DataGridViewElement.DataGridView" /> property of the cell is not null and the specified <paramref name="rowIndex" /> is less than 0 or greater than the number of rows in the control minus 1.</exception>
		// Token: 0x0600228D RID: 8845 RVA: 0x000A53DC File Offset: 0x000A35DC
		public override ContextMenuStrip GetInheritedContextMenuStrip(int rowIndex)
		{
			if (base.DataGridView != null && (rowIndex < 0 || rowIndex >= base.DataGridView.Rows.Count))
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			ContextMenuStrip contextMenuStrip = base.GetContextMenuStrip(rowIndex);
			if (contextMenuStrip != null)
			{
				return contextMenuStrip;
			}
			if (base.DataGridView != null)
			{
				return base.DataGridView.ContextMenuStrip;
			}
			return null;
		}

		/// <returns>A <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> that includes the style settings of the cell inherited from the cell's parent row, column, and <see cref="T:System.Windows.Forms.DataGridView" />.</returns>
		/// <param name="inheritedCellStyle">A <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> to be populated with the inherited cell style. </param>
		/// <param name="rowIndex">The index of the cell's parent row. </param>
		/// <param name="includeColors">true to include inherited colors in the returned cell style; otherwise, false. </param>
		// Token: 0x0600228E RID: 8846 RVA: 0x000A5438 File Offset: 0x000A3638
		public override DataGridViewCellStyle GetInheritedStyle(DataGridViewCellStyle inheritedCellStyle, int rowIndex, bool includeColors)
		{
			DataGridViewCellStyle dataGridViewCellStyle = (inheritedCellStyle == null) ? new DataGridViewCellStyle() : inheritedCellStyle;
			DataGridViewCellStyle dataGridViewCellStyle2 = null;
			if (base.HasStyle)
			{
				dataGridViewCellStyle2 = base.Style;
			}
			DataGridViewCellStyle rowHeadersDefaultCellStyle = base.DataGridView.RowHeadersDefaultCellStyle;
			DataGridViewCellStyle defaultCellStyle = base.DataGridView.DefaultCellStyle;
			if (includeColors)
			{
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.BackColor.IsEmpty)
				{
					dataGridViewCellStyle.BackColor = dataGridViewCellStyle2.BackColor;
				}
				else if (!rowHeadersDefaultCellStyle.BackColor.IsEmpty)
				{
					dataGridViewCellStyle.BackColor = rowHeadersDefaultCellStyle.BackColor;
				}
				else
				{
					dataGridViewCellStyle.BackColor = defaultCellStyle.BackColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.ForeColor.IsEmpty)
				{
					dataGridViewCellStyle.ForeColor = dataGridViewCellStyle2.ForeColor;
				}
				else if (!rowHeadersDefaultCellStyle.ForeColor.IsEmpty)
				{
					dataGridViewCellStyle.ForeColor = rowHeadersDefaultCellStyle.ForeColor;
				}
				else
				{
					dataGridViewCellStyle.ForeColor = defaultCellStyle.ForeColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.SelectionBackColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionBackColor = dataGridViewCellStyle2.SelectionBackColor;
				}
				else if (!rowHeadersDefaultCellStyle.SelectionBackColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionBackColor = rowHeadersDefaultCellStyle.SelectionBackColor;
				}
				else
				{
					dataGridViewCellStyle.SelectionBackColor = defaultCellStyle.SelectionBackColor;
				}
				if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.SelectionForeColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionForeColor = dataGridViewCellStyle2.SelectionForeColor;
				}
				else if (!rowHeadersDefaultCellStyle.SelectionForeColor.IsEmpty)
				{
					dataGridViewCellStyle.SelectionForeColor = rowHeadersDefaultCellStyle.SelectionForeColor;
				}
				else
				{
					dataGridViewCellStyle.SelectionForeColor = defaultCellStyle.SelectionForeColor;
				}
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Font != null)
			{
				dataGridViewCellStyle.Font = dataGridViewCellStyle2.Font;
			}
			else if (rowHeadersDefaultCellStyle.Font != null)
			{
				dataGridViewCellStyle.Font = rowHeadersDefaultCellStyle.Font;
			}
			else
			{
				dataGridViewCellStyle.Font = defaultCellStyle.Font;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsNullValueDefault)
			{
				dataGridViewCellStyle.NullValue = dataGridViewCellStyle2.NullValue;
			}
			else if (!rowHeadersDefaultCellStyle.IsNullValueDefault)
			{
				dataGridViewCellStyle.NullValue = rowHeadersDefaultCellStyle.NullValue;
			}
			else
			{
				dataGridViewCellStyle.NullValue = defaultCellStyle.NullValue;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsDataSourceNullValueDefault)
			{
				dataGridViewCellStyle.DataSourceNullValue = dataGridViewCellStyle2.DataSourceNullValue;
			}
			else if (!rowHeadersDefaultCellStyle.IsDataSourceNullValueDefault)
			{
				dataGridViewCellStyle.DataSourceNullValue = rowHeadersDefaultCellStyle.DataSourceNullValue;
			}
			else
			{
				dataGridViewCellStyle.DataSourceNullValue = defaultCellStyle.DataSourceNullValue;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Format.Length != 0)
			{
				dataGridViewCellStyle.Format = dataGridViewCellStyle2.Format;
			}
			else if (rowHeadersDefaultCellStyle.Format.Length != 0)
			{
				dataGridViewCellStyle.Format = rowHeadersDefaultCellStyle.Format;
			}
			else
			{
				dataGridViewCellStyle.Format = defaultCellStyle.Format;
			}
			if (dataGridViewCellStyle2 != null && !dataGridViewCellStyle2.IsFormatProviderDefault)
			{
				dataGridViewCellStyle.FormatProvider = dataGridViewCellStyle2.FormatProvider;
			}
			else if (!rowHeadersDefaultCellStyle.IsFormatProviderDefault)
			{
				dataGridViewCellStyle.FormatProvider = rowHeadersDefaultCellStyle.FormatProvider;
			}
			else
			{
				dataGridViewCellStyle.FormatProvider = defaultCellStyle.FormatProvider;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Alignment != DataGridViewContentAlignment.NotSet)
			{
				dataGridViewCellStyle.AlignmentInternal = dataGridViewCellStyle2.Alignment;
			}
			else if (rowHeadersDefaultCellStyle.Alignment != DataGridViewContentAlignment.NotSet)
			{
				dataGridViewCellStyle.AlignmentInternal = rowHeadersDefaultCellStyle.Alignment;
			}
			else
			{
				dataGridViewCellStyle.AlignmentInternal = defaultCellStyle.Alignment;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.WrapMode != DataGridViewTriState.NotSet)
			{
				dataGridViewCellStyle.WrapModeInternal = dataGridViewCellStyle2.WrapMode;
			}
			else if (rowHeadersDefaultCellStyle.WrapMode != DataGridViewTriState.NotSet)
			{
				dataGridViewCellStyle.WrapModeInternal = rowHeadersDefaultCellStyle.WrapMode;
			}
			else
			{
				dataGridViewCellStyle.WrapModeInternal = defaultCellStyle.WrapMode;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Tag != null)
			{
				dataGridViewCellStyle.Tag = dataGridViewCellStyle2.Tag;
			}
			else if (rowHeadersDefaultCellStyle.Tag != null)
			{
				dataGridViewCellStyle.Tag = rowHeadersDefaultCellStyle.Tag;
			}
			else
			{
				dataGridViewCellStyle.Tag = defaultCellStyle.Tag;
			}
			if (dataGridViewCellStyle2 != null && dataGridViewCellStyle2.Padding != Padding.Empty)
			{
				dataGridViewCellStyle.PaddingInternal = dataGridViewCellStyle2.Padding;
			}
			else if (rowHeadersDefaultCellStyle.Padding != Padding.Empty)
			{
				dataGridViewCellStyle.PaddingInternal = rowHeadersDefaultCellStyle.Padding;
			}
			else
			{
				dataGridViewCellStyle.PaddingInternal = defaultCellStyle.Padding;
			}
			return dataGridViewCellStyle;
		}

		// Token: 0x0600228F RID: 8847 RVA: 0x000A57E6 File Offset: 0x000A39E6
		private static Bitmap GetPencilBitmap(bool rightToLeft)
		{
			if (!rightToLeft)
			{
				return DataGridViewRowHeaderCell.PencilLTRBitmap;
			}
			return DataGridViewRowHeaderCell.PencilRTLBitmap;
		}

		/// <returns>A <see cref="T:System.Drawing.Size" /> that represents the preferred size, in pixels, of the cell.</returns>
		/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> used to draw the cell.</param>
		/// <param name="cellStyle">A <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> that represents the style of the cell.</param>
		/// <param name="rowIndex">The zero-based row index of the cell.</param>
		/// <param name="constraintSize">The cell's maximum allowable size.</param>
		// Token: 0x06002290 RID: 8848 RVA: 0x000A57F8 File Offset: 0x000A39F8
		protected override Size GetPreferredSize(Graphics graphics, DataGridViewCellStyle cellStyle, int rowIndex, Size constraintSize)
		{
			if (base.DataGridView == null)
			{
				return new Size(-1, -1);
			}
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			DataGridViewAdvancedBorderStyle dataGridViewAdvancedBorderStylePlaceholder = new DataGridViewAdvancedBorderStyle();
			DataGridViewAdvancedBorderStyle advancedBorderStyle = base.OwningRow.AdjustRowHeaderBorderStyle(base.DataGridView.AdvancedRowHeadersBorderStyle, dataGridViewAdvancedBorderStylePlaceholder, false, false, false, false);
			Rectangle rectangle = this.BorderWidths(advancedBorderStyle);
			int num = rectangle.Left + rectangle.Width + cellStyle.Padding.Horizontal;
			int num2 = rectangle.Top + rectangle.Height + cellStyle.Padding.Vertical;
			TextFormatFlags flags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				Rectangle themeMargins = DataGridViewHeaderCell.GetThemeMargins(graphics);
				num += themeMargins.Y;
				num += themeMargins.Height;
				num2 += themeMargins.X;
				num2 += themeMargins.Width;
			}
			object obj = this.GetValue(rowIndex);
			if (!(obj is string))
			{
				obj = null;
			}
			return DataGridViewUtilities.GetPreferredRowHeaderSize(graphics, (string)obj, cellStyle, num, num2, base.DataGridView.ShowRowErrors, true, constraintSize, flags);
		}

		/// <summary>Gets the value of the cell. </summary>
		/// <returns>The value contained in the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" />.</returns>
		/// <param name="rowIndex">The index of the cell's parent row.</param>
		/// <exception cref="T:System.ArgumentOutOfRangeException">The value of the <see cref="P:System.Windows.Forms.DataGridViewElement.DataGridView" /> property of the cell is not null and <paramref name="rowIndex" /> is less than -1 or greater than or equal to the number of rows in the parent <see cref="T:System.Windows.Forms.DataGridView" />.</exception>
		// Token: 0x06002291 RID: 8849 RVA: 0x000A5923 File Offset: 0x000A3B23
		protected override object GetValue(int rowIndex)
		{
			if (base.DataGridView != null && (rowIndex < -1 || rowIndex >= base.DataGridView.Rows.Count))
			{
				throw new ArgumentOutOfRangeException("rowIndex");
			}
			return base.Properties.GetObject(DataGridViewCell.PropCellValue);
		}

		/// <summary>Paints the current <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" />.</summary>
		/// <param name="graphics">The <see cref="T:System.Drawing.Graphics" /> used to paint the <see cref="T:System.Windows.Forms.DataGridViewCell" />.</param>
		/// <param name="clipBounds">A <see cref="T:System.Drawing.Rectangle" /> that represents the area of the <see cref="T:System.Windows.Forms.DataGridView" /> that needs to be repainted.</param>
		/// <param name="cellBounds">A <see cref="T:System.Drawing.Rectangle" /> that contains the bounds of the <see cref="T:System.Windows.Forms.DataGridViewCell" /> that is being painted.</param>
		/// <param name="rowIndex">The row index of the cell that is being painted.</param>
		/// <param name="cellState">A bitwise combination of <see cref="T:System.Windows.Forms.DataGridViewElementStates" /> values that specifies the state of the cell.</param>
		/// <param name="value">The data of the <see cref="T:System.Windows.Forms.DataGridViewCell" /> that is being painted.</param>
		/// <param name="formattedValue">The formatted data of the <see cref="T:System.Windows.Forms.DataGridViewCell" /> that is being painted.</param>
		/// <param name="errorText">An error message that is associated with the cell.</param>
		/// <param name="cellStyle">A <see cref="T:System.Windows.Forms.DataGridViewCellStyle" /> that contains formatting and style information about the cell.</param>
		/// <param name="advancedBorderStyle">A <see cref="T:System.Windows.Forms.DataGridViewAdvancedBorderStyle" /> that contains border styles for the cell that is being painted.</param>
		/// <param name="paintParts">A bitwise combination of the <see cref="T:System.Windows.Forms.DataGridViewPaintParts" /> values that specifies which parts of the cell need to be painted.</param>
		// Token: 0x06002292 RID: 8850 RVA: 0x000A5960 File Offset: 0x000A3B60
		protected override void Paint(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates cellState, object value, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts)
		{
			if (cellStyle == null)
			{
				throw new ArgumentNullException("cellStyle");
			}
			this.PaintPrivate(graphics, clipBounds, cellBounds, rowIndex, cellState, formattedValue, errorText, cellStyle, advancedBorderStyle, paintParts, false, false, true);
		}

		// Token: 0x06002293 RID: 8851 RVA: 0x000A5998 File Offset: 0x000A3B98
		private Rectangle PaintPrivate(Graphics graphics, Rectangle clipBounds, Rectangle cellBounds, int rowIndex, DataGridViewElementStates dataGridViewElementState, object formattedValue, string errorText, DataGridViewCellStyle cellStyle, DataGridViewAdvancedBorderStyle advancedBorderStyle, DataGridViewPaintParts paintParts, bool computeContentBounds, bool computeErrorIconBounds, bool paint)
		{
			Rectangle result = Rectangle.Empty;
			if (paint && DataGridViewCell.PaintBorder(paintParts))
			{
				this.PaintBorder(graphics, clipBounds, cellBounds, cellStyle, advancedBorderStyle);
			}
			Rectangle rectangle = cellBounds;
			Rectangle rectangle2 = this.BorderWidths(advancedBorderStyle);
			rectangle.Offset(rectangle2.X, rectangle2.Y);
			rectangle.Width -= rectangle2.Right;
			rectangle.Height -= rectangle2.Bottom;
			Rectangle destRect = rectangle;
			bool flag = (dataGridViewElementState & DataGridViewElementStates.Selected) > DataGridViewElementStates.None;
			if (base.DataGridView.ApplyVisualStylesToHeaderCells)
			{
				if (cellStyle.Padding != Padding.Empty)
				{
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
					}
					else
					{
						rectangle.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
					}
					rectangle.Width -= cellStyle.Padding.Horizontal;
					rectangle.Height -= cellStyle.Padding.Vertical;
				}
				if (destRect.Width > 0 && destRect.Height > 0)
				{
					if (paint && DataGridViewCell.PaintBackground(paintParts))
					{
						int headerState = 1;
						if (base.DataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || base.DataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect)
						{
							if (base.ButtonState != ButtonState.Normal)
							{
								headerState = 3;
							}
							else if (base.DataGridView.MouseEnteredCellAddress.Y == rowIndex && base.DataGridView.MouseEnteredCellAddress.X == -1)
							{
								headerState = 2;
							}
							else if (flag)
							{
								headerState = 3;
							}
						}
						using (Bitmap bitmap = new Bitmap(destRect.Height, destRect.Width))
						{
							using (Graphics graphics2 = Graphics.FromImage(bitmap))
							{
								DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.DrawHeader(graphics2, new Rectangle(0, 0, destRect.Height, destRect.Width), headerState);
								bitmap.RotateFlip(base.DataGridView.RightToLeftInternal ? RotateFlipType.Rotate90FlipNone : RotateFlipType.Rotate90FlipX);
								graphics.DrawImage(bitmap, destRect, new Rectangle(0, 0, destRect.Width, destRect.Height), GraphicsUnit.Pixel);
							}
						}
					}
					Rectangle themeMargins = DataGridViewHeaderCell.GetThemeMargins(graphics);
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle.X += themeMargins.Height;
					}
					else
					{
						rectangle.X += themeMargins.Y;
					}
					rectangle.Width -= themeMargins.Y + themeMargins.Height;
					rectangle.Height -= themeMargins.X + themeMargins.Width;
					rectangle.Y += themeMargins.X;
				}
			}
			else
			{
				if (rectangle.Width > 0 && rectangle.Height > 0)
				{
					SolidBrush cachedBrush = base.DataGridView.GetCachedBrush((DataGridViewCell.PaintSelectionBackground(paintParts) && flag) ? cellStyle.SelectionBackColor : cellStyle.BackColor);
					if (paint && DataGridViewCell.PaintBackground(paintParts) && cachedBrush.Color.A == 255)
					{
						graphics.FillRectangle(cachedBrush, rectangle);
					}
				}
				if (cellStyle.Padding != Padding.Empty)
				{
					if (base.DataGridView.RightToLeftInternal)
					{
						rectangle.Offset(cellStyle.Padding.Right, cellStyle.Padding.Top);
					}
					else
					{
						rectangle.Offset(cellStyle.Padding.Left, cellStyle.Padding.Top);
					}
					rectangle.Width -= cellStyle.Padding.Horizontal;
					rectangle.Height -= cellStyle.Padding.Vertical;
				}
			}
			Bitmap bitmap2 = null;
			if (rectangle.Width > 0 && rectangle.Height > 0)
			{
				Rectangle cellValueBounds = rectangle;
				string text = formattedValue as string;
				if (!string.IsNullOrEmpty(text))
				{
					if (rectangle.Width >= (int)(DataGridViewCell.iconsWidth + 6) && rectangle.Height >= (int)(DataGridViewCell.iconsHeight + 4))
					{
						if (paint && DataGridViewCell.PaintContentBackground(paintParts))
						{
							if (base.DataGridView.CurrentCellAddress.Y == rowIndex)
							{
								if (base.DataGridView.VirtualMode)
								{
									if (base.DataGridView.IsCurrentRowDirty && base.DataGridView.ShowEditingIcon)
									{
										bitmap2 = DataGridViewRowHeaderCell.GetPencilBitmap(base.DataGridView.RightToLeftInternal);
									}
									else if (base.DataGridView.NewRowIndex == rowIndex)
									{
										bitmap2 = DataGridViewRowHeaderCell.GetArrowStarBitmap(base.DataGridView.RightToLeftInternal);
									}
									else
									{
										bitmap2 = DataGridViewRowHeaderCell.GetArrowBitmap(base.DataGridView.RightToLeftInternal);
									}
								}
								else if (base.DataGridView.IsCurrentCellDirty && base.DataGridView.ShowEditingIcon)
								{
									bitmap2 = DataGridViewRowHeaderCell.GetPencilBitmap(base.DataGridView.RightToLeftInternal);
								}
								else if (base.DataGridView.NewRowIndex == rowIndex)
								{
									bitmap2 = DataGridViewRowHeaderCell.GetArrowStarBitmap(base.DataGridView.RightToLeftInternal);
								}
								else
								{
									bitmap2 = DataGridViewRowHeaderCell.GetArrowBitmap(base.DataGridView.RightToLeftInternal);
								}
							}
							else if (base.DataGridView.NewRowIndex == rowIndex)
							{
								bitmap2 = DataGridViewRowHeaderCell.StarBitmap;
							}
							if (bitmap2 != null)
							{
								Color foreColor;
								if (base.DataGridView.ApplyVisualStylesToHeaderCells)
								{
									foreColor = DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.VisualStyleRenderer.GetColor(ColorProperty.TextColor);
								}
								else
								{
									foreColor = (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor);
								}
								Bitmap obj = bitmap2;
								lock (obj)
								{
									this.PaintIcon(graphics, bitmap2, rectangle, foreColor);
								}
							}
						}
						if (!base.DataGridView.RightToLeftInternal)
						{
							rectangle.X += (int)(DataGridViewCell.iconsWidth + 6);
						}
						rectangle.Width -= (int)(DataGridViewCell.iconsWidth + 6);
					}
					rectangle.Offset(4, 1);
					rectangle.Width -= 9;
					rectangle.Height -= 2;
					if (rectangle.Width > 0 && rectangle.Height > 0)
					{
						TextFormatFlags textFormatFlags = DataGridViewUtilities.ComputeTextFormatFlagsForCellStyleAlignment(base.DataGridView.RightToLeftInternal, cellStyle.Alignment, cellStyle.WrapMode);
						if (base.DataGridView.ShowRowErrors && rectangle.Width > (int)(DataGridViewCell.iconsWidth + 6))
						{
							Size maxBounds = new Size(rectangle.Width - (int)DataGridViewCell.iconsWidth - 6, rectangle.Height);
							if (DataGridViewCell.TextFitsInBounds(graphics, text, cellStyle.Font, maxBounds, textFormatFlags))
							{
								if (base.DataGridView.RightToLeftInternal)
								{
									rectangle.X += (int)(DataGridViewCell.iconsWidth + 6);
								}
								rectangle.Width -= (int)(DataGridViewCell.iconsWidth + 6);
							}
						}
						if (DataGridViewCell.PaintContentForeground(paintParts))
						{
							if (paint)
							{
								Color foreColor2;
								if (base.DataGridView.ApplyVisualStylesToHeaderCells)
								{
									foreColor2 = DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.VisualStyleRenderer.GetColor(ColorProperty.TextColor);
								}
								else
								{
									foreColor2 = (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor);
								}
								if ((textFormatFlags & TextFormatFlags.SingleLine) != TextFormatFlags.Default)
								{
									textFormatFlags |= TextFormatFlags.EndEllipsis;
								}
								TextRenderer.DrawText(graphics, text, cellStyle.Font, rectangle, foreColor2, textFormatFlags);
							}
							else if (computeContentBounds)
							{
								result = DataGridViewUtilities.GetTextBounds(rectangle, text, textFormatFlags, cellStyle);
							}
						}
					}
					if (cellValueBounds.Width >= (int)(9 + 2 * DataGridViewCell.iconsWidth))
					{
						if (paint && base.DataGridView.ShowRowErrors && DataGridViewCell.PaintErrorIcon(paintParts))
						{
							this.PaintErrorIcon(graphics, clipBounds, cellValueBounds, errorText);
						}
						else if (computeErrorIconBounds && !string.IsNullOrEmpty(errorText))
						{
							result = base.ComputeErrorIconBounds(cellValueBounds);
						}
					}
				}
				else
				{
					if (rectangle.Width >= (int)(DataGridViewCell.iconsWidth + 6) && rectangle.Height >= (int)(DataGridViewCell.iconsHeight + 4) && paint && DataGridViewCell.PaintContentBackground(paintParts))
					{
						if (base.DataGridView.CurrentCellAddress.Y == rowIndex)
						{
							if (base.DataGridView.VirtualMode)
							{
								if (base.DataGridView.IsCurrentRowDirty && base.DataGridView.ShowEditingIcon)
								{
									bitmap2 = DataGridViewRowHeaderCell.GetPencilBitmap(base.DataGridView.RightToLeftInternal);
								}
								else if (base.DataGridView.NewRowIndex == rowIndex)
								{
									bitmap2 = DataGridViewRowHeaderCell.GetArrowStarBitmap(base.DataGridView.RightToLeftInternal);
								}
								else
								{
									bitmap2 = DataGridViewRowHeaderCell.GetArrowBitmap(base.DataGridView.RightToLeftInternal);
								}
							}
							else if (base.DataGridView.IsCurrentCellDirty && base.DataGridView.ShowEditingIcon)
							{
								bitmap2 = DataGridViewRowHeaderCell.GetPencilBitmap(base.DataGridView.RightToLeftInternal);
							}
							else if (base.DataGridView.NewRowIndex == rowIndex)
							{
								bitmap2 = DataGridViewRowHeaderCell.GetArrowStarBitmap(base.DataGridView.RightToLeftInternal);
							}
							else
							{
								bitmap2 = DataGridViewRowHeaderCell.GetArrowBitmap(base.DataGridView.RightToLeftInternal);
							}
						}
						else if (base.DataGridView.NewRowIndex == rowIndex)
						{
							bitmap2 = DataGridViewRowHeaderCell.StarBitmap;
						}
						if (bitmap2 != null)
						{
							Bitmap obj2 = bitmap2;
							lock (obj2)
							{
								Color foreColor3;
								if (base.DataGridView.ApplyVisualStylesToHeaderCells)
								{
									foreColor3 = DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.VisualStyleRenderer.GetColor(ColorProperty.TextColor);
								}
								else
								{
									foreColor3 = (flag ? cellStyle.SelectionForeColor : cellStyle.ForeColor);
								}
								this.PaintIcon(graphics, bitmap2, rectangle, foreColor3);
							}
						}
					}
					if (cellValueBounds.Width >= (int)(9 + 2 * DataGridViewCell.iconsWidth))
					{
						if (paint && base.DataGridView.ShowRowErrors && DataGridViewCell.PaintErrorIcon(paintParts))
						{
							base.PaintErrorIcon(graphics, cellStyle, rowIndex, cellBounds, cellValueBounds, errorText);
						}
						else if (computeErrorIconBounds && !string.IsNullOrEmpty(errorText))
						{
							result = base.ComputeErrorIconBounds(cellValueBounds);
						}
					}
				}
			}
			return result;
		}

		// Token: 0x06002294 RID: 8852 RVA: 0x000A63BC File Offset: 0x000A45BC
		private void PaintIcon(Graphics g, Bitmap bmp, Rectangle bounds, Color foreColor)
		{
			Rectangle destRect = new Rectangle(base.DataGridView.RightToLeftInternal ? (bounds.Right - 3 - (int)DataGridViewCell.iconsWidth) : (bounds.Left + 3), bounds.Y + (bounds.Height - (int)DataGridViewCell.iconsHeight) / 2, (int)DataGridViewCell.iconsWidth, (int)DataGridViewCell.iconsHeight);
			DataGridViewRowHeaderCell.colorMap[0].NewColor = foreColor;
			DataGridViewRowHeaderCell.colorMap[0].OldColor = Color.Black;
			ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetRemapTable(DataGridViewRowHeaderCell.colorMap, ColorAdjustType.Bitmap);
			g.DrawImage(bmp, destRect, 0, 0, (int)DataGridViewCell.iconsWidth, (int)DataGridViewCell.iconsHeight, GraphicsUnit.Pixel, imageAttributes);
			imageAttributes.Dispose();
		}

		/// <returns>true if the value has been set; otherwise, false.</returns>
		/// <param name="rowIndex">The index of the cell's parent row. </param>
		/// <param name="value">The cell value to set. </param>
		// Token: 0x06002295 RID: 8853 RVA: 0x000A6468 File Offset: 0x000A4668
		protected override bool SetValue(int rowIndex, object value)
		{
			object value2 = this.GetValue(rowIndex);
			if (value != null || base.Properties.ContainsObject(DataGridViewCell.PropCellValue))
			{
				base.Properties.SetObject(DataGridViewCell.PropCellValue, value);
			}
			if (base.DataGridView != null && value2 != value)
			{
				base.RaiseCellValueChanged(new DataGridViewCellEventArgs(-1, rowIndex));
			}
			return true;
		}

		/// <summary>Returns the string representation of the cell.</summary>
		/// <returns>A string that represents the current cell.</returns>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06002296 RID: 8854 RVA: 0x000A64C0 File Offset: 0x000A46C0
		public override string ToString()
		{
			return "DataGridViewRowHeaderCell { RowIndex=" + base.RowIndex.ToString(CultureInfo.CurrentCulture) + " }";
		}

		// Token: 0x04000E2B RID: 3627
		private static readonly VisualStyleElement HeaderElement = VisualStyleElement.Header.Item.Normal;

		// Token: 0x04000E2C RID: 3628
		private static ColorMap[] colorMap = new ColorMap[]
		{
			new ColorMap()
		};

		// Token: 0x04000E2D RID: 3629
		private static Bitmap rightArrowBmp = null;

		// Token: 0x04000E2E RID: 3630
		private static Bitmap leftArrowBmp = null;

		// Token: 0x04000E2F RID: 3631
		private static Bitmap rightArrowStarBmp;

		// Token: 0x04000E30 RID: 3632
		private static Bitmap leftArrowStarBmp;

		// Token: 0x04000E31 RID: 3633
		private static Bitmap pencilLTRBmp = null;

		// Token: 0x04000E32 RID: 3634
		private static Bitmap pencilRTLBmp = null;

		// Token: 0x04000E33 RID: 3635
		private static Bitmap starBmp = null;

		// Token: 0x04000E34 RID: 3636
		private static Type cellType = typeof(DataGridViewRowHeaderCell);

		// Token: 0x04000E35 RID: 3637
		private const byte DATAGRIDVIEWROWHEADERCELL_iconMarginWidth = 3;

		// Token: 0x04000E36 RID: 3638
		private const byte DATAGRIDVIEWROWHEADERCELL_iconMarginHeight = 2;

		// Token: 0x04000E37 RID: 3639
		private const byte DATAGRIDVIEWROWHEADERCELL_contentMarginWidth = 3;

		// Token: 0x04000E38 RID: 3640
		private const byte DATAGRIDVIEWROWHEADERCELL_horizontalTextMarginLeft = 1;

		// Token: 0x04000E39 RID: 3641
		private const byte DATAGRIDVIEWROWHEADERCELL_horizontalTextMarginRight = 2;

		// Token: 0x04000E3A RID: 3642
		private const byte DATAGRIDVIEWROWHEADERCELL_verticalTextMargin = 1;

		// Token: 0x02000678 RID: 1656
		private class DataGridViewRowHeaderCellRenderer
		{
			// Token: 0x06006699 RID: 26265 RVA: 0x00002843 File Offset: 0x00000A43
			private DataGridViewRowHeaderCellRenderer()
			{
			}

			// Token: 0x1700165B RID: 5723
			// (get) Token: 0x0600669A RID: 26266 RVA: 0x0017F40E File Offset: 0x0017D60E
			public static VisualStyleRenderer VisualStyleRenderer
			{
				get
				{
					if (DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.visualStyleRenderer == null)
					{
						DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.visualStyleRenderer = new VisualStyleRenderer(DataGridViewRowHeaderCell.HeaderElement);
					}
					return DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.visualStyleRenderer;
				}
			}

			// Token: 0x0600669B RID: 26267 RVA: 0x0017F42B File Offset: 0x0017D62B
			public static void DrawHeader(Graphics g, Rectangle bounds, int headerState)
			{
				DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.VisualStyleRenderer.SetParameters(DataGridViewRowHeaderCell.HeaderElement.ClassName, DataGridViewRowHeaderCell.HeaderElement.Part, headerState);
				DataGridViewRowHeaderCell.DataGridViewRowHeaderCellRenderer.VisualStyleRenderer.DrawBackground(g, bounds, Rectangle.Truncate(g.ClipBounds));
			}

			// Token: 0x04003A77 RID: 14967
			private static VisualStyleRenderer visualStyleRenderer;
		}

		/// <summary>Provides information about a <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" /> to accessibility client applications.</summary>
		// Token: 0x02000679 RID: 1657
		protected class DataGridViewRowHeaderCellAccessibleObject : DataGridViewCell.DataGridViewCellAccessibleObject
		{
			/// <summary>Initializes a new instance of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" /> class. </summary>
			/// <param name="owner">The <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell" /> that owns this accessible object.</param>
			// Token: 0x0600669C RID: 26268 RVA: 0x0017BC42 File Offset: 0x00179E42
			public DataGridViewRowHeaderCellAccessibleObject(DataGridViewRowHeaderCell owner) : base(owner)
			{
			}

			/// <returns>A <see cref="T:System.Drawing.Rectangle" /> that represents the bounds of the accessible object.</returns>
			// Token: 0x1700165C RID: 5724
			// (get) Token: 0x0600669D RID: 26269 RVA: 0x0017F464 File Offset: 0x0017D664
			public override Rectangle Bounds
			{
				get
				{
					if (base.Owner.OwningRow == null)
					{
						return Rectangle.Empty;
					}
					Rectangle bounds = this.ParentPrivate.Bounds;
					bounds.Width = base.Owner.DataGridView.RowHeadersWidth;
					return bounds;
				}
			}

			/// <summary>Gets a description of the default action of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>An empty string ("").</returns>
			// Token: 0x1700165D RID: 5725
			// (get) Token: 0x0600669E RID: 26270 RVA: 0x0017F4A8 File Offset: 0x0017D6A8
			public override string DefaultAction
			{
				get
				{
					if (base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect)
					{
						return SR.GetString("DataGridView_RowHeaderCellAccDefaultAction");
					}
					return string.Empty;
				}
			}

			/// <summary>Gets the name of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>The name of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</returns>
			// Token: 0x1700165E RID: 5726
			// (get) Token: 0x0600669F RID: 26271 RVA: 0x0017F4E0 File Offset: 0x0017D6E0
			public override string Name
			{
				get
				{
					if (this.ParentPrivate != null)
					{
						return this.ParentPrivate.Name;
					}
					return string.Empty;
				}
			}

			/// <summary>Gets the parent of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>The <see cref="T:System.Windows.Forms.DataGridViewRow.DataGridViewRowAccessibleObject" /> that belongs to the <see cref="T:System.Windows.Forms.DataGridViewRow" /> of the current <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</returns>
			// Token: 0x1700165F RID: 5727
			// (get) Token: 0x060066A0 RID: 26272 RVA: 0x0017F4FB File Offset: 0x0017D6FB
			public override AccessibleObject Parent
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return this.ParentPrivate;
				}
			}

			// Token: 0x17001660 RID: 5728
			// (get) Token: 0x060066A1 RID: 26273 RVA: 0x0017F503 File Offset: 0x0017D703
			private AccessibleObject ParentPrivate
			{
				get
				{
					if (base.Owner.OwningRow == null)
					{
						return null;
					}
					return base.Owner.OwningRow.AccessibilityObject;
				}
			}

			/// <summary>Gets the role of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>The <see cref="F:System.Windows.Forms.AccessibleRole.RowHeader" /> value.</returns>
			// Token: 0x17001661 RID: 5729
			// (get) Token: 0x060066A2 RID: 26274 RVA: 0x0017F524 File Offset: 0x0017D724
			public override AccessibleRole Role
			{
				get
				{
					return AccessibleRole.RowHeader;
				}
			}

			/// <summary>Gets the state of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>A bitwise combination of <see cref="T:System.Windows.Forms.AccessibleStates" /> values. </returns>
			// Token: 0x17001662 RID: 5730
			// (get) Token: 0x060066A3 RID: 26275 RVA: 0x0017F528 File Offset: 0x0017D728
			public override AccessibleStates State
			{
				get
				{
					AccessibleStates accessibleStates = AccessibleStates.Selectable;
					AccessibleStates state = base.State;
					if ((state & AccessibleStates.Offscreen) == AccessibleStates.Offscreen)
					{
						accessibleStates |= AccessibleStates.Offscreen;
					}
					if ((base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect) && base.Owner.OwningRow != null && base.Owner.OwningRow.Selected)
					{
						accessibleStates |= AccessibleStates.Selected;
					}
					return accessibleStates;
				}
			}

			/// <summary>Gets the value of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			/// <returns>An empty string ("").</returns>
			// Token: 0x17001663 RID: 5731
			// (get) Token: 0x060066A4 RID: 26276 RVA: 0x0017E19D File Offset: 0x0017C39D
			public override string Value
			{
				[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
				get
				{
					return string.Empty;
				}
			}

			/// <summary>Performs the default action of the <see cref="T:System.Windows.Forms.DataGridViewRowHeaderCell.DataGridViewRowHeaderCellAccessibleObject" />.</summary>
			// Token: 0x060066A5 RID: 26277 RVA: 0x0017F5A4 File Offset: 0x0017D7A4
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void DoDefaultAction()
			{
				if ((base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || base.Owner.DataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect) && base.Owner.OwningRow != null)
				{
					base.Owner.OwningRow.Selected = true;
				}
			}

			/// <summary>Navigates to another accessible object.</summary>
			/// <returns>An <see cref="T:System.Windows.Forms.AccessibleObject" /> that represents an object in the specified direction.</returns>
			/// <param name="navigationDirection">One of the <see cref="T:System.Windows.Forms.AccessibleNavigation" /> values.</param>
			// Token: 0x060066A6 RID: 26278 RVA: 0x0017F5F8 File Offset: 0x0017D7F8
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override AccessibleObject Navigate(AccessibleNavigation navigationDirection)
			{
				switch (navigationDirection)
				{
				case AccessibleNavigation.Up:
					if (base.Owner.OwningRow == null)
					{
						return null;
					}
					if (base.Owner.OwningRow.Index == base.Owner.DataGridView.Rows.GetFirstRow(DataGridViewElementStates.Visible))
					{
						if (base.Owner.DataGridView.ColumnHeadersVisible)
						{
							return base.Owner.DataGridView.AccessibilityObject.GetChild(0).GetChild(0);
						}
						return null;
					}
					else
					{
						int previousRow = base.Owner.DataGridView.Rows.GetPreviousRow(base.Owner.OwningRow.Index, DataGridViewElementStates.Visible);
						int rowCount = base.Owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, previousRow);
						if (base.Owner.DataGridView.ColumnHeadersVisible)
						{
							return base.Owner.DataGridView.AccessibilityObject.GetChild(rowCount + 1).GetChild(0);
						}
						return base.Owner.DataGridView.AccessibilityObject.GetChild(rowCount).GetChild(0);
					}
					break;
				case AccessibleNavigation.Down:
				{
					if (base.Owner.OwningRow == null)
					{
						return null;
					}
					if (base.Owner.OwningRow.Index == base.Owner.DataGridView.Rows.GetLastRow(DataGridViewElementStates.Visible))
					{
						return null;
					}
					int nextRow = base.Owner.DataGridView.Rows.GetNextRow(base.Owner.OwningRow.Index, DataGridViewElementStates.Visible);
					int rowCount2 = base.Owner.DataGridView.Rows.GetRowCount(DataGridViewElementStates.Visible, 0, nextRow);
					if (base.Owner.DataGridView.ColumnHeadersVisible)
					{
						return base.Owner.DataGridView.AccessibilityObject.GetChild(1 + rowCount2).GetChild(0);
					}
					return base.Owner.DataGridView.AccessibilityObject.GetChild(rowCount2).GetChild(0);
				}
				case AccessibleNavigation.Next:
					if (base.Owner.OwningRow != null && base.Owner.DataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible) > 0)
					{
						return this.ParentPrivate.GetChild(1);
					}
					return null;
				case AccessibleNavigation.Previous:
					return null;
				}
				return null;
			}

			/// <summary>Modifies the row selection depending on the selection mode.</summary>
			/// <param name="flags">A bitwise combination of the <see cref="T:System.Windows.Forms.AccessibleSelection" /> values.</param>
			/// <exception cref="T:System.InvalidOperationException">The <see cref="P:System.Windows.Forms.DataGridViewCell.DataGridViewCellAccessibleObject.Owner" /> property value is null.</exception>
			// Token: 0x060066A7 RID: 26279 RVA: 0x0017F828 File Offset: 0x0017DA28
			[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			public override void Select(AccessibleSelection flags)
			{
				if (base.Owner == null)
				{
					throw new InvalidOperationException(SR.GetString("DataGridViewCellAccessibleObject_OwnerNotSet"));
				}
				DataGridViewRowHeaderCell dataGridViewRowHeaderCell = (DataGridViewRowHeaderCell)base.Owner;
				DataGridView dataGridView = dataGridViewRowHeaderCell.DataGridView;
				if (dataGridView == null)
				{
					return;
				}
				if ((flags & AccessibleSelection.TakeFocus) == AccessibleSelection.TakeFocus)
				{
					dataGridView.FocusInternal();
				}
				if (dataGridViewRowHeaderCell.OwningRow != null && (dataGridView.SelectionMode == DataGridViewSelectionMode.FullRowSelect || dataGridView.SelectionMode == DataGridViewSelectionMode.RowHeaderSelect))
				{
					if ((flags & (AccessibleSelection.TakeSelection | AccessibleSelection.AddSelection)) != AccessibleSelection.None)
					{
						dataGridViewRowHeaderCell.OwningRow.Selected = true;
						return;
					}
					if ((flags & AccessibleSelection.RemoveSelection) == AccessibleSelection.RemoveSelection)
					{
						dataGridViewRowHeaderCell.OwningRow.Selected = false;
					}
				}
			}

			// Token: 0x060066A8 RID: 26280 RVA: 0x0017F8B4 File Offset: 0x0017DAB4
			internal override UnsafeNativeMethods.IRawElementProviderFragment FragmentNavigate(UnsafeNativeMethods.NavigateDirection direction)
			{
				if (base.Owner.OwningRow == null)
				{
					return null;
				}
				switch (direction)
				{
				case UnsafeNativeMethods.NavigateDirection.Parent:
					return base.Owner.OwningRow.AccessibilityObject;
				case UnsafeNativeMethods.NavigateDirection.NextSibling:
					if (base.Owner.DataGridView.Columns.GetColumnCount(DataGridViewElementStates.Visible) > 0)
					{
						return base.Owner.OwningRow.AccessibilityObject.GetChild(1);
					}
					return null;
				}
				return null;
			}

			// Token: 0x060066A9 RID: 26281 RVA: 0x0017F92C File Offset: 0x0017DB2C
			internal override object GetPropertyValue(int propertyId)
			{
				if (AccessibilityImprovements.Level3)
				{
					switch (propertyId)
					{
					case 30003:
						return 50034;
					case 30004:
					case 30006:
					case 30011:
					case 30012:
						goto IL_CB;
					case 30005:
						return this.Name;
					case 30007:
						return string.Empty;
					case 30008:
						break;
					case 30009:
						return (this.State & AccessibleStates.Focusable) == AccessibleStates.Focusable;
					case 30010:
						return base.Owner.DataGridView.Enabled;
					case 30013:
						return this.Help ?? string.Empty;
					default:
						if (propertyId != 30019)
						{
							if (propertyId != 30022)
							{
								goto IL_CB;
							}
							return (this.State & AccessibleStates.Offscreen) == AccessibleStates.Offscreen;
						}
						break;
					}
					return false;
				}
				IL_CB:
				return base.GetPropertyValue(propertyId);
			}
		}
	}
}
