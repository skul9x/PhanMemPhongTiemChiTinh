using System;

namespace System.Windows.Forms
{
	/// <summary>Defines common functionality for a cell that allows the manipulation of its value.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001CE RID: 462
	public interface IDataGridViewEditingCell
	{
		/// <summary>Gets or sets the formatted value of the cell.</summary>
		/// <returns>An <see cref="T:System.Object" /> that contains the cell's value.</returns>
		// Token: 0x17000753 RID: 1875
		// (get) Token: 0x0600205A RID: 8282
		// (set) Token: 0x0600205B RID: 8283
		object EditingCellFormattedValue { get; set; }

		/// <summary>Gets or sets a value indicating whether the value of the cell has changed.</summary>
		/// <returns>true if the value of the cell has changed; otherwise, false.</returns>
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x0600205C RID: 8284
		// (set) Token: 0x0600205D RID: 8285
		bool EditingCellValueChanged { get; set; }

		/// <summary>Retrieves the formatted value of the cell.</summary>
		/// <returns>An <see cref="T:System.Object" /> that represents the formatted version of the cell contents.</returns>
		/// <param name="context">A bitwise combination of <see cref="T:System.Windows.Forms.DataGridViewDataErrorContexts" /> values that specifies the context in which the data is needed.</param>
		// Token: 0x0600205E RID: 8286
		object GetEditingCellFormattedValue(DataGridViewDataErrorContexts context);

		/// <summary>Prepares the currently selected cell for editing</summary>
		/// <param name="selectAll">true to select the cell contents; otherwise, false.</param>
		// Token: 0x0600205F RID: 8287
		void PrepareEditingCellForEdit(bool selectAll);
	}
}
