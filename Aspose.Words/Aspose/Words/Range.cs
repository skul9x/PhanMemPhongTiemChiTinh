using System;
using System.Text.RegularExpressions;
using Aspose.Words.Fields;
using Aspose.Words.NS012;
using Aspose.Words.NS055;

namespace Aspose.Words
{
	// Token: 0x0200063F RID: 1599
	public class Range
	{
		// Token: 0x06003D8B RID: 15755 RVA: 0x00143500 File Offset: 0x00141700
		internal Range(Node node)
		{
			this.f000f46 = node;
		}

		// Token: 0x17000E64 RID: 3684
		// (get) Token: 0x06003D8C RID: 15756 RVA: 0x00143510 File Offset: 0x00141710
		public string Text
		{
			get
			{
				return this.f000f46.GetText();
			}
		}

		// Token: 0x17000E65 RID: 3685
		// (get) Token: 0x06003D8D RID: 15757 RVA: 0x00143520 File Offset: 0x00141720
		public FormFieldCollection FormFields
		{
			get
			{
				if (this.f001600 == null)
				{
					this.f001600 = new FormFieldCollection(this.f000f46);
				}
				return this.f001600;
			}
		}

		// Token: 0x17000E66 RID: 3686
		// (get) Token: 0x06003D8E RID: 15758 RVA: 0x00143544 File Offset: 0x00141744
		public BookmarkCollection Bookmarks
		{
			get
			{
				if (this.f0004fd == null)
				{
					this.f0004fd = new BookmarkCollection(this.f000f46);
				}
				return this.f0004fd;
			}
		}

		// Token: 0x06003D8F RID: 15759 RVA: 0x00143568 File Offset: 0x00141768
		public void Delete()
		{
			if (this.f000f46.IsComposite)
			{
				((CompositeNode)this.f000f46).RemoveAllChildren();
			}
			if (this.f000f46.ParentNode != null)
			{
				this.f000f46.ParentNode.RemoveChild(this.f000f46);
			}
		}

		// Token: 0x06003D90 RID: 15760 RVA: 0x001435B8 File Offset: 0x001417B8
		public int Replace(string oldValue, string newValue, bool isMatchCase, bool isMatchWholeWord)
		{
			c00002e c00002e = new c00002e(this.f000f46, oldValue, newValue, isMatchCase, isMatchWholeWord);
			return c00002e.m000060();
		}

		// Token: 0x06003D91 RID: 15761 RVA: 0x001435DC File Offset: 0x001417DC
		public int Replace(Regex pattern, string replacement)
		{
			c00002e c00002e = new c00002e(this.f000f46, pattern, replacement, null, false);
			return c00002e.m000060();
		}

		// Token: 0x06003D92 RID: 15762 RVA: 0x00143600 File Offset: 0x00141800
		public int Replace(Regex pattern, ReplaceEvaluator evaluator, bool isForward)
		{
			if (evaluator == null)
			{
				throw new ArgumentNullException("evaluator");
			}
			c00002e c00002e = new c00002e(this.f000f46, pattern, "", evaluator, isForward);
			return c00002e.m000060();
		}

		// Token: 0x06003D93 RID: 15763 RVA: 0x00143638 File Offset: 0x00141838
		public void UpdateFields()
		{
			c0004db c0004db = c0004dc.m000ca9(this.f000f46);
			for (int i = 0; i < c0004db.Count; i++)
			{
				c0004db.get_p000013(i).m000024();
			}
		}

		// Token: 0x04002C44 RID: 11332
		private readonly Node f000f46;

		// Token: 0x04002C45 RID: 11333
		private FormFieldCollection f001600;

		// Token: 0x04002C46 RID: 11334
		private BookmarkCollection f0004fd;
	}
}
