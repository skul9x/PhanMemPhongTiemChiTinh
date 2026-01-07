using System;
using System.Collections;
using System.Data;

namespace Janus.Windows.GridEX
{
	// Token: 0x0200015F RID: 351
	public class GetChildListEventArgs : EventArgs
	{
		// Token: 0x060019B9 RID: 6585 RVA: 0x0009AA3B File Offset: 0x00098C3B
		internal GetChildListEventArgs(GridEXRow parentRow, GridEXTable childTable)
		{
			this.a = parentRow;
			this.a = childTable;
		}

		// Token: 0x17000500 RID: 1280
		// (get) Token: 0x060019BA RID: 6586 RVA: 0x0009AA51 File Offset: 0x00098C51
		public GridEXRow ParentRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000501 RID: 1281
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x0009AA59 File Offset: 0x00098C59
		public GridEXTable ChildTable
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x17000502 RID: 1282
		// (get) Token: 0x060019BC RID: 6588 RVA: 0x0009AA61 File Offset: 0x00098C61
		// (set) Token: 0x060019BD RID: 6589 RVA: 0x0009AA69 File Offset: 0x00098C69
		public object ChildList
		{
			get
			{
				return this.a;
			}
			set
			{
				if (value != null && !(value is IList) && !(value is DataTable))
				{
					throw new ArgumentException(global::a.a("ᒬᓑᓒᓕᓍᒵᓒᓜᓝᒉᓖᓞᓜᓝᒉᓋᓎᒉᓊᒉᒭᓊᓝᓊᒽᓊᓋᓕᓎᒉᓘᓛᒉᓊᒉᓌᓘᓕᓕᓎᓌᓝᓒᓘᓗᒉᓝᓑᓊᓝᒉᓒᓖᓙᓕᓎᓖᓎᓗᓝᓜᒉᒲᒵᓒᓜᓝᒉᓒᓗᓝᓎᓛᓏᓊᓌᓎᒗ"));
				}
				this.a = value;
			}
		}

		// Token: 0x04000AB7 RID: 2743
		private GridEXRow a;

		// Token: 0x04000AB8 RID: 2744
		private GridEXTable a;

		// Token: 0x04000AB9 RID: 2745
		private object a;
	}
}
