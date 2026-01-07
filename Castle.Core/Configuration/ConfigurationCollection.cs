using System;
using System.Collections;

namespace Castle.Core.Configuration
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class ConfigurationCollection : ReadOnlyCollectionBase
	{
		// Token: 0x0600017B RID: 379 RVA: 0x0000378E File Offset: 0x0000278E
		public ConfigurationCollection()
		{
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00003796 File Offset: 0x00002796
		public ConfigurationCollection(ConfigurationCollection value)
		{
			this.AddRange(value);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x000037A5 File Offset: 0x000027A5
		public ConfigurationCollection(IConfiguration[] value)
		{
			this.AddRange(value);
		}

		// Token: 0x1700004D RID: 77
		public IConfiguration this[int index]
		{
			get
			{
				return (IConfiguration)base.InnerList[index];
			}
			set
			{
				base.InnerList[index] = value;
			}
		}

		// Token: 0x1700004E RID: 78
		public IConfiguration this[string name]
		{
			get
			{
				foreach (object obj in base.InnerList)
				{
					IConfiguration configuration = (IConfiguration)obj;
					if (name.Equals(configuration.Name))
					{
						return configuration;
					}
				}
				return null;
			}
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00003840 File Offset: 0x00002840
		public IConfiguration Add(IConfiguration value)
		{
			base.InnerList.Add(value);
			return value;
		}

		// Token: 0x06000182 RID: 386 RVA: 0x00003850 File Offset: 0x00002850
		public void AddRange(IConfiguration[] value)
		{
			foreach (IConfiguration value2 in value)
			{
				this.Add(value2);
			}
		}

		// Token: 0x06000183 RID: 387 RVA: 0x0000387C File Offset: 0x0000287C
		public void AddRange(ConfigurationCollection value)
		{
			foreach (object obj in value)
			{
				IConfiguration value2 = (IConfiguration)obj;
				this.Add(value2);
			}
		}

		// Token: 0x06000184 RID: 388 RVA: 0x000038D4 File Offset: 0x000028D4
		public void CopyTo(IConfiguration[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x000038E3 File Offset: 0x000028E3
		public bool Contains(IConfiguration value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x000038F1 File Offset: 0x000028F1
		public void Remove(IConfiguration value)
		{
			base.InnerList.Remove(value);
		}
	}
}
