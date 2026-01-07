using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001F7 RID: 503
	[Serializable]
	public class TThuockhoCollection : ActiveList<TThuockho, TThuockhoCollection>
	{
		// Token: 0x06003B83 RID: 15235 RVA: 0x000E6878 File Offset: 0x000E4A78
		public TThuockhoCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThuockho tthuockho = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthuockho.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthuockho, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(tthuockho);
						break;
					}
				}
			}
			return this;
		}
	}
}
