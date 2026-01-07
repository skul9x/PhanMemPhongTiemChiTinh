using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Janus.Data
{
	// Token: 0x0200001D RID: 29
	public class JanusNewDataRow : JanusRow
	{
		// Token: 0x0600028A RID: 650 RVA: 0x00009C96 File Offset: 0x00008C96
		internal JanusNewDataRow(JanusTableRow parentTableRow)
		{
			this.a = parentTableRow;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600028B RID: 651 RVA: 0x00009CA5 File Offset: 0x00008CA5
		public override JanusTableBase Table
		{
			get
			{
				return this.a.Table;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600028C RID: 652 RVA: 0x00009CB2 File Offset: 0x00008CB2
		public override JanusRow ParentRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600028D RID: 653 RVA: 0x00009CBC File Offset: 0x00008CBC
		protected override int CompareTo(JanusRow row)
		{
			if (row == this)
			{
				return 0;
			}
			NewRowPosition newRowPosition = Janus.Data.NewRowPosition.TopRow;
			if (this.Table.a() == newRowPosition)
			{
				return -1;
			}
			return 1;
		}

		// Token: 0x0600028E RID: 654 RVA: 0x00009CE4 File Offset: 0x00008CE4
		public override object GetValue(JanusFieldBase field)
		{
			if (field != null && ((IJanusField)field).BoundMode == ColumnBoundMode.UnboundKeepValues)
			{
				return this.a(field);
			}
			return this.GetValueOfFieldCore(field, ((IJanusField)field).DataMember);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x00009D14 File Offset: 0x00008D14
		protected override object GetValueOfFieldCore(JanusFieldBase field, string dataMember)
		{
			if (this.a == null || field == null)
			{
				return null;
			}
			JanusRowCache janusRowCache = this.a as JanusRowCache;
			if (janusRowCache != null)
			{
				if (janusRowCache.a(field.Index) == null && ((IJanusField)field).MultipleValues)
				{
					object a_ = new List<JanusRowCache>();
					janusRowCache.a(field.Index, a_);
				}
				return janusRowCache.a(field.Index);
			}
			if (this.a != null && this.a.a() != null)
			{
				return this.a.a().a(field, this.a, dataMember);
			}
			return field.a(this.a);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x00009DB4 File Offset: 0x00008DB4
		public override void SetValue(JanusFieldBase field, object newValue)
		{
			if (field != null)
			{
				JanusRowCache janusRowCache = this.a as JanusRowCache;
				if (janusRowCache != null)
				{
					if (janusRowCache.a != null && field.Index < janusRowCache.a.Length)
					{
						janusRowCache.a(field.Index, newValue);
					}
					return;
				}
				if (((IJanusField)field).BoundMode == ColumnBoundMode.UnboundKeepValues)
				{
					this.a(field, newValue);
					return;
				}
				this.SetValue(field, ((IJanusField)field).DataMember, newValue);
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x00009E1B File Offset: 0x00008E1B
		internal object a(JanusFieldBase A_1)
		{
			if (this.a == null)
			{
				return null;
			}
			return this.a.a(A_1);
		}

		// Token: 0x06000292 RID: 658 RVA: 0x00009E33 File Offset: 0x00008E33
		internal void a(JanusFieldBase A_1, object A_2)
		{
			if (this.a == null)
			{
				this.a = new JNSO();
			}
			this.a.a(A_1, A_2);
		}

		// Token: 0x06000293 RID: 659 RVA: 0x00009E55 File Offset: 0x00008E55
		private new TableListHolderRow a()
		{
			if (this.a != null)
			{
				return this.a.a();
			}
			return null;
		}

		// Token: 0x06000294 RID: 660 RVA: 0x00009E6C File Offset: 0x00008E6C
		public override void SetValue(JanusFieldBase field, string dataMember, object newValue)
		{
			if (this.a() != null)
			{
				this.a().a(JNSA.a(this.DataSourceManager), field, this.DataRow, dataMember, newValue);
				return;
			}
			JNSA.a(JNSA.a(this.DataSourceManager), this.DataRow, null, dataMember, newValue);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x00009EBA File Offset: 0x00008EBA
		public override void BeginEdit()
		{
			if (this.a)
			{
				return;
			}
			this.a = true;
			this.a.a(this);
			if (this.a is IEditableObject)
			{
				((IEditableObject)this.a).BeginEdit();
			}
		}

		// Token: 0x06000296 RID: 662 RVA: 0x00009EF8 File Offset: 0x00008EF8
		internal new int a(int A_1)
		{
			if (!this.a)
			{
				return -1;
			}
			int result = this.a.a(this, A_1);
			this.a = false;
			return result;
		}

		// Token: 0x06000297 RID: 663 RVA: 0x00009F28 File Offset: 0x00008F28
		internal new void a()
		{
			if (this.a != null)
			{
				foreach (object obj in base.a().Fields)
				{
					IJanusField janusField = (IJanusField)obj;
					JanusFieldBase a_ = janusField as JanusFieldBase;
					if (janusField.MultipleValues && janusField.BoundMode == ColumnBoundMode.Bound)
					{
						this.a.a(a_);
					}
				}
				if (this.a.a())
				{
					this.a = null;
				}
			}
		}

		// Token: 0x06000298 RID: 664 RVA: 0x00009FC0 File Offset: 0x00008FC0
		internal void b()
		{
			if (this.a != null)
			{
				foreach (object obj in base.a().Fields)
				{
					IJanusField janusField = (IJanusField)obj;
					JanusFieldBase janusFieldBase = janusField as JanusFieldBase;
					if (janusField.MultipleValues && janusField.BoundMode == ColumnBoundMode.Bound)
					{
						janusFieldBase.a(this, this.a(janusFieldBase));
					}
				}
			}
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000A044 File Offset: 0x00009044
		public override void EndEdit()
		{
			if (!this.a)
			{
				return;
			}
			this.a.b(this);
			this.a = false;
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000A064 File Offset: 0x00009064
		public override void CancelEdit()
		{
			if (!this.a)
			{
				this.a.c(this);
				return;
			}
			if (this.a is IEditableObject)
			{
				((IEditableObject)this.a).CancelEdit();
			}
			this.a.c(this);
			this.a = null;
			this.a = false;
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600029B RID: 667 RVA: 0x0000A0BD File Offset: 0x000090BD
		public override object DataRow
		{
			get
			{
				return this.a;
			}
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000A0C5 File Offset: 0x000090C5
		public void AddExtraNewRow()
		{
			this.a.a();
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000A0D2 File Offset: 0x000090D2
		// (set) Token: 0x0600029E RID: 670 RVA: 0x0000A0DA File Offset: 0x000090DA
		public override bool IsCheckedCore
		{
			get
			{
				return this.c;
			}
			set
			{
				this.c = value;
			}
		}

		// Token: 0x04000070 RID: 112
		internal new JNSO a;

		// Token: 0x04000071 RID: 113
		private new JanusTableRow a;

		// Token: 0x04000072 RID: 114
		private new bool a;

		// Token: 0x04000073 RID: 115
		internal new object a;

		// Token: 0x04000074 RID: 116
		internal new bool b;

		// Token: 0x04000075 RID: 117
		private bool c;
	}
}
