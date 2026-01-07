using System;
using System.Collections;

namespace Aspose.Words.NS012
{
	// Token: 0x02000145 RID: 325
	internal class c00006b : IEnumerator
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x000318A4 File Offset: 0x0002FAA4
		internal c00006b(CompositeNode container)
		{
			this.f000136 = container;
			this.Reset();
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000BE3 RID: 3043 RVA: 0x000318BC File Offset: 0x0002FABC
		public object Current
		{
			get
			{
				return this.f000138;
			}
		}

		// Token: 0x06000BE4 RID: 3044 RVA: 0x000318C4 File Offset: 0x0002FAC4
		public bool MoveNext()
		{
			if (this.f000137)
			{
				this.f000138 = this.f000136.FirstChild;
				this.f000137 = false;
			}
			else if (this.f000138 != null)
			{
				this.f000138 = this.f000138.NextSibling;
			}
			return this.f000138 != null;
		}

		// Token: 0x06000BE5 RID: 3045 RVA: 0x00031918 File Offset: 0x0002FB18
		public void Reset()
		{
			this.f000137 = true;
			this.f000138 = null;
		}

		// Token: 0x04000A36 RID: 2614
		private CompositeNode f000136;

		// Token: 0x04000A37 RID: 2615
		private bool f000137;

		// Token: 0x04000A38 RID: 2616
		private Node f000138;
	}
}
