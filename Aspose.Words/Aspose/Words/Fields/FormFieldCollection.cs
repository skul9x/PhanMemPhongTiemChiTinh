using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.Fields
{
	// Token: 0x0200004D RID: 77
	public class FormFieldCollection : IEnumerable
	{
		// Token: 0x060004E4 RID: 1252 RVA: 0x0000C6AC File Offset: 0x0000A8AC
		internal FormFieldCollection(Node parent)
		{
			if (parent.IsComposite)
			{
				this.f0001e8 = ((CompositeNode)parent).GetChildNodes(NodeType.FormField, true);
				return;
			}
			this.f0001e8 = c0001b5.f001e61;
		}

		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060004E5 RID: 1253 RVA: 0x0000C6DC File Offset: 0x0000A8DC
		public int Count
		{
			get
			{
				return this.f0001e8.Count;
			}
		}

		// Token: 0x170001DF RID: 479
		public FormField this[int index]
		{
			get
			{
				return (FormField)this.f0001e8[index];
			}
		}

		// Token: 0x170001E0 RID: 480
		public FormField this[string bookmarkName]
		{
			get
			{
				c0001c3.m000651(bookmarkName, "bookmarkName");
				for (int i = 0; i < this.Count; i++)
				{
					if (string.Compare(this[i].Name, bookmarkName, true) == 0)
					{
						return this[i];
					}
				}
				return null;
			}
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x0000C748 File Offset: 0x0000A948
		public void Remove(FormField formField)
		{
			if (formField == null)
			{
				throw new ArgumentNullException("formField");
			}
			formField.m001410();
		}

		// Token: 0x060004E9 RID: 1257 RVA: 0x0000C760 File Offset: 0x0000A960
		public void Remove(string formField)
		{
			c0001c3.m000651(formField, "formField");
			this.Remove(this[formField]);
		}

		// Token: 0x060004EA RID: 1258 RVA: 0x0000C77C File Offset: 0x0000A97C
		public void RemoveAt(int index)
		{
			this.Remove(this[index]);
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0000C78C File Offset: 0x0000A98C
		public void Clear()
		{
			for (int i = this.Count; i > 0; i--)
			{
				this.RemoveAt(0);
			}
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0000C7B4 File Offset: 0x0000A9B4
		public IEnumerator GetEnumerator()
		{
			return this.f0001e8.GetEnumerator();
		}

		// Token: 0x0400030F RID: 783
		private readonly INodeCollection f0001e8;
	}
}
