using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200028F RID: 655
	[Serializable]
	public class TThuockhoCollection : ActiveList<TThuockho, TThuockhoCollection>
	{
		// Token: 0x060050E3 RID: 20707 RVA: 0x00141AD4 File Offset: 0x0013FCD4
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
