using System;
using System.Collections;
using Aspose.Words.NS012;
using Aspose.Words.NS013;

namespace Aspose.Words.Fields
{
	// Token: 0x02000045 RID: 69
	public class DropDownItemCollection : CollectionBase, i00026f
	{
		// Token: 0x06000487 RID: 1159 RVA: 0x0000B240 File Offset: 0x00009440
		internal DropDownItemCollection()
		{
		}

		// Token: 0x170001B9 RID: 441
		public string this[int index]
		{
			get
			{
				return (string)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0000B26C File Offset: 0x0000946C
		public int Add(string s)
		{
			c0001c3.m000650(s, "s");
			int count = base.Count;
			this.Insert(count, s);
			return count;
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0000B294 File Offset: 0x00009494
		public void Insert(int index, string value)
		{
			c0001c3.m000650(value, "value");
			if (base.Count >= 25)
			{
				throw new InvalidOperationException(string.Format(string.Intern("There can be a maximum of {0} items in a dropdown form field."), 25));
			}
			base.InnerList.Insert(index, value);
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0000B2E4 File Offset: 0x000094E4
		internal DropDownItemCollection m0000f3()
		{
			DropDownItemCollection dropDownItemCollection = new DropDownItemCollection();
			for (int i = 0; i < base.Count; i++)
			{
				dropDownItemCollection.Add(this[i]);
			}
			return dropDownItemCollection;
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0000B318 File Offset: 0x00009518
		bool i00026f.m000813()
		{
			return false;
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0000B31C File Offset: 0x0000951C
		i00026f i00026f.m0000f3()
		{
			return this.m0000f3();
		}
	}
}
