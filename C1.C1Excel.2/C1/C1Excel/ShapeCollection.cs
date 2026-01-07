using System;
using System.Collections;
using System.Collections.Generic;
using \u0017\u0004\u0002;

namespace C1.C1Excel
{
	// Token: 0x0200001C RID: 28
	public class ShapeCollection : IEnumerable
	{
		// Token: 0x06000184 RID: 388 RVA: 0x0000CDEC File Offset: 0x000095EC
		internal ShapeCollection(XLSheet sheet)
		{
			this.\u0002 = new List<XLShape>();
			this.\u0001 = sheet;
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000CE08 File Offset: 0x00009608
		IEnumerator IEnumerable.\u000E\u0016()
		{
			return this.\u0002.GetEnumerator();
		}

		// Token: 0x17000066 RID: 102
		public XLShape this[int index]
		{
			get
			{
				return this.\u0002[index];
			}
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x06000187 RID: 391 RVA: 0x0000CE2C File Offset: 0x0000962C
		public int Count
		{
			get
			{
				return this.\u0002.Count;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000CE3C File Offset: 0x0000963C
		public XLSheet Sheet
		{
			get
			{
				return this.\u0001;
			}
		}

		// Token: 0x06000189 RID: 393 RVA: 0x0000CE44 File Offset: 0x00009644
		public bool Contains(XLShape shape)
		{
			return this.Contains(shape.Id);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x0000CE54 File Offset: 0x00009654
		public bool Contains(int id)
		{
			return this.IndexOf(id) != -1;
		}

		// Token: 0x0600018B RID: 395 RVA: 0x0000CE64 File Offset: 0x00009664
		public int IndexOf(XLShape shape)
		{
			return this.IndexOf(shape.Id);
		}

		// Token: 0x0600018C RID: 396 RVA: 0x0000CE74 File Offset: 0x00009674
		public int IndexOf(int id)
		{
			for (int i = 0; i < this.\u0002.Count; i++)
			{
				if (this[i].Id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x0600018D RID: 397 RVA: 0x0000CEAC File Offset: 0x000096AC
		public bool Remove(XLShape shape)
		{
			return shape != null && this.Remove(shape.Id);
		}

		// Token: 0x0600018E RID: 398 RVA: 0x0000CEC0 File Offset: 0x000096C0
		public bool Remove(int id)
		{
			int num = this.IndexOf(id);
			if (num < 0)
			{
				return false;
			}
			this.\u0002.RemoveAt(num);
			return true;
		}

		// Token: 0x0600018F RID: 399 RVA: 0x0000CEE8 File Offset: 0x000096E8
		public XLShape Add(XLShape shape)
		{
			return this.Insert(this.\u0002.Count, shape);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x0000CEFC File Offset: 0x000096FC
		public virtual XLShape Insert(int index, XLShape shape)
		{
			if (shape.IsEmpty)
			{
				return null;
			}
			if (shape.Sheet != null && this.Contains(shape))
			{
				string text = "Graphic canvas shape is already a member of this sheet.";
				text = \u0019\u0004\u0002.\u0086\u0005\u0002(text);
				throw new ArgumentException(text);
			}
			shape.\u0001 = this.\u0001;
			this.\u0002.Insert(index, shape);
			return shape;
		}

		// Token: 0x06000191 RID: 401 RVA: 0x0000CF54 File Offset: 0x00009754
		internal void RemoveAt(int index)
		{
			this.\u0002.RemoveAt(index);
		}

		// Token: 0x06000192 RID: 402 RVA: 0x0000CF64 File Offset: 0x00009764
		internal ShapeCollection Clone(XLSheet sheet)
		{
			ShapeCollection shapeCollection = new ShapeCollection(sheet);
			foreach (object obj in ((IEnumerable)this))
			{
				XLShape xlshape = (XLShape)obj;
				shapeCollection.Add(xlshape.Clone());
			}
			return shapeCollection;
		}

		// Token: 0x0400011D RID: 285
		private XLSheet \u0001;

		// Token: 0x0400011E RID: 286
		private List<XLShape> \u0002;
	}
}
