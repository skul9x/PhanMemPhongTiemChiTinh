using System;
using System.Collections;

namespace Castle.MicroKernel.ComponentActivator
{
	// Token: 0x02000005 RID: 5
	public class DecomissioningResponsibility
	{
		// Token: 0x0600000F RID: 15 RVA: 0x00002178 File Offset: 0x00001178
		public void AddResponsiblity(object instance, IHandler handler)
		{
			if (instance == null)
			{
				throw new ArgumentNullException("instance");
			}
			if (handler == null)
			{
				throw new ArgumentNullException("handler");
			}
			this.references.Add(new DecomissioningResponsibilityReference(instance, handler));
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000021AE File Offset: 0x000011AE
		public bool HasResponsibilities
		{
			get
			{
				return this.references.Count != 0;
			}
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000021C4 File Offset: 0x000011C4
		public void ReleaseResponsibilities()
		{
			foreach (object obj in this.references)
			{
				DecomissioningResponsibilityReference decomissioningResponsibilityReference = (DecomissioningResponsibilityReference)obj;
				decomissioningResponsibilityReference.Handler.Release(decomissioningResponsibilityReference.Instance);
			}
			this.references.Clear();
		}

		// Token: 0x04000005 RID: 5
		private IList references = new ArrayList();
	}
}
