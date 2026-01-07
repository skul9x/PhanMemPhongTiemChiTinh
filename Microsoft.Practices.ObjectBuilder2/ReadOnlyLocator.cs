using System;
using System.Collections.Generic;

namespace Microsoft.Practices.ObjectBuilder2
{
	// Token: 0x02000040 RID: 64
	public class ReadOnlyLocator : ReadableLocator
	{
		// Token: 0x06000119 RID: 281 RVA: 0x00004595 File Offset: 0x00003595
		public ReadOnlyLocator(IReadableLocator innerLocator)
		{
			Guard.ArgumentNotNull(innerLocator, "innerLocator");
			this.innerLocator = innerLocator;
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x0600011A RID: 282 RVA: 0x000045AF File Offset: 0x000035AF
		public override int Count
		{
			get
			{
				return this.innerLocator.Count;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x0600011B RID: 283 RVA: 0x000045BC File Offset: 0x000035BC
		public override IReadableLocator ParentLocator
		{
			get
			{
				if (this.innerLocator.ParentLocator != null)
				{
					return new ReadOnlyLocator(this.innerLocator.ParentLocator);
				}
				return null;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x0600011C RID: 284 RVA: 0x000045DD File Offset: 0x000035DD
		public override bool ReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600011D RID: 285 RVA: 0x000045E0 File Offset: 0x000035E0
		public override bool Contains(object key)
		{
			return this.innerLocator.Contains(key);
		}

		// Token: 0x0600011E RID: 286 RVA: 0x000045EE File Offset: 0x000035EE
		public override object Get(object key)
		{
			return this.innerLocator.Get(key);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x000045FC File Offset: 0x000035FC
		public override IEnumerator<KeyValuePair<object, object>> GetEnumerator()
		{
			return this.innerLocator.GetEnumerator();
		}

		// Token: 0x04000037 RID: 55
		private readonly IReadableLocator innerLocator;
	}
}
